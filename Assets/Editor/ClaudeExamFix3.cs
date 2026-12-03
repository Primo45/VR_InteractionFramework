// Scene 04 fix round 3 (run after "Exam: hands-on instruments" and "Patients: body info + sleeves"):
//  - BP: side table widened, monitor turned to face the player at the back of the table, cuffs folded and laid in a row
//    in front (labels just above each, nothing over the screen); START / ON-ZERO get a large key (finger or laser);
//    "วางคืนที่นี่" marker for the cuff after the measurement
//  - blood table: instruments regrouped (the meshes move with the grabbed tool), spread out, cotton jar with 5 cotton
//    balls (2 poking out) and a separate 70% alcohol bottle, labels above / behind each item at alternating heights
//  - target circle on the skin, needle laser, blue glove material for both hands
//  - floating toolbar (zoom buttons + "สิ้นสุดการตรวจร่างกาย" with confirmation), ViewZoom on the rig (A/X in, B/Y out)
// Menu: Tools > Claude Look > Exam: fix round 3 (Scene 04)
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

public static class ClaudeExamFix3
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    const string Scene05 = "Assets/_Scenes/Scene_05_SelectPingPong.unity";
    const string UiDir = "Assets/_Scenes/Scene05_Look/AnswerFlowUI";
    const string MatDir = "Assets/_Scenes/Scene_04_PhysicalExam/ExamUI";
    const string RingSprite = "Assets/ResultTablet/Textures/UI_Ring.png";
    const string FontPath = "Packages/com.phengine.thaitextcare/Examples/Fonts/Mitr-Regular SDF.asset";
    const float TagScale = 0.00055f;

    static TMP_FontAsset font; static Sprite sRound, sHalo, sRing;
    static readonly StringBuilder log = new StringBuilder();
    static int grabLayer; static bool haveRef;
    static string OutDir => System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
    static readonly Color Ink = Hex("1F2733"), Sub = Hex("6B7685"), Blue = Hex("2F7DE1"), Glow = Hex("9CCBFF"), Red = Hex("D9473A"), Green = Hex("2E9E5B");

    [MenuItem("Tools/Claude Look/Exam: fix round 3 (Scene 04)")]
    public static void Run()
    {
        log.Clear(); log.AppendLine("# Exam fix round 3\n");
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
        sRing = AssetDatabase.LoadAssetAtPath<Sprite>(RingSprite);
        var ctl = Object.FindFirstObjectByType<ExamStationsController>();
        var spawner = Object.FindFirstObjectByType<CasePatientSpawner>();
        var rig = Find("XR Rig Advanced");
        if (!ctl || !spawner) { log.AppendLine("- controller / spawner missing"); Write(); return; }
        foreach (var n in new[] { "ArmTargetReticle", "NeedleLaser", "CuffHomeMarker", "ExamToolbar", "BP_StartKey", "Scale_ZeroKey", "Cotton_Jar", "Alcohol_Bottle" })
            foreach (var o in All().Where(t => t && t.name == n).ToList()) Object.DestroyImmediate(o.gameObject);

        try { BP(ctl); } catch (System.Exception e) { log.AppendLine("- BP FAILED " + e); }
        try { BloodTable(ctl); } catch (System.Exception e) { log.AppendLine("- blood table FAILED " + e); }
        try { Targets(ctl); } catch (System.Exception e) { log.AppendLine("- targets FAILED " + e); }
        try { Keys(ctl); } catch (System.Exception e) { log.AppendLine("- keys FAILED " + e); }
        try { Toolbar(ctl, rig); } catch (System.Exception e) { log.AppendLine("- toolbar FAILED " + e); }

        EditorUtility.SetDirty(ctl);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // ---------- captures (player's eye height)
        float floorY = spawner.transform.position.y;
        var body = Find("BP_Body");
        if (body)
        {
            var at = B(body).center;
            Cap("fix3_bp_player.png", new Vector3(at.x + 0.15f, floorY + 1.6f, at.z + 0.95f), at + Vector3.forward * 0.15f, 55f, rig);
            Cap("fix3_bp_close.png", new Vector3(at.x, floorY + 1.3f, at.z + 0.5f), at + Vector3.forward * 0.12f, 55f, rig);
        }
        var set = Find("Blood_Collection_Set");
        if (set)
        {
            var tt = Find("Table_Top"); var c = tt ? B(tt).center : set.position;
            Cap("fix3_blood_table.png", new Vector3(c.x - 0.95f, floorY + 1.6f, c.z - 0.2f), new Vector3(c.x, B(tt).max.y, c.z + 0.1f), 60f, rig);
            var jar = Find("Cotton_Jar");
            if (jar) Cap("fix3_jar_close.png", jar.position + new Vector3(-0.45f, 0.3f, -0.05f), jar.position + new Vector3(0.1f, 0.04f, 0.05f), 50f, rig);
        }
        var tb = Find("ExamToolbar");
        if (tb) Cap("fix3_toolbar.png", tb.position - tb.forward * 0.55f, tb.position, 60f, rig);
        Write();
    }

    // =========================================================================== BP
    static void BP(ExamStationsController ctl)
    {
        var bp = Find("BP_Monitor_Cuffs"); var table = Find("NewDoc_BP_SideTable");
        var top = table ? table.Find("Top") : null;
        if (!bp || !top) { log.AppendLine("- BP monitor / side table missing"); return; }
        // 1) widen the side table to 1.0 m (towards the west wall; the patient side stays)
        var tb = B(top);
        if (tb.size.x < 0.95f)
        {
            float grow = 1.0f - tb.size.x, cx = tb.center.x;
            var ax = top.InverseTransformDirection(Vector3.right);
            int i = Mathf.Abs(ax.x) >= Mathf.Abs(ax.y) && Mathf.Abs(ax.x) >= Mathf.Abs(ax.z) ? 0 : Mathf.Abs(ax.y) >= Mathf.Abs(ax.z) ? 1 : 2;
            var s = top.localScale; s[i] *= 1.0f / tb.size.x; top.localScale = s;
            top.position += Vector3.left * (grow / 2f);
            foreach (Transform leg in table) if (leg != top && B(leg).center.x < cx) leg.position += Vector3.left * grow;
            log.AppendLine($"- BP side table widened {tb.size.x:F2} → 1.00 m");
        }
        tb = B(top);
        float topY = tb.max.y;

        // 2) monitor: faces the player (+z, towards the doctor's desk and the patient), back of the table, centred
        var cuffs = new[] { "S", "M", "L", "XL" }.Select(z => bp.Find("Tool_Cuff_" + z)).Where(t => t).ToList();
        var parts = bp.Cast<Transform>().Where(t => !t.name.StartsWith("Tool_Cuff_")).ToList();
        var hose = bp.Find("BP_Hose"); if (hose) hose.gameObject.SetActive(false);
        var bodyT = bp.Find("BP_Body"); var front = bp.Find("BP_FrontPanel");
        Vector3 pivot = B(bodyT).center;
        Vector3 n = front.position - bodyT.position; n.y = 0; n.Normalize();
        float ang = Vector3.SignedAngle(n, Vector3.forward, Vector3.up);
        if (Mathf.Abs(ang) > 1f) foreach (var p in parts) p.RotateAround(pivot, Vector3.up, ang);
        var mb = Bounds(parts.Where(p => p.gameObject.activeSelf));
        Vector3 want = new Vector3(tb.center.x, mb.center.y + (topY - mb.min.y), tb.min.z + mb.size.z / 2f + 0.05f);
        foreach (var p in parts) p.position += want - mb.center;
        log.AppendLine($"- BP monitor turned {ang:F0}° (front now +z, towards the player), at the back of the table {want:F2}");
        var arrow = Find("Arrow_BP_Monitor_Cuffs");
        if (arrow) { var a = arrow.position; arrow.position = new Vector3(want.x, a.y, want.z); }

        // 3) cuffs folded (half length) in a row along the front edge, 25 cm apart; label just above each
        float x0 = tb.min.x + 0.12f, x1 = tb.max.x - 0.12f;
        for (int i = 0; i < cuffs.Count; i++)
        {
            var c = cuffs[i];
            if (c.localScale.z > 0.7f) c.localScale = new Vector3(c.localScale.x, c.localScale.y, c.localScale.z * 0.55f);
            var cb = B(c);
            float x = Mathf.Lerp(x0, x1, cuffs.Count == 1 ? 0.5f : i / (float)(cuffs.Count - 1));
            Vector3 target = new Vector3(x, topY + cb.extents.y + 0.002f, tb.max.z - cb.extents.z - 0.04f);
            c.position += target - cb.center;
            FitCollider(c, new Vector3(0.02f, 0.03f, 0.02f));
            var tag = c.Find("NameTag");
            if (tag)
            {
                tag.SetParent(c, true);
                tag.position = new Vector3(target.x, topY + 0.07f + (i % 2) * 0.05f, target.z);
                SetWorldScale(tag, TagScale);
            }
        }
        log.AppendLine($"- {cuffs.Count} cuffs folded, in a row at the front edge (x {x0:F2}..{x1:F2})");

        // 4) "วางคืนที่นี่" marker for the cuff after the measurement
        var mk = WorldCanvas("CuffHomeMarker", null, bp.position, Quaternion.identity, 340, 120, 0.0005f);
        var bg = Img(mk.transform, "Bg", 0, 0, 340, 120, Hex("2E9E5B")); bg.color = new Color(0.18f, 0.62f, 0.36f, 0.95f);
        Txt(bg.transform, "T", 8, 0, 324, 120, "<b>▼ วางผ้าพันแขนคืนที่นี่</b>", 34, Color.white, TextAlignmentOptions.Center).enableAutoSizing = true;
        var ga = mk.gameObject.AddComponent<GuideArrow>(); ga.faceCamera = true; ga.bob = 0.015f;
        mk.gameObject.SetActive(false);
        ctl.cuffHomeMarker = mk.gameObject;
    }

    // =========================================================================== blood table
    static void BloodTable(ExamStationsController ctl)
    {
        var set = Find("Blood_Collection_Set"); var tt = Find("Table_Top");
        if (!set || !tt) { log.AppendLine("- blood set / table missing"); return; }
        var tb = B(tt); float topY = tb.max.y;

        // 1) the meshes go inside their tool (so they move when the tool is grabbed) — a prefab instance cannot be
        //    regrouped, so it is unpacked first
        if (PrefabUtility.IsPartOfPrefabInstance(set))
        {
            var pr = PrefabUtility.GetOutermostPrefabInstanceRoot(set);
            PrefabUtility.UnpackPrefabInstance(pr, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            log.AppendLine($"- unpacked prefab instance {pr.name}");
        }
        Regroup(set, "Tool_Gloves", t => t.name.StartsWith("Glove_"));
        Regroup(set, "Tool_Tourniquet", t => t.name == "Tourniquet");
        Regroup(set, "Tool_Needle", t => t.name.StartsWith("Butterfly_") || t.name.StartsWith("Holder_"));
        Regroup(set, "Tool_AlcoholSwab", t => t.name.StartsWith("Alcohol_Swab"));
        var oldSwab = set.Find("Tool_AlcoholSwab"); if (oldSwab) oldSwab.gameObject.SetActive(false);
        var oldCotton = set.Find("Tool_Cotton"); if (oldCotton) oldCotton.gameObject.SetActive(false);
        log.AppendLine("- old swab pads + single cotton ball replaced by the cotton jar + alcohol bottle");

        // 2) layout on the table (the player stands on the -x side)
        var gloves = set.Find("Tool_Gloves"); var tq = set.Find("Tool_Tourniquet"); var needle = set.Find("Tool_Needle");
        if (gloves) MoveTo(gloves, new Vector3(2.32f, 0, 8.13f), topY);
        if (tq)
        {
            var bb = B(tq);
            if (bb.size.z > bb.size.x) tq.RotateAround(bb.center, Vector3.up, 90f);
            MoveTo(tq, new Vector3(2.34f, 0, 7.88f), topY);
            FitCollider(tq, new Vector3(0.03f, 0.04f, 0.04f));
        }
        if (gloves) FitCollider(gloves, new Vector3(0.02f, 0.03f, 0.02f));
        if (needle) FitCollider(needle, new Vector3(0.03f, 0.03f, 0.02f));

        // 3) cotton jar (glass) with 5 cotton balls, 2 poking out of the top
        var glass = Mat("Glass_Jar", new Color(0.85f, 0.95f, 1f, 0.28f), true);
        var cottonM = Mat("Cotton_White", new Color(0.97f, 0.97f, 0.95f));
        var jar = new GameObject("Cotton_Jar").transform; jar.SetParent(set, true);
        jar.position = new Vector3(2.29f, topY, 7.66f);
        var g1 = Prim(PrimitiveType.Cylinder, jar, "Glass", glass); g1.localScale = new Vector3(0.09f, 0.04f, 0.09f); g1.localPosition = new Vector3(0, 0.04f, 0);
        var g2 = Prim(PrimitiveType.Cylinder, jar, "Base", Mat("Jar_Base", new Color(0.8f, 0.86f, 0.9f))); g2.localScale = new Vector3(0.092f, 0.003f, 0.092f); g2.localPosition = new Vector3(0, 0.003f, 0);
        var balls = new List<BloodTool>();
        Vector3[] at =
        {
            new Vector3(0.019f, 0.019f, 0f), new Vector3(-0.01f, 0.019f, 0.017f), new Vector3(-0.01f, 0.019f, -0.017f),
            new Vector3(0.008f, 0.083f, 0.006f), new Vector3(-0.012f, 0.078f, -0.01f),
        };
        for (int i = 0; i < at.Length; i++)
        {
            var b = new GameObject("Cotton_Ball_" + (i + 1)).transform; b.SetParent(jar, false); b.localPosition = at[i];
            var s = Prim(PrimitiveType.Sphere, b, "Ball", cottonM); s.localScale = new Vector3(0.032f, 0.029f, 0.031f);
            var bt = MakeGrabbable(b.gameObject, new Vector3(0.042f, 0.042f, 0.042f), "cotton");
            bt.tipRadius = 0.015f; bt.reach = 0.12f;
            balls.Add(bt);
        }
        Label(jar, "สำลี (หยิบทีละก้อน)", 0.07f);
        log.AppendLine($"- cotton jar with {balls.Count} cotton balls at {jar.position:F2}");

        // 4) 70% alcohol bottle, apart from the jar
        var bottle = new GameObject("Alcohol_Bottle").transform; bottle.SetParent(set, true);
        bottle.position = new Vector3(2.53f, topY, 7.68f);
        var bb1 = Prim(PrimitiveType.Cylinder, bottle, "Body", Mat("Bottle_White", new Color(0.95f, 0.96f, 0.97f))); bb1.localScale = new Vector3(0.056f, 0.055f, 0.056f); bb1.localPosition = new Vector3(0, 0.055f, 0);
        var bb2 = Prim(PrimitiveType.Cylinder, bottle, "Label", Mat("Bottle_Label", new Color(0.2f, 0.45f, 0.85f))); bb2.localScale = new Vector3(0.058f, 0.022f, 0.058f); bb2.localPosition = new Vector3(0, 0.055f, 0);
        var bb3 = Prim(PrimitiveType.Cylinder, bottle, "Neck", Mat("Bottle_White", new Color(0.95f, 0.96f, 0.97f))); bb3.localScale = new Vector3(0.026f, 0.012f, 0.026f); bb3.localPosition = new Vector3(0, 0.122f, 0);
        var bb4 = Prim(PrimitiveType.Cylinder, bottle, "Cap", Mat("Bottle_Cap", new Color(0.12f, 0.35f, 0.8f))); bb4.localScale = new Vector3(0.03f, 0.009f, 0.03f); bb4.localPosition = new Vector3(0, 0.14f, 0);
        var mouth = new GameObject("Mouth").transform; mouth.SetParent(bottle, false); mouth.localPosition = new Vector3(0, 0.152f, 0);
        Label(bottle, "แอลกอฮอล์ 70%  (แตะสำลีที่ปากขวด)", 0.12f);
        ctl.alcoholBottleTop = mouth;

        // 5) labels: above / a little behind each instrument, heights alternating so none overlap
        var items = new List<Transform>();
        foreach (var n in new[] { "Tool_Gloves", "Tool_Tourniquet", "Tool_Needle" }) { var t = set.Find(n); if (t) items.Add(t); }
        var names = new Dictionary<string, string> { { "Tool_Gloves", "ถุงมือ" }, { "Tool_Tourniquet", "สายรัดแขน" }, { "Tool_Needle", "เข็มเจาะเลือด" } };
        int k = 0;
        foreach (var t in items.OrderByDescending(t => B(t).center.z))
        {
            Label(t, names[t.name], 0.06f + (k % 2) * 0.06f);
            var tag = t.Find("NameTag"); if (tag) tag.position += Vector3.right * 0.04f;     // a little behind (towards the wall)
            k++;
        }
        foreach (var t in new[] { jar, bottle }) { var tag = t.Find("NameTag"); if (tag) tag.position += Vector3.right * 0.04f; }
        // tubes in the tray: a small label too
        var rack = set.Find("Tube_Rack");
        if (rack) { Label(rack, "หลอดเก็บเลือด", 0.12f); var tag = rack.Find("NameTag"); if (tag) tag.position += Vector3.right * 0.03f; }
        log.AppendLine("- labels: gloves, tourniquet, needle, cotton jar, alcohol bottle, tubes (alternating heights, 4 cm behind)");
    }

    static void MoveTo(Transform t, Vector3 xz, float topY)
    {
        var b = B(t);
        t.position += new Vector3(xz.x - b.center.x, topY + 0.002f - b.min.y, xz.z - b.center.z);
    }

    static void Regroup(Transform set, string tool, System.Func<Transform, bool> part)
    {
        var t = set.Find(tool); if (!t) return;
        var parts = set.Cast<Transform>().Where(c => c != t && !c.name.StartsWith("Tool_") && part(c)).ToList();
        foreach (var p in parts) p.SetParent(t, true);
        if (parts.Count > 0) log.AppendLine($"  - {tool}: {parts.Count} meshes moved inside");
    }

    static void FitCollider(Transform t, Vector3 pad)
    {
        var rs = t.GetComponentsInChildren<Renderer>(true).Where(r => !r.GetComponentInParent<Canvas>(true)).ToArray();
        if (rs.Length == 0) return;
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        var bc = t.GetComponent<BoxCollider>(); if (!bc) bc = t.gameObject.AddComponent<BoxCollider>();
        bc.center = t.InverseTransformPoint(b.center);
        var sz = t.InverseTransformVector(b.size + pad);
        bc.size = new Vector3(Mathf.Abs(sz.x), Mathf.Abs(sz.y), Mathf.Abs(sz.z));
    }

    // =========================================================================== skin target, laser, gloves
    static void Targets(ExamStationsController ctl)
    {
        // target circle on the skin (orange; green when the laser is on it)
        var cv = WorldCanvas("ArmTargetReticle", ctl.transform, Vector3.zero, Quaternion.identity, 300, 300, 0.0002f);
        var ring = Img(cv.transform, "Ring", 0, 0, 300, 300, new Color(1f, 0.55f, 0.1f, 0.9f)); ring.sprite = sRing ? sRing : sRound; ring.type = Image.Type.Simple;
        var dot = Img(cv.transform, "Dot", 130, 130, 40, 40, new Color(1f, 1f, 1f, 0.95f));
        cv.gameObject.SetActive(false);
        ctl.aimReticle = cv.gameObject; ctl.aimReticleImage = ring;
        // needle laser
        var lgo = new GameObject("NeedleLaser"); lgo.transform.SetParent(ctl.transform, false);
        var lr = lgo.AddComponent<LineRenderer>();
        lr.useWorldSpace = true; lr.positionCount = 2; lr.widthMultiplier = 0.003f;
        lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; lr.receiveShadows = false;
        lr.sharedMaterial = Mat("Needle_Laser", new Color(1f, 0.2f, 0.2f), false, "Unlit/Color");
        lr.enabled = false;
        ctl.needleLaser = lr;
        // gloves
        ctl.gloveMaterial = Mat("NitrileGlove", new Color(0.25f, 0.55f, 0.95f));
        ctl.gloveMaterial.SetFloat("_Glossiness", 0.55f);
        log.AppendLine("- target circle on the skin, needle laser, glove material (both hands)");
    }

    // =========================================================================== START / ZERO keys (finger or laser)
    static void Keys(ExamStationsController ctl)
    {
        var start = Find("BP_Btn_Start"); var body = Find("BP_Body"); var front = Find("BP_FrontPanel");
        if (start && body && front)
        {
            Vector3 n = front.position - body.position; n.y = 0; n.Normalize();
            var cv = WorldCanvas("BP_StartKey", start.parent, start.position + n * 0.012f + Vector3.up * 0.005f, Quaternion.LookRotation(-n), 300, 130, 0.00036f);
            UiCanvas(cv);
            var b = Btn(cv.transform, "Btn_Start", 0, 0, 300, 130, "START");
            b.image.color = Green; var vp = b.GetComponent<VRPokeButton>(); if (vp) vp.SetBaseColor(Green);
            b.gameObject.AddComponent<UseToolButton>().action = "bp_start";
            foreach (var old in new[] { start.parent.Find("StartLabel"), start.Find("StartLabel"), start.Find("Label") }) if (old) Object.DestroyImmediate(old.gameObject);
            var tb = start.GetComponent<TouchButton3D>(); if (tb) { tb.radius = 0.045f; EditorUtility.SetDirty(tb); }
            log.AppendLine("- BP START: large key on the monitor front (finger or laser + trigger)");
        }
        var box = Find("Scale_ControlBox");
        if (box)
        {
            var bb = B(box);
            var cv = WorldCanvas("Scale_ZeroKey", box, new Vector3(bb.center.x, bb.max.y + 0.06f, bb.center.z), Quaternion.identity, 300, 130, 0.00036f);
            UiCanvas(cv);
            var b = Btn(cv.transform, "Btn_Zero", 0, 0, 300, 130, "ON / ZERO");
            b.image.color = Green; var vp = b.GetComponent<VRPokeButton>(); if (vp) vp.SetBaseColor(Green);
            b.gameObject.AddComponent<UseToolButton>().action = "scale_zero";
            var fv = cv.gameObject.AddComponent<FaceViewer>(); fv.maxPitch = 35f;
            log.AppendLine("- scale ON/ZERO: large key above the control box (turns to the player)");
        }
    }

    // =========================================================================== toolbar + zoom
    static void Toolbar(ExamStationsController ctl, Transform rig)
    {
        var sp = ctl.spawner;
        Vector3 eye = rig ? rig.position + Vector3.up * 1.4f : Vector3.up * 1.4f;
        var cv = WorldCanvas("ExamToolbar", null, eye + Vector3.forward * 0.6f, Quaternion.identity, 900, 330, 0.0005f);
        UiCanvas(cv);
        var tb = cv.gameObject.AddComponent<ExamToolbar>();
        var gf = cv.gameObject.AddComponent<GazeFollowPanel>(); gf.distance = 0.62f; gf.heightOffset = -0.4f; gf.followAngle = 32f; gf.sideOffset = 18f; gf.clearAngle = 26f;
        var content = Rect(cv.transform, "Content", 0, 0, 900, 330).gameObject;
        var bg = Img(content.transform, "Bg", 0, 0, 900, 330, new Color(0.98f, 0.97f, 0.93f, 0.96f));
        var main = Rect(content.transform, "Main", 0, 0, 900, 330).gameObject;
        Txt(main.transform, "Title", 24, 10, 852, 44, "<b>เครื่องมือ</b>   <size=80%><color=#6B7685>ซูมด้วยปุ่ม A/X (เข้า) · B/Y (ออก) บนคอนโทรลเลอร์ หรือกดปุ่มด้านล่าง</color></size>", 28, Ink, TextAlignmentOptions.Left);
        string[] zl = { "ซูมเข้า", "ซูมออก", "สูงขึ้น", "ต่ำลง", "ปกติ" };
        var zb = new Button[5];
        for (int i = 0; i < 5; i++) zb[i] = Btn(main.transform, "Btn_Zoom" + i, 24 + i * 172, 64, 160, 90, zl[i]);
        var end = Btn(main.transform, "Btn_EndExam", 24, 180, 852, 120, "สิ้นสุดการตรวจร่างกาย");
        end.image.color = Red; var vp = end.GetComponent<VRPokeButton>(); if (vp) vp.SetBaseColor(Red);
        var conf = Rect(content.transform, "Confirm", 0, 0, 900, 330).gameObject;
        var txt = Txt(conf.transform, "Text", 24, 12, 852, 170, "", 28, Ink, TextAlignmentOptions.TopLeft);
        var ok = Btn(conf.transform, "Btn_ConfirmEnd", 24, 200, 410, 110, "ยืนยันสิ้นสุดการตรวจ");
        ok.image.color = Red; vp = ok.GetComponent<VRPokeButton>(); if (vp) vp.SetBaseColor(Red);
        var cancel = Btn(conf.transform, "Btn_Cancel", 466, 200, 410, 110, "กลับไปตรวจต่อ");
        conf.SetActive(false);
        tb.content = content; tb.mainPage = main; tb.confirmPage = conf; tb.txtConfirm = txt;
        tb.btnCloser = zb[0]; tb.btnBack = zb[1]; tb.btnUp = zb[2]; tb.btnDown = zb[3]; tb.btnReset = zb[4];
        tb.btnEnd = end; tb.btnConfirm = ok; tb.btnCancel = cancel;
        content.SetActive(false);
        ctl.toolbar = tb;
        // ViewZoom on the rig
        if (rig)
        {
            var z = rig.GetComponent<ViewZoom>(); if (!z) z = rig.gameObject.AddComponent<ViewZoom>();
            tb.zoom = z;
            // face buttons used by VRIF locomotion? (zoom uses A/B/X/Y)
            foreach (var sl in rig.GetComponentsInChildren<SmoothLocomotion>(true))
                log.AppendLine($"- SmoothLocomotion jump [{string.Join(",", sl.JumpInput)}] sprint [{string.Join(",", sl.SprintInput)}]");
            foreach (var lm in rig.GetComponentsInChildren<LocomotionManager>(true))
                log.AppendLine($"- LocomotionManager toggle [{string.Join(",", lm.locomotionToggleInput)}]");
        }
        log.AppendLine("- toolbar (zoom ×5 + สิ้นสุดการตรวจร่างกาย + confirm page), ViewZoom on the rig");
    }

    // =========================================================================== helpers
    static void UiCanvas(Canvas cv)
    {
        if (!cv.GetComponent<GraphicRaycaster>()) cv.gameObject.AddComponent<GraphicRaycaster>();
        if (!cv.GetComponent<VRCanvas>()) cv.gameObject.AddComponent<VRCanvas>();
    }

    static IEnumerable<Transform> All() => UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true));

    static Transform Find(string name) => All().FirstOrDefault(t => t.name == name);

    static Bounds B(Transform t) => Bounds(new[] { t });

    static Bounds Bounds(IEnumerable<Transform> ts)
    {
        var rs = ts.SelectMany(t => t.GetComponentsInChildren<Renderer>(true)).Where(r => !r.GetComponentInParent<Canvas>(true) && !(r is LineRenderer)).ToArray();
        if (rs.Length == 0) return new Bounds(ts.First().position, Vector3.zero);
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
    }

    static void SetWorldScale(Transform t, float s)
    {
        var p = t.parent ? t.parent.lossyScale : Vector3.one;
        t.localScale = new Vector3(s / p.x, s / p.y, s / p.z);
    }

    static BloodTool MakeGrabbable(GameObject go, Vector3 colliderSize, string tool)
    {
        foreach (var t in go.GetComponentsInChildren<Transform>(true)) { GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0); t.gameObject.layer = grabLayer; }
        foreach (var c in go.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
        var bc = go.AddComponent<BoxCollider>();
        bc.center = Vector3.zero;
        var ls = go.transform.lossyScale;
        bc.size = new Vector3(colliderSize.x / Mathf.Max(1e-4f, ls.x), colliderSize.y / Mathf.Max(1e-4f, ls.y), colliderSize.z / Mathf.Max(1e-4f, ls.z));
        var rb = Get<Rigidbody>(go);
        rb.isKinematic = true; rb.useGravity = false; rb.mass = 0.05f; rb.interpolation = RigidbodyInterpolation.Interpolate;
        if (haveRef && !go.GetComponent<Grabbable>()) ComponentUtility.PasteComponentAsNew(go);
        var g = Get<Grabbable>(go);
        g.ForceDisableKinematicOnDrop = false; g.CanBeSnappedToSnapZone = false; g.RemoteGrabbable = true;
        if (!go.GetComponent<GrabGlow>()) go.AddComponent<GrabGlow>();
        var bt = Get<BloodTool>(go); bt.tool = tool;
        return bt;
    }

    static T Get<T>(GameObject go) where T : Component { var c = go.GetComponent<T>(); return c ? c : go.AddComponent<T>(); }

    static void Label(Transform t, string text, float above)
    {
        var old = t.Find("NameTag"); if (old) Object.DestroyImmediate(old.gameObject);
        var b = B(t);
        var tag = WorldCanvas("NameTag", t, b.center + Vector3.up * (b.extents.y + above), Quaternion.identity, 380, 70, TagScale);
        var bg = Img(tag.transform, "Bg", 0, 0, 380, 70, new Color(1f, 1f, 1f, 0.92f));
        var tx = Txt(bg.transform, "Text", 8, 0, 364, 70, "<b>" + text + "</b>", 34, Ink, TextAlignmentOptions.Center);
        tx.enableAutoSizing = true; tx.fontSizeMin = 20; tx.fontSizeMax = 36;
        var ga = tag.gameObject.AddComponent<GuideArrow>(); ga.faceCamera = true; ga.bob = 0f;
    }

    static Button Btn(Transform parent, string name, float x, float y, float w, float h, string label)
    {
        var halo = Img(parent, "Glow_" + name, x - 12, y - 12, w + 24, h + 24, Glow); halo.sprite = sHalo; halo.type = Image.Type.Sliced; halo.pixelsPerUnitMultiplier = 1.4f;
        var img = Img(parent, name, x, y, w, h, Blue);
        img.raycastTarget = true;
        var b = img.gameObject.AddComponent<Button>();
        b.colors = new ColorBlock { normalColor = Color.white, highlightedColor = Color.white, pressedColor = new Color(0.85f, 0.85f, 0.85f), selectedColor = Color.white, disabledColor = Color.white, colorMultiplier = 1, fadeDuration = 0.08f };
        var poke = new GameObject("PokeCollider", typeof(RectTransform)).transform as RectTransform;
        poke.SetParent(img.transform, false); poke.anchorMin = poke.anchorMax = new Vector2(0.5f, 0.5f); poke.sizeDelta = new Vector2(w, h);
        var bc = poke.gameObject.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(w, h, 40); bc.center = new Vector3(0, 0, -10);
        var u = poke.gameObject.AddComponent<UIButtonCollider>(); u.CanBeHeldDown = false;
        var vp = img.gameObject.AddComponent<VRPokeButton>(); vp.glow = halo; vp.glowColor = new Color(Glow.r, Glow.g, Glow.b, 1f);
        var t = Txt(b.transform, "Label", 8, 0, w - 16, h, "<b>" + label + "</b>", 40, Color.white, TextAlignmentOptions.Center);
        t.enableAutoSizing = true; t.fontSizeMax = 42; t.fontSizeMin = 18;
        return b;
    }

    static Transform Prim(PrimitiveType type, Transform parent, string name, Material m)
    {
        var g = GameObject.CreatePrimitive(type); g.name = name;
        Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        var r = g.GetComponent<Renderer>(); r.sharedMaterial = m;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return g.transform;
    }

    static Material Mat(string name, Color c, bool transparent = false, string shader = "Standard")
    {
        if (!AssetDatabase.IsValidFolder(MatDir)) AssetDatabase.CreateFolder("Assets/_Scenes/Scene_04_PhysicalExam", "ExamUI");
        string path = MatDir + "/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(m, path); }
        if (m.shader.name != shader) m.shader = Shader.Find(shader);
        m.color = c;
        if (transparent && shader == "Standard")
        {
            m.SetFloat("_Mode", 2f);
            m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.DisableKeyword("_ALPHATEST_ON"); m.EnableKeyword("_ALPHABLEND_ON"); m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            m.renderQueue = 3000;
        }
        EditorUtility.SetDirty(m);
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

    static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }

    static void Cap(string file, Vector3 eye, Vector3 target, float fov, Transform rig)
    {
        try { ClaudeSceneCapture.Capture(System.IO.Path.Combine(OutDir, file), eye, Quaternion.LookRotation(target - eye), fov, rig ? rig.gameObject : null); log.AppendLine($"- capture {file}"); }
        catch (System.Exception e) { log.AppendLine($"- capture {file} failed {e.Message}"); }
    }

    static void Write() { File.WriteAllText(System.IO.Path.Combine(OutDir, "exam_fix3.md"), log.ToString()); Debug.Log(log.ToString()); }
}
