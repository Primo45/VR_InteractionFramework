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
/// Progressive UI: no station panel is shown before the history folder closes; afterwards only the panel of the
/// station the player is at (or whose instrument they hold) is shown. The instruments are used by hand: scale ON/ZERO
/// button, stadiometer head plate pulled down to the head, cuff wrapped on the arm + START button, blood draw with the
/// tray instruments (wipe motion checked), tube into the analyzer. When every required exam is saved, the analysis
/// tablet (history + all results) appears in front of the player.
/// Blood draw on the skin: a target circle sits on the skin of the right forearm (the sleeve is rolled up first),
/// cotton balls from the jar are wetted at the alcohol bottle and wiped in circles on the skin (motion + coverage
/// checked, instruments are kept outside the arm), the needle is aimed with a laser at the target and let go.
/// BP: after saving, the cuff is taken off the arm by hand and put back on the monitor table.
/// The floating toolbar can end the exam early: the analysis then shows only what was really recorded.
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
    public Button btnLoadTube, btnTestGlucose, btnTestLipid, btnRunTest, btnSaveBlood;
    [Header("5 EMR")]
    public TextMeshProUGUI txtEMR;
    [Tooltip("Live BMI screen laid over the EMR tablet on the desk")]
    public TextMeshProUGUI txtTabletBMI;
    [Tooltip("Arrow + 'ดูผลการบันทึก BMI ได้ที่นี่', shown once the BMI is recorded")]
    public GameObject bmiPointer;
    [Tooltip("Line on the weight/height panel that tells where the BMI is shown")]
    public TextMeshProUGUI txtBmiHint;
    [Header("Real instruments")]
    [Tooltip("Opening of the sharps container (needle is dropped here)")]
    public Transform sharpsPoint;
    [Tooltip("Opening of the infectious-waste bin (swab, cotton, gloves)")]
    public Transform wastePoint;
    public HeightSlider heightSlider;
    public BloodTool tubeTool;
    public BloodTool[] cuffTools = new BloodTool[0];
    [Tooltip("Circle + arrows on the arm that show how to wipe with alcohol (Image 'Progress' = filled radial)")]
    public GameObject wipeGuide;
    public Image wipeProgress;
    [Tooltip("Turns of circular wiping needed")]
    public float wipeTurns = 1.5f;

    [Header("Blood draw on the skin")]
    [Tooltip("Blue nitrile glove material (both hands)")]
    public Material gloveMaterial;
    [Tooltip("Alcohol in the stainless tray (was: top of the 70% alcohol bottle): a cotton ball dipped here becomes wet")]
    public Transform alcoholBottleTop;
    [Tooltip("How close (m) a cotton ball has to come to the alcohol point to be wet (the tray is ~16 cm wide)")]
    public float alcoholDipRadius = 0.09f;
    [Tooltip("Laser from the needle in the hand to the arm")]
    public LineRenderer needleLaser;
    [Tooltip("Target circle on the skin where the blood is drawn")]
    public GameObject aimReticle;
    public Image aimReticleImage;
    [Tooltip("'วางคืนที่นี่' marker shown where the cuff has to go back")]
    public GameObject cuffHomeMarker;
    public ExamToolbar toolbar;

    [Header("Progressive UI")]
    public GameObject panelAnthro, panelBP, panelBlood, panelAnalyzer, panelEMR;
    public Transform anchorAnthro, anchorBP, anchorBlood, anchorAnalyzer;
    [Tooltip("A station's panel opens when the player's head is this close (m, horizontal) to the station's anchor (where the player stands to work there)")]
    public float stationRadius = 1.6f;
    [Tooltip("Walking away: the last station's panel stays shown while the player is within this distance of it, then it is hidden")]
    public float stationKeepRadius = 2.6f;
    public CaseAnalysisPanel analysisPanel;

    [Header("Stations follow their equipment (moving furniture never leaves a station's area or arrow behind)")]
    [Tooltip("At start, each station's standing spot (anchor) and guide arrow are placed from where its equipment actually is")]
    public bool autoPlaceStations = true;
    [Tooltip("Equipment of each station (found by name when empty)")]
    public Transform equipAnthro, equipBP, equipBlood, equipAnalyzer;
    [Tooltip("Where the player stands: this far in front of the equipment's front edge (m)")]
    public float standOff = 0.55f;
    [Tooltip("Guide arrow height above the top of its equipment (m)")]
    public float arrowAbove = 0.35f;
    [Tooltip("Blood / analyzer panels further than this from their equipment are moved onto the wall above it (m)")]
    public float panelFollowDistance = 1.2f;

    [Tooltip("Seconds that stand for the 5-minute rest before measuring blood pressure")]
    public float restSeconds = 5f;

    readonly string[] labelCodes = new string[3];
    bool busy;
    string pendingTest = "";
    /// <summary>The test the player picked on the analyzer (before it is run).</summary>
    public string PendingTest => pendingTest;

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
        Wire(btnDraw, () => StartDraw());
        Wire(btnRelease, () => BloodStep("release"));
        Wire(btnDispose, () => BloodStep("dispose"));
        for (int i = 0; i < btnLabels.Length; i++) { int k = i; Wire(btnLabels[i], () => Label(k)); }

        Wire(btnLoadTube, LoadTube);
        Wire(btnTestGlucose, () => ChooseTest("glucose"));
        Wire(btnTestLipid, () => ChooseTest("lipid"));
        Wire(btnRunTest, () => StartCoroutine(RunAnalyzer()));
        Wire(btnSaveBlood, SaveBlood);
        foreach (var pnl in new[] { panelAnthro, panelBP, panelBlood, panelAnalyzer, panelEMR }) if (pnl) pnl.SetActive(false);
        if (!GetComponent<BloodStepGuide>()) gameObject.AddComponent<BloodStepGuide>();   // small red "next step" arrow for the blood draw
        // the blood tube shows its blood: empty after the draw, filled once the site was pressed with dry cotton
        if (tubeVisual) { tubeFill = tubeVisual.GetComponent<TubeBloodFill>(); if (!tubeFill) tubeFill = tubeVisual.AddComponent<TubeBloodFill>(); tubeFill.Init(); }
        // the infectious-waste bin: lid opens when the player comes to it, things let go above it go in
        foreach (var t in FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "Medical_Waste_Bin" && !t.GetComponent<InfectiousWasteBin>()) { t.gameObject.AddComponent<InfectiousWasteBin>(); break; }
        if (autoPlaceStations) { try { AutoPlaceStations(); } catch (Exception e) { Debug.LogWarning("[Exam] station placement: " + e.Message); } }
        if (wipeGuide) wipeGuide.SetActive(false);
        if (analysisPanel) analysisPanel.gameObject.SetActive(false);

        HandTouch.GloveMaterial = gloveMaterial;
        MakeLabels();
        if (cuffVisual) cuffVisual.SetActive(false);
        if (needleLaser) needleLaser.enabled = false;
        if (aimReticle) aimReticle.SetActive(false);
        if (cuffHomeMarker) cuffHomeMarker.SetActive(false);
        if (tubeVisual) tubeVisual.SetActive(false);
        HandTouch.SetGloves(false);
        if (tourniquetVisual) tourniquetVisual.SetActive(false);
        RefreshAll();
    }

    /// <summary>A hand-held instrument touched the patient's arm (or the sharps box): do that blood-draw step.</summary>
    public void UseTool(string step)
    {
        // putting the gloves on does not involve the patient: it works even while the patient is walking / an
        // instrument is busy (only the history has to be finished)
        if (step == "gloves")
        {
            if (!HistorySession.AllSaved) { Gate(); return; }
            if (ExamSession.Gloves) return;
            if (ExamSession.NeedsBlood) { BloodStep("gloves"); return; }
            // a case without a blood draw: the gloves still go on (they are worn for the whole physical exam)
            ExamSession.Gloves = true; HandTouch.SetGloves(true);
            ExamSession.Event("gloves on (no blood draw in this case)");
            Status(txtBloodStatus, "<color=#2E9E5B><b>OK</b></color> สวมถุงมือแล้ว");
            RefreshAll();
            return;
        }
        if (!Gate()) return;
        switch (step)
        {
            case "scale_zero": ScaleZero(); return;
            case "bp_start": StartCoroutine(MeasureBP()); return;
            case "draw": StartDraw(); return;
            case "needle_out": NeedleOut(); return;
            case "tube": LoadTube(); return;
            case "waste_alcohol": Bin("swab"); return;
            case "waste_cotton": Bin("cotton"); return;
            case "gloves_off": GlovesOff(); return;
            case "alcohol": BloodStep("alcohol"); return;
            case "cotton_wet": Status(txtBloodStatus, "<color=#2E9E5B><b>OK</b></color> จุ่มสำลีในถาดแอลกอฮอล์ 70% แล้ว — เช็ดวนเป็นวงกลมที่วงเป้าหมายบนแขน จากจุดเจาะออกด้านนอก"); return;
            case "cotton_dry_wipe":
                if (Time.time > dryMsg) { dryMsg = Time.time + 3f; Status(txtBloodStatus, "<color=#E0901F>สำลียังแห้ง</color> — นำสำลีไปจุ่มแอลกอฮอล์ในถาดสแตนเลสก่อน แล้วจึงเช็ดผิวหนัง"); }
                return;
            case "release_wet":
                ExamSession.Error("ใช้สำลีชุบแอลกอฮอล์กดห้ามเลือด (ควรใช้สำลีแห้ง)");
                BloodStep("release"); return;
            case "cuff_off": CuffOff(); return;
            case "cuff_back_on_arm": CuffToolOnArm(); return;
            case "cuff_home": CuffHome(); return;
        }
        if (step.StartsWith("cuff_")) { CuffOnArm(step.Substring(5)); return; }
        BloodStep(step);
    }

    string heldTool; float heldUntil; BloodTool heldItem; float dryMsg;
    /// <summary>An instrument is in the player's hand: its station panel is the one shown.</summary>
    public void NoteToolHeld(string tool, BloodTool item = null) { heldTool = tool; heldItem = item; heldUntil = Time.time + 0.5f; }

    // ================================================================ the patient's arms (skin, not bones)
    Transform Bone(HumanBodyBones b) { var an = spawner ? spawner.Anim : null; return an ? an.GetBoneTransform(b) : null; }
    PatientBodyInfo Body => spawner && spawner.Current ? PatientBodyInfo.On(spawner.Current) : null;
    float ForearmR => Body ? Body.forearmRadius : 0.042f;
    float UpperArmR => Body ? Body.upperArmRadius : 0.05f;

    /// <summary>Middle of the left upper arm (where the BP cuff goes).</summary>
    public Vector3 LeftUpperArmPoint()
    {
        var up = Bone(HumanBodyBones.LeftUpperArm); var low = Bone(HumanBodyBones.LeftLowerArm);
        return up && low ? Vector3.Lerp(up.position, low.position, 0.5f) : Vector3.one * 9999f;
    }

    /// <summary>Point on the right arm bone line: 0 = shoulder … 1 = elbow.</summary>
    public Vector3 ArmPoint(float alongUpperArm)
    {
        var up = Bone(HumanBodyBones.RightUpperArm); var low = Bone(HumanBodyBones.RightLowerArm);
        return up && low ? Vector3.Lerp(up.position, low.position, alongUpperArm) : Vector3.one * 9999f;
    }

    bool Forearm(out Vector3 elbow, out Vector3 wrist)
    {
        var low = Bone(HumanBodyBones.RightLowerArm); var hand = Bone(HumanBodyBones.RightHand);
        elbow = low ? low.position : Vector3.zero; wrist = hand ? hand.position : Vector3.zero;
        return low && hand;
    }

    /// <summary>The puncture site ON THE SKIN of the right arm, just below the inside of the elbow:
    /// n = skin normal there (towards the player / up), u = along the forearm towards the wrist.</summary>
    public Vector3 Site(out Vector3 n, out Vector3 u)
    {
        n = Vector3.up; u = Vector3.forward;
        if (!Forearm(out var e, out var w)) return Vector3.one * 9999f;
        u = (w - e).normalized;
        n = Vector3.ProjectOnPlane(Vector3.up, u);
        if (n.sqrMagnitude < 1e-4f) n = Vector3.Cross(u, Vector3.right);
        n.Normalize();
        return Vector3.Lerp(e, w, 0.16f) + n * ForearmR;
    }

    public Vector3 SitePoint() => Site(out _, out _);
    public Vector3 ArmPoint() => SitePoint();
    public bool NearSite(Vector3 p, float r) => HasPatientArm && (p - SitePoint()).sqrMagnitude < r * r;

    /// <summary>On the skin of the upper arm, ~8 cm above the puncture site (where the tourniquet goes).</summary>
    public Vector3 TourniquetPoint()
    {
        var up = Bone(HumanBodyBones.RightUpperArm); var low = Bone(HumanBodyBones.RightLowerArm);
        if (!up || !low) return Vector3.one * 9999f;
        Vector3 a = up.position, b = low.position, d = (b - a).normalized;
        Vector3 axis = b - d * 0.08f;
        Vector3 n = Vector3.ProjectOnPlane(Vector3.up, d); if (n.sqrMagnitude < 1e-4f) n = Vector3.Cross(d, Vector3.right);
        return axis + n.normalized * UpperArmR;
    }

    /// <summary>Pushes a point out of the patient's blood-draw arm (upper arm + forearm, modelled as capsules on the
    /// skin): hands' instruments rest on the skin and never go through the arm.</summary>
    public Vector3 KeepOutsideArm(Vector3 p, float pad)
    {
        if (!AtBed || !HasPatientArm) return p;
        var up = Bone(HumanBodyBones.RightUpperArm); var low = Bone(HumanBodyBones.RightLowerArm); var hand = Bone(HumanBodyBones.RightHand);
        if (!up || !low || !hand) return p;
        p = OutOfCapsule(p, up.position, low.position, UpperArmR + pad);
        p = OutOfCapsule(p, low.position, hand.position, ForearmR + pad);
        return p;
    }

    static Vector3 OutOfCapsule(Vector3 p, Vector3 a, Vector3 b, float r)
    {
        Vector3 ab = b - a; float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
        Vector3 q = a + ab * t, d = p - q; float m = d.magnitude;
        if (m >= r) return p;
        if (m < 1e-5f) { d = Vector3.ProjectOnPlane(Vector3.up, ab); m = d.magnitude; if (m < 1e-5f) return p; }
        return q + d / m * r;
    }

    static float DistToSegment(Vector3 p, Vector3 a, Vector3 b)
    {
        Vector3 ab = b - a; float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
        return (p - (a + ab * t)).magnitude;
    }

    /// <summary>A cotton ball at p touches the mouth of the alcohol bottle.</summary>
    public bool NearAlcohol(Vector3 p) => alcoholBottleTop && (p - alcoholBottleTop.position).sqrMagnitude < alcoholDipRadius * alcoholDipRadius;

    // ---------------------------------------------------------------- alcohol wipe (motion + coverage checked, on the skin)
    float wipeAngle, wipeLast, wipeSeen; bool wipeHasLast; int wipeSectors;

    /// <summary>The wet cotton is at p this frame: circular wiping on the skin around the puncture site counts.
    /// Done (returns true) after <see cref="wipeTurns"/> turns that also covered every side of the circle.</summary>
    public bool WipeSample(Vector3 p)
    {
        if (ExamSession.Alcohol) return false;
        if (!AtBed || !HasPatientArm) return false;
        Vector3 site = Site(out var n, out var u);
        Vector3 v = p - site;
        float dn = Vector3.Dot(v, n);
        Vector3 pl = v - n * dn;
        float r = pl.magnitude;
        if (Mathf.Abs(dn) > 0.04f || r > 0.08f) { wipeHasLast = false; return false; }
        if (!ExamSession.Tourniquet)
        {
            if (Time.time > wipeSeen) { wipeSeen = Time.time + 3f; Status(txtBloodStatus, "<color=#E0901F>รัดสายรัดเหนือจุดเจาะก่อน แล้วจึงทำความสะอาดผิวหนัง</color>"); }
            return false;
        }
        if (r < 0.003f) { wipeHasLast = false; return false; }
        Vector3 w = Vector3.Cross(n, u);
        float a = Mathf.Atan2(Vector3.Dot(pl, w), Vector3.Dot(pl, u)) * Mathf.Rad2Deg;
        if (wipeHasLast) wipeAngle += Mathf.DeltaAngle(wipeLast, a);
        wipeLast = a; wipeHasLast = true;
        wipeSectors |= 1 << (Mathf.FloorToInt((a + 180f) / 45f) & 7);
        int covered = 0; for (int i = 0; i < 8; i++) if ((wipeSectors & (1 << i)) != 0) covered++;
        ExamSession.WipeProgress = Mathf.Clamp01(Mathf.Min(Mathf.Abs(wipeAngle) / (360f * wipeTurns), covered / 8f));
        if (ExamSession.WipeProgress >= 1f) { BloodStep("alcohol"); return ExamSession.Alcohol; }
        return false;
    }

    TextMeshProUGUI wipeHint;

    /// <summary>Direction on the skin pointing away from the player's eyes (so text lying on the arm reads upright).</summary>
    static Vector3 AwayFromViewer(Vector3 at, Vector3 n, Vector3 fallback)
    {
        var cam = GazeFollowPanel.ViewCamera();
        if (!cam) return fallback;
        var a = Vector3.ProjectOnPlane(at - cam.transform.position, n);
        return a.sqrMagnitude > 1e-4f ? a.normalized : fallback;
    }

    void UpdateWipeGuide()
    {
        bool cottonInHand = heldTool == "cotton" && Time.time < heldUntil && heldItem && (heldItem.cotton == BloodTool.Cotton.Dry || heldItem.cotton == BloodTool.Cotton.Wet);
        bool show = wipeGuide && cottonInHand && !ExamSession.Alcohol && AtBed && HasPatientArm;
        if (wipeGuide && wipeGuide.activeSelf != show) wipeGuide.SetActive(show);
        if (show)
        {
            Vector3 site = Site(out var n, out var u);
            wipeGuide.transform.SetPositionAndRotation(site + n * 0.004f, Quaternion.LookRotation(-n, AwayFromViewer(site, n, u)));
            if (wipeProgress) wipeProgress.fillAmount = ExamSession.WipeProgress;
            if (!wipeHint) foreach (var t in wipeGuide.GetComponentsInChildren<TextMeshProUGUI>(true)) if (t.name == "Hint") wipeHint = t;
            if (wipeHint)
                wipeHint.text = heldItem.cotton == BloodTool.Cotton.Wet
                    ? "<b>เช็ดวนเป็นวงกลม จากจุดเจาะออกด้านนอก</b>"
                    : "<b>จุ่มสำลีในถาดแอลกอฮอล์ (ถาดสแตนเลส) ก่อน</b>";
        }
        // the target circle on the skin: from the moment the patient sits at the bed until the blood is drawn,
        // and again after the needle is out: where to press the dry cotton to stop the bleeding
        bool press = aimReticle && AtBed && HasPatientArm && ExamSession.NeedsBlood && ExamSession.Drawn && ExamSession.NeedleOut && !ExamSession.Released && !ExamSession.EndedEarly;
        bool target = (aimReticle && AtBed && HasPatientArm && ExamSession.NeedsBlood && !ExamSession.Drawn && !show) || press;
        if (aimReticle && aimReticle.activeSelf != target) aimReticle.SetActive(target);
        if (target)
        {
            Vector3 site = Site(out var n, out var u);
            aimReticle.transform.SetPositionAndRotation(site + n * 0.004f, Quaternion.LookRotation(-n, u));
            if (aimReticleImage)
            {
                if (press)
                {
                    // light blue = put the cotton here; green = the cotton in the hand is on the spot
                    bool cottonOn = heldTool == "cotton" && Time.time < heldUntil && heldItem && (heldItem.cotton == BloodTool.Cotton.Dry || heldItem.cotton == BloodTool.Cotton.Wet) && NearSite(heldItem.Tip(), 0.06f);
                    aimReticleImage.color = cottonOn ? new Color(0.2f, 0.95f, 0.35f, 0.95f) : new Color(0.25f, 0.7f, 1f, 0.95f);
                }
                else aimReticleImage.color = NeedleAimed ? new Color(0.2f, 0.95f, 0.35f, 0.95f) : new Color(1f, 0.55f, 0.1f, 0.9f);
            }
        }
    }

    // ---------------------------------------------------------------- needle laser
    public bool NeedleAimed { get; private set; }

    /// <summary>While the needle is in the hand (before the draw): a laser from the needle along the hand's pointing
    /// direction. It stops where it meets the arm; it is on target when it meets the skin inside the target circle.</summary>
    public void NeedleAim(bool active, BloodTool needle)
    {
        if (!active || !needle || !needle.IsHeld)
        {
            if (needleLaser && needleLaser.enabled && (!needle || needle == heldNeedleLaserOwner)) needleLaser.enabled = false;
            if (!needle || needle == heldNeedleLaserOwner) NeedleAimed = false;
            return;
        }
        heldNeedleLaserOwner = needle;
        var g = needle.GetComponent<BNG.Grabbable>();
        var gr = g && g.BeingHeld ? g.GetPrimaryGrabber() : null;
        Vector3 o = needle.Tip();
        Vector3 d = gr ? gr.transform.forward : needle.transform.forward;
        Vector3 end = o + d * 1.2f; bool hitArm = false;
        var up = Bone(HumanBodyBones.RightUpperArm); var low = Bone(HumanBodyBones.RightLowerArm); var hand = Bone(HumanBodyBones.RightHand);
        if (up && low && hand)
        {
            for (float t = 0f; t < 1.2f; t += 0.004f)
            {
                Vector3 q = o + d * t;
                if (DistToSegment(q, low.position, hand.position) < ForearmR || DistToSegment(q, up.position, low.position) < UpperArmR) { end = q; hitArm = true; break; }
            }
        }
        Vector3 site = SitePoint();
        NeedleAimed = hitArm && (end - site).sqrMagnitude < 0.032f * 0.032f;
        if (needleLaser)
        {
            needleLaser.enabled = true;
            needleLaser.positionCount = 2;
            needleLaser.SetPosition(0, o); needleLaser.SetPosition(1, end);
            var col = NeedleAimed ? new Color(0.2f, 1f, 0.35f) : hitArm ? new Color(1f, 0.75f, 0.1f) : new Color(1f, 0.2f, 0.2f);
            needleLaser.startColor = needleLaser.endColor = col;
            if (needleLaser.sharedMaterial && needleLaser.sharedMaterial.HasProperty("_Color")) needleLaser.material.color = col;
        }
        if (NeedleAimed && Time.time > aimMsg) { aimMsg = Time.time + 4f; Status(txtBloodStatus, "<color=#2E9E5B><b>เล็งถูกตำแหน่งแล้ว</b></color> — ปล่อยเข็ม (หรือแตะเข็มที่จุดเจาะ) เพื่อแทงเข็ม"); }
    }
    BloodTool heldNeedleLaserOwner; float aimMsg;

    public bool AtBedPublic => AtBed;

    void SetArmBlockers(bool on)
    {
        if (!spawner || !spawner.Current) return;
        foreach (var (a, b, name) in new[] { (HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, "ArmBlocker_Upper"), (HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, "ArmBlocker_Fore") })
        {
            var ta = Bone(a); var tb = Bone(b); if (!ta || !tb) continue;
            var t = ta.Find(name);
            if (!on) { if (t) t.gameObject.SetActive(false); continue; }
            if (!t)
            {
                t = new GameObject(name).transform; t.SetParent(ta, false);
                var cc = t.gameObject.AddComponent<CapsuleCollider>(); cc.direction = 1;
            }
            t.gameObject.SetActive(true);
            Vector3 d = tb.position - ta.position;
            t.position = ta.position + d * 0.5f;
            t.rotation = Quaternion.FromToRotation(Vector3.up, d.normalized);
            var cap = t.GetComponent<CapsuleCollider>();
            float s = Mathf.Max(1e-4f, t.lossyScale.y);
            cap.radius = (name.EndsWith("Upper") ? UpperArmR : ForearmR) / s;
            cap.height = (d.magnitude + 2f * cap.radius * s) / s;
        }
    }

    public bool HasPatientArm => spawner && spawner.Anim;

    void ArmPose(bool leftArm, PatientArmPose.Kind k)
    {
        if (!spawner || !spawner.Current) return;
        PatientArmPose.On(spawner.Current).Set(leftArm, k);
    }

    void ArmsDown() { if (spawner && spawner.Current) PatientArmPose.On(spawner.Current).Clear(); }

    void Wire(Button b, Action a) { if (b) b.onClick.AddListener(() => Press(a)); }

    // A button pressed while the patient is walking / an instrument is working is not lost: it is kept and done as
    // soon as the patient stands still (a message says so), so a press always does something.
    Action pendingPress; float pendingSince;
    void Press(Action a)
    {
        if (!HistorySession.AllSaved) { Gate(); return; }
        if (busy || (spawner && spawner.Moving))
        {
            pendingPress = a; pendingSince = Time.time;
            StatusActive("<color=#2B6CB0>รับคำสั่งแล้ว</color> — รอผู้ป่วยหยุดนิ่งสักครู่ ระบบจะทำต่อให้ทันที");
            return;
        }
        a();
    }

    void RunPendingPress()
    {
        if (pendingPress == null) return;
        if (Time.time - pendingSince > 20f) { pendingPress = null; return; }
        if (busy || (spawner && spawner.Moving)) return;
        var a = pendingPress; pendingPress = null; a();
    }

    TextMeshProUGUI ActiveStatus => activeStation == "anthro" ? txtAnthroStatus : activeStation == "bp" ? txtBPStatus : activeStation == "blood" ? txtBloodStatus : activeStation == "analyzer" ? txtAnalyzerStatus : null;
    void StatusActive(string msg) { var t = ActiveStatus; if (t) t.text = msg; else SetAll(msg); }

    /// <summary>An instrument was just picked up: the panel says what it is and what to do with it.</summary>
    public void OnToolPicked(string tool, BloodTool item)
    {
        if (!HistorySession.AllSaved || ExamSession.Finished) return;
        string name = ToolName(tool), next = null;
        switch (tool)
        {
            case "tourniquet": if (!ExamSession.Tourniquet) next = AtBed ? "นำไปแตะที่<b>ต้นแขนขวา</b>ของผู้ป่วย เหนือข้อพับประมาณ 8 ซม. เพื่อรัด" : "เชิญผู้ป่วยไปนั่งที่เตียงตรวจก่อน แล้วนำสายรัดไปรัดที่ต้นแขน"; break;
            case "cotton":
                if (item && item.cotton == BloodTool.Cotton.Dry && !ExamSession.Alcohol && !ExamSession.Drawn) next = "นำสำลีไป<b>จุ่มแอลกอฮอล์ในถาดสแตนเลส</b> แล้วเช็ดวนที่จุดเจาะ";
                else if (ExamSession.NeedleOut && !ExamSession.Released) next = "กดสำลี<b>แห้ง</b>ที่จุดเจาะเพื่อห้ามเลือด";
                break;
            case "needle": if (!ExamSession.Drawn) next = AtBed ? "เล็งเลเซอร์จากเข็มไปที่<b>วงเป้าหมายบนแขน</b> แล้วปล่อยเข็ม (หรือแตะเข็มที่จุดเจาะ)" : "เชิญผู้ป่วยไปนั่งที่เตียงตรวจก่อน"; else if (!ExamSession.Disposed) next = "นำเข็มทิ้งลง<b>ถังของมีคมสีเหลือง</b>"; break;
            case "tube": if (!ExamSession.TubeLoaded) next = "นำหลอดเลือดไปเสียบที่<b>ช่องเครื่องวิเคราะห์</b>"; break;
        }
        if (tool.StartsWith("cuff_") && !ExamSession.CuffOn && !ExamSession.BPSaved) next = "นำผ้าพันแขนไปแตะที่<b>ต้นแขนซ้าย</b>ของผู้ป่วยเพื่อพัน";
        var t = tool.StartsWith("cuff_") ? txtBPStatus : tool == "tube" ? txtAnalyzerStatus : txtBloodStatus;
        if (next != null) Status(t, $"<color=#2B6CB0><b>กำลังถือ: {name}</b></color>\n{next}");
    }

    public static string ToolName(string tool)
    {
        switch (tool)
        {
            case "gloves": return "ถุงมือ"; case "tourniquet": return "สายรัดแขน"; case "cotton": return "สำลี";
            case "needle": return "เข็มเจาะเลือด"; case "tube": return "หลอดเลือด";
        }
        return tool.StartsWith("cuff_") ? "ผ้าพันแขน ขนาด " + tool.Substring(5) : tool;
    }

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
    void ScaleZero()
    {
        if (ExamSession.OnScale && spawner && !spawner.Seated) { Status(txtAnthroStatus, "<color=#E0901F>ต้องกด ON/ZERO ก่อนผู้ป่วยขึ้นเครื่องชั่ง</color>"); return; }
        ExamSession.ScaleZeroed = true;
        ExamSession.Event("scale zeroed");
        Lcd(txtScaleLcd, "<b>0.0</b> kg  <size=60%>พร้อมชั่ง</size>");
        Status(txtAnthroStatus, "เครื่องชั่งพร้อม (0.0 kg) — เชิญผู้ป่วยถอดรองเท้าแล้วขึ้นเครื่องชั่ง");
        RefreshAll();
    }

    IEnumerator StepOnScale()
    {
        if (!spawner || !spawner.Current || !scaleSpot) yield break;
        if (!ExamSession.ScaleZeroed) { Status(txtAnthroStatus, "<color=#E0901F>กดปุ่ม ON/ZERO ที่เครื่องชั่งก่อน ให้หน้าจอขึ้น 0.0 kg</color>"); yield break; }
        busy = true;
        Status(txtAnthroStatus, "เชิญผู้ป่วยถอดรองเท้าแล้วขึ้นยืนบนเครื่องชั่ง…");
        ExamSession.Event("patient to scale");
        ArmsDown();
        if (cuffVisual && cuffVisual.activeSelf) { cuffVisual.SetActive(false); ExamSession.CuffOn = false; }
        yield return spawner.WalkTo(scaleSpot.position, scaleSpot.forward);
        ExamSession.OnScale = true;
        Status(txtAnthroStatus, "กำลังชั่ง… ให้ผู้ป่วยยืนนิ่ง ๆ รอตัวเลขหยุด");
        // the reading rolls up like a real digital scale: fast at first, slower and slower near the real weight,
        // a little wobble while the patient settles, then it stops on the recorded value
        float w = ExamSession.Vitals.WeightKg;
        foreach (var shown in WeighRoll(w, rollSeconds))
        {
            Lcd(txtScaleLcd, $"{Mathf.Max(0, shown).ToString("0.0", CultureInfo.InvariantCulture)} kg  <size=55%>กำลังชั่ง</size>");
            yield return null;
        }
        for (int blink = 0; blink < 3; blink++)
        {
            Lcd(txtScaleLcd, $"<b>{w.ToString("0.0", CultureInfo.InvariantCulture)}</b> kg"); yield return new WaitForSeconds(0.22f);
            Lcd(txtScaleLcd, $"<color=#3A5A40>{w.ToString("0.0", CultureInfo.InvariantCulture)}</color> kg"); yield return new WaitForSeconds(0.16f);
        }
        Lcd(txtScaleLcd, $"<b>{w.ToString("0.0", CultureInfo.InvariantCulture)}</b> kg  <size=60%>นิ่งแล้ว</size>");
        ExamSession.WeightMeasured = true;
        ExamSession.Event($"weight {w} kg");
        busy = false;
        Status(txtAnthroStatus, "อ่านน้ำหนักแล้ว — เชิญผู้ป่วยยืนชิดเสาวัดส่วนสูง");
        RefreshAll();
    }

    [Tooltip("Seconds the scale needs to roll up to the weight")]
    public float rollSeconds = 3.4f;

    /// <summary>Values shown frame by frame while the scale settles (ends exactly on w).</summary>
    public static System.Collections.Generic.IEnumerable<float> WeighRoll(float w, float seconds)
    {
        float t = 0f;
        while (t < seconds)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / seconds);
            float ease = 1f - Mathf.Pow(1f - k, 3f);                       // slows down towards the end
            float wobble = k < 0.85f ? Mathf.Sin(t * 17f) * 0.6f * (1f - k / 0.85f) : 0f;
            float v = w * ease + wobble;
            yield return Mathf.Round(Mathf.Min(v, w + 0.4f) * 10f) / 10f;   // the display steps 0.1 kg
        }
        yield return w;
    }

    IEnumerator MeasureHeight()
    {
        if (!ExamSession.WeightMeasured) { Status(txtAnthroStatus, "ชั่งน้ำหนักก่อน แล้วจึงวัดส่วนสูง"); yield break; }
        busy = true;
        if (stadiometerSpot) yield return spawner.WalkTo(stadiometerSpot.position, stadiometerSpot.forward);
        ExamSession.OnScale = true;
        standY = spawner ? spawner.transform.position.y : 0f;
        headTop = HeadTop();
        if (heightSlider) { heightSlider.minY = headTop; heightSlider.active = true; }
        busy = false;
        Status(txtAnthroStatus, "ผู้ป่วยยืนตัวตรง ส้นเท้า ก้น หลัง ชิดเสา มองตรง\n<b>จับไม้วัด (แผ่นสีส้มหรือตัวเลื่อนบนเสา) แล้วดึงลงมาจนแตะศีรษะ</b>");
        RefreshAll();
    }

    float standY, headTop;

    /// <summary>The head plate was grabbed before the patient stands at the column.</summary>
    public void HeightNotReadyHint()
    {
        if (ExamSession.AnthroSaved) return;
        Status(txtAnthroStatus, !ExamSession.WeightMeasured
            ? "<color=#E0901F>ชั่งน้ำหนักก่อน</color> แล้วกด \"วัดส่วนสูง\" ให้ผู้ป่วยยืนชิดเสา จากนั้นจึงดึงไม้วัดลงมา"
            : "<color=#E0901F>กด \"วัดส่วนสูง\" ก่อน</color> ให้ผู้ป่วยยืนชิดเสา แล้วจึงจับไม้วัด (ส่วนสีส้ม) ดึงลงมาจนแตะศีรษะ");
    }

    /// <summary>The head plate moved (player's hand): the reading follows where it is; touching the head = measured.</summary>
    public void OnHeadPlateMoved(float y)
    {
        if (!heightSlider || !heightSlider.active || ExamSession.Vitals == null || ExamSession.AnthroSaved) return;
        float rec = ExamSession.Vitals.HeightCm;
        float model = Mathf.Max(0.5f, headTop - standY);
        float cm = rec * (y - standY) / model;
        bool touching = y <= headTop + 0.006f;
        Lcd(txtScaleLcd, $"{ExamSession.Vitals.WeightKg.ToString("0.0", CultureInfo.InvariantCulture)} kg   |   <b>{cm:0.0}</b> cm" + (touching ? "  <size=55%>แตะศีรษะ</size>" : ""));
        if (touching && !ExamSession.HeightMeasured)
        {
            ExamSession.HeightMeasured = true;
            ExamSession.Event($"height {rec} cm (head plate on the head)");
            Status(txtAnthroStatus, "ไม้วัดแตะศีรษะแล้ว อ่านค่าส่วนสูง แล้วกด \"บันทึกน้ำหนัก/ส่วนสูง\"");
            RefreshAll();
        }
        else if (!touching && ExamSession.HeightMeasured)
        {
            ExamSession.HeightMeasured = false;            // lifted again before saving
            RefreshAll();
        }
    }

    float HeadTop()
    {
        var an = spawner ? spawner.Anim : null;
        var head = an ? an.GetBoneTransform(HumanBodyBones.Head) : null;
        float above = Body ? Body.headTopAboveHeadBone : 0.2f;
        return head ? head.position.y + above : spawner.transform.position.y + ExamSession.Vitals.HeightCm / 100f;
    }

    void SaveAnthro()
    {
        if (!ExamSession.WeightMeasured || !ExamSession.HeightMeasured) { Status(txtAnthroStatus, "ยังวัดไม่ครบ: ต้องชั่งน้ำหนักและวัดส่วนสูงก่อนบันทึก"); return; }
        ExamSession.AnthroSaved = true;
        ExamSession.Event("anthro saved");
        var v = ExamSession.Vitals;
        Lcd(txtScaleLcd, $"<b>{v.WeightKg.ToString("0.0", CultureInfo.InvariantCulture)}</b> kg   |   <b>{v.HeightCm:0}</b> cm  <size=55%>บันทึกแล้ว</size>");
        Status(txtAnthroStatus, $"<color=#28A862>บันทึกแล้ว</color> น้ำหนัก {v.WeightKg.ToString("0.0", CultureInfo.InvariantCulture)} kg · ส่วนสูง {v.HeightCm:0} cm — ผู้ป่วยกลับไปนั่ง\n<b><color=#2B6CB0>ตรวจสอบค่า BMI ได้ที่หน้าจอแท็บเล็ต</color></b> บนโต๊ะแพทย์");
        if (heightSlider) heightSlider.active = false;
        RefreshAll();
        StartCoroutine(BackToChair());
    }

    IEnumerator BackToChair()
    {
        if (!spawner || spawner.OnMainChair) yield break;
        busy = true;
        SetArmBlockers(false);
        var body = Body;
        if (body && body.Roll > 0f) { body.SetSleeveUp(false); yield return new WaitForSeconds(body.rollSeconds + 0.1f); }
        if (heightSlider) heightSlider.ResetTop();
        else if (headPlate) headPlate.position = new Vector3(headPlate.position.x, headPlateTopY, headPlate.position.z);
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

    /// <summary>A cuff was brought to the patient's left upper arm by hand.</summary>
    void CuffOnArm(string size)
    {
        if (!spawner.OnMainChair) { Status(txtBPStatus, "ให้ผู้ป่วยนั่งที่เก้าอี้ก่อน แล้วจึงพันผ้าพันแขน"); return; }
        if (ExamSession.CuffOn) return;
        PickCuff(size);
        WrapCuff();
    }

    void WrapCuff()
    {
        if (string.IsNullOrEmpty(ExamSession.Cuff)) { Status(txtBPStatus, "เลือกขนาดผ้าพันแขนก่อน"); return; }
        if (!spawner.OnMainChair) { Status(txtBPStatus, "ให้ผู้ป่วยกลับไปนั่งที่เก้าอี้ก่อน"); return; }
        ExamSession.CuffOn = true; ExamSession.Event("cuff on upper arm");
        AttachCuff();
        Status(txtBPStatus, $"พันผ้าขนาด {ExamSession.Cuff} ที่ต้นแขนซ้ายเหนือข้อพับ ~2-3 ซม. แล้ว — กดปุ่ม START ที่เครื่องวัด");
        RefreshAll();
    }

    void AttachCuff()
    {
        if (!cuffVisual || !spawner || !spawner.Anim) return;
        var up = spawner.Anim.GetBoneTransform(HumanBodyBones.LeftUpperArm);
        var low = spawner.Anim.GetBoneTransform(HumanBodyBones.LeftLowerArm);
        if (!up || !low) return;
        cuffVisual.SetActive(true);
        float s = ExamSession.Cuff == "S" ? 0.9f : ExamSession.Cuff == "L" ? 1.08f : ExamSession.Cuff == "XL" ? 1.15f : 1f;
        float dia = 2f * (UpperArmR + 0.012f) * s;
        cuffVisual.transform.SetParent(null, false);
        cuffVisual.transform.localScale = new Vector3(dia, 0.07f, dia);     // cylinder: 14 cm wide band around the skin
        cuffVisual.transform.position = Vector3.Lerp(up.position, low.position, 0.5f);
        cuffVisual.transform.rotation = Quaternion.FromToRotation(Vector3.up, (low.position - up.position).normalized);
        cuffVisual.transform.SetParent(up, true);
    }

    IEnumerator MeasureBP()
    {
        if (!spawner.OnMainChair) { Status(txtBPStatus, "ให้ผู้ป่วยนั่งที่เก้าอี้ก่อนวัดความดัน"); yield break; }
        if (!ExamSession.CuffOn) { Status(txtBPStatus, "พันผ้าพันแขนที่ต้นแขนผู้ป่วยก่อน"); yield break; }
        if (!ExamSession.NeedsBP) { Status(txtBPStatus, "เคสนี้ไม่มีข้อมูลความดันในเวชระเบียน (ไม่ต้องวัด)"); yield break; }
        if (ExamSession.BPSaved) { Status(txtBPStatus, "บันทึกค่าความดันแล้ว — ถอดผ้าพันแขนแล้วนำไปวางคืนที่เดิม"); yield break; }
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
        Status(txtBPStatus, $"<color=#28A862>บันทึกความดันแล้ว</color> ค่าเฉลี่ย {a.x}/{a.y} mmHg\n<b>ถอดผ้าพันแขนออกจากแขนผู้ป่วย แล้วนำไปวางคืนที่เดิมข้างเครื่องวัด</b>");
        CuffToolOnArm();
        RefreshAll();
    }

    BloodTool WornCuff()
    {
        foreach (var ct in cuffTools) if (ct && ct.tool == "cuff_" + ExamSession.Cuff) return ct;
        return null;
    }

    /// <summary>The cuff that is on the arm can be grabbed: the wrapped band is shown, the cuff tool (invisible) sits there.</summary>
    void CuffToolOnArm()
    {
        var ct = WornCuff();
        if (!ct || ExamSession.CuffReturned) return;
        ExamSession.CuffOn = true;
        AttachCuff();
        ct.gameObject.SetActive(true);
        var at = new GameObject("CuffOnArmSpot").transform;
        at.position = LeftUpperArmPoint(); at.rotation = cuffVisual ? cuffVisual.transform.rotation : Quaternion.identity;
        ct.PlaceAt(at, true, Bone(HumanBodyBones.LeftUpperArm));
        Destroy(at.gameObject);
        ct.SetVisible(false);
        var tag = ct.transform.Find("NameTag"); if (tag) tag.gameObject.SetActive(false);
        if (cuffHomeMarker) cuffHomeMarker.SetActive(false);
    }

    /// <summary>The player took the cuff off the arm.</summary>
    void CuffOff()
    {
        var ct = WornCuff();
        if (cuffVisual) cuffVisual.SetActive(false);
        ExamSession.CuffOn = false;
        ExamSession.Event("cuff taken off the arm");
        if (ct)
        {
            ct.SetVisible(true);
            var tag = ct.transform.Find("NameTag"); if (tag) tag.gameObject.SetActive(true);
            if (cuffHomeMarker) { cuffHomeMarker.SetActive(true); cuffHomeMarker.transform.position = ct.HomePosition + Vector3.up * 0.06f; }
        }
        Status(txtBPStatus, "ถอดผ้าพันแขนแล้ว — <b>นำไปวางคืนที่เดิม</b> (จุดที่มีวง \"วางคืนที่นี่\" ข้างเครื่องวัด)");
        RefreshAll();
    }

    /// <summary>The cuff is back in its place on the monitor table: the BP exam is complete.</summary>
    void CuffHome()
    {
        if (ExamSession.CuffReturned) return;
        ExamSession.CuffReturned = true;
        ExamSession.CuffOn = false;
        if (cuffVisual) cuffVisual.SetActive(false);
        if (cuffHomeMarker) cuffHomeMarker.SetActive(false);
        ExamSession.Event("cuff put back on the monitor table");
        Status(txtBPStatus, "<color=#28A862><b>การวัดความดันเสร็จสมบูรณ์</b></color> — เก็บผ้าพันแขนคืนที่เดิมแล้ว");
        RefreshAll();
    }

    // ===================================================================== 3 blood draw
    static readonly string[] BloodOrder = { "gloves", "tourniquet", "alcohol", "draw" };
    static readonly Dictionary<string, string> BloodName = new Dictionary<string, string>
    {
        { "gloves", "สวมถุงมือ" }, { "tourniquet", "รัดสายรัดเหนือจุดเจาะ" }, { "alcohol", "เช็ดแอลกอฮอล์ 70% รอแห้ง" },
        { "draw", "เจาะเลือดใส่หลอด" }, { "release", "กดสำลีแห้งห้ามเลือด" }, { "label", "ติดฉลากชื่อ/รหัสผู้ป่วย" }, { "dispose", "ทิ้งเข็มลงภาชนะของมีคม" },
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
        yield return new WaitForSeconds(0.9f);                   // the arm is straight before the sleeve is rolled up
        var body = Body;
        if (body && body.hasLongSleeve)
        {
            Status(txtBloodStatus, "ผู้ป่วยถกแขนเสื้อขวาขึ้นเหนือข้อศอก…");
            body.SetSleeveUp(true);
            yield return new WaitForSeconds(body.rollSeconds + 0.1f);
        }
        SetArmBlockers(true);
        busy = false;
        Status(txtBloodStatus, "ผู้ป่วยนั่งเหยียดแขนขวาพร้อมแล้ว (วงสีส้มบนแขน = จุดเจาะ)\nสวมถุงมือ → รัดสายรัด → ชุบสำลีแอลกอฮอล์แล้วเช็ดวน → เล็งเข็มด้วยเลเซอร์");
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
        if (step == "dispose" && !ExamSession.NeedleOut) { Status(txtBloodStatus, "ยังไม่ได้ถอนเข็ม"); return; }
        if (step == "release" && !ExamSession.NeedleOut) { Status(txtBloodStatus, "ถอนเข็มออกก่อน แล้วจึงกดสำลีห้ามเลือด"); return; }
        if (step == "tourniquet" && Body && !Body.SleeveUp) { Status(txtBloodStatus, "รอผู้ป่วยถกแขนเสื้อขึ้นก่อน"); return; }
        ExamSession.BloodSteps.Add(step);
        switch (step)
        {
            case "gloves": ExamSession.Gloves = true; HandTouch.SetGloves(true); break;
            case "tourniquet": ExamSession.Tourniquet = true; if (tourniquetVisual) AttachTourniquet(); break;
            case "alcohol": ExamSession.Alcohol = true; break;
            case "release": ExamSession.Released = true; if (tourniquetVisual) tourniquetVisual.SetActive(false); StartCoroutine(FillTube()); break;
            case "dispose": ExamSession.Disposed = true; break;
        }
        ExamSession.Event("blood step " + step);
        Status(txtBloodStatus, "<color=#2E9E5B><b>OK</b></color> " + (BloodName.TryGetValue(step, out var nm) ? nm : step) + NextBloodHint());
        RefreshAll();
    }

    /// <summary>The tourniquet band wrapped around the patient's right upper arm, ~8 cm above the elbow (where the
    /// player brought the strap), sized to the arm so it sits on the skin.</summary>
    void AttachTourniquet()
    {
        var an = spawner ? spawner.Anim : null;
        var up = an ? an.GetBoneTransform(HumanBodyBones.RightUpperArm) : null;
        var low = an ? an.GetBoneTransform(HumanBodyBones.RightLowerArm) : null;
        if (!up || !low) return;
        Vector3 d = (low.position - up.position).normalized;
        float armLen = Vector3.Distance(up.position, low.position);
        float back = Mathf.Min(0.08f, armLen * 0.35f);
        float dia = 2f * (UpperArmR + 0.006f);
        tourniquetVisual.SetActive(true);
        tourniquetVisual.transform.SetParent(null, false);
        tourniquetVisual.transform.localScale = new Vector3(dia, 0.0125f, dia);        // Unity cylinder: 1 wide, 2 high
        tourniquetVisual.transform.position = low.position - d * back;
        tourniquetVisual.transform.rotation = Quaternion.FromToRotation(Vector3.up, d);
        tourniquetVisual.transform.SetParent(up, true);
        ExamSession.Event($"tourniquet wrapped on the right upper arm ({dia * 100f:0.0} cm band, {back * 100f:0} cm above the elbow)");
    }

    bool drawing;

    /// <summary>Starts the draw if everything is ready (gloves, tourniquet, cleaned skin, sleeve up). Returns true when the
    /// needle went into the arm.</summary>
    public bool StartDraw()
    {
        if (!ExamSession.NeedsBlood) { Status(txtBloodStatus, "เคสนี้ไม่ต้องเจาะเลือด"); return false; }
        if (!AtBed) { Status(txtBloodStatus, "เชิญผู้ป่วยไปนั่งที่เตียงตรวจก่อน"); return false; }
        if (ExamSession.Drawn || drawing) return drawing;
        if (Body && !Body.SleeveUp) { Status(txtBloodStatus, "รอผู้ป่วยถกแขนเสื้อขึ้นก่อน"); return false; }
        string missing = !ExamSession.Gloves ? "สวมถุงมือ" : !ExamSession.Tourniquet ? "รัดสายรัด" : !ExamSession.Alcohol ? "ทำความสะอาดผิวหนังด้วยสำลีชุบแอลกอฮอล์" : null;
        if (missing != null)
        {
            ExamSession.Error($"พยายามเจาะเลือดก่อน{missing}");
            Status(txtBloodStatus, $"<color=#E05A38>ยังเจาะเลือดไม่ได้</color> — ต้อง{missing}ก่อน");
            return false;
        }
        StartCoroutine(Draw());
        return true;
    }

    IEnumerator Draw()
    {
        drawing = true; busy = true;
        Status(txtBloodStatus, "แทงเข็มทำมุม 15-30° เลือดไหลเข้าหลอด…");
        // the needle sits in the arm at the target, pointing along the forearm
        var needle = NeedleTool();
        if (needle)
        {
            Vector3 site = Site(out var n, out var u);
            var at = new GameObject("NeedleInArm").transform;
            at.position = site + n * 0.006f - u * 0.012f;
            at.rotation = Quaternion.LookRotation((u * 0.94f - n * 0.34f).normalized, n);
            needle.PlaceAt(at, false, Bone(HumanBodyBones.RightLowerArm));
            if (needle.HasNeedleTip)
                needle.transform.position += (site - n * 0.004f) - needle.Tip();  // the syringe: needle tip 4 mm under the skin (in the vein), the body outside
            else
                needle.transform.position += (site + n * 0.016f) - needle.Tip();  // the needle body rests on the skin, its tip in the vein
            Destroy(at.gameObject);
        }
        if (needleLaser) needleLaser.enabled = false;
        NeedleAimed = false;
        // the blood comes into the syringe while the plunger is drawn back (2.2 s)
        var fill = needle ? needle.GetComponent<SyringeFill>() : null;
        if (fill)
        {
            const float secs = 2.2f;
            for (float t = 0f; t < secs; t += Time.deltaTime) { fill.SetFill(Mathf.SmoothStep(0f, 1f, t / secs)); yield return null; }
            fill.SetFill(1f);
        }
        else yield return new WaitForSeconds(2.2f);
        // the draw is done: the blood sample tube is ready to be picked up
        if (tubeVisual)
        {
            tubeVisual.SetActive(true);
            PutTubeInRack();
            if (tubeFill) tubeFill.SetFill(0f);      // empty: the blood goes into it after the site is pressed
        }
        ExamSession.Drawn = true;
        ExamSession.BloodSteps.Add("draw");
        ExamSession.Event("blood drawn (needle aimed at the target on the skin)");
        if (needle) { var g = needle.GetComponent<BNG.Grabbable>(); if (g) g.enabled = true; }
        busy = false; drawing = false;
        Status(txtBloodStatus, "<color=#2E9E5B><b>เจาะเลือดเสร็จแล้ว</b></color> — ได้เลือดในกระบอกฉีดยา\n<b>คลายสายรัด แล้วจับเข็มดึงออก</b> → กดสำลีแห้งที่จุดเจาะ (วงกลมบนแขน) → เลือดจะถูกใส่ลง<b>หลอดเก็บเลือด</b>ที่ชั้นวางหลอด → ทิ้งเข็มลงถังของมีคม (สีเหลือง)");
        RefreshAll();
    }

    TubeBloodFill tubeFill;

    /// <summary>The sample tube stands in the tube rack of the blood set. The tube has a Rigidbody: its body is moved
    /// too (moving only the transform of a just-shown Rigidbody left the tube at the scene origin, out of reach).</summary>
    void PutTubeInRack()
    {
        if (!tubeVisual || !tubeAtSet) return;
        tubeVisual.transform.SetPositionAndRotation(tubeAtSet.position, tubeAtSet.rotation);
        var rb = tubeVisual.GetComponent<Rigidbody>();
        if (rb)
        {
            if (!rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
            rb.position = tubeAtSet.position; rb.rotation = tubeAtSet.rotation;
        }
        Physics.SyncTransforms();
        if (tubeTool) tubeTool.SaveHome();
    }
    /// <summary>The blood tube has its blood in it (ready to be labelled and taken to the analyzer).</summary>
    public bool TubeFilled => ExamSession.Released && (!tubeFill || tubeFill.Fill >= 0.99f);

    /// <summary>After the site is pressed with dry cotton: the blood from the syringe goes into the sample tube (1.6 s).</summary>
    IEnumerator FillTube()
    {
        if (tubeVisual && !tubeVisual.activeSelf) tubeVisual.SetActive(true);
        if (tubeFill)
        {
            const float secs = 1.6f;
            for (float t = 0f; t < secs; t += Time.deltaTime) { tubeFill.SetFill(Mathf.SmoothStep(0f, 1f, t / secs)); yield return null; }
            tubeFill.SetFill(1f);
        }
        ExamSession.Event("blood put into the sample tube");
        Status(txtBloodStatus, "<color=#2E9E5B><b>OK</b></color> กดสำลีห้ามเลือดแล้ว — ใส่เลือดลง<b>หลอดเก็บเลือด</b>แล้ว (ที่ชั้นวางหลอด)" + NextBloodHint());
        RefreshAll();
    }

    BloodTool NeedleTool()
    {
        foreach (var bt in FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (bt.tool == "needle") return bt;
        return null;
    }

    /// <summary>The player pulled the needle out (the tourniquet is released first).</summary>
    void NeedleOut()
    {
        if (!ExamSession.Drawn || ExamSession.NeedleOut) return;
        ExamSession.NeedleOut = true;
        if (tourniquetVisual && tourniquetVisual.activeSelf) { tourniquetVisual.SetActive(false); ExamSession.Event("tourniquet released before the needle came out"); }
        ExamSession.Event("needle out");
        Status(txtBloodStatus, "ถอนเข็มแล้ว — <b>กดสำลีแห้ง</b>ที่จุดเจาะ และ<b>ทิ้งเข็มลงถังของมีคม</b> (สีเหลือง)");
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
        if (!ExamSession.Drawn)
        {
            if (!ExamSession.Gloves) return "\n<size=85%>หยิบถุงมือบนถาดเพื่อสวม</size>";
            if (!ExamSession.Tourniquet) return "\n<size=85%>หยิบสายรัดแขน แล้วนำไปรัดที่ต้นแขนขวา เหนือข้อพับ ~8 ซม.</size>";
            if (!ExamSession.Alcohol) return "\n<size=85%>หยิบสำลีจากโถ จุ่มแอลกอฮอล์ใน<b>ถาดสแตนเลส</b> แล้วเช็ดวนที่จุดเจาะ</size>";
            return "\n<size=85%>หยิบเข็ม เล็งเลเซอร์ที่วงเป้าหมายบนแขน แล้วปล่อยเข็ม</size>";
        }
        if (ExamSession.Drawn && !ExamSession.NeedleOut) return "\n<size=85%>คลายสายรัด แล้วจับเข็มดึงออก</size>";
        if (ExamSession.NeedleOut && !ExamSession.Released) return "\n<size=85%>กดสำลีแห้งที่จุดเจาะห้ามเลือด</size>";
        if (ExamSession.NeedleOut && !ExamSession.Disposed) return "\n<size=85%>นำเข็มที่ใช้แล้วทิ้งลงถังของมีคม (สีเหลือง)</size>";
        if (ExamSession.Drawn && !ExamSession.Labeled) return "\n<size=85%>ติดฉลากหลอดเลือด (เลือกชื่อ-รหัสผู้ป่วยที่ถูกต้อง)</size>";
        return CleanUpHint();
    }

    void Bin(string what)
    {
        if (what == "swab") { if (ExamSession.SwabBinned) return; ExamSession.SwabBinned = true; }
        else { if (ExamSession.CottonBinned) return; ExamSession.CottonBinned = true; }
        ExamSession.Event(what + " into the infectious-waste bin");
        Status(txtBloodStatus, (what == "swab" ? "ทิ้งสำลีแอลกอฮอล์" : "ทิ้งสำลีแห้ง") + "ลงถังขยะติดเชื้อแล้ว" + CleanUpHint());
        RefreshAll();
    }

    void GlovesOff()
    {
        if (!ExamSession.Gloves || ExamSession.GlovesOff) return;
        // after a blood draw the sharps and cotton go first; with no draw there is nothing to clear away
        if (ExamSession.Drawn && (!ExamSession.Disposed || !ExamSession.SwabBinned || !ExamSession.CottonBinned))
        {
            if (Time.time > glovesMsg) { glovesMsg = Time.time + 3f; Status(txtBloodStatus, "<color=#E0901F>ทิ้งเข็มและสำลีให้เรียบร้อยก่อน แล้วจึงถอดถุงมือ</color>"); }
            return;
        }
        ExamSession.GlovesOff = true;
        HandTouch.SetGloves(false);
        ExamSession.Event("gloves off into the infectious-waste bin");
        Status(txtBloodStatus, "<color=#28A862>ถอดถุงมือทิ้งลงถังขยะติดเชื้อแล้ว</color> — เก็บอุปกรณ์เรียบร้อย");
        RefreshAll();
    }
    float glovesMsg;

    string CleanUpHint()
    {
        if (!ExamSession.Disposed) return "\n<size=85%>ทิ้งเข็มลงถังของมีคม</size>";
        if (!ExamSession.SwabBinned || !ExamSession.CottonBinned) return "\n<size=85%>ทิ้งสำลีที่ใช้แล้วลงถังขยะติดเชื้อ</size>";
        if (!ExamSession.GlovesOff) return "\n<size=85%>ถอดถุงมือ: นำมือไปที่ถังขยะติดเชื้อ</size>";
        return "";
    }

    // ===================================================================== 4 analyzer
    void LoadTube()
    {
        if (!ExamSession.Drawn || !ExamSession.Labeled) { Status(txtAnalyzerStatus, "ต้องมีหลอดเลือดที่ติดฉลากแล้วก่อน"); return; }
        if (ExamSession.TubeLoaded) return;
        if (!TubeFilled) { Status(txtAnalyzerStatus, "หลอดยังไม่มีเลือด — กดสำลีแห้งห้ามเลือดที่จุดเจาะก่อน แล้วเลือดจะถูกใส่ลงหลอด"); return; }
        ExamSession.TubeLoaded = true; ExamSession.Event("tube loaded");
        if (tubeTool && tubeAtAnalyzer) tubeTool.PlaceAt(tubeAtAnalyzer);
        else if (tubeVisual && tubeAtAnalyzer) tubeVisual.transform.SetPositionAndRotation(tubeAtAnalyzer.position, tubeAtAnalyzer.rotation);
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
            Status(txtAnalyzerStatus, "<color=#28A862>ได้ผลตรวจแล้ว</color> — ตรวจสอบค่า แล้วกด \"บันทึกผลตรวจเลือด\"");
            ExamSession.Event("analyzer result " + pendingTest);
        }
        busy = false;
        RefreshAll();
    }

    public void SaveBlood()
    {
        if (!ExamSession.ResultReady) { Status(txtAnalyzerStatus, "ยังไม่มีผลตรวจที่ถูกต้องให้บันทึก"); return; }
        ExamSession.BloodSaved = true;
        ExamSession.Event("blood result saved");
        Status(txtAnalyzerStatus, "<color=#28A862>บันทึกผลตรวจเลือดแล้ว</color>" + CleanUpHint());
        RefreshAll();
    }

    // ===================================================================== save button on the station panels
    /// <summary>"บันทึกข้อมูล": saves every measurement that is ready but not saved yet (weight/height, blood pressure,
    /// blood result) exactly as the station's own save buttons do, and returns a short Thai summary for the panel.</summary>
    public string SaveRecorded()
    {
        if (ExamSession.Finished) return "<color=#E0901F>การตรวจร่างกายสิ้นสุดแล้ว</color>";
        var saved = new List<string>(); var already = new List<string>(); var none = new List<string>();
        if (ExamSession.AnthroSaved) already.Add("น้ำหนัก/ส่วนสูง");
        else if (ExamSession.WeightMeasured && ExamSession.HeightMeasured) { SaveAnthro(); saved.Add("น้ำหนัก/ส่วนสูง"); }
        else none.Add("น้ำหนัก/ส่วนสูง");
        if (ExamSession.NeedsBP)
        {
            if (ExamSession.BPSaved) already.Add("ความดันโลหิต");
            else if (ExamSession.Readings.Count > 0) { SaveBP(); saved.Add("ความดันโลหิต"); }
            else none.Add("ความดันโลหิต");
        }
        if (ExamSession.NeedsBlood)
        {
            if (ExamSession.BloodSaved) already.Add("ผลตรวจเลือด");
            else if (ExamSession.ResultReady) { SaveBlood(); saved.Add("ผลตรวจเลือด"); }
            else none.Add("ผลตรวจเลือด");
        }
        ExamSession.Event("save-all button: saved [" + string.Join(", ", saved) + "] already [" + string.Join(", ", already) + "] no data [" + string.Join(", ", none) + "]");
        var t = new System.Text.StringBuilder();
        if (saved.Count > 0) t.Append("<color=#28A862><b>บันทึกแล้ว:</b></color> ").Append(string.Join(", ", saved));
        if (already.Count > 0) { if (t.Length > 0) t.Append("\n"); t.Append("<color=#6B7685>บันทึกไว้ก่อนแล้ว:</color> ").Append(string.Join(", ", already)); }
        if (none.Count > 0) { if (t.Length > 0) t.Append("\n"); t.Append("<color=#E05A38>ยังไม่มีค่าให้บันทึก:</color> ").Append(string.Join(", ", none)); }
        if (saved.Count == 0 && already.Count == 0) t.Insert(0, "ยังไม่มีข้อมูลที่วัดแล้วให้บันทึก\n");
        return t.ToString();
    }

    // ===================================================================== end the exam early
    /// <summary>The floating "สิ้นสุดการตรวจร่างกาย" button (after confirming): stops the exam with whatever was recorded;
    /// the analysis shows only the history and results that were actually saved.</summary>
    public void EndExamEarly()
    {
        if (ExamSession.Finished) return;
        ExamSession.EndedEarly = true;
        var ev = ExamSession.Evaluate();
        ExamSession.Event("exam ended early by the player; not done: " + string.Join(", ", ev.Missing));
        if (needleLaser) needleLaser.enabled = false;
        if (wipeGuide) wipeGuide.SetActive(false);
        if (aimReticle) aimReticle.SetActive(false);
        if (cuffVisual && !ExamSession.BPSaved) { cuffVisual.SetActive(false); ExamSession.CuffOn = false; }
        if (heightSlider) heightSlider.active = false;
        SetAll("<color=#E0901F>สิ้นสุดการตรวจร่างกายแล้ว</color> — ไปวิเคราะห์ข้อมูลเท่าที่บันทึกไว้");
        RefreshAll();
    }

    // ===================================================================== common
    static void Lcd(TextMeshProUGUI t, string s) { if (t) t.text = s; }
    static void Status(TextMeshProUGUI t, string s) { if (t) t.text = s; }
    /// <summary>A message on the blood-draw panel (from other blood-draw objects, e.g. the waste bin).</summary>
    public void BloodHint(string msg) => Status(txtBloodStatus, msg);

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
        SetDone(btnSaveBlood, ExamSession.BloodSaved, ExamSession.ResultReady);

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
        if (txtBmiHint)
            txtBmiHint.text = ExamSession.AnthroSaved
                ? "<b><color=#2B6CB0>ตรวจสอบค่า BMI ได้ที่หน้าจอแท็บเล็ต</color></b> บนโต๊ะแพทย์ (มีลูกศรชี้)"
                : "<color=#6B7685>หลังบันทึกน้ำหนัก/ส่วนสูง ตรวจสอบค่า BMI ได้ที่หน้าจอแท็บเล็ต บนโต๊ะแพทย์</color>";
        if (!HistorySession.AllSaved) SetAll("ซักประวัติให้ครบ 6 หัวข้อก่อน แล้วจึงเริ่มตรวจร่างกาย");
    }

    string activeStation;
    /// <summary>The station whose panel is open ("anthro", "bp", "blood", "analyzer" or null).</summary>
    public string ActiveStation => activeStation;

    /// <summary>Exam phase = history saved and the folder put away.</summary>
    public static bool ExamPhase => HistorySession.AllSaved && HistoryTakingPanel.FolderClosed;

    void UpdatePanels()
    {
        string want = null;
        if (ExamPhase && !ExamSession.Finished)
        {
            // an instrument in the hand decides; otherwise the nearest station the player stands at
            if (Time.time < heldUntil && heldTool != null)
                want = heldTool == "tube" ? "analyzer" : heldTool.StartsWith("cuff_") ? "bp" : heldTool == "gloves" || heldTool == "tourniquet" || heldTool == "cotton" || heldTool == "needle" ? "blood" : activeStation;
            else
            {
                var cam = Camera.main;
                Vector3 h = cam ? cam.transform.position : Vector3.one * 9999f;
                if (cam)
                {
                    float best = stationRadius;
                    foreach (var (k, a) in new[] { ("anthro", anchorAnthro), ("bp", anchorBP), ("blood", anchorBlood), ("analyzer", anchorAnalyzer) })
                    {
                        if (!a) continue;
                        // the BP and blood stations open in every case: the player decides what this patient needs
                        if (k == "analyzer" && !ExamSession.NeedsBlood) continue;     // the blood station itself opens in every case
                        var d = a.position - h; d.y = 0;
                        if (d.magnitude < best) { best = d.magnitude; want = k; }
                    }
                }
                // blood set and analyzer stand side by side: the step decides which of the two is meant
                if (want == "analyzer" && !ExamSession.Drawn) want = "blood";
                if (want == "blood" && ExamSession.Labeled && !ExamSession.BloodSaved && anchorAnalyzer)
                {
                    var d = anchorAnalyzer.position - h; d.y = 0;
                    if (d.magnitude < stationRadius) want = "analyzer";
                }
                // keep the last one while the player is still around it (its result stays readable), hide it once they walk away
                if (want == null && activeStation != null && cam)
                {
                    var a = AnchorOf(activeStation);
                    if (a) { var d = a.position - h; d.y = 0; if (d.magnitude < stationKeepRadius) want = activeStation; }
                }
            }
        }
        if (want == "bp" && activeStation != "bp" && !ExamSession.NeedsBP)
        {
            bpNotNeededSeen = true;
            Status(txtBPStatus, "<color=#E0901F><b>เคสนี้ไม่ต้องวัดความดัน</b></color> — ในเวชระเบียนไม่มีข้อมูลความดันของผู้ป่วยรายนี้\nข้ามไปตรวจรายการอื่นได้เลย");
        }
        if (want == "blood" && activeStation != "blood" && !ExamSession.NeedsBlood)
        {
            bloodNotNeededSeen = true;
            Status(txtBloodStatus, "<color=#E0901F><b>เคสนี้ไม่ต้องเจาะเลือด</b></color> — ในเวชระเบียนไม่มีผลตรวจเลือดของผู้ป่วยรายนี้\nข้ามไปตรวจรายการอื่นได้เลย");
        }
        activeStation = want;
        Show(panelAnthro, want == "anthro"); Show(panelBP, want == "bp"); Show(panelBlood, want == "blood"); Show(panelAnalyzer, want == "analyzer");
        Show(panelEMR, false);
    }

    bool bloodNotNeededSeen, bpNotNeededSeen;

    Transform AnchorOf(string k) => k == "anthro" ? anchorAnthro : k == "bp" ? anchorBP : k == "blood" ? anchorBlood : k == "analyzer" ? anchorAnalyzer : null;

    static void Show(GameObject g, bool on) { if (g && g.activeSelf != on) g.SetActive(on); }

    /// <summary>Play test: open a station's panel as if the player walked up to it.</summary>
    public void DebugOpenStation(string k) { activeStation = k; }

    /// <summary>The patient's arms follow the exam state (robust against walks / reloads):
    /// on the exam bed the right arm is stretched out for the draw; on the chair, once positioned for BP, the left arm rests on the table.</summary>
    void UpdateArmPose()
    {
        if (!spawner || !spawner.Current) return;
        var pose = PatientArmPose.On(spawner.Current);
        if (spawner.Moving) { pose.Clear(); return; }
        pose.Set(false, AtBed ? PatientArmPose.Kind.Extended : PatientArmPose.Kind.None);
        bool bpArm = spawner.OnMainChair && ExamSession.Positioned && (!ExamSession.BPSaved || ExamSession.CuffOn);
        pose.Set(true, bpArm ? PatientArmPose.Kind.RestOnTable : PatientArmPose.Kind.None);
    }

    void Update()
    {
        UpdatePanels();
        RunPendingPress();
        UpdateArmPose();
        UpdateWipeGuide();
        if (ExamSession.Gloves && !ExamSession.GlovesOff && wastePoint && HandTouch.Within(wastePoint.position, 0.2f)) UseTool("gloves_off");
        bool hist = HistorySession.AllSaved;
        // an arrow + its sign shows only until that check has been done (measured), so a done station never invites the player again
        SetArrow(arrowAnthro, hist && !AnthroDone && !ExamSession.EndedEarly);
        // shown in every case: until the BP is measured, or (a case without BP) until the player has been to the station
        SetArrow(arrowBP, hist && (ExamSession.NeedsBP ? !BPMeasured : !bpNotNeededSeen) && !ExamSession.EndedEarly);
        // the blood station is shown in every case (the player decides whether this patient needs a blood test):
        // a case that needs blood keeps its arrow until the blood is drawn; a case without one, until the player has
        // been to the station and read that no blood test is needed
        SetArrow(arrowBlood, hist && (ExamSession.NeedsBlood ? !ExamSession.Drawn : !bloodNotNeededSeen) && !ExamSession.EndedEarly);
        SetArrow(arrowAnalyzer, hist && ExamSession.NeedsBlood && ExamSession.Labeled && !(ExamSession.ResultReady || ExamSession.BloodSaved) && !ExamSession.EndedEarly);
        SetArrow(arrowEMR, false);
        if (hist && ExamSession.Finished && (!spawner || !spawner.Moving))
        {
            if (spawner && !spawner.OnMainChair && !busy) StartCoroutine(BackToChair());
            else if (analysisPanel) { if (!analysisPanel.gameObject.activeSelf && !analysisPanel.Done) analysisPanel.Open(); }
            else if (nextPanel && !nextPanel.activeSelf) nextPanel.SetActive(true);
        }
    }

    static void SetArrow(GameObject a, bool on) { if (a && a.activeSelf != on) a.SetActive(on); }

    /// <summary>Weight and height measured (or saved): the scale / stadiometer arrow is no longer needed.</summary>
    static bool AnthroDone => ExamSession.AnthroSaved || (ExamSession.WeightMeasured && ExamSession.HeightMeasured);
    /// <summary>Blood pressure measured (both readings or saved): the BP arrow is no longer needed.</summary>
    static bool BPMeasured => ExamSession.BPSaved || ExamSession.Readings.Count >= 2;

    // ------------------------------------------------------------------------------------------------ station placement
    /// <summary>
    /// Places every station from its equipment, so moving a table / scale / BP desk in the scene can never leave
    /// the standing area (anchor) or the guide arrow behind: anchor = in front of the equipment (away from the wall
    /// it stands against), arrow = above it. Blood and analyzer panels that are far from their equipment go onto the
    /// wall above it. Logged once to the console.
    /// </summary>
    public void AutoPlaceStations()
    {
        var log = new System.Text.StringBuilder("[Exam] stations placed from their equipment:");
        if (!equipAnthro) equipAnthro = FindNamed("Station_1_Weight_Height");
        if (!equipBP) equipBP = FindNamed("BP_Monitor_Cuffs");
        if (!equipBlood) equipBlood = FindNamed("Blood_Collection_Set");
        if (!equipAnalyzer) equipAnalyzer = FindNamed("Blood_Analyzer") ?? tubeAtAnalyzer;
        Vector3 roomCentre = Camera.main ? Camera.main.transform.position : transform.position;
        // anthro and BP keep their hand-placed spots (a stadiometer/scale group is too spread out to place from its bounds);
        // only a station whose spot was left far behind by moved furniture is re-placed
        if (Stale(equipAnthro, anchorAnthro)) PlaceStation("anthro", equipAnthro, anchorAnthro, arrowAnthro, null, roomCentre, log);
        if (Stale(equipBP, anchorBP)) PlaceStation("bp", equipBP, anchorBP, arrowBP, null, roomCentre, log);
        PlaceStation("blood", equipBlood, anchorBlood, arrowBlood, panelBlood, roomCentre, log);
        // the analyzer stands on the blood table: same standing spot and wall when they are together
        if (equipAnalyzer && equipBlood && anchorAnalyzer && anchorBlood && Flat(equipAnalyzer.position - equipBlood.position) < 1.2f)
        {
            anchorAnalyzer.position = new Vector3(anchorBlood.position.x, anchorAnalyzer.position.y, anchorBlood.position.z);
            if (arrowAnalyzer) { var ab = EquipBounds(equipAnalyzer); MoveArrow(arrowAnalyzer, new Vector3(ab.center.x, ArrowY(ab), ab.center.z)); }
            if (panelAnalyzer && panelBlood && Flat(panelAnalyzer.transform.position - equipAnalyzer.position) > panelFollowDistance)
                SetPanel(panelAnalyzer, panelBlood.transform.position, panelBlood.transform.rotation);
            log.Append($" | analyzer: with the blood table, anchor {anchorAnalyzer.position:F2}");
        }
        else PlaceStation("analyzer", equipAnalyzer, anchorAnalyzer, arrowAnalyzer, panelAnalyzer, roomCentre, log);
        Debug.Log(log.ToString());
    }

    void PlaceStation(string key, Transform equip, Transform anchor, GameObject arrow, GameObject panel, Vector3 roomCentre, System.Text.StringBuilder log)
    {
        if (!equip) { log.Append($" | {key}: no equipment"); return; }
        var b = EquipBounds(equip);
        // the wall the equipment stands against → the room side is its normal; no wall close by → towards the room centre
        Vector3 n; Vector3 wallPoint;
        if (!NearestWall(equip, b, out wallPoint, out n)) { n = roomCentre - b.center; n.y = 0; n = n.sqrMagnitude > 1e-4f ? n.normalized : Vector3.forward; wallPoint = b.center - n * 0.5f; }
        float depth = Mathf.Abs(Vector3.Dot(b.extents, new Vector3(Mathf.Abs(n.x), 0, Mathf.Abs(n.z))));
        var stand = new Vector3(b.center.x, 0, b.center.z) + n * (depth + standOff);
        if (anchor) anchor.position = new Vector3(stand.x, anchor.position.y, stand.z);
        if (arrow) MoveArrow(arrow, new Vector3(b.center.x, ArrowY(b), b.center.z));
        if (panel && Flat(panel.transform.position - b.center) > panelFollowDistance)
        {
            var along = Vector3.ProjectOnPlane(b.center - wallPoint, n); along.y = 0;
            var p = wallPoint + along + n * 0.10f; p.y = b.max.y + 0.86f;
            SetPanel(panel, p, Quaternion.LookRotation(-n, Vector3.up));
            log.Append($" | {key} panel moved to the wall above it {p:F2}");
        }
        log.Append($" | {key}: equipment {b.center:F2}, stand {stand.x:F2},{stand.z:F2}, facing {n:F2}");
    }

    static float Flat(Vector3 v) { v.y = 0; return v.magnitude; }

    /// <summary>The standing spot is more than staleDistance (horizontal) from the equipment: furniture was moved without it.</summary>
    public float staleDistance = 3.0f;
    bool Stale(Transform equip, Transform anchor) => equip && anchor && Flat(anchor.position - equip.position) > staleDistance;

    /// <summary>Just above the equipment, but never higher than 2 m above its foot (tall stadiometer).</summary>
    float ArrowY(Bounds b) => Mathf.Min(b.max.y + arrowAbove, b.min.y + 2.0f);

    static Transform FindNamed(string n)
    {
        foreach (var t in FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (t.name == n) return t;
        return null;
    }

    static Bounds EquipBounds(Transform equip)
    {
        Bounds b = new Bounds(equip.position, Vector3.one * 0.15f); bool any = false;
        foreach (var r in equip.GetComponentsInChildren<Renderer>(true))
        {
            if (!r.enabled || r is ParticleSystemRenderer || r is LineRenderer || r.GetComponentInParent<Canvas>(true)) continue;
            if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds);
        }
        // a lone point (e.g. the analyzer tube slot): use its parent's meshes when they are a single small object
        if (!any && equip.parent)
            foreach (var r in equip.parent.GetComponentsInChildren<Renderer>(true))
                if (r.enabled && !r.GetComponentInParent<Canvas>(true) && r.bounds.size.magnitude < 1f && (r.bounds.center - equip.position).magnitude < 0.4f) { if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds); }
        return b;
    }

    bool NearestWall(Transform equip, Bounds b, out Vector3 point, out Vector3 normal)
    {
        point = normal = Vector3.zero; float best = 1.6f; bool found = false;
        var o = new Vector3(b.center.x, b.max.y + 0.2f, b.center.z);
        for (int a = 0; a < 360; a += 15)
        {
            var dir = Quaternion.Euler(0, a, 0) * Vector3.forward;
            foreach (var h in Physics.RaycastAll(o, dir, best, ~0, QueryTriggerInteraction.Ignore))
            {
                var c = h.collider;
                if (c.attachedRigidbody || c is CharacterController || c.GetComponentInParent<Canvas>(true) || c.transform.IsChildOf(equip) || c.transform.IsChildOf(transform)) continue;
                if (equip.parent && c.transform.IsChildOf(equip.parent)) continue;
                if (Mathf.Abs(h.normal.y) > 0.3f || h.distance >= best) continue;
                best = h.distance; point = h.point; normal = h.normal; found = true;
            }
        }
        normal.y = 0; if (found) normal.Normalize();
        return found;
    }

    static void MoveArrow(GameObject arrow, Vector3 p)
    {
        bool was = arrow.activeSelf;
        if (was) arrow.SetActive(false);          // GuideArrow remembers its start position when enabled
        arrow.transform.position = p;
        if (was) arrow.SetActive(true);
    }

    static void SetPanel(GameObject panel, Vector3 p, Quaternion r)
    {
        panel.transform.SetPositionAndRotation(p, r);
        var fv = panel.GetComponent<FaceViewer>(); if (fv) fv.SetHome(p);
    }

    /// <summary>Play test helper: does every required exam the right way, instantly.</summary>
    public void DebugCompleteAll()
    {
        var v = ExamSession.Vitals; if (v == null) return;
        ExamSession.ScaleZeroed = ExamSession.WeightMeasured = ExamSession.HeightMeasured = ExamSession.AnthroSaved = true;
        if (v.HasBP) { ExamSession.Cuff = v.CorrectCuff; ExamSession.Rested = ExamSession.Positioned = true; ExamSession.Readings.Clear(); ExamSession.Readings.Add(v.Reading(1)); ExamSession.Readings.Add(v.Reading(2)); ExamSession.BPSaved = true; ExamSession.CuffReturned = true; ExamSession.CuffOn = false; }
        if (v.NeedsBlood)
        {
            ExamSession.BloodSteps.Clear(); ExamSession.BloodSteps.AddRange(BloodOrder); ExamSession.BloodSteps.AddRange(new[] { "release", "label", "dispose" });
            ExamSession.NeedleOut = true;
            ExamSession.Gloves = ExamSession.Tourniquet = ExamSession.Alcohol = ExamSession.Drawn = ExamSession.Released = ExamSession.Labeled = ExamSession.LabelCorrect = ExamSession.Disposed = true;
            ExamSession.TubeLoaded = true; ExamSession.TestChosen = v.BloodTest; ExamSession.ResultReady = true; ExamSession.BloodSaved = true;
            ExamSession.SwabBinned = ExamSession.CottonBinned = ExamSession.GlovesOff = true;
        }
        RefreshAll();
    }
}
