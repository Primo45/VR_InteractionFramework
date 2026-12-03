// Scene 04: hands-on instruments + progressive UI + analysis tablet (run after "Exam: build instruments" and "Exam: polish").
//  - folder banner "ซักประวัติเสร็จสิ้นแล้ว"; station panels are shown one at a time by ExamStationsController
//  - scale: ON/ZERO control box with a real button; stadiometer: grab the head plate handle and pull it down
//  - BP: the 4 cuffs on the monitor become grabbable (wrap = bring to the left upper arm), START button on the monitor
//  - blood: wipe guide on the arm, tube grabbable into the analyzer, waste-bin target, "บันทึกผลตรวจเลือด" button
//  - analysis tablet (history + all results) in front of the player
// Menu: Tools > Claude Look > Exam: hands-on instruments + analysis tablet (Scene 04)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BNG;
using PhEngine.ThaiTextCare;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

public static class ClaudeExamInteractive
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    const string Scene05 = "Assets/_Scenes/Scene_05_SelectPingPong.unity";
    const string UiDir = "Assets/_Scenes/Scene05_Look/AnswerFlowUI";
    const string MatDir = "Assets/_Scenes/Scene_04_PhysicalExam/ExamUI";
    const string RingSprite = "Assets/ResultTablet/Textures/UI_Ring.png";
    const string FontPath = "Packages/com.phengine.thaitextcare/Examples/Fonts/Mitr-Regular SDF.asset";

    static TMP_FontAsset font; static Sprite sRound, sHalo, sArrow, sRing;
    static readonly StringBuilder log = new StringBuilder();
    static int grabLayer; static bool haveRef;
    static string OutDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
    static readonly Color Ink = Hex("1F2733"), Sub = Hex("6B7685"), Blue = Hex("2F7DE1"), Glow = Hex("9CCBFF"), Paper = Hex("FBF6EA");

    [MenuItem("Tools/Claude Look/Exam: hands-on instruments + analysis tablet (Scene 04)")]
    public static void Run()
    {
        log.Clear(); log.AppendLine("# Exam hands-on + analysis\n");
        Directory.CreateDirectory(OutDir);
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EditorSceneManager.OpenScene(Scene05, OpenSceneMode.Single);
        var refGrab = Object.FindObjectsByType<PingPongBallItem>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                            .Select(b => b.GetComponent<Grabbable>()).FirstOrDefault(g => g != null);
        grabLayer = refGrab ? refGrab.gameObject.layer : 0;
        haveRef = refGrab && ComponentUtility.CopyComponent(refGrab);

        var scene = EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        sRound = AssetDatabase.LoadAssetAtPath<Sprite>(UiDir + "/af_round.png");
        sHalo = AssetDatabase.LoadAssetAtPath<Sprite>(UiDir + "/af_neon_halo.png");
        sArrow = AssetDatabase.LoadAssetAtPath<Sprite>(UiDir + "/af_arrow.png");
        sRing = AssetDatabase.LoadAssetAtPath<Sprite>(RingSprite);
        var ctl = Object.FindFirstObjectByType<ExamStationsController>();
        var spawner = Object.FindFirstObjectByType<CasePatientSpawner>();
        if (!ctl || !spawner) { log.AppendLine("- run 'Exam: build instruments' first"); Write(); return; }
        var root = ctl.transform;
        float floorY = spawner.transform.position.y;
        var doc = Find("Chair_Doctor");
        Vector3 doctorEye = doc ? doc.position : new Vector3(-2.57f, floorY, 5.91f); doctorEye.y = floorY + 1.55f;
        foreach (var n in new[] { "Scale_ControlBox", "BP_StartButton", "StartLabel", "HeadPlate_Handle", "WastePoint", "WipeGuide", "CaseAnalysis", "Anchor_Anthro", "Anchor_Blood" })
        { var o = Find(n); if (o) Object.DestroyImmediate(o.gameObject); }

        // ---------- banner
        var banner = Find("HistoryReadyBanner");
        if (banner)
        {
            var title = banner.GetComponentsInChildren<TextMeshProUGUI>(true).FirstOrDefault(t => t.name == "Title");
            if (title) { title.text = "<b>ซักประวัติเสร็จสิ้นแล้ว</b>"; EditorUtility.SetDirty(title); }
        }
        var hp = Object.FindFirstObjectByType<HistoryTakingPanel>(FindObjectsInactive.Include);
        if (hp) { hp.bannerSeconds = 4f; EditorUtility.SetDirty(hp); }

        // ---------- panels + anchors
        ctl.panelAnthro = Obj("Station1_Panel"); ctl.panelBP = Obj("Station2_BP_Panel"); ctl.panelBlood = Obj("Station3_Blood_Panel");
        ctl.panelAnalyzer = Obj("Station4_Analyzer_Panel"); ctl.panelEMR = Obj("Station5_EMR_Panel");
        var scale = Find("Digital_Scale"); var stadio = Find("Stadiometer"); var bp = Find("BP_Monitor_Cuffs");
        var set = Find("Blood_Collection_Set"); var analyzer = Find("Blood_Analyzer"); var bin = Find("Medical_Waste_Bin");
        Bounds sb = WB(scale), stb = WB(stadio), bpb = WB(bp), anb = WB(analyzer);
        ctl.anchorAnthro = Point(root, "Anchor_Anthro", (sb.center + stb.center) / 2f);
        ctl.anchorBP = bp;
        ctl.anchorBlood = Point(root, "Anchor_Blood", Vector3.Lerp(ctl.bedSeat.position, WB(set).center, 0.5f));
        ctl.anchorAnalyzer = analyzer;
        ctl.stationRadius = 1.6f;
        log.AppendLine($"- panels {(ctl.panelAnthro ? 1 : 0) + (ctl.panelBP ? 1 : 0) + (ctl.panelBlood ? 1 : 0) + (ctl.panelAnalyzer ? 1 : 0)}/4, anchors set");

        // ---------- 1 scale: ON/ZERO control box at hand height beside the scale
        Vector3 room = new Vector3(doctorEye.x, 0, doctorEye.z) - new Vector3(sb.center.x, 0, sb.center.z); room.Normalize();
        Vector3 side = Vector3.Cross(Vector3.up, room);
        Vector3 boxPos = new Vector3(sb.center.x, floorY + 1.0f, sb.center.z) + room * 0.05f - side * (sb.extents.x + 0.2f);
        var box = Prim(PrimitiveType.Cube, root, "Scale_ControlBox", Mat("ScaleBox", Hex("DDE3EA")));
        box.localScale = new Vector3(0.18f, 0.11f, 0.06f);
        box.SetPositionAndRotation(boxPos, Quaternion.LookRotation(-room));
        var pole = Prim(PrimitiveType.Cylinder, root, "Scale_ControlPole", Mat("ScalePole", Hex("9AA3AD")));
        pole.SetParent(box, true);
        pole.position = new Vector3(boxPos.x, floorY + 0.47f, boxPos.z); pole.localScale = new Vector3(0.12f, 4.2f, 0.25f);
        MakeButton3D(box, "ZeroButton", boxPos + room * 0.032f, room, Hex("2E9E5B"), "scale_zero", "ON / ZERO");
        log.AppendLine($"- scale control box with ON/ZERO at {boxPos}");

        // ---------- 2 stadiometer: grabbable handle that drags the head plate
        var plate = ctl.headPlate;
        if (plate)
        {
            var hs = Get<HeightSlider>(plate.gameObject);
            hs.topY = ctl.headPlateTopY;
            var handle = Prim(PrimitiveType.Cylinder, root, "HeadPlate_Handle", Mat("PlateHandle", Hex("F2A33A")));
            handle.localScale = new Vector3(0.05f, 0.03f, 0.05f);
            handle.position = plate.position + Vector3.up * 0.02f;
            MakeGrabbable(handle.gameObject, new Vector3(0.12f, 0.08f, 0.12f), null);
            hs.handle = handle.GetComponent<Grabbable>();
            ctl.heightSlider = hs;
            EditorUtility.SetDirty(hs);
            Label(handle, "ดึงไม้วัดลง", 0.08f);
            log.AppendLine($"- head plate slider: top {hs.topY:F2}, handle grabbable");
        }

        // ---------- 3 BP: cuffs on the monitor become grabbable tools + START button
        // the monitor + cuffs are a prefab instance: unpack it so the cuffs can be regrouped as hand tools
        if (PrefabUtility.IsPartOfPrefabInstance(bp))
        {
            var pr = PrefabUtility.GetOutermostPrefabInstanceRoot(bp);
            PrefabUtility.UnpackPrefabInstance(pr, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            log.AppendLine($"- unpacked prefab instance {pr.name}");
        }
        foreach (var empty in bp.Cast<Transform>().Where(t => t.name.StartsWith("Tool_Cuff_")).ToList())
        {
            foreach (Transform c in empty.Cast<Transform>().ToList()) { if (c.name == "NameTag") Object.DestroyImmediate(c.gameObject); else c.SetParent(bp, true); }
            Object.DestroyImmediate(empty.gameObject);
        }
        var cuffs = new List<BloodTool>();
        foreach (var size in new[] { "S", "M", "L", "XL" })
        {
            var old = Find("Tool_Cuff_" + size);
            if (old) { foreach (Transform c in old.Cast<Transform>().ToList()) { if (c.name == "NameTag") Object.DestroyImmediate(c.gameObject); else c.SetParent(bp, true); } Object.DestroyImmediate(old.gameObject); }
            var parts = bp.Cast<Transform>().Where(t => t.name == "Cuff_" + size || t.name.StartsWith("Cuff_" + size + "_")).ToList();
            if (parts.Count == 0) { log.AppendLine("  - cuff " + size + " missing"); continue; }
            var t0 = Group(bp, "Tool_Cuff_" + size, parts);
            var bt = MakeGrabbable(t0.gameObject, Vector3.zero, "cuff_" + size);
            cuffs.Add(bt);
            Label(t0, "ผ้าพันแขน " + size, 0.05f + cuffs.Count * 0.04f);
        }
        ctl.cuffTools = cuffs.ToArray();
        // START = the monitor's own Start key (front panel): a fingertip press runs the measurement
        var startKey = Find("BP_Btn_Start"); var body = Find("BP_Body"); var frontPanel = Find("BP_FrontPanel");
        if (startKey)
        {
            var old = startKey.GetComponent<TouchButton3D>(); if (old) Object.DestroyImmediate(old);
            Vector3 n = frontPanel && body ? frontPanel.position - body.position : Vector3.right; n.y = 0; n.Normalize();
            var tb = startKey.gameObject.AddComponent<TouchButton3D>();
            tb.action = "bp_start"; tb.radius = 0.035f;
            var lampT = Find("BP_LED"); tb.lamp = lampT ? lampT.GetComponent<Renderer>() : null;
            var lc = WorldCanvas("StartLabel", startKey, startKey.position + Vector3.up * 0.12f + n * 0.03f, Quaternion.LookRotation(-n), 300, 70, 0.00035f);
            var lbg = Img(lc.transform, "Bg", 0, 0, 300, 70, new Color(1f, 1f, 1f, 0.9f));
            Txt(lbg.transform, "T", 0, 0, 300, 70, "<b>START</b>", 44, Ink, TextAlignmentOptions.Center);
            var ga = lc.gameObject.AddComponent<GuideArrow>(); ga.faceCamera = true; ga.bob = 0f;
            log.AppendLine($"- START = BP_Btn_Start at {startKey.position}, front {n}");
        }
        Vector3 startPos = startKey ? startKey.position : bpb.center;
        Vector3 toDoc = frontPanel && body ? (frontPanel.position - body.position).normalized : Vector3.right;
        log.AppendLine($"- {cuffs.Count} cuffs grabbable, START button on the monitor");

        // ---------- 4 blood: waste point, tube tool, wipe guide
        var wb = WB(bin);
        ctl.wastePoint = Point(root, "WastePoint", new Vector3(wb.center.x, wb.max.y + 0.03f, wb.center.z));
        if (ctl.tubeVisual)
        {
            var tube = ctl.tubeVisual;
            foreach (var c in tube.GetComponents<Collider>()) Object.DestroyImmediate(c);
            foreach (var c in tube.GetComponents<BloodTool>()) Object.DestroyImmediate(c);
            foreach (var c in tube.GetComponents<GrabGlow>()) Object.DestroyImmediate(c);
            foreach (var c in tube.GetComponents<Grabbable>()) Object.DestroyImmediate(c);
            foreach (var c in tube.GetComponents<Rigidbody>()) Object.DestroyImmediate(c);
            ctl.tubeTool = MakeGrabbable(tube, new Vector3(0.05f, 0.12f, 0.05f), "tube", true);
        }
        // wipe guide: flat ring on the arm + arrows (clockwise) + progress
        {
            var wg = WorldCanvas("WipeGuide", root, Vector3.zero, Quaternion.identity, 300, 300, 0.0004f);
            var ring = Img(wg.transform, "Ring", 30, 30, 240, 240, new Color(1f, 1f, 1f, 0.55f)); ring.sprite = sRing; ring.type = Image.Type.Simple;
            var prog = Img(wg.transform, "Progress", 30, 30, 240, 240, new Color(0.2f, 0.85f, 0.45f, 0.95f));
            prog.sprite = sRing; prog.type = Image.Type.Filled; prog.fillMethod = Image.FillMethod.Radial360; prog.fillClockwise = true; prog.fillAmount = 0f;
            for (int i = 0; i < 4; i++)
            {
                float a = i * 90f;
                var ar = Img(wg.transform, "Arrow" + i, 120, 120, 60, 60, new Color(1f, 0.82f, 0.25f)); ar.sprite = sArrow; ar.type = Image.Type.Simple;
                var rt = ar.rectTransform; rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                float rad = a * Mathf.Deg2Rad;
                rt.anchoredPosition = new Vector2(Mathf.Cos(rad) * 125f, Mathf.Sin(rad) * 125f);
                rt.localRotation = Quaternion.Euler(0, 0, a + 180f);     // tangent, clockwise
            }
            var dot = Img(wg.transform, "Site", 138, 138, 24, 24, new Color(0.9f, 0.2f, 0.25f, 0.9f));
            var tip = Txt(wg.transform, "Hint", -150, -95, 600, 90, "<b>เช็ดวนเป็นวงกลม จากจุดเจาะออกด้านนอก</b>", 36, Color.white, TextAlignmentOptions.Center);
            tip.fontStyle = FontStyles.Bold; tip.outlineWidth = 0.25f; tip.outlineColor = new Color32(20, 30, 40, 255);
            ctl.wipeGuide = wg.gameObject; ctl.wipeProgress = prog;
            wg.gameObject.SetActive(false);
        }
        // blood panel instruction (no step order given away)
        var bloodPanel = ctl.panelBlood ? ctl.panelBlood.transform : null;
        var hint = bloodPanel ? bloodPanel.Find("HandToolsHint")?.GetComponent<TextMeshProUGUI>() : null;
        if (hint) hint.text = "<b>ใช้อุปกรณ์จริงบนถาด</b>\nหยิบอุปกรณ์ด้วยมือ แล้วปฏิบัติกับแขนผู้ป่วยตามขั้นตอนการเจาะเลือด\n<size=85%><color=#6B7685>ของที่ใช้แล้ว: เข็ม → ถังของมีคม (เหลือง) · สำลี/ถุงมือ → ถังขยะติดเชื้อ</color></size>";

        // ---------- 5 station panels: hide the skip buttons, add instructions / save blood
        HideBtn(ctl.btnCuffS); HideBtn(ctl.btnCuffM); HideBtn(ctl.btnCuffL); HideBtn(ctl.btnCuffXL);
        HideBtn(ctl.btnWrap); HideBtn(ctl.btnStartBP); HideBtn(ctl.btnLoadTube);
        var cuffLabel = ctl.panelBP ? ctl.panelBP.transform.Find("CuffLabel") : null; if (cuffLabel) cuffLabel.gameObject.SetActive(false);
        Relabel(ctl.btnStepOn, "เชิญผู้ป่วยขึ้นเครื่องชั่ง");
        Relabel(ctl.btnHeight, "เชิญผู้ป่วยยืนที่เสาวัดส่วนสูง");
        if (ctl.panelBP)
        {
            var old = ctl.panelBP.transform.Find("HandHint"); if (old) Object.DestroyImmediate(old.gameObject);
            Txt(ctl.panelBP.transform, "HandHint", 40, 315, 920, 150,
                "<b>หยิบผ้าพันแขนขนาดที่เหมาะสมจากเครื่องวัด</b> พันที่ต้นแขนซ้ายของผู้ป่วย\nแล้วกดปุ่ม <b>START</b> ที่ตัวเครื่อง", 32, Ink, TextAlignmentOptions.TopLeft).enableAutoSizing = true;
        }
        if (ctl.panelAnthro)
        {
            var old = ctl.panelAnthro.transform.Find("HandHint"); if (old) Object.DestroyImmediate(old.gameObject);
            var t = Txt(ctl.panelAnthro.transform, "HandHint", 40, 560, 820, 60, "<color=#6B7685>เครื่องชั่ง: กดปุ่ม ON/ZERO ที่กล่องข้างเครื่องก่อน · ส่วนสูง: ดึงไม้วัด (ปุ่มสีส้ม) ลงมาแตะศีรษะ</color>", 26, Ink, TextAlignmentOptions.TopLeft);
            t.enableAutoSizing = true; t.fontSizeMin = 18; t.fontSizeMax = 26;
            if (ctl.txtAnthroStatus) { var r = ctl.txtAnthroStatus.rectTransform; r.anchoredPosition = new Vector2(40, -625); r.sizeDelta = new Vector2(820, 170); }
        }
        if (ctl.panelAnalyzer && !ctl.btnSaveBlood)
        {
            var old = ctl.panelAnalyzer.transform.Find("Btn_SaveBlood"); if (old) Object.DestroyImmediate(old.gameObject);
            var oldG = ctl.panelAnalyzer.transform.Find("Glow_Btn_SaveBlood"); if (oldG) Object.DestroyImmediate(oldG.gameObject);
            ctl.btnSaveBlood = Btn(ctl.panelAnalyzer.GetComponent<Canvas>(), "Btn_SaveBlood", 40, 460, 720, 95, "บันทึกผลตรวจเลือด");
            var t = Txt(ctl.panelAnalyzer.transform, "HandHint", 40, 440, 720, 20, "", 20, Sub, TextAlignmentOptions.TopLeft);
        }
        // analyzer: choose test → run → save, top to bottom
        void MoveBtn(Button bt, float y)
        {
            if (!bt) return;
            var r = (RectTransform)bt.transform; r.anchoredPosition = new Vector2(r.anchoredPosition.x, -y);
            var g = bt.transform.parent.Find("Glow_" + bt.name) as RectTransform; if (g) g.anchoredPosition = new Vector2(g.anchoredPosition.x, -(y - 14));
        }
        MoveBtn(ctl.btnTestGlucose, 460); MoveBtn(ctl.btnTestLipid, 460); MoveBtn(ctl.btnRunTest, 570); MoveBtn(ctl.btnSaveBlood, 680);
        if (ctl.panelAnalyzer)
        {
            var hh = ctl.panelAnalyzer.transform.Find("TubeHint"); if (hh) Object.DestroyImmediate(hh.gameObject);
            var t = Txt(ctl.panelAnalyzer.transform, "TubeHint", 40, 880, 720, 60, "<color=#6B7685>นำหลอดเลือดที่ติดฉลากแล้วใส่ช่องของเครื่องด้วยมือ</color>", 26, Ink, TextAlignmentOptions.TopLeft);
            t.enableAutoSizing = true; t.fontSizeMin = 18; t.fontSizeMax = 26;
            if (ctl.txtAnalyzerStatus) { var r = ctl.txtAnalyzerStatus.rectTransform; r.anchoredPosition = new Vector2(40, -795); r.sizeDelta = new Vector2(720, 85); }
        }

        // ---------- 6 analysis tablet
        var ap = BuildAnalysis(root, doctorEye, floorY, ctl.nextPanel);
        ctl.analysisPanel = ap;

        EditorUtility.SetDirty(ctl);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // ---------- previews
        var rig = Find("XR Rig Advanced");
        Cap("hands_scale_box.png", boxPos + room * 0.7f + Vector3.up * 0.25f, boxPos, 50f, rig);
        Cap("hands_bp_start.png", startPos + toDoc * 0.7f + Vector3.up * 0.3f, startPos, 50f, rig);
        if (plate) Cap("hands_stadiometer.png", plate.position + new Vector3(-1.2f, -0.3f, -0.9f), plate.position + Vector3.down * 0.5f, 60f, rig);
        {   // analysis with sample data
            var rec = PatientRecordDatabase.FindByCode("HT05");
            PatientRecordDatabase.SelectPatient(rec);
            HistorySession.Begin("HT05");
            for (int t = 0; t < HistorySession.TopicCount; t++) { HistorySession.Ask(t, 0); HistorySession.Ask(t, 1); HistorySession.Save(t); }
            ExamSession.Begin("HT05");
            ExamSession.AnthroSaved = ExamSession.WeightMeasured = ExamSession.HeightMeasured = true;
            ExamSession.Cuff = "L"; ExamSession.Readings.Add(ExamSession.Vitals.Reading(1)); ExamSession.Readings.Add(ExamSession.Vitals.Reading(2)); ExamSession.BPSaved = true;
            ap.gameObject.SetActive(true); ap.Open(); Refresh(ap.transform);
            Vector3 front = ap.transform.position - ap.transform.forward * 1.25f;
            Cap("hands_analysis_intro.png", front, ap.transform.position, 60f, rig);
            ap.pageIntro.SetActive(false); ap.pageData.SetActive(true); ap.Fill(); Refresh(ap.transform);
            Cap("hands_analysis_data.png", front, ap.transform.position, 60f, rig);
            ap.pageIntro.SetActive(true); ap.pageData.SetActive(false); ap.gameObject.SetActive(false);
            HistorySession.Clear(); ExamSession.Clear();
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Write();
    }

    // ======================================================================= analysis tablet
    static CaseAnalysisPanel BuildAnalysis(Transform root, Vector3 doctorEye, float floorY, GameObject next)
    {
        const float W = 1700, H = 1000, S = 0.00068f;
        var spawner = Object.FindFirstObjectByType<CasePatientSpawner>();
        Vector3 seat = spawner && spawner.seatPoint ? spawner.seatPoint.position : doctorEye + Vector3.forward;
        Vector3 view = seat - doctorEye; view.y = 0; view.Normalize();
        Vector3 pos = doctorEye + view * 1.2f + Vector3.Cross(Vector3.up, view) * -0.55f; pos.y = floorY + 1.45f;
        var cv = WorldCanvas("CaseAnalysis", null, pos, Quaternion.LookRotation(pos - doctorEye), W, H, S);
        cv.gameObject.AddComponent<GraphicRaycaster>();
        cv.gameObject.AddComponent<VRCanvas>();
        var gf = cv.gameObject.AddComponent<GazeFollowPanel>(); gf.distance = 1.25f; gf.heightOffset = -0.1f; gf.clearAngle = 30f;
        var ap = cv.gameObject.AddComponent<CaseAnalysisPanel>();
        ap.nextPanel = next;
        Img(cv.transform, "Bg", 0, 0, W, H, Paper);
        var head = Img(cv.transform, "Header", 0, 0, W, 110, Blue);
        Txt(head.transform, "Title", 40, 10, W - 80, 90, "<b>วิเคราะห์ข้อมูลผู้ป่วย</b>", 52, Color.white, TextAlignmentOptions.Left);

        // page 1: instruction
        var p1 = Rect(cv.transform, "PageIntro", 0, 110, W, H - 110).gameObject;
        ap.txtIntroName = Txt(p1.transform, "Name", 80, 70, W - 160, 80, "", 46, Ink, TextAlignmentOptions.Center);
        Txt(p1.transform, "Msg", 120, 210, W - 240, 260, "<b>กรุณาวิเคราะห์ประวัติและผลการตรวจของผู้ป่วยก่อนดำเนินการประเมิน</b>\n<size=80%><color=#6B7685>ยืนอยู่กับที่ได้เลย ข้อมูลการซักประวัติและผลตรวจทั้งหมดจะแสดงบนแท็บเล็ตนี้</color></size>", 50, Ink, TextAlignmentOptions.Center);
        ap.btnStart = Btn(p1.transform, "Btn_StartAnalysis", W / 2 - 300, 560, 600, 140, "เริ่มวิเคราะห์");
        ap.pageIntro = p1;

        // page 2: everything, in categories
        var p2 = Rect(cv.transform, "PageData", 0, 110, W, H - 110).gameObject;
        ap.txtPatient = Txt(p2.transform, "Patient", 40, 14, W - 80, 64, "", 40, Ink, TextAlignmentOptions.Left);
        var lb = Img(p2.transform, "HistoryBox", 30, 90, 930, 680, Color.white);
        Txt(lb.transform, "Head", 24, 12, 880, 50, "<b>ประวัติการซักถาม 6 หัวข้อ (คำตอบของผู้ป่วย)</b>", 34, Blue, TextAlignmentOptions.Left);
        ap.txtHistory = Txt(lb.transform, "Text", 24, 68, 880, 600, "", 28, Ink, TextAlignmentOptions.TopLeft);
        ap.txtHistory.enableAutoSizing = true; ap.txtHistory.fontSizeMin = 16; ap.txtHistory.fontSizeMax = 28;
        var rb = Img(p2.transform, "ExamBox", 980, 90, 690, 680, Color.white);
        Txt(rb.transform, "Head", 24, 12, 640, 50, "<b>ผลการตรวจร่างกาย</b>", 34, Blue, TextAlignmentOptions.Left);
        ap.txtExam = Txt(rb.transform, "Text", 24, 68, 640, 600, "", 30, Ink, TextAlignmentOptions.TopLeft);
        ap.txtExam.enableAutoSizing = true; ap.txtExam.fontSizeMin = 18; ap.txtExam.fontSizeMax = 32;
        ap.btnGoAssess = Btn(p2.transform, "Btn_GoAssess", W - 680, 785, 650, 90, "ไปประเมินด้วยปิงปอง 7 สี  →");
        Txt(p2.transform, "Tip", 40, 795, 980, 70, "<color=#6B7685>พิจารณาความสัมพันธ์ระหว่างประวัติกับผลตรวจ แล้วจึงไปประเมิน</color>", 30, Ink, TextAlignmentOptions.Left);
        ap.pageData = p2;
        p2.SetActive(false);
        cv.gameObject.SetActive(false);
        log.AppendLine($"- analysis tablet {W * S:F2} x {H * S:F2} m, follows the gaze 1.25 m in front");
        return ap;
    }

    // ======================================================================= helpers
    static GameObject Obj(string n) { var t = Find(n); return t ? t.gameObject : null; }

    static Transform Point(Transform parent, string name, Vector3 pos)
    {
        var t = new GameObject(name).transform; t.SetParent(parent, false); t.position = pos; return t;
    }

    static Transform Group(Transform parent, string name, List<Transform> parts)
    {
        var rs = parts.SelectMany(p => p.GetComponentsInChildren<Renderer>(true)).ToList();
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        var g = new GameObject(name).transform; g.SetParent(parent, false);
        g.SetPositionAndRotation(b.center, Quaternion.identity);
        foreach (var p in parts) p.SetParent(g, true);
        return g;
    }

    /// <summary>Rigidbody (kinematic) + collider + VRIF Grabbable (+ BloodTool when tool != null) + glow.</summary>
    static BloodTool MakeGrabbable(GameObject go, Vector3 colliderSize, string tool, bool keepMesh = false)
    {
        foreach (var t in go.GetComponentsInChildren<Transform>(true)) { GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0); t.gameObject.layer = grabLayer; }
        foreach (var r in go.GetComponentsInChildren<MeshRenderer>(true)) { r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.BlendProbes; r.receiveGI = ReceiveGI.LightProbes; }
        foreach (var c in go.GetComponents<Collider>()) Object.DestroyImmediate(c);
        var bc = go.AddComponent<BoxCollider>();
        if (colliderSize == Vector3.zero)
        {
            var rs = go.GetComponentsInChildren<Renderer>(true).Where(r => r.GetComponentInParent<Canvas>(true) == null).ToArray();
            log.AppendLine($"  - {go.name}: {rs.Length} renderers, {go.transform.childCount} children");
            var b = rs.Length > 0 ? rs[0].bounds : new Bounds(go.transform.position, Vector3.one * 0.06f); foreach (var r in rs) b.Encapsulate(r.bounds);
            bc.center = go.transform.InverseTransformPoint(b.center);
            bc.size = Vector3.Max(go.transform.InverseTransformVector(b.size).Abs(), Vector3.one * 0.05f);
        }
        else { bc.center = Vector3.zero; bc.size = new Vector3(colliderSize.x / Mathf.Max(1e-4f, go.transform.lossyScale.x), colliderSize.y / Mathf.Max(1e-4f, go.transform.lossyScale.y), colliderSize.z / Mathf.Max(1e-4f, go.transform.lossyScale.z)); }
        var rb = Get<Rigidbody>(go);
        rb.isKinematic = true; rb.useGravity = false; rb.mass = 0.1f; rb.interpolation = RigidbodyInterpolation.Interpolate;
        if (haveRef && !go.GetComponent<Grabbable>()) ComponentUtility.PasteComponentAsNew(go);
        var g = Get<Grabbable>(go);
        g.ForceDisableKinematicOnDrop = false; g.CanBeSnappedToSnapZone = false; g.RemoteGrabbable = true;
        if (!go.GetComponent<GrabGlow>()) go.AddComponent<GrabGlow>();
        BloodTool bt = null;
        if (tool != null) { bt = Get<BloodTool>(go); bt.tool = tool; }
        return bt;
    }

    static T Get<T>(GameObject go) where T : Component { var c = go.GetComponent<T>(); return c ? c : go.AddComponent<T>(); }

    static Vector3 Abs(this Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

    static void MakeButton3D(Transform parent, string name, Vector3 pos, Vector3 facing, Color col, string action, string label)
    {
        var b = new GameObject(name).transform; b.SetParent(parent, true);
        b.SetPositionAndRotation(pos, Quaternion.LookRotation(facing));
        var capT = Prim(PrimitiveType.Cylinder, b, "Cap", Mat("Btn_" + action, col));
        capT.localScale = new Vector3(0.032f, 0.008f, 0.032f);
        capT.localRotation = Quaternion.Euler(90, 0, 0);
        capT.localPosition = Vector3.zero;
        var lampT = Prim(PrimitiveType.Sphere, b, "Lamp", Mat("Lamp_" + action, new Color(0.2f, 0.25f, 0.2f)));
        lampT.localScale = Vector3.one * 0.01f; lampT.localPosition = new Vector3(0.03f, 0.0f, 0f);
        var tb = b.gameObject.AddComponent<TouchButton3D>();
        tb.action = action; tb.cap = capT; tb.lamp = lampT.GetComponent<Renderer>(); tb.radius = 0.035f;
        var lc = WorldCanvas("Label", b, pos + Vector3.up * 0.05f, Quaternion.LookRotation(-facing.y > 0.5f ? Vector3.forward : -facing), 300, 70, 0.00035f);
        var lbg = Img(lc.transform, "Bg", 0, 0, 300, 70, new Color(1f, 1f, 1f, 0.9f));
        Txt(lbg.transform, "T", 0, 0, 300, 70, "<b>" + label + "</b>", 44, Ink, TextAlignmentOptions.Center);
        var ga = lc.gameObject.AddComponent<GuideArrow>(); ga.faceCamera = true; ga.bob = 0f;
    }

    static void Label(Transform t, string text, float above)
    {
        var old = t.Find("NameTag"); if (old) Object.DestroyImmediate(old.gameObject);
        var rs = t.GetComponentsInChildren<Renderer>(true);
        var b = rs.Length > 0 ? rs[0].bounds : new Bounds(t.position, Vector3.zero); foreach (var r in rs) b.Encapsulate(r.bounds);
        var tag = WorldCanvas("NameTag", t, b.center + Vector3.up * (b.extents.y + above), Quaternion.identity, 360, 70, 0.0004f);
        var bg = Img(tag.transform, "Bg", 0, 0, 360, 70, new Color(1f, 1f, 1f, 0.92f));
        Txt(bg.transform, "Text", 6, 0, 348, 70, "<b>" + text + "</b>", 34, Ink, TextAlignmentOptions.Center).enableAutoSizing = true;
        var ga = tag.gameObject.AddComponent<GuideArrow>(); ga.faceCamera = true; ga.bob = 0f;
    }

    static void HideBtn(Button b)
    {
        if (!b) return;
        b.gameObject.SetActive(false);
        var g = b.transform.parent ? b.transform.parent.Find("Glow_" + b.name) : null; if (g) g.gameObject.SetActive(false);
    }

    static void Relabel(Button b, string text)
    {
        if (!b) return;
        var t = b.GetComponentInChildren<TextMeshProUGUI>(true); if (t) { t.text = text; EditorUtility.SetDirty(t); }
    }

    static Button Btn(Canvas c, string name, float x, float y, float w, float h, string label) => Btn(c.transform, name, x, y, w, h, label);

    static Button Btn(Transform parent, string name, float x, float y, float w, float h, string label)
    {
        var halo = Img(parent, "Glow_" + name, x - 14, y - 14, w + 28, h + 28, Glow); halo.sprite = sHalo; halo.type = Image.Type.Sliced; halo.pixelsPerUnitMultiplier = 1.4f;
        var img = Img(parent, name, x, y, w, h, Blue);
        img.raycastTarget = true;
        var b = img.gameObject.AddComponent<Button>();
        b.colors = new ColorBlock { normalColor = Color.white, highlightedColor = Color.white, pressedColor = new Color(0.85f, 0.85f, 0.85f), selectedColor = Color.white, disabledColor = Color.white, colorMultiplier = 1, fadeDuration = 0.08f };
        var poke = new GameObject("PokeCollider", typeof(RectTransform)).transform as RectTransform;
        poke.SetParent(img.transform, false); poke.anchorMin = poke.anchorMax = new Vector2(0.5f, 0.5f); poke.sizeDelta = new Vector2(w, h);
        var bc = poke.gameObject.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(w, h, 40); bc.center = new Vector3(0, 0, -10);
        var u = poke.gameObject.AddComponent<UIButtonCollider>(); u.CanBeHeldDown = false;
        var vp = img.gameObject.AddComponent<VRPokeButton>(); vp.glow = halo; vp.glowColor = new Color(Glow.r, Glow.g, Glow.b, 1f);
        var t = Txt(b.transform, "Label", 10, 0, w - 20, h, "<b>" + label + "</b>", 40, Color.white, TextAlignmentOptions.Center);
        t.enableAutoSizing = true; t.fontSizeMax = 44; t.fontSizeMin = 22;
        return b;
    }

    static Bounds WB(Transform t)
    {
        if (!t) return new Bounds();
        var rs = t.GetComponentsInChildren<Renderer>(true);
        var b = rs.Length > 0 ? rs[0].bounds : new Bounds(t.position, Vector3.zero);
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    static Transform Prim(PrimitiveType type, Transform parent, string name, Material m)
    {
        var g = GameObject.CreatePrimitive(type); g.name = name;
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        g.GetComponent<Renderer>().sharedMaterial = m;
        return g.transform;
    }

    static Material Mat(string name, Color c)
    {
        if (!AssetDatabase.IsValidFolder(MatDir)) AssetDatabase.CreateFolder("Assets/_Scenes/Scene_04_PhysicalExam", "ExamUI");
        string path = MatDir + "/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m, path); }
        m.color = c; EditorUtility.SetDirty(m);
        return m;
    }

    static Canvas WorldCanvas(string name, Transform parent, Vector3 pos, Quaternion rot, float w, float h, float scale)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        if (parent) go.transform.SetParent(parent, false);
        var cv = go.AddComponent<Canvas>(); cv.renderMode = RenderMode.WorldSpace;
        go.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 10;
        var rt = (RectTransform)go.transform; rt.sizeDelta = new Vector2(w, h);
        rt.SetPositionAndRotation(pos, rot);
        var ls = parent ? parent.lossyScale : Vector3.one;
        rt.localScale = new Vector3(scale / ls.x, scale / ls.y, scale / ls.z);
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

    static void Refresh(Transform t) { foreach (var x in t.GetComponentsInChildren<TextMeshProUGUI>(true)) x.ForceMeshUpdate(); Canvas.ForceUpdateCanvases(); }

    static void Cap(string file, Vector3 eye, Vector3 at, float fov, Transform rig)
        => ClaudeSceneCapture.Capture(Path.Combine(OutDir, file), eye, Quaternion.LookRotation(at - eye), fov, rig ? rig.gameObject : null);

    static void Write() { File.WriteAllText(Path.Combine(OutDir, "exam_hands.md"), log.ToString()); Debug.Log("[ExamHands]\n" + log); }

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
