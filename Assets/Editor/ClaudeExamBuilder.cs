// Scene 04: working medical instruments (weight/height, blood pressure, blood draw, analyzer, EMR) driven by
// ExamStationsController. Builds the station panels, spots, small visuals (cuff, tube, tourniquet, head plate)
// and wires the existing instrument arrows. Re-running rebuilds everything.
// Menu: Tools > Claude Look > Exam: build instruments (Scene 04)
using System.IO;
using System.Linq;
using System.Text;
using BNG;
using PhEngine.ThaiTextCare;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

public static class ClaudeExamBuilder
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    const string UiDir = "Assets/_Scenes/Scene05_Look/AnswerFlowUI";
    const string MatDir = "Assets/_Scenes/Scene_04_PhysicalExam/ExamUI";
    const string FontPath = "Packages/com.phengine.thaitextcare/Examples/Fonts/Mitr-Regular SDF.asset";
    const float S = 0.0009f;

    static TMP_FontAsset font;
    static Sprite sRound, sHalo;
    static readonly StringBuilder log = new StringBuilder();
    static string OutDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
    static readonly Color Ink = Hex("1F2733"), Sub = Hex("6B7685"), Blue = Hex("2F7DE1"), Glow = Hex("9CCBFF");
    static readonly Color Paper = Hex("FBF6EA"), LcdBg = Hex("1E2B22"), LcdInk = Hex("8CFFB0");

    [MenuItem("Tools/Claude Look/Exam: build instruments (Scene 04)")]
    public static void Run()
    {
        log.Clear(); log.AppendLine("# Exam instruments build\n");
        Directory.CreateDirectory(OutDir);
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        sRound = AssetDatabase.LoadAssetAtPath<Sprite>(UiDir + "/af_round.png");
        sHalo = AssetDatabase.LoadAssetAtPath<Sprite>(UiDir + "/af_neon_halo.png");
        log.AppendLine($"- font {(bool)font}, round {(bool)sRound}, halo {(bool)sHalo}");

        var old = Find("ExamStations"); if (old) Object.DestroyImmediate(old.gameObject);
        var spawner = Object.FindFirstObjectByType<CasePatientSpawner>();
        var scale = Find("Digital_Scale"); var stadio = Find("Stadiometer"); var bed = Find("ExamBed");
        var bpMon = Find("BP_Monitor_Cuffs"); var bloodSet = Find("Blood_Collection_Set"); var analyzer = Find("Blood_Analyzer");
        var tablet = Find("07_EMR_Tablet_BMI"); var doctorChair = Find("Chair_Doctor"); var rig = Find("XR Rig Advanced");
        if (!spawner || !scale || !stadio || !bed || !bpMon || !bloodSet || !analyzer || !tablet)
        { log.AppendLine("- missing objects, abort"); Write(); return; }
        float floorY = spawner.transform.position.y;
        Vector3 doctorEye = (doctorChair ? doctorChair.position : new Vector3(-2.57f, floorY, 5.91f)); doctorEye.y = floorY + 1.25f;

        var root = new GameObject("ExamStations").transform;
        var ctl = root.gameObject.AddComponent<ExamStationsController>();
        ctl.spawner = spawner;
        var next = Find("NextPanel"); ctl.nextPanel = next ? next.gameObject : null;

        // ---------- places
        Bounds sb = WB(scale), stb = WB(stadio), bb = WB(bed), setB = WB(bloodSet), anB = WB(analyzer);
        ctl.scaleSpot = Spot(root, "ScaleSpot", new Vector3(sb.center.x, sb.max.y, sb.center.z), Vector3.back);
        ctl.stadiometerSpot = Spot(root, "StadiometerSpot", new Vector3(stb.center.x, floorY, stb.min.z + 0.12f), Vector3.back);
        float bedTop = bb.max.y;
        ctl.bedSeat = Spot(root, "BedSeat", new Vector3(bb.min.x + 0.2f, bedTop + 0.09f, bb.center.z + 0.15f), Vector3.left);
        ctl.bedFeet = Spot(root, "BedFeet", new Vector3(bb.min.x - 0.15f, floorY, bb.center.z + 0.15f), Vector3.left);
        log.AppendLine($"- scale top {sb.max.y:F2}, stadiometer {stb.center}, bed top {bedTop:F2}, bed seat {ctl.bedSeat.position}");

        // ---------- visuals
        var plate = Prim(PrimitiveType.Cube, root, "Stadiometer_HeadPlate", Mat("HeadPlate", Hex("E9EEF3")));
        plate.transform.localScale = new Vector3(0.22f, 0.015f, 0.2f);
        ctl.headPlateTopY = floorY + 2.0f;
        plate.transform.position = new Vector3(stb.center.x, ctl.headPlateTopY, stb.min.z + 0.12f);
        ctl.headPlate = plate.transform;
        ctl.cuffVisual = Prim(PrimitiveType.Cylinder, root, "BP_Cuff_OnArm", Mat("Cuff", Hex("2F5FA8"))).gameObject;
        ctl.tourniquetVisual = Prim(PrimitiveType.Cylinder, root, "Tourniquet_OnArm", Mat("Tourniquet", Hex("37B7A6"))).gameObject;
        var tube = Prim(PrimitiveType.Cylinder, root, "BloodTube", Mat("BloodTube", Hex("B3122A")));
        tube.transform.localScale = new Vector3(0.016f, 0.05f, 0.016f);
        var cap = Prim(PrimitiveType.Cylinder, tube, "Cap", Mat("TubeCap", Hex("7D3FC2")));
        cap.localScale = new Vector3(1.15f, 0.18f, 1.15f); cap.localPosition = new Vector3(0, 1.05f, 0);
        ctl.tubeVisual = tube.gameObject;
        ctl.tubeAtSet = Spot(root, "TubeAtSet", new Vector3(setB.center.x - 0.1f, setB.max.y + 0.05f, setB.center.z), Vector3.forward);
        ctl.tubeAtAnalyzer = Spot(root, "TubeAtAnalyzer", new Vector3(anB.center.x - 0.12f, anB.max.y + 0.05f, anB.center.z), Vector3.forward);

        // ---------- arrows
        ctl.arrowAnthro = Child("Arrow_Station_1_Weight_Height"); ctl.arrowBP = Child("Arrow_BP_Monitor_Cuffs");
        ctl.arrowBlood = Child("Arrow_Blood_Collection_Set"); ctl.arrowAnalyzer = Child("Arrow_Blood_Analyzer"); ctl.arrowEMR = Child("Arrow_07_EMR_Tablet_BMI");

        // ---------- 1 weight / height panel (against the back wall, left of the scale)
        Vector3 p1 = new Vector3(Mathf.Min(sb.min.x, stb.min.x) - 0.62f, floorY + 1.5f, Mathf.Max(sb.max.z, stb.max.z) + 0.05f);
        var c1 = Panel(root, "Station1_Panel", p1, Quaternion.LookRotation(Vector3.forward), 900, 820, "สถานีที่ 1 · ชั่งน้ำหนัก / วัดส่วนสูง");
        ctl.txtScaleLcd = Lcd(c1, 40, 110, 820, 170, "0.0 kg");
        ctl.btnStepOn = Btn(c1, "Btn_StepOn", 40, 310, 400, 110, "เชิญผู้ป่วยขึ้นเครื่องชั่ง");
        ctl.btnHeight = Btn(c1, "Btn_Height", 460, 310, 400, 110, "เลื่อนไม้วัดลงถึงศีรษะ");
        ctl.btnSaveAnthro = Btn(c1, "Btn_SaveAnthro", 40, 440, 400, 110, "บันทึกน้ำหนัก/ส่วนสูง");
        ctl.btnBackToChair = Btn(c1, "Btn_BackToChair", 460, 440, 400, 110, "ให้ผู้ป่วยกลับไปนั่ง");
        ctl.txtAnthroStatus = Status(c1, 40, 580, 820, 200);

        // ---------- 2 blood pressure panel (above the side table, facing the doctor chair)
        Bounds bpB = WB(bpMon);
        Vector3 p2 = new Vector3(bpB.center.x, floorY + 1.55f, bpB.center.z - 0.1f);
        var c2 = Panel(root, "Station2_BP_Panel", p2, Face(p2, doctorEye), 1000, 1000, "สถานีที่ 2 · วัดความดันโลหิต");
        ctl.txtBPLcd = Lcd(c2, 40, 110, 920, 190, "--- / ---");
        Txt(c2.transform, "CuffLabel", 40, 315, 920, 50, "เลือกขนาดผ้าพันแขน", 34, Sub, TextAlignmentOptions.Left);
        ctl.btnCuffS = Btn(c2, "Btn_CuffS", 40, 370, 215, 95, "S เด็ก");
        ctl.btnCuffM = Btn(c2, "Btn_CuffM", 275, 370, 215, 95, "M ผู้ใหญ่");
        ctl.btnCuffL = Btn(c2, "Btn_CuffL", 510, 370, 215, 95, "L แขนใหญ่");
        ctl.btnCuffXL = Btn(c2, "Btn_CuffXL", 745, 370, 215, 95, "XL");
        ctl.btnRest = Btn(c2, "Btn_Rest", 40, 485, 450, 95, "ให้นั่งพัก 5 นาที");
        ctl.btnPosition = Btn(c2, "Btn_Position", 510, 485, 450, 95, "จัดท่านั่ง / แขนระดับหัวใจ");
        ctl.btnWrap = Btn(c2, "Btn_Wrap", 40, 595, 450, 95, "พันผ้าที่ต้นแขน");
        ctl.btnStartBP = Btn(c2, "Btn_StartBP", 510, 595, 450, 95, "เริ่มวัด (Start)");
        ctl.btnSaveBP = Btn(c2, "Btn_SaveBP", 40, 705, 450, 95, "บันทึกค่าเฉลี่ย");
        var back2 = Btn(c2, "Btn_BackToChair2", 510, 705, 450, 95, "ให้ผู้ป่วยกลับมานั่งเก้าอี้");
        ctl.txtBPStatus = Status(c2, 40, 820, 920, 150);

        // ---------- 3 blood draw panel (at the foot end of the exam bed where the patient sits, facing the room)
        Vector3 bedViewer = new Vector3(bb.min.x - 0.9f, floorY + 1.55f, bb.center.z + 0.15f);
        Vector3 p3 = new Vector3(bb.min.x - 0.25f, floorY + 1.6f, bb.min.z + 0.05f);   // in front of the IV pole
        var c3 = Panel(root, "Station3_Blood_Panel", p3, Face(p3, bedViewer), 1000, 1060, "สถานีที่ 3 · เจาะเลือด");
        ctl.btnGoBed = Btn(c3, "Btn_GoBed", 40, 110, 450, 95, "เชิญผู้ป่วยนั่งเตียงตรวจ");
        var back3 = Btn(c3, "Btn_BackToChair3", 510, 110, 450, 95, "ให้ผู้ป่วยกลับไปนั่ง");
        ctl.btnGloves = Btn(c3, "Btn_Gloves", 40, 220, 290, 95, "สวมถุงมือ");
        ctl.btnTourniquet = Btn(c3, "Btn_Tourniquet", 355, 220, 290, 95, "รัดสายรัด");
        ctl.btnAlcohol = Btn(c3, "Btn_Alcohol", 670, 220, 290, 95, "เช็ดแอลกอฮอล์");
        ctl.btnDraw = Btn(c3, "Btn_Draw", 40, 330, 290, 95, "เจาะเลือด");
        ctl.btnRelease = Btn(c3, "Btn_Release", 355, 330, 290, 95, "คลายสายรัด/กดสำลี");
        ctl.btnDispose = Btn(c3, "Btn_Dispose", 670, 330, 290, 95, "ทิ้งเข็ม (ของมีคม)");
        Txt(c3.transform, "LabelTitle", 40, 440, 920, 50, "ติดฉลากหลอดเลือด — เลือกฉลากของผู้ป่วยรายนี้", 32, Sub, TextAlignmentOptions.Left);
        for (int i = 0; i < 3; i++)
        {
            ctl.btnLabels[i] = MakeButton(c3.transform, "Btn_Label" + i, 40 + i * 315, 495, 290, 120, Hex("FFFFFF"), Glow, out _);
            ctl.txtLabels[i] = Txt(ctl.btnLabels[i].transform, "Label", 0, 0, 290, 120, "-", 34, Ink, TextAlignmentOptions.Center);
        }
        ctl.txtBloodStatus = Status(c3, 40, 640, 920, 380);
        ctl.btnBackToChairOther = new[] { back2, back3 };

        // ---------- 4 analyzer panel
        Vector3 p4 = new Vector3(anB.max.x + 0.08f, floorY + 1.62f, anB.center.z);
        var c4 = Panel(root, "Station4_Analyzer_Panel", p4, Quaternion.LookRotation(Vector3.right), 800, 1000, "สถานีที่ 4 · เครื่องวิเคราะห์เลือด");
        ctl.txtAnalyzerLcd = Lcd(c4, 40, 110, 720, 330, "พร้อม");
        ctl.btnLoadTube = Btn(c4, "Btn_LoadTube", 40, 460, 720, 95, "ใส่หลอดเลือดเข้าเครื่อง");
        ctl.btnTestGlucose = Btn(c4, "Btn_TestGlucose", 40, 570, 350, 95, "FBS + HbA1c");
        ctl.btnTestLipid = Btn(c4, "Btn_TestLipid", 410, 570, 350, 95, "Lipid profile");
        ctl.btnRunTest = Btn(c4, "Btn_RunTest", 40, 680, 720, 95, "เริ่มวิเคราะห์");
        ctl.txtAnalyzerStatus = Status(c4, 40, 795, 720, 180);

        // ---------- 5 EMR panel above the tablet
        Bounds tb = WB(tablet);
        Vector3 p5 = new Vector3(tb.center.x, tb.max.y + 0.42f, tb.center.z + 0.2f);
        var c5 = Panel(root, "Station5_EMR_Panel", p5, Face(p5, doctorEye), 800, 520, "แท็บเล็ต EMR · ผลตรวจร่างกาย");
        ctl.txtEMR = Txt(c5.transform, "EMR", 40, 105, 720, 400, "", 32, Ink, TextAlignmentOptions.TopLeft);
        ctl.txtEMR.enableAutoSizing = true; ctl.txtEMR.fontSizeMax = 34; ctl.txtEMR.fontSizeMin = 20;

        log.AppendLine($"- panels: P1 {p1}, P2 {p2}, P3 {p3}, P4 {p4}, P5 {p5}");

        // ---------- preview: fill texts with HT05 / DL06 examples and take pictures
        Shots(ctl, rig ? rig.gameObject : null, p1, p2, p3, p4, p5, c1, c2, c3, c4, c5, doctorEye);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Write();
    }

    static void Shots(ExamStationsController ctl, GameObject rig, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 p5,
                      Canvas c1, Canvas c2, Canvas c3, Canvas c4, Canvas c5, Vector3 doctorEye)
    {
        var v = PatientVitals.From(PatientRecordDatabase.FindByCode("HT05"));
        var d = PatientVitals.From(PatientRecordDatabase.FindByCode("DL06"));
        var p = PatientVitals.From(PatientRecordDatabase.FindByCode("P03"));
        log.AppendLine($"- vitals HT05: {v.HeightCm}cm {v.WeightKg}kg BMI {v.BMI} BP {v.Sys}/{v.Dia} cuff {v.CorrectCuff} blood '{v.BloodTest}'");
        log.AppendLine($"- vitals DL06: lipid {d.HasLipid} TC {d.TC} LDL {d.LDL} {d.LdlNote} HDL {d.HDL} TG {d.TG} nonHDL {d.NonHDL}; BP {d.HasBP}");
        log.AppendLine($"- vitals P03: FBS {p.FBS} HbA1c {p.HbA1c} BP {p.Sys}/{p.Dia} child {p.IsChild} cuff {p.CorrectCuff}");
        int bad = 0;
        foreach (var r in PatientRecordDatabase.AllPatients)
        {
            var x = PatientVitals.From(r);
            bool ok = x.HeightCm > 0 && x.WeightKg > 0 && (x.Code.StartsWith("DL") ? x.HasLipid : x.HasBP) && (!x.Code.StartsWith("P") || x.HasGlucose);
            if (!ok) { bad++; log.AppendLine($"  - PARSE PROBLEM {x.Code}"); }
        }
        log.AppendLine($"- parsed all {PatientRecordDatabase.AllPatients.Count()} patients, problems {bad}");

        ctl.txtScaleLcd.text = $"<b>{v.WeightKg:0.0}</b> kg   |   <b>{v.HeightCm:0}</b> cm";
        ctl.txtAnthroStatus.text = "ตัวอย่าง: อ่านส่วนสูงแล้ว กด \"บันทึกน้ำหนัก/ส่วนสูง\"";
        var r1 = v.Reading(1);
        ctl.txtBPLcd.text = $"<size=55%>SYS</size> <b>{r1.x}</b>   <size=55%>DIA</size> <b>{r1.y}</b>  <size=50%>mmHg</size>\n<size=50%>ครั้งที่ 1</size>";
        ctl.txtBPStatus.text = "ได้ค่าครั้งที่ 1 แล้ว — เว้น 1-2 นาทีแล้ววัดซ้ำครั้งที่ 2";
        for (int i = 0; i < 3; i++) ctl.txtLabels[i].text = $"<b>{new[] { "HT05", "DL02", "P07" }[i]}</b>\n<size=70%>ชื่อผู้ป่วย</size>";
        ctl.txtBloodStatus.text = "<color=#2E9E5B><b>OK</b></color> เจาะเลือดใส่หลอด\n<size=85%>ขั้นต่อไป: คลายสายรัด กดสำลีห้ามเลือด</size>";
        ctl.txtAnalyzerLcd.text = $"<size=60%>{d.BloodResultText()}</size>";
        ctl.txtAnalyzerStatus.text = "ได้ผลตรวจแล้ว — ส่งเข้าแท็บเล็ต EMR แล้ว";
        ctl.txtEMR.text = $"<b>EMR · HT05</b>  {PatientRecordDatabase.FindByCode("HT05").FullName}\n<size=80%>ต้องตรวจ: ชั่งน้ำหนัก/ส่วนสูง, ความดัน 2 ครั้ง</size>\nน้ำหนัก {v.WeightKg} kg\nส่วนสูง {v.HeightCm} cm\nBMI {v.BMI:0.0} ({v.BmiText(v.BMI)})\nBP เฉลี่ย {v.Sys}/{v.Dia} mmHg";

        Cap("exam_1_weight_height.png", p1 - c1.transform.forward * 1.25f, p1, 60, rig);
        Cap("exam_2_bp.png", p2 - c2.transform.forward * 1.3f, p2, 60, rig);
        Cap("exam_3_blood.png", p3 - c3.transform.forward * 1.35f, p3, 60, rig);
        Cap("exam_4_analyzer.png", p4 - c4.transform.forward * 1.3f, p4, 60, rig);
        Cap("exam_5_emr.png", doctorEye, p5, 50, rig);
        Vector3 roomEye = new Vector3(-0.3f, p1.y + 0.1f, 5.4f);
        Cap("exam_0_room.png", roomEye, new Vector3(1.6f, p1.y - 0.5f, 7.6f), 80, rig);

        // reset the preview texts
        ctl.txtScaleLcd.text = "0.0 kg"; ctl.txtAnthroStatus.text = ""; ctl.txtBPLcd.text = "--- / ---"; ctl.txtBPStatus.text = "";
        for (int i = 0; i < 3; i++) ctl.txtLabels[i].text = "-";
        ctl.txtBloodStatus.text = ""; ctl.txtAnalyzerLcd.text = "พร้อม"; ctl.txtAnalyzerStatus.text = ""; ctl.txtEMR.text = "";
    }

    // ======================================================================= helpers
    static void Write() { File.WriteAllText(Path.Combine(OutDir, "exam_build.md"), log.ToString()); Debug.Log("[ExamBuilder]\n" + log); }

    static Bounds WB(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>(true);
        var b = rs.Length > 0 ? rs[0].bounds : new Bounds(t.position, Vector3.zero);
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    static Transform Spot(Transform parent, string name, Vector3 pos, Vector3 forward)
    {
        var t = new GameObject(name).transform; t.SetParent(parent, false);
        t.SetPositionAndRotation(pos, Quaternion.LookRotation(forward, Vector3.up));
        return t;
    }

    static Quaternion Face(Vector3 panel, Vector3 eye) { var d = panel - eye; d.y = 0; return Quaternion.LookRotation(d.normalized, Vector3.up); }

    static Transform Prim(PrimitiveType type, Transform parent, string name, Material m)
    {
        var g = GameObject.CreatePrimitive(type); g.name = name;
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        g.GetComponent<Renderer>().sharedMaterial = m;
        g.transform.localScale = new Vector3(0.1f, 0.07f, 0.1f);
        return g.transform;
    }

    static Material Mat(string name, Color c)
    {
        if (!AssetDatabase.IsValidFolder(MatDir)) AssetDatabase.CreateFolder("Assets/_Scenes/Scene_04_PhysicalExam", "ExamUI");
        string path = MatDir + "/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m, path); }
        m.color = c; m.SetFloat("_Glossiness", 0.35f);
        EditorUtility.SetDirty(m);
        return m;
    }

    static GameObject Child(string name) { var t = Find(name); return t ? t.gameObject : null; }

    static Canvas Panel(Transform parent, string name, Vector3 pos, Quaternion rot, float w, float h, string title)
    {
        var cv = WorldCanvas(name, parent, pos, rot, w, h);
        Img(cv.transform, "Bg", 0, 0, w, h, Paper);
        var head = Img(cv.transform, "Header", 0, 0, w, 88, Blue);
        Txt(head.transform, "Title", 36, 10, w - 72, 70, "<b>" + title + "</b>", 40, Color.white, TextAlignmentOptions.Left);
        return cv;
    }

    static TextMeshProUGUI Lcd(Canvas c, float x, float y, float w, float h, string text)
    {
        var bg = Img(c.transform, "LCD", x, y, w, h, LcdBg);
        var t = Txt(bg.transform, "Text", 20, 10, w - 40, h - 20, text, 72, LcdInk, TextAlignmentOptions.Center);
        t.enableAutoSizing = true; t.fontSizeMax = 76; t.fontSizeMin = 24;
        return t;
    }

    static TextMeshProUGUI Status(Canvas c, float x, float y, float w, float h)
    {
        var t = Txt(c.transform, "Status", x, y, w, h, "", 32, Ink, TextAlignmentOptions.TopLeft);
        t.enableAutoSizing = true; t.fontSizeMax = 34; t.fontSizeMin = 22;
        return t;
    }

    static Button Btn(Canvas c, string name, float x, float y, float w, float h, string label)
    {
        var b = MakeButton(c.transform, name, x, y, w, h, Blue, Glow, out _);
        var t = Txt(b.transform, "Label", 10, 0, w - 20, h, label, 34, Color.white, TextAlignmentOptions.Center);
        t.enableAutoSizing = true; t.fontSizeMax = 34; t.fontSizeMin = 22;
        return b;
    }

    static Button MakeButton(Transform parent, string name, float x, float y, float w, float h, Color body, Color glow, out Image img)
    {
        var halo = Img(parent, "Glow_" + name, x - 14, y - 14, w + 28, h + 28, glow); halo.sprite = sHalo; halo.type = Image.Type.Sliced;
        halo.pixelsPerUnitMultiplier = 1.4f;
        img = Img(parent, name, x, y, w, h, body);
        img.raycastTarget = true;
        var b = img.gameObject.AddComponent<Button>();
        b.colors = new ColorBlock { normalColor = Color.white, highlightedColor = Color.white, pressedColor = new Color(0.85f, 0.85f, 0.85f), selectedColor = Color.white, disabledColor = Color.white, colorMultiplier = 1, fadeDuration = 0.08f };
        var poke = new GameObject("PokeCollider", typeof(RectTransform)).transform as RectTransform;
        poke.SetParent(img.transform, false); poke.anchorMin = poke.anchorMax = new Vector2(0.5f, 0.5f); poke.sizeDelta = new Vector2(w, h);
        var bc = poke.gameObject.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(w, h, 40); bc.center = new Vector3(0, 0, -10);
        var u = poke.gameObject.AddComponent<UIButtonCollider>(); u.CanBeHeldDown = false;
        var vp = img.gameObject.AddComponent<VRPokeButton>(); vp.glow = halo; vp.glowColor = new Color(glow.r, glow.g, glow.b, 1f);
        return b;
    }

    static void Cap(string file, Vector3 eye, Vector3 target, float fov, GameObject rig)
    {
        ClaudeSceneCapture.Capture(Path.Combine(OutDir, file), eye, Quaternion.LookRotation(target - eye), fov, rig);
    }

    static Canvas WorldCanvas(string name, Transform parent, Vector3 pos, Quaternion rot, float w, float h)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        if (parent) go.transform.SetParent(parent, false);
        var cv = go.AddComponent<Canvas>(); cv.renderMode = RenderMode.WorldSpace;
        go.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 10;
        go.AddComponent<GraphicRaycaster>();
        go.AddComponent<VRCanvas>();
        var rt = (RectTransform)go.transform; rt.sizeDelta = new Vector2(w, h);
        rt.SetPositionAndRotation(pos, rot); rt.localScale = Vector3.one * S;
        return cv;
    }

    static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
    {
        var g = new GameObject(name, typeof(RectTransform)); g.layer = LayerMask.NameToLayer("UI");
        g.transform.SetParent(parent, false);
        var rt = (RectTransform)g.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y); rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    static Image Img(Transform parent, string name, float x, float y, float w, float h, Color col)
    {
        var img = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
        img.sprite = sRound; img.type = Image.Type.Sliced; img.color = col; img.raycastTarget = false;
        return img;
    }

    static TextMeshProUGUI Txt(Transform parent, string name, float x, float y, float w, float h, string text, float size, Color col, TextAlignmentOptions align)
    {
        var t = Rect(parent, name, x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font; t.text = text; t.fontSize = size; t.color = col; t.alignment = align; t.raycastTarget = false;
        t.textWrappingMode = TextWrappingModes.Normal; t.richText = true; t.overflowMode = TextOverflowModes.Overflow;
        t.gameObject.AddComponent<ThaiTextNurse>();
        return t;
    }

    static Transform Find(string name)
    {
        foreach (var r in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (r.name == name) return r.transform;
            var t = r.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == name);
            if (t != null) return t;
        }
        return null;
    }

    static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }
}
