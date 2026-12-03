// Scene 04 polish (after "Exam: build instruments"):
//  - ready banner: no hint about which instruments to use
//  - instrument arrows: arrow on top, label box clearly below it
//  - blood draw with the real tray instruments (grab gloves / tourniquet / alcohol swab / needle / dry cotton by hand)
//  - live BMI screen on the EMR tablet + arrow "ดูผลการบันทึก BMI ได้ที่นี่"
// Menu: Tools > Claude Look > Exam: polish (arrows, BMI, hand tools)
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

public static class ClaudeExamPolish
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    const string Scene05 = "Assets/_Scenes/Scene_05_SelectPingPong.unity";
    const string UiDir = "Assets/_Scenes/Scene05_Look/AnswerFlowUI";
    const string MatDir = "Assets/_Scenes/Scene_04_PhysicalExam/ExamUI";
    const string FontPath = "Packages/com.phengine.thaitextcare/Examples/Fonts/Mitr-Regular SDF.asset";

    static TMP_FontAsset font; static Sprite sRound, sArrow;
    static readonly StringBuilder log = new StringBuilder();
    static string OutDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    [MenuItem("Tools/Claude Look/Exam: polish (arrows, BMI, hand tools)")]
    public static void Run()
    {
        log.Clear(); log.AppendLine("# Exam polish\n");
        Directory.CreateDirectory(OutDir);
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        // a working VRIF Grabbable to copy (the ping-pong ball in Scene 05)
        var s05 = EditorSceneManager.OpenScene(Scene05, OpenSceneMode.Single);
        var refGrab = Object.FindObjectsByType<PingPongBallItem>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                            .Select(b => b.GetComponent<Grabbable>()).FirstOrDefault(g => g != null);
        int grabLayer = refGrab ? refGrab.gameObject.layer : 0;
        bool haveRef = refGrab && ComponentUtility.CopyComponent(refGrab);
        log.AppendLine($"- reference grabbable {(haveRef ? refGrab.name : "none")} layer {LayerMask.LayerToName(grabLayer)}");

        var scene = EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        sRound = AssetDatabase.LoadAssetAtPath<Sprite>(UiDir + "/af_round.png");
        sArrow = AssetDatabase.LoadAssetAtPath<Sprite>(UiDir + "/af_arrow.png");
        var ctl = Object.FindFirstObjectByType<ExamStationsController>();
        var spawner = Object.FindFirstObjectByType<CasePatientSpawner>();
        if (!ctl || !spawner) { log.AppendLine("- ExamStationsController / spawner missing (run 'Exam: build instruments' first)"); Write(); return; }
        float floorY = spawner.transform.position.y;
        var doc = Find("Chair_Doctor");
        Vector3 doctorEye = doc ? doc.position : new Vector3(-2.57f, floorY, 5.91f); doctorEye.y = floorY + 1.55f;

        // ---------- 1 ready banner text
        var banner = Find("HistoryReadyBanner");
        var body = banner ? banner.GetComponentsInChildren<TextMeshProUGUI>(true).FirstOrDefault(t => t.name == "Body") : null;
        if (body) { body.text = "เริ่มตรวจร่างกายได้"; EditorUtility.SetDirty(body); log.AppendLine("- banner: 'เริ่มตรวจร่างกายได้' (no instrument hint)"); }

        // ---------- 2 instrument arrows: arrow above, label below
        var arrows = Find("InstrumentArrows");
        if (arrows)
            foreach (Transform holder in arrows)
            {
                var sign = holder.Find("Sign") as RectTransform; if (!sign) continue;
                var label = sign.Find("Label") as RectTransform; var arrow = sign.Find("Arrow") as RectTransform;
                if (!label || !arrow) continue;
                bool first = Mathf.Abs(sign.sizeDelta.y - 360f) > 1f;
                sign.sizeDelta = new Vector2(560, 360);
                arrow.anchoredPosition = new Vector2(200, -4);       // top
                arrow.sizeDelta = new Vector2(160, 150);
                label.anchoredPosition = new Vector2(0, -224);      // well below the arrow tip (gap 70 px)
                label.sizeDelta = new Vector2(560, 120);
                // lift the sign so the label box is just above the instrument (not inside it)
                if (first) holder.position += Vector3.up * 0.03f;
                EditorUtility.SetDirty(sign);
                log.AppendLine($"  - {holder.name}: arrow on top, label below");
            }

        // station panels must not sit behind / around an instrument arrow: slide the panel sideways off the arrow
        if (arrows)
            foreach (var pn in new[] { "Station1_Panel", "Station2_BP_Panel", "Station3_Blood_Panel", "Station4_Analyzer_Panel" })
            {
                var p = Find(pn) as RectTransform; if (!p) continue;
                float halfW = p.rect.width * p.lossyScale.x / 2f, halfH = p.rect.height * p.lossyScale.y / 2f;
                foreach (Transform h in arrows)
                {
                    var sign = h.Find("Sign") as RectTransform; if (!sign) continue;
                    float hw = sign.rect.width * sign.lossyScale.x / 2f, hh = sign.rect.height * sign.lossyScale.y / 2f;
                    Vector3 d = sign.position - p.position;
                    float lat = Vector3.Dot(d, p.right), depth = Vector3.Dot(d, p.forward);
                    if (Mathf.Abs(depth) > 0.7f || Mathf.Abs(d.y) > halfH + hh || Mathf.Abs(lat) > halfW + hw + 0.04f) continue;
                    float need = halfW + hw + 0.06f - Mathf.Abs(lat);
                    float dir = Mathf.Abs(lat) < 0.02f ? 1f : -Mathf.Sign(lat);
                    p.position += p.right * (need * dir);
                    EditorUtility.SetDirty(p);
                    log.AppendLine($"- {pn} moved {need:F2} m sideways off {h.name}");
                }
            }

        // ---------- 3 blood draw with real instruments
        var set = Find("Blood_Collection_Set");
        var oldTools = set ? set.Cast<Transform>().Where(t => t.name.StartsWith("Tool_")).ToList() : new List<Transform>();
        foreach (var t in oldTools)
        {
            foreach (Transform c in t.Cast<Transform>().ToList())
                if (c.name == "NameTag") Object.DestroyImmediate(c.gameObject); else c.SetParent(set, true);
            Object.DestroyImmediate(t.gameObject);
        }
        var oldCotton = set ? set.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Cotton_Ball") : null;
        if (oldCotton) Object.DestroyImmediate(oldCotton.gameObject);
        if (set)
        {
            var kids = set.Cast<Transform>().ToList();
            Tool(set, "Tool_Gloves", "gloves", kids.Where(k => k.name.StartsWith("Glove_")), grabLayer, haveRef, "ถุงมือ");
            Tool(set, "Tool_Tourniquet", "tourniquet", kids.Where(k => k.name == "Tourniquet"), grabLayer, haveRef, "สายรัด");
            Tool(set, "Tool_AlcoholSwab", "alcohol", kids.Where(k => k.name == "Alcohol_Swab_1"), grabLayer, haveRef, "สำลีแอลกอฮอล์");
            Tool(set, "Tool_Needle", "needle", kids.Where(k => k.name.StartsWith("Butterfly_") || k.name.StartsWith("Holder_")), grabLayer, haveRef, "เข็มเจาะเลือด");
            // dry cotton ball (not in the model): small white sphere on the tray
            var swab = kids.FirstOrDefault(k => k.name == "Alcohol_Swab_2");
            var cotton = GameObject.CreatePrimitive(PrimitiveType.Sphere); cotton.name = "Cotton_Ball";
            Object.DestroyImmediate(cotton.GetComponent<Collider>());
            cotton.transform.SetParent(set, false);
            cotton.transform.localScale = Vector3.one * 0.035f;
            cotton.transform.position = (swab ? swab.position : set.position) + new Vector3(-0.07f, 0.017f, 0f);
            cotton.GetComponent<Renderer>().sharedMaterial = Mat("Cotton", new Color(0.97f, 0.97f, 0.95f));
            Tool(set, "Tool_Cotton", "cotton", new[] { cotton.transform }, grabLayer, haveRef, "สำลีแห้ง");
        }
        var sharps = Find("Sharps_Opening") ?? Find("Sharps_Container");
        ctl.sharpsPoint = sharps;
        log.AppendLine($"- sharps target: {(sharps ? sharps.name : "missing")}");

        // the blood panel: the step buttons go away (the player uses the instruments), a short instruction instead
        var blood = new[] { ctl.btnGloves, ctl.btnTourniquet, ctl.btnAlcohol, ctl.btnDraw, ctl.btnRelease, ctl.btnDispose };
        Canvas bloodPanel = ctl.btnGloves ? ctl.btnGloves.GetComponentInParent<Canvas>(true) : null;
        foreach (var b in blood)
        {
            if (!b) continue;
            b.gameObject.SetActive(false);
            var glow = b.transform.parent.Find("Glow_" + b.name); if (glow) glow.gameObject.SetActive(false);
        }
        if (bloodPanel)
        {
            var old = bloodPanel.transform.Find("HandToolsHint"); if (old) Object.DestroyImmediate(old.gameObject);
            var hint = Txt(bloodPanel.transform, "HandToolsHint", 40, 225, 920, 200,
                "<b>ใช้อุปกรณ์จริงบนถาด</b>\nหยิบอุปกรณ์ด้วยมือ แล้วนำไปที่ข้อพับแขนผู้ป่วย\n<size=85%><color=#6B7685>เข็มที่ใช้แล้ว: นำไปทิ้งที่ถังของมีคม (สีเหลือง)</color></size>",
                34, new Color(0.12f, 0.15f, 0.2f), TextAlignmentOptions.TopLeft);
            hint.enableAutoSizing = true; hint.fontSizeMax = 36; hint.fontSizeMin = 22;
            log.AppendLine("- blood panel: step buttons hidden, hand-tool instruction shown");
        }

        // ---------- 4 live BMI on the EMR tablet + pointer arrow
        var tablet = Find("07_EMR_Tablet_BMI");
        var screen = Find("Tablet_Screen");
        foreach (var n in new[] { "EMR_LiveBMI", "BMI_Pointer" }) { var o = Find(n); if (o) Object.DestroyImmediate(o.gameObject); }
        if (tablet && screen && screen.GetComponent<MeshFilter>())
        {
            var mf = screen.GetComponent<MeshFilter>(); var mb = mf.sharedMesh.bounds;
            Vector3 lsz = Vector3.Scale(mb.size, screen.lossyScale);
            int thin = lsz.x <= lsz.y && lsz.x <= lsz.z ? 0 : lsz.y <= lsz.z ? 1 : 2;
            Vector3 axis = thin == 0 ? screen.right : thin == 1 ? screen.up : screen.forward;
            Vector3 centre = screen.TransformPoint(mb.center);
            if (Vector3.Dot(axis, doctorEye - centre) < 0) axis = -axis;
            float thick = lsz[thin];
            var others = new List<float>(); for (int i = 0; i < 3; i++) if (i != thin) others.Add(lsz[i]);
            Vector3 up = Vector3.ProjectOnPlane(Vector3.up, axis).normalized;
            if (up.sqrMagnitude < 0.01f) up = Vector3.ProjectOnPlane(screen.up, axis).normalized;
            float wM = Mathf.Max(others[0], others[1]), hM = Mathf.Min(others[0], others[1]);
            const float px = 0.00025f;
            var cv = WorldCanvas("EMR_LiveBMI", tablet, centre + axis * (thick / 2f + 0.002f), Quaternion.LookRotation(-axis, up), wM / px * 0.96f, hM / px * 0.94f, px);
            float W = wM / px * 0.96f, H = hM / px * 0.94f;
            Img(cv.transform, "Bg", 0, 0, W, H, Color.white);
            var head = Img(cv.transform, "Head", 0, 0, W, H * 0.2f, new Color(0.18f, 0.49f, 0.88f));
            Txt(head.transform, "Title", 20, 0, W - 40, H * 0.2f, "<b>EMR · ดัชนีมวลกาย (BMI)</b>", 40, Color.white, TextAlignmentOptions.Left);
            var val = Txt(cv.transform, "Value", 24, H * 0.24f, W - 48, H * 0.72f, "<size=80%><color=#6B7685>รอบันทึกน้ำหนัก / ส่วนสูง</color></size>", 60, new Color(0.12f, 0.15f, 0.2f), TextAlignmentOptions.Center);
            val.enableAutoSizing = true; val.fontSizeMax = 64; val.fontSizeMin = 20;
            ctl.txtTabletBMI = val;

            // pointer to the right of the tablet (seen from the doctor's place), arrow pointing at the BMI value
            Vector3 view = centre - doctorEye; view.y = 0; view.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, view);
            Vector3 valuePos = centre - up * (hM * 0.08f);
            const float ppx = 0.0005f;
            float cw = 760, ch = 180;
            Vector3 pc = valuePos + right * (wM / 2f + 0.015f + cw * ppx / 2f) - axis * 0.0f;
            var pcv = WorldCanvas("BMI_Pointer", null, pc, Quaternion.LookRotation(view, Vector3.up), cw, ch, ppx);
            var ar = Img(pcv.transform, "Arrow", 0, 20, 150, 140, new Color(1f, 0.82f, 0.25f)); ar.sprite = sArrow; ar.type = Image.Type.Simple;
            ar.rectTransform.localRotation = Quaternion.Euler(0, 0, 90);          // the sprite points up → now points left, at the value
            var lb = Img(pcv.transform, "Label", 165, 25, 595, 130, new Color(0.055f, 0.55f, 0.52f));
            var lt = Txt(lb.transform, "Text", 14, 8, 567, 114, "<b>ดูผลการบันทึก BMI ได้ที่นี่</b>", 44, Color.white, TextAlignmentOptions.Center);
            lt.enableAutoSizing = true; lt.fontSizeMax = 46; lt.fontSizeMin = 24;
            var ga = pcv.gameObject.AddComponent<GuideArrow>(); ga.bob = 0.008f; ga.speed = 3f;
            pcv.gameObject.SetActive(false);
            ctl.bmiPointer = pcv.gameObject;
            log.AppendLine($"- live BMI screen on the tablet ({wM:F3} x {hM:F3} m), pointer at {pc}");

            // preview
            ctl.txtTabletBMI.text = "<size=70%><color=#6B7685>น้ำหนัก 87.5 kg · ส่วนสูง 168 cm</color></size>\n<b>BMI <size=160%>31.0</size></b> <size=65%>kg/m²</size>\n<size=80%>อ้วนระดับ 2</size>";
            pcv.gameObject.SetActive(true);
            Refresh(cv.transform); Refresh(pcv.transform);
            Cap("polish_bmi_tablet.png", doctorEye, Vector3.Lerp(centre, pc, 0.45f), 34f);
            Cap("polish_bmi_close.png", centre + axis * 0.45f + up * 0.05f + right * 0.12f, Vector3.Lerp(centre, pc, 0.4f), 50f);
            pcv.gameObject.SetActive(false);
            ctl.txtTabletBMI.text = "<size=80%><color=#6B7685>รอบันทึกน้ำหนัก / ส่วนสูง</color></size>";
        }
        else log.AppendLine("- EMR tablet screen not found");

        // ---------- previews
        if (arrows)
        {
            arrows.gameObject.SetActive(true);
            foreach (Transform h in arrows) Refresh(h);
            var a1 = arrows.Find("Arrow_Blood_Collection_Set");
            if (a1) Cap("polish_arrow_blood.png", a1.position + new Vector3(-1.4f, -0.1f, -0.4f), a1.position + Vector3.down * 0.25f, 50f);
            var a2 = arrows.Find("Arrow_BP_Monitor_Cuffs");
            if (a2) Cap("polish_arrow_bp.png", doctorEye, a2.position + Vector3.down * 0.2f, 45f);
            arrows.gameObject.SetActive(false);
        }
        if (set) Cap("polish_tray_tools.png", set.position + new Vector3(-0.75f, 0.55f, -0.1f), set.position, 45f);
        if (bloodPanel) { Refresh(bloodPanel.transform); Cap("polish_blood_panel.png", bloodPanel.transform.position - bloodPanel.transform.forward * 1.3f, bloodPanel.transform.position, 55f); }
        if (banner && body)
        {
            banner.gameObject.SetActive(true); Refresh(banner);
            Cap("polish_banner.png", banner.position - banner.forward * 1.2f, banner.position, 50f);
            banner.gameObject.SetActive(false);
        }

        EditorUtility.SetDirty(ctl);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Write();
    }

    static void Tool(Transform set, string name, string kind, IEnumerable<Transform> parts, int layer, bool haveRef, string labelTh)
    {
        var list = parts.Where(p => p).ToList();
        if (list.Count == 0) { log.AppendLine($"  - {name}: parts missing"); return; }
        var rs = list.SelectMany(p => p.GetComponentsInChildren<Renderer>(true)).ToList();
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        var root = new GameObject(name).transform;
        root.SetParent(set, false);
        root.SetPositionAndRotation(b.center, Quaternion.identity);
        foreach (var p in list) p.SetParent(root, true);
        foreach (var t in root.GetComponentsInChildren<Transform>(true)) { GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0); t.gameObject.layer = layer; }
        foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true)) { r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.BlendProbes; r.receiveGI = ReceiveGI.LightProbes; }
        var bc = root.gameObject.AddComponent<BoxCollider>();
        bc.center = Vector3.zero; bc.size = Vector3.Max(b.size, Vector3.one * 0.05f);       // easy to pinch with hand tracking
        var rb = root.gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true; rb.useGravity = false; rb.mass = 0.1f; rb.interpolation = RigidbodyInterpolation.Interpolate;
        if (haveRef) ComponentUtility.PasteComponentAsNew(root.gameObject);
        var g = root.GetComponent<Grabbable>() ?? root.gameObject.AddComponent<Grabbable>();
        g.ForceDisableKinematicOnDrop = false;
        g.CanBeSnappedToSnapZone = false;
        g.RemoteGrabbable = true;
        var bt = root.gameObject.AddComponent<BloodTool>(); bt.tool = kind;
        root.gameObject.AddComponent<GrabGlow>();
        // small name tag above the tool
        var tag = WorldCanvas("NameTag", root, b.center + Vector3.up * (b.extents.y + 0.045f), Quaternion.identity, 320, 70, 0.0004f);
        var tb = Img(tag.transform, "Bg", 0, 0, 320, 70, new Color(1f, 1f, 1f, 0.92f));
        Txt(tb.transform, "Text", 6, 0, 308, 70, "<b>" + labelTh + "</b>", 34, new Color(0.12f, 0.15f, 0.2f), TextAlignmentOptions.Center).enableAutoSizing = true;
        var ga = tag.gameObject.AddComponent<GuideArrow>(); ga.faceCamera = true; ga.bob = 0f;
        log.AppendLine($"  - {name} ({kind}): {list.Count} parts, collider {bc.size}");
    }

    // ====================================================================== helpers
    static void Write() { File.WriteAllText(Path.Combine(OutDir, "exam_polish.md"), log.ToString()); Debug.Log("[ExamPolish]\n" + log); }

    static void Refresh(Transform t)
    {
        foreach (var x in t.GetComponentsInChildren<TextMeshProUGUI>(true)) x.ForceMeshUpdate();
        Canvas.ForceUpdateCanvases();
    }

    static void Cap(string file, Vector3 eye, Vector3 target, float fov)
    {
        var rig = Find("XR Rig Advanced");
        ClaudeSceneCapture.Capture(Path.Combine(OutDir, file), eye, Quaternion.LookRotation(target - eye), fov, rig ? rig.gameObject : null);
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
        rt.localScale = Vector3.one;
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
}
