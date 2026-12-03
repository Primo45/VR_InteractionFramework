using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Scene 04 physical examination: the instruments in the room do what they do in a real clinic and read out the
/// current patient's own values (PatientVitals, from the doctor-checked record).
///  1 Weight scale + stadiometer   2 Blood-pressure monitor (cuff size, rest, posture, 2 readings)
///  3 Blood collection set (gloves → tourniquet → alcohol → draw → release → label → sharps)   4 Blood analyzer   5 EMR tablet
/// Everything is logged in ExamSession (values, step order, mistakes) for scoring and the AI report.
/// The "exam finished" panel (NextPanel) appears only when history taking AND the required exams are done.
/// </summary>
public class ExamStationsController : MonoBehaviour
{
    public static ExamStationsController Instance { get; private set; }

    public CasePatientSpawner spawner;
    public GameObject nextPanel;
    [Header("Places")]
    public Transform scaleSpot, stadiometerSpot, bedSeat, bedFeet, headPlate;
    public float headPlateTopY = 0f;
    [Header("Visuals")]
    public GameObject cuffVisual, tubeVisual, tourniquetVisual;
    public Transform tubeAtSet, tubeAtAnalyzer;
    [Header("Arrows (hidden when the station is done)")]
    public GameObject arrowAnthro, arrowBP, arrowBlood, arrowAnalyzer, arrowEMR;

    [Header("1 Weight / height")]
    public TextMeshProUGUI txtScaleLcd, txtAnthroStatus;
    public Button btnStepOn, btnHeight, btnSaveAnthro, btnBackToChair;
    [Tooltip("More 'back to the chair' buttons on other stations")]
    public Button[] btnBackToChairOther = new Button[0];
    [Header("2 Blood pressure")]
    public TextMeshProUGUI txtBPLcd, txtBPStatus;
    public Button btnCuffS, btnCuffM, btnCuffL, btnCuffXL, btnRest, btnPosition, btnWrap, btnStartBP, btnSaveBP;
    [Header("3 Blood draw")]
    public TextMeshProUGUI txtBloodStatus;
    public Button btnGloves, btnTourniquet, btnAlcohol, btnDraw, btnRelease, btnDispose, btnGoBed;
    public Button[] btnLabels = new Button[3];
    public TextMeshProUGUI[] txtLabels = new TextMeshProUGUI[3];
    [Header("4 Analyzer")]
    public TextMeshProUGUI txtAnalyzerLcd, txtAnalyzerStatus;
    public Button btnLoadTube, btnTestGlucose, btnTestLipid, btnRunTest;
    [Header("5 EMR")]
    public TextMeshProUGUI txtEMR;
    [Tooltip("Live BMI screen laid over the EMR tablet on the desk")]
    public TextMeshProUGUI txtTabletBMI;
    [Tooltip("Arrow + 'ดูผลการบันทึก BMI ได้ที่นี่', shown once the BMI is recorded")]
    public GameObject bmiPointer;
    [Header("Real instruments")]
    [Tooltip("Opening of the sharps container (needle is dropped here)")]
    public Transform sharpsPoint;

    [Tooltip("Seconds that stand for the 5-minute rest before measuring blood pressure")]
    public float restSeconds = 5f;

    readonly string[] labelCodes = new string[3];
    bool busy;
    string pendingTest = "";

    static readonly Color Ok = new Color(0.16f, 0.66f, 0.38f), Warn = new Color(0.88f, 0.45f, 0.12f), Ink = new Color(0.12f, 0.15f, 0.2f);

    void Awake() { Instance = this; }
    void OnDestroy() { if (Instance == this) Instance = null; }

    void Start()
    {
        if (!spawner) spawner = FindFirstObjectByType<CasePatientSpawner>();
        CaseRound.EnsureStarted();
        var p = PatientRecordDatabase.GetOrSelectCurrentPatient();
        if (p != null) ExamSession.Begin(p.Code);

        Wire(btnStepOn, () => StartCoroutine(StepOnScale()));
        Wire(btnHeight, () => StartCoroutine(MeasureHeight()));
        Wire(btnSaveAnthro, SaveAnthro);
        Wire(btnBackToChair, () => StartCoroutine(BackToChair()));
        foreach (var b in btnBackToChairOther) Wire(b, () => StartCoroutine(BackToChair()));

        Wire(btnCuffS, () => PickCuff("S")); Wire(btnCuffM, () => PickCuff("M"));
        Wire(btnCuffL, () => PickCuff("L")); Wire(btnCuffXL, () => PickCuff("XL"));
        Wire(btnRest, () => StartCoroutine(Rest()));
        Wire(btnPosition, Position);
        Wire(btnWrap, WrapCuff);
        Wire(btnStartBP, () => StartCoroutine(MeasureBP()));
        Wire(btnSaveBP, SaveBP);

        Wire(btnGoBed, () => StartCoroutine(GoToBed()));
        Wire(btnGloves, () => BloodStep("gloves"));
        Wire(btnTourniquet, () => BloodStep("tourniquet"));
        Wire(btnAlcohol, () => BloodStep("alcohol"));
        Wire(btnDraw, () => StartCoroutine(Draw()));
        Wire(btnRelease, () => BloodStep("release"));
        Wire(btnDispose, () => BloodStep("dispose"));
        for (int i = 0; i < btnLabels.Length; i++) { int k = i; Wire(btnLabels[i], () => Label(k)); }

        Wire(btnLoadTube, LoadTube);
        Wire(btnTestGlucose, () => ChooseTest("glucose"));
        Wire(btnTestLipid, () => ChooseTest("lipid"));
        Wire(btnRunTest, () => StartCoroutine(RunAnalyzer()));

        MakeLabels();
        if (cuffVisual) cuffVisual.SetActive(false);
        if (tubeVisual) tubeVisual.SetActive(false);
        if (tourniquetVisual) tourniquetVisual.SetActive(false);
        RefreshAll();
    }

    /// <summary>A hand-held instrument touched the patient's arm (or the sharps box): do that blood-draw step.</summary>
    public void UseTool(string step)
    {
        if (!Gate()) return;
        if (step == "draw") StartCoroutine(Draw());
        else BloodStep(step);
    }

    public bool HasPatientArm => spawner && spawner.Anim;

    /// <summary>Inside of the elbow of the arm used for blood draws (right arm).</summary>
    public Vector3 ArmPoint()
    {
        var pose = spawner && spawner.Current ? PatientArmPose.On(spawner.Current) : null;
        return pose ? pose.ElbowPoint(false) : Vector3.one * 9999f;
    }

    void ArmPose(bool leftArm, PatientArmPose.Kind k)
    {
        if (!spawner || !spawner.Current) return;
        PatientArmPose.On(spawner.Current).Set(leftArm, k);
    }

    void ArmsDown() { if (spawner && spawner.Current) PatientArmPose.On(spawner.Current).Clear(); }

    void Wire(Button b, Action a) { if (b) b.onClick.AddListener(() => { if (Gate()) a(); }); }

    /// <summary>Instruments are used after the 6 history topics are saved.</summary>
    bool Gate()
    {
        if (busy || (spawner && spawner.Moving)) return false;
        if (!HistorySession.AllSaved)
        {
            SetAll("<color=#E0901F>ซักประวัติให้ครบ 6 หัวข้อก่อน แล้วจึงเริ่มตรวจร่างกาย</color>");
            return false;
        }
        return true;
    }

    void SetAll(string msg)
    {
        foreach (var t in new[] { txtAnthroStatus, txtBPStatus, txtBloodStatus, txtAnalyzerStatus }) if (t) t.text = msg;
    }

    // ===================================================================== 1 weight / height
    IEnumerator StepOnScale()
    {
        if (!spawner || !spawner.Current || !scaleSpot) yield break;
        busy = true;
        Status(txtAnthroStatus, "เชิญผู้ป่วยถอดรองเท้าแล้วขึ้นยืนบนเครื่องชั่ง…");
        ExamSession.Event("patient to scale");
        ArmsDown();
        if (cuffVisual && cuffVisual.activeSelf) { cuffVisual.SetActive(false); ExamSession.CuffOn = false; }
        yield return spawner.WalkTo(scaleSpot.position, scaleSpot.forward);
        ExamSession.OnScale = true;
        // the reading settles like a real digital scale
        float w = ExamSession.Vitals.WeightKg, t = 0;
        while (t < 2.2f)
        {
            t += Time.deltaTime;
            float shown = w * Mathf.Clamp01(t / 1.2f) + (t < 1.8f ? Mathf.Sin(t * 23f) * 0.4f * (1.8f - t) : 0f);
            Lcd(txtScaleLcd, $"{Mathf.Max(0, shown).ToString("0.0", CultureInfo.InvariantCulture)} kg");
            yield return null;
        }
        Lcd(txtScaleLcd, $"<b>{w.ToString("0.0", CultureInfo.InvariantCulture)}</b> kg  <size=60%>นิ่งแล้ว</size>");
        ExamSession.WeightMeasured = true;
        ExamSession.Event($"weight {w} kg");
        busy = false;
        Status(txtAnthroStatus, "อ่านน้ำหนักแล้ว ต่อไป: ให้ผู้ป่วยยืนชิดเสาวัดส่วนสูง แล้วเลื่อนไม้วัดลงถึงศีรษะ");
        RefreshAll();
    }

    IEnumerator MeasureHeight()
    {
        if (!ExamSession.OnScale) { Status(txtAnthroStatus, "ให้ผู้ป่วยขึ้นเครื่องชั่ง/ยืนที่จุดวัดก่อน"); yield break; }
        busy = true;
        if (stadiometerSpot) yield return spawner.WalkTo(stadiometerSpot.position, stadiometerSpot.forward);
        Status(txtAnthroStatus, "ยืนตัวตรง ส้นเท้า ก้น หลัง ชิดเสา มองตรง — กำลังเลื่อนไม้วัดลง…");
        float headY = HeadTop();
        if (headPlate)
        {
            Vector3 p0 = headPlate.position, p1 = new Vector3(p0.x, headY, p0.z);
            float t = 0;
            while (t < 1.6f) { t += Time.deltaTime; headPlate.position = Vector3.Lerp(p0, p1, Mathf.SmoothStep(0, 1, t / 1.6f)); yield return null; }
        }
        float h = ExamSession.Vitals.HeightCm;
        Lcd(txtScaleLcd, $"{ExamSession.Vitals.WeightKg.ToString("0.0", CultureInfo.InvariantCulture)} kg   |   <b>{h:0}</b> cm");
        ExamSession.HeightMeasured = true;
        ExamSession.Event($"height {h} cm");
        busy = false;
        Status(txtAnthroStatus, "อ่านส่วนสูงแล้ว กด \"บันทึกน้ำหนัก/ส่วนสูง\" แล้วให้ผู้ป่วยกลับไปนั่ง");
        RefreshAll();
    }

    float HeadTop()
    {
        var an = spawner ? spawner.Anim : null;
        var head = an ? an.GetBoneTransform(HumanBodyBones.Head) : null;
        return head ? head.position.y + 0.12f : spawner.transform.position.y + ExamSession.Vitals.HeightCm / 100f;
    }

    void SaveAnthro()
    {
        if (!ExamSession.WeightMeasured || !ExamSession.HeightMeasured) { Status(txtAnthroStatus, "ยังวัดไม่ครบ: ต้องชั่งน้ำหนักและวัดส่วนสูงก่อนบันทึก"); return; }
        ExamSession.AnthroSaved = true;
        ExamSession.Event("anthro saved");
        Status(txtAnthroStatus, $"<color=#28A862>บันทึกแล้ว</color> BMI {ExamSession.Vitals.BMI.ToString("0.0", CultureInfo.InvariantCulture)} — ส่งเข้าแท็บเล็ต EMR แล้ว");
        RefreshAll();
    }

    IEnumerator BackToChair()
    {
        if (!spawner || spawner.OnMainChair) yield break;
        busy = true;
        if (headPlate) headPlate.position = new Vector3(headPlate.position.x, headPlateTopY, headPlate.position.z);
        if (tourniquetVisual) tourniquetVisual.SetActive(false);
        ArmsDown();
        yield return spawner.ReturnToChair();
        ExamSession.OnScale = false;
        busy = false;
        RefreshAll();
    }

    // ===================================================================== 2 blood pressure
    void PickCuff(string c)
    {
        ExamSession.Cuff = c;
        bool ok = c == ExamSession.Vitals.CorrectCuff;
        ExamSession.Event("cuff " + c + (ok ? " ok" : " wrong"));
        Status(txtBPStatus, $"เลือกผ้าพันแขน {PatientVitals.CuffName(c)}");
        RefreshAll();
    }

    IEnumerator Rest()
    {
        if (!spawner.OnMainChair) { Status(txtBPStatus, "ให้ผู้ป่วยกลับไปนั่งที่เก้าอี้ก่อน"); yield break; }
        busy = true;
        float t = restSeconds;
        while (t > 0)
        {
            float min = t / restSeconds * 5f;
            Status(txtBPStatus, $"ผู้ป่วยนั่งพัก ไม่พูดคุย งดกาแฟ/บุหรี่ก่อนวัด… <b>{Mathf.FloorToInt(min)}:{Mathf.FloorToInt(min % 1f * 60f):00}</b> นาที");
            t -= Time.deltaTime; yield return null;
        }
        ExamSession.Rested = true; ExamSession.Event("rested 5 min");
        busy = false;
        Status(txtBPStatus, "พักครบ 5 นาทีแล้ว");
        RefreshAll();
    }

    void Position()
    {
        if (!spawner.OnMainChair) { Status(txtBPStatus, "ให้ผู้ป่วยกลับไปนั่งที่เก้าอี้ก่อน"); return; }
        ExamSession.Positioned = true; ExamSession.Event("posture ok");
        ArmPose(true, PatientArmPose.Kind.RestOnTable);
        Status(txtBPStatus, "จัดท่าแล้ว: นั่งพิงพนัก เท้าวางราบ ไม่ไขว่ห้าง แขนวางระดับหัวใจ");
        RefreshAll();
    }

    void WrapCuff()
    {
        if (string.IsNullOrEmpty(ExamSession.Cuff)) { Status(txtBPStatus, "เลือกขนาดผ้าพันแขนก่อน"); return; }
        if (!spawner.OnMainChair) { Status(txtBPStatus, "ให้ผู้ป่วยกลับไปนั่งที่เก้าอี้ก่อน"); return; }
        ExamSession.CuffOn = true; ExamSession.Event("cuff on upper arm");
        AttachCuff();
        Status(txtBPStatus, "พันผ้าที่ต้นแขนเหนือข้อพับ ~2-3 ซม. แล้ว พร้อมวัด");
        RefreshAll();
    }

    void AttachCuff()
    {
        if (!cuffVisual || !spawner || !spawner.Anim) return;
        var up = spawner.Anim.GetBoneTransform(HumanBodyBones.LeftUpperArm);
        var low = spawner.Anim.GetBoneTransform(HumanBodyBones.LeftLowerArm);
        if (!up || !low) return;
        cuffVisual.SetActive(true);
        float s = ExamSession.Cuff == "S" ? 0.75f : ExamSession.Cuff == "L" ? 1.2f : ExamSession.Cuff == "XL" ? 1.4f : 1f;
        cuffVisual.transform.SetParent(null, false);
        cuffVisual.transform.localScale = new Vector3(0.115f * s, 0.07f, 0.115f * s);     // cylinder: 14 cm wide band
        cuffVisual.transform.position = Vector3.Lerp(up.position, low.position, 0.5f);
        cuffVisual.transform.rotation = Quaternion.FromToRotation(Vector3.up, (low.position - up.position).normalized);
        cuffVisual.transform.SetParent(up, true);
    }

    IEnumerator MeasureBP()
    {
        if (!spawner.OnMainChair) { Status(txtBPStatus, "ให้ผู้ป่วยนั่งที่เก้าอี้ก่อนวัดความดัน"); yield break; }
        if (!ExamSession.CuffOn) { Status(txtBPStatus, "พันผ้าพันแขนที่ต้นแขนผู้ป่วยก่อน"); yield break; }
        if (!ExamSession.NeedsBP) { Status(txtBPStatus, "เคสนี้ไม่มีข้อมูลความดันในเวชระเบียน (ไม่ต้องวัด)"); yield break; }
        if (ExamSession.Readings.Count >= 2) { Status(txtBPStatus, "วัดครบ 2 ครั้งแล้ว กดบันทึกค่าเฉลี่ย"); yield break; }
        if (!ExamSession.Rested) ExamSession.Error("วัดความดันโดยไม่ให้ผู้ป่วยนั่งพัก 5 นาที");
        if (!ExamSession.Positioned) ExamSession.Error("วัดความดันโดยไม่จัดท่านั่ง/แขนให้ถูกต้อง");
        if (ExamSession.Cuff != ExamSession.Vitals.CorrectCuff) ExamSession.Error($"ใช้ผ้าพันแขนขนาด {ExamSession.Cuff} (ควรใช้ {ExamSession.Vitals.CorrectCuff})");
        busy = true;
        int n = ExamSession.Readings.Count + 1;
        var r = ExamSession.Vitals.Reading(n);
        Status(txtBPStatus, $"กำลังวัดครั้งที่ {n}… ให้ผู้ป่วยอยู่นิ่ง ไม่พูด");
        float top = r.x + 30, t = 0;
        while (t < 2.5f) { t += Time.deltaTime; Lcd(txtBPLcd, $"<size=55%>กำลังบีบลม</size>\n{Mathf.RoundToInt(top * t / 2.5f)} mmHg"); yield return null; }
        t = 0;
        while (t < 3.2f) { t += Time.deltaTime; Lcd(txtBPLcd, $"<size=55%>กำลังปล่อยลม</size>\n{Mathf.RoundToInt(Mathf.Lerp(top, r.y - 10, t / 3.2f))} mmHg"); yield return null; }
        ExamSession.Readings.Add(r);
        ExamSession.Event($"BP reading {n}: {r.x}/{r.y}");
        Lcd(txtBPLcd, $"<size=55%>SYS</size> <b>{r.x}</b>   <size=55%>DIA</size> <b>{r.y}</b>  <size=50%>mmHg</size>\n<size=50%>ครั้งที่ {n}</size>");
        busy = false;
        Status(txtBPStatus, n == 1 ? "ได้ค่าครั้งที่ 1 แล้ว — เว้น 1-2 นาทีแล้ววัดซ้ำครั้งที่ 2" : $"ได้ 2 ครั้งแล้ว ค่าเฉลี่ย {ExamSession.BPAverage.x}/{ExamSession.BPAverage.y} mmHg — กดบันทึก");
        RefreshAll();
    }

    void SaveBP()
    {
        if (ExamSession.Readings.Count == 0) { Status(txtBPStatus, "ยังไม่ได้วัดความดัน"); return; }
        if (ExamSession.Readings.Count < 2) ExamSession.Error("บันทึกความดันจากการวัดเพียงครั้งเดียว (ควรวัด 2 ครั้งแล้วใช้ค่าเฉลี่ย)");
        ExamSession.BPSaved = true;
        var a = ExamSession.BPAverage;
        ExamSession.Event($"BP saved avg {a.x}/{a.y}");
        Lcd(txtBPLcd, $"<size=55%>เฉลี่ย</size> <b>{a.x}/{a.y}</b> <size=50%>mmHg</size>");
        Status(txtBPStatus, "<color=#28A862>บันทึกความดันแล้ว</color> — ถอดผ้าพันแขนแล้ว");
        if (cuffVisual) cuffVisual.SetActive(false);
        ExamSession.CuffOn = false;
        ArmPose(true, PatientArmPose.Kind.None);
        RefreshAll();
    }

    // ===================================================================== 3 blood draw
    static readonly string[] BloodOrder = { "gloves", "tourniquet", "alcohol", "draw", "release", "label", "dispose" };
    static readonly Dictionary<string, string> BloodName = new Dictionary<string, string>
    {
        { "gloves", "สวมถุงมือ" }, { "tourniquet", "รัดสายรัดเหนือจุดเจาะ" }, { "alcohol", "เช็ดแอลกอฮอล์ 70% รอแห้ง" },
        { "draw", "เจาะเลือดใส่หลอด" }, { "release", "คลายสายรัด กดสำลีห้ามเลือด" }, { "label", "ติดฉลากชื่อ/รหัสผู้ป่วย" }, { "dispose", "ทิ้งเข็มลงภาชนะของมีคม" },
    };

    IEnumerator GoToBed()
    {
        if (!bedFeet || !bedSeat) yield break;
        busy = true;
        Status(txtBloodStatus, "เชิญผู้ป่วยนั่งที่เตียงตรวจ เหยียดแขน…");
        if (cuffVisual) cuffVisual.SetActive(false);
        ArmsDown();
        yield return spawner.WalkTo(bedFeet.position, bedSeat.forward, bedSeat);
        ArmPose(false, PatientArmPose.Kind.Extended);
        yield return new WaitForSeconds(0.8f);
        busy = false;
        Status(txtBloodStatus, "ผู้ป่วยนั่งเหยียดแขนขวาพร้อมแล้ว — หยิบอุปกรณ์บนถาดด้วยมือ แล้วนำไปที่ข้อพับแขนผู้ป่วย");
        RefreshAll();
    }

    bool AtBed => spawner && spawner.Seated && !spawner.OnMainChair;

    void BloodStep(string step)
    {
        if (!ExamSession.NeedsBlood) { Status(txtBloodStatus, "เคสนี้ไม่มีผลตรวจเลือดในเวชระเบียน (ไม่ต้องเจาะเลือด)"); return; }
        if (step != "gloves" && step != "dispose" && !AtBed) { Status(txtBloodStatus, "เชิญผู้ป่วยไปนั่งที่เตียงตรวจก่อน"); return; }
        if (ExamSession.BloodSteps.Contains(step)) return;
        int idx = Array.IndexOf(BloodOrder, step);
        for (int i = 0; i < idx; i++)
            if (!ExamSession.BloodSteps.Contains(BloodOrder[i]))
            {
                ExamSession.Error($"ขั้นตอนเจาะเลือดผิดลำดับ: \"{BloodName[step]}\" ก่อน \"{BloodName[BloodOrder[i]]}\"");
                break;
            }
        if (step == "dispose" && !ExamSession.Drawn) { Status(txtBloodStatus, "ยังไม่ได้ใช้เข็ม"); return; }
        ExamSession.BloodSteps.Add(step);
        switch (step)
        {
            case "gloves": ExamSession.Gloves = true; break;
            case "tourniquet": ExamSession.Tourniquet = true; if (tourniquetVisual) AttachTourniquet(); break;
            case "alcohol": ExamSession.Alcohol = true; break;
            case "release": ExamSession.Released = true; if (tourniquetVisual) tourniquetVisual.SetActive(false); break;
            case "dispose": ExamSession.Disposed = true; break;
        }
        ExamSession.Event("blood step " + step);
        Status(txtBloodStatus, "<color=#2E9E5B><b>OK</b></color> " + BloodName[step] + NextBloodHint());
        RefreshAll();
    }

    void AttachTourniquet()
    {
        var an = spawner ? spawner.Anim : null;
        var up = an ? an.GetBoneTransform(HumanBodyBones.RightUpperArm) : null;
        var low = an ? an.GetBoneTransform(HumanBodyBones.RightLowerArm) : null;
        if (!up || !low) return;
        tourniquetVisual.SetActive(true);
        tourniquetVisual.transform.SetParent(null, false);
        tourniquetVisual.transform.localScale = new Vector3(0.1f, 0.012f, 0.1f);
        tourniquetVisual.transform.position = Vector3.Lerp(up.position, low.position, 0.8f);
        tourniquetVisual.transform.rotation = Quaternion.FromToRotation(Vector3.up, (low.position - up.position).normalized);
        tourniquetVisual.transform.SetParent(up, true);
    }

    IEnumerator Draw()
    {
        if (!ExamSession.NeedsBlood) { Status(txtBloodStatus, "เคสนี้ไม่ต้องเจาะเลือด"); yield break; }
        if (!AtBed) { Status(txtBloodStatus, "เชิญผู้ป่วยไปนั่งที่เตียงตรวจก่อน"); yield break; }
        if (ExamSession.Drawn) yield break;
        if (!ExamSession.Gloves) ExamSession.Error("เจาะเลือดโดยไม่สวมถุงมือ");
        BloodStepOrderCheck("draw");
        busy = true;
        Status(txtBloodStatus, "แทงเข็มทำมุม 15-30° เลือดไหลเข้าหลอด…");
        if (tubeVisual) { tubeVisual.SetActive(true); if (tubeAtSet) tubeVisual.transform.SetPositionAndRotation(tubeAtSet.position, tubeAtSet.rotation); }
        yield return new WaitForSeconds(2.2f);
        ExamSession.Drawn = true;
        ExamSession.BloodSteps.Add("draw");
        ExamSession.Event("blood drawn");
        busy = false;
        Status(txtBloodStatus, "<color=#2E9E5B><b>OK</b></color> ได้ตัวอย่างเลือดแล้ว" + NextBloodHint());
        RefreshAll();
    }

    void BloodStepOrderCheck(string step)
    {
        int idx = Array.IndexOf(BloodOrder, step);
        for (int i = 0; i < idx; i++)
            if (!ExamSession.BloodSteps.Contains(BloodOrder[i]))
            { ExamSession.Error($"ขั้นตอนเจาะเลือดผิดลำดับ: \"{BloodName[step]}\" ก่อน \"{BloodName[BloodOrder[i]]}\""); break; }
    }

    void MakeLabels()
    {
        var codes = new List<string>();
        foreach (var p in PatientRecordDatabase.AllPatients) if (p.Code != ExamSession.PatientCode) codes.Add(p.Code);
        var rnd = new System.Random((ExamSession.PatientCode ?? "x").GetHashCode());
        int right = rnd.Next(3);
        for (int i = 0; i < 3; i++)
        {
            string code = i == right ? ExamSession.PatientCode : codes.Count > 0 ? codes[rnd.Next(codes.Count)] : "-";
            codes.Remove(code);
            labelCodes[i] = code;
            var p = PatientRecordDatabase.FindByCode(code);
            if (txtLabels.Length > i && txtLabels[i]) txtLabels[i].text = $"<b>{code}</b>\n<size=70%>{(p != null ? p.FullName : "")}</size>";
        }
    }

    void Label(int i)
    {
        if (!ExamSession.Drawn) { Status(txtBloodStatus, "ยังไม่มีหลอดเลือดให้ติดฉลาก"); return; }
        if (ExamSession.Labeled) return;
        BloodStepOrderCheck("label");
        ExamSession.Labeled = true;
        ExamSession.LabelCorrect = labelCodes[i] == ExamSession.PatientCode;
        ExamSession.BloodSteps.Add("label");
        if (!ExamSession.LabelCorrect) ExamSession.Error($"ติดฉลากหลอดเลือดผิดคน ({labelCodes[i]} แทน {ExamSession.PatientCode})");
        ExamSession.Event("label " + labelCodes[i]);
        Status(txtBloodStatus, (ExamSession.LabelCorrect ? "<color=#2E9E5B><b>OK</b></color> ติดฉลากแล้ว (ตรวจสอบชื่อ-รหัสตรงกับผู้ป่วย)" : "<color=#E0901F>ติดฉลากแล้ว</color>") + NextBloodHint());
        RefreshAll();
    }

    string NextBloodHint()
    {
        foreach (var s in BloodOrder) if (!ExamSession.BloodSteps.Contains(s)) return $"\n<size=85%>ขั้นต่อไป: {BloodName[s]}</size>";
        return "\n<size=85%>ครบทุกขั้นตอน นำหลอดเลือดไปใส่เครื่องวิเคราะห์</size>";
    }

    // ===================================================================== 4 analyzer
    void LoadTube()
    {
        if (!ExamSession.Drawn || !ExamSession.Labeled) { Status(txtAnalyzerStatus, "ต้องมีหลอดเลือดที่ติดฉลากแล้วก่อน"); return; }
        ExamSession.TubeLoaded = true; ExamSession.Event("tube loaded");
        if (tubeVisual && tubeAtAnalyzer) tubeVisual.transform.SetPositionAndRotation(tubeAtAnalyzer.position, tubeAtAnalyzer.rotation);
        Status(txtAnalyzerStatus, "ใส่หลอดเลือดแล้ว เลือกรายการตรวจ");
        RefreshAll();
    }

    void ChooseTest(string test)
    {
        if (!ExamSession.TubeLoaded) { Status(txtAnalyzerStatus, "ใส่หลอดเลือดก่อน"); return; }
        pendingTest = test;
        Status(txtAnalyzerStatus, "เลือก " + (test == "lipid" ? "Lipid profile" : "FBS + HbA1c") + " แล้ว กดเริ่มวิเคราะห์");
        RefreshAll();
    }

    IEnumerator RunAnalyzer()
    {
        if (!ExamSession.TubeLoaded) { Status(txtAnalyzerStatus, "ใส่หลอดเลือดก่อน"); yield break; }
        if (string.IsNullOrEmpty(pendingTest)) { Status(txtAnalyzerStatus, "เลือกรายการตรวจก่อน"); yield break; }
        busy = true;
        float t = 0;
        while (t < 4f) { t += Time.deltaTime; Lcd(txtAnalyzerLcd, $"<size=60%>กำลังวิเคราะห์</size>\n{Mathf.RoundToInt(t / 4f * 100)}%"); yield return null; }
        ExamSession.TestChosen = pendingTest;
        var v = ExamSession.Vitals;
        if (pendingTest != v.BloodTest)
        {
            ExamSession.Error($"สั่งตรวจเลือดไม่ตรงกับโรค (เลือก {(pendingTest == "lipid" ? "Lipid profile" : "FBS + HbA1c")} ควรเป็น {v.BloodTestName})");
            Lcd(txtAnalyzerLcd, "<size=55%>ไม่มีผลรายการนี้ในเวชระเบียนผู้ป่วย</size>");
            Status(txtAnalyzerStatus, "<color=#E0901F>รายการตรวจไม่ตรงกับโรคของผู้ป่วย เลือกใหม่แล้ววิเคราะห์ซ้ำ</color>");
            ExamSession.ResultReady = false;
        }
        else
        {
            ExamSession.ResultReady = true;
            Lcd(txtAnalyzerLcd, $"<size=60%>{v.BloodResultText()}</size>");
            Status(txtAnalyzerStatus, "<color=#28A862>ได้ผลตรวจแล้ว</color> — ส่งเข้าแท็บเล็ต EMR แล้ว");
            ExamSession.Event("analyzer result " + pendingTest);
        }
        busy = false;
        RefreshAll();
    }

    // ===================================================================== common
    static void Lcd(TextMeshProUGUI t, string s) { if (t) t.text = s; }
    static void Status(TextMeshProUGUI t, string s) { if (t) t.text = s; }

    void SetDone(Button b, bool done, bool enabled = true)
    {
        if (!b) return;
        var vp = b.GetComponent<VRPokeButton>();
        if (vp) vp.SetBaseColor(done ? new Color(0.78f, 0.93f, 0.83f) : enabled ? new Color(0.18f, 0.49f, 0.88f) : new Color(0.7f, 0.74f, 0.8f));
    }

    public void RefreshAll()
    {
        var v = ExamSession.Vitals;
        if (v == null) return;
        SetDone(btnStepOn, ExamSession.WeightMeasured);
        SetDone(btnHeight, ExamSession.HeightMeasured, ExamSession.OnScale);
        SetDone(btnSaveAnthro, ExamSession.AnthroSaved, ExamSession.WeightMeasured && ExamSession.HeightMeasured);
        SetDone(btnBackToChair, spawner && spawner.OnMainChair);
        foreach (var b in btnBackToChairOther) SetDone(b, spawner && spawner.OnMainChair);
        foreach (var (b, c) in new[] { (btnCuffS, "S"), (btnCuffM, "M"), (btnCuffL, "L"), (btnCuffXL, "XL") }) SetDone(b, ExamSession.Cuff == c);
        SetDone(btnRest, ExamSession.Rested); SetDone(btnPosition, ExamSession.Positioned); SetDone(btnWrap, ExamSession.CuffOn || ExamSession.BPSaved);
        SetDone(btnStartBP, ExamSession.Readings.Count >= 2); SetDone(btnSaveBP, ExamSession.BPSaved, ExamSession.Readings.Count > 0);
        SetDone(btnGoBed, AtBed || ExamSession.Drawn);
        SetDone(btnGloves, ExamSession.Gloves); SetDone(btnTourniquet, ExamSession.Tourniquet); SetDone(btnAlcohol, ExamSession.Alcohol);
        SetDone(btnDraw, ExamSession.Drawn); SetDone(btnRelease, ExamSession.Released); SetDone(btnDispose, ExamSession.Disposed);
        for (int i = 0; i < btnLabels.Length; i++) SetDone(btnLabels[i], ExamSession.Labeled && labelCodes[i] == ExamSession.PatientCode, !ExamSession.Labeled);
        SetDone(btnLoadTube, ExamSession.TubeLoaded); SetDone(btnTestGlucose, pendingTest == "glucose"); SetDone(btnTestLipid, pendingTest == "lipid");
        SetDone(btnRunTest, ExamSession.ResultReady);

        if (txtEMR)
        {
            string req = $"ต้องตรวจ: ชั่งน้ำหนัก/ส่วนสูง{(ExamSession.NeedsBP ? ", ความดัน 2 ครั้ง" : "")}{(ExamSession.NeedsBlood ? ", " + v.BloodTestName : "")}";
            string m = ExamSession.MeasuredText();
            txtEMR.text = $"<b>EMR · {v.Code}</b>  {v.Name}\n<size=80%>{req}</size>\n" + (string.IsNullOrEmpty(m) ? "<color=#6B7685>ยังไม่มีผลตรวจ</color>" : m.Replace("  ", "\n"));
        }
        if (txtTabletBMI)
            txtTabletBMI.text = ExamSession.AnthroSaved
                ? $"<size=70%><color=#6B7685>น้ำหนัก {v.WeightKg.ToString("0.0", CultureInfo.InvariantCulture)} kg · ส่วนสูง {v.HeightCm:0} cm</color></size>\n<b>BMI <size=160%>{v.BMI.ToString("0.0", CultureInfo.InvariantCulture)}</size></b> <size=65%>kg/m²</size>\n<size=80%>{v.BmiText(v.BMI)}</size>"
                : "<size=80%><color=#6B7685>รอบันทึกน้ำหนัก / ส่วนสูง</color></size>";
        if (bmiPointer && bmiPointer.activeSelf != ExamSession.AnthroSaved) bmiPointer.SetActive(ExamSession.AnthroSaved);
        if (!HistorySession.AllSaved) SetAll("ซักประวัติให้ครบ 6 หัวข้อก่อน แล้วจึงเริ่มตรวจร่างกาย");
    }

    void Update()
    {
        bool hist = HistorySession.AllSaved;
        SetArrow(arrowAnthro, hist && !ExamSession.AnthroSaved);
        SetArrow(arrowBP, hist && ExamSession.NeedsBP && !ExamSession.BPSaved);
        SetArrow(arrowBlood, hist && ExamSession.NeedsBlood && !(ExamSession.Labeled && ExamSession.Disposed));
        SetArrow(arrowAnalyzer, hist && ExamSession.NeedsBlood && ExamSession.Labeled && !ExamSession.BloodDone);
        SetArrow(arrowEMR, false);
        if (nextPanel && !nextPanel.activeSelf && hist && ExamSession.RequiredDone && (!spawner || !spawner.Moving))
        {
            if (spawner && !spawner.OnMainChair && !busy) StartCoroutine(BackToChair());
            else nextPanel.SetActive(true);
        }
    }

    static void SetArrow(GameObject a, bool on) { if (a && a.activeSelf != on) a.SetActive(on); }

    /// <summary>Play test helper: does every required exam the right way, instantly.</summary>
    public void DebugCompleteAll()
    {
        var v = ExamSession.Vitals; if (v == null) return;
        ExamSession.WeightMeasured = ExamSession.HeightMeasured = ExamSession.AnthroSaved = true;
        if (v.HasBP) { ExamSession.Cuff = v.CorrectCuff; ExamSession.Rested = ExamSession.Positioned = true; ExamSession.Readings.Clear(); ExamSession.Readings.Add(v.Reading(1)); ExamSession.Readings.Add(v.Reading(2)); ExamSession.BPSaved = true; }
        if (v.NeedsBlood)
        {
            ExamSession.BloodSteps.Clear(); ExamSession.BloodSteps.AddRange(BloodOrder);
            ExamSession.Gloves = ExamSession.Tourniquet = ExamSession.Alcohol = ExamSession.Drawn = ExamSession.Released = ExamSession.Labeled = ExamSession.LabelCorrect = ExamSession.Disposed = true;
            ExamSession.TubeLoaded = true; ExamSession.TestChosen = v.BloodTest; ExamSession.ResultReady = true;
        }
        RefreshAll();
    }
}
