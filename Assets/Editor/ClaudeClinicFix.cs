// Scene 04 clinic fix list (9 points from the lecturer, 6 Dec):
//  1 BP monitor turned so its screen and START face the nurse; the white BP table moved towards the nurse
//  2/8 station panels stay at their station (turn to the player, slide at most 20 cm), shown only near the station
//  3 scale console: the whole top of the box (green button) is one big key for laser and finger; its label no longer turns
//  4 stadiometer: the measuring arm of the model moves with the head plate; one big grab box over plate + slider
//  5 the exam bed moves 0.8 m towards the back wall, the blood cart turns and stands at the head of the bed (its own
//    corner), the weight/height corner moves 0.5 m along the front wall: the two stations are clearly apart
//  6 bigger grab boxes for the blood-draw instruments (label "กำลังถือ …" while held is in BloodTool)
//  7 stainless alcohol tray (+ the 70% bottle beside it): cotton is dipped in the tray
//  9 a BMI hint line on the weight/height panel
// Menus: Tools > Claude Look > Exam: clinic fix 9 points (Scene 04)
//        Tools > Claude Look > Exam: clinic pictures (Scene 04)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BNG;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class ClaudeClinicFix
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    static string OutDir => System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "clinic");
    static string PathOf(Transform x) => x.parent ? PathOf(x.parent) + "/" + x.name : x.name;
    static StringBuilder log;
    static List<Transform> all;

    static Transform Find(string name, string parentName = null) =>
        all.FirstOrDefault(t => t.name == name && (parentName == null || (t.parent && t.parent.name == parentName)));

    static Bounds MeshBounds(Transform t, bool self = false)
    {
        var rs = (self ? t.GetComponents<Renderer>() : t.GetComponentsInChildren<Renderer>(true))
            .Where(r => !(r is ParticleSystemRenderer) && !(r is LineRenderer) && !r.GetComponentInParent<Canvas>(true)).ToList();
        if (rs.Count == 0) return new Bounds(t.position, Vector3.zero);
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
    }

    // moves t as if it were glued to a body that turns by yaw around pivot and whose pivot goes to newPivot
    static void Rigid(Transform t, Vector3 pivot, float yaw, Vector3 newPivot)
    {
        if (!t) return;
        Undo.RecordObject(t, "clinic fix");
        var q = Quaternion.Euler(0, yaw, 0);
        var off = t.position - pivot; off.y = t.position.y - pivot.y;
        var np = newPivot + q * new Vector3(off.x, 0, off.z); np.y = t.position.y + (newPivot.y - pivot.y);
        t.position = np;
        t.rotation = q * t.rotation;
    }

    static void Move(Transform t, Vector3 d) { if (!t) return; Undo.RecordObject(t, "clinic fix"); t.position += d; }

    [MenuItem("Tools/Claude Look/Exam: clinic fix 9 points (Scene 04)")]
    static void Run()
    {
        Directory.CreateDirectory(OutDir);
        log = new StringBuilder("# Scene 04 clinic fix (9 points)\n\n");
        if (Application.isPlaying) { Debug.LogWarning("Stop Play mode first"); return; }
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.path != Scene04) scene = EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);
        all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        var c = Object.FindFirstObjectByType<ExamStationsController>(FindObjectsInactive.Include);
        var stations = Find("ExamStations");
        if (Find("ClinicFix9_Done")) { log.AppendLine("- already applied (ExamStations/ClinicFix9_Done exists): layout steps skipped"); }
        else
        {
            try { Tray(c); } catch (System.Exception e) { log.AppendLine("EXCEPTION tray " + e); }
            try { BP(c, stations); } catch (System.Exception e) { log.AppendLine("EXCEPTION bp " + e); }
            try { Layout(c, stations); } catch (System.Exception e) { log.AppendLine("EXCEPTION layout " + e); }
            var done = new GameObject("ClinicFix9_Done"); done.transform.SetParent(stations, false); Undo.RegisterCreatedObjectUndo(done, "clinic fix");
        }
        try { Panels(c); } catch (System.Exception e) { log.AppendLine("EXCEPTION panels " + e); }
        try { Scale(c); } catch (System.Exception e) { log.AppendLine("EXCEPTION scale " + e); }
        try { Stadiometer(c); } catch (System.Exception e) { log.AppendLine("EXCEPTION stadiometer " + e); }
        try { GrabBoxes(); } catch (System.Exception e) { log.AppendLine("EXCEPTION grab " + e); }
        try { BmiHint(c); } catch (System.Exception e) { log.AppendLine("EXCEPTION bmi " + e); }
        try { NonStatic(); } catch (System.Exception e) { log.AppendLine("EXCEPTION nonstatic " + e); }
        try
        {
            // the bottle's own label told to touch the bottle mouth: now the cotton is dipped in the tray
            var bottle = Find("Alcohol_Bottle");
            if (bottle)
                foreach (var tx in bottle.GetComponentsInChildren<TextMeshProUGUI>(true))
                    if (tx.text.Contains("ปาก")) { Undo.RecordObject(tx, "clinic fix"); tx.text = "ขวดแอลกอฮอล์ 70% (เทใส่ถาดแล้ว)"; log.AppendLine($"- bottle label → {tx.text}"); }
            foreach (var t in all.Where(x => x && x.name == "NameTag" && x.parent && x.parent.name == "Alcohol_Bottle"))
                foreach (var tx in t.GetComponentsInChildren<TextMeshProUGUI>(true)) log.AppendLine($"- bottle tag text now: {tx.text}");
        }
        catch (System.Exception e) { log.AppendLine("EXCEPTION bottle label " + e); }
        EditorUtility.SetDirty(c);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine("\n- Scene 04 saved");
        Write("fix.md");
        Pictures();
    }


    // ---------------------------------------------------------------------------------------------- 6 instruments visible in the hand
    // Static-batched meshes never move in play: the grab point followed the hand while the mesh stayed on the cart.
    // Everything that can be picked up or slides (instruments, cuffs, cotton, tubes, the stadiometer arm) is made non-static.
    static void NonStatic()
    {
        log.AppendLine("\n## 6 instruments: not static (so the mesh moves with the hand)");
        var roots = new List<GameObject>();
        foreach (var t in all)
        {
            if (!t) continue;
            if (t.GetComponent<Grabbable>() || t.GetComponent<BloodTool>()) roots.Add(t.gameObject);
            var hs = t.GetComponent<HeightSlider>();
            if (hs) { roots.Add(t.gameObject); if (hs.followers != null) foreach (var f in hs.followers) if (f) roots.Add(f.gameObject); }
        }
        int n = 0;
        foreach (var r in roots.Distinct())
            foreach (var t in r.GetComponentsInChildren<Transform>(true))
            {
                var go = t.gameObject;
                if (GameObjectUtility.GetStaticEditorFlags(go) == 0) continue;
                Undo.RecordObject(go, "clinic fix");
                GameObjectUtility.SetStaticEditorFlags(go, 0);
                n++;
            }
        // a static parent also batches its children: report any static parent above an instrument
        foreach (var r in roots.Distinct())
            for (var p = r.transform.parent; p; p = p.parent)
                if (GameObjectUtility.GetStaticEditorFlags(p.gameObject) != 0) { log.AppendLine($"- note: static parent {p.name} above {r.name}"); break; }
        log.AppendLine($"- {roots.Distinct().Count()} movable objects, {n} game objects made non-static");
    }

    // ---------------------------------------------------------------------------------------------- 7 alcohol tray
    static Material Mat(string file, Color col, float metal, float gloss)
    {
        string dir = "Assets/_Materials"; if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder("Assets", "_Materials");
        string path = dir + "/" + file + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m, path); }
        m.color = col; m.SetFloat("_Metallic", metal); m.SetFloat("_Glossiness", gloss);
        EditorUtility.SetDirty(m);
        return m;
    }

    static GameObject Box(string name, Transform parent, Vector3 localPos, Vector3 size, Material m)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = name; Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false); g.transform.localPosition = localPos; g.transform.localScale = size;
        g.GetComponent<Renderer>().sharedMaterial = m;
        return g;
    }

    static void Tray(ExamStationsController c)
    {
        log.AppendLine("## 7 alcohol tray");
        var set = Find("Blood_Collection_Set"); var bottle = Find("Alcohol_Bottle");
        if (!set || !bottle) { log.AppendLine("- set / bottle missing"); return; }
        var steel = Mat("Claude_Stainless", new Color(0.80f, 0.82f, 0.85f), 0.85f, 0.78f);
        var liquid = Mat("Claude_Alcohol70", new Color(0.70f, 0.86f, 0.98f), 0f, 0.96f);
        var bb = MeshBounds(bottle);
        float topY = bb.min.y;                                   // the cart top
        var tray = new GameObject("Alcohol_Tray").transform;
        Undo.RegisterCreatedObjectUndo(tray.gameObject, "clinic fix");
        tray.SetParent(set, false);
        tray.position = new Vector3(bb.center.x - 0.02f, topY, bb.center.z);
        tray.rotation = set.rotation;
        float w = 0.16f, d = 0.11f, h = 0.032f, t = 0.004f;
        Box("Tray_Bottom", tray, new Vector3(0, 0.003f, 0), new Vector3(w, 0.006f, d), steel);
        Box("Tray_Wall_N", tray, new Vector3(0, h / 2, d / 2), new Vector3(w, h, t), steel);
        Box("Tray_Wall_S", tray, new Vector3(0, h / 2, -d / 2), new Vector3(w, h, t), steel);
        Box("Tray_Wall_E", tray, new Vector3(w / 2, h / 2, 0), new Vector3(t, h, d), steel);
        Box("Tray_Wall_W", tray, new Vector3(-w / 2, h / 2, 0), new Vector3(t, h, d), steel);
        Box("Tray_Rim", tray, new Vector3(0, h, 0), new Vector3(w + 0.012f, 0.003f, d + 0.012f), steel).GetComponent<Renderer>().enabled = false;
        Box("Alcohol_70", tray, new Vector3(0, 0.017f, 0), new Vector3(w - 0.01f, 0.002f, d - 0.01f), liquid);
        var point = new GameObject("AlcoholTray_Point").transform; point.SetParent(tray, false); point.localPosition = new Vector3(0, 0.02f, 0);
        // the 70% bottle stands beside the tray
        Undo.RecordObject(bottle, "clinic fix");
        bottle.position = tray.position + tray.right * (w / 2 + 0.05f);
        // a label over the tray (copy of an instrument's name tag)
        var tagSrc = Find("NameTag", "Tool_Gloves");
        if (tagSrc)
        {
            var tag = Object.Instantiate(tagSrc.gameObject, tray).transform; tag.name = "NameTag";
            tag.position = tray.position + Vector3.up * 0.11f;
            foreach (var tx in tag.GetComponentsInChildren<TextMeshProUGUI>(true)) tx.text = "ถาดแอลกอฮอล์ 70% (จุ่มสำลีที่นี่)";
        }
        Undo.RecordObject(c, "clinic fix");
        c.alcoholBottleTop = point; c.alcoholDipRadius = 0.10f;
        log.AppendLine($"- tray {w * 100:0}×{d * 100:0} cm at {tray.position:F3}, alcohol point {point.position:F3} (dip radius 10 cm), bottle now at {bottle.position:F3}");
    }

    // ---------------------------------------------------------------------------------------------- 1 blood pressure
    static void BP(ExamStationsController c, Transform stations)
    {
        log.AppendLine("\n## 1 blood pressure");
        var table = Find("NewDoc_BP_SideTable"); var bp = Find("BP_Monitor_Cuffs");
        var body = Find("BP_Body"); var front = Find("BP_FrontPanel");
        if (!table || !bp || !body || !front) { log.AppendLine("- missing parts"); return; }
        var shift = new Vector3(0.35f, 0, 0);
        Move(table, shift); Move(bp, shift); Move(Find("CuffHomeMarker"), shift); Move(Find("Arrow_BP_Monitor_Cuffs"), shift);
        log.AppendLine($"- white BP table, monitor and cuffs moved 35 cm towards the nurse (table now {MeshBounds(table).center:F2})");
        // the monitor itself (not the cuffs) turns so its screen + START face +x (the nurse stands there)
        Vector3 pivot = body.position;
        Vector3 faceDir = front.position - body.position; faceDir.y = 0;
        float yaw = Vector3.SignedAngle(faceDir.normalized, Vector3.right, Vector3.up);
        var parts = bp.Cast<Transform>().Where(t => !t.name.StartsWith("Tool_Cuff") && t.name != "BP_Hose").ToList();
        foreach (var p in parts) Rigid(p, pivot, yaw, pivot);
        log.AppendLine($"- monitor turned {yaw:0}° (screen faced {faceDir.normalized:F2}, now {(front.position - body.position).normalized:F2}); parts: {string.Join(", ", parts.Select(p => p.name))}");
        var anchor = new GameObject("Anchor_BP").transform; Undo.RegisterCreatedObjectUndo(anchor.gameObject, "clinic fix");
        anchor.SetParent(stations, false); anchor.position = new Vector3(-1.0f, -2.30f, 4.75f);
        Undo.RecordObject(c, "clinic fix"); c.anchorBP = anchor;
        log.AppendLine($"- BP station anchor = where the nurse stands {anchor.position:F2}");
    }

    // ---------------------------------------------------------------------------------------------- 5 layout
    static void Layout(ExamStationsController c, Transform stations)
    {
        log.AppendLine("\n## 5 bed / blood cart / weight-height corner");
        // exam bed 0.8 m towards the back wall (with the seat / feet points)
        var bed = Find("ExamBed"); var dz = new Vector3(0, 0, -0.80f);
        Move(bed, dz); Move(c.bedSeat, dz); Move(c.bedFeet, dz);
        log.AppendLine($"- exam bed now {MeshBounds(bed).center:F2} size {MeshBounds(bed).size:F2}; patient seat {c.bedSeat.position:F2}");

        // blood cart: turned 90° and placed at the head of the bed (long side along x), tray at the nurse's end
        var table = Find("Exam_Table"); var set = Find("Blood_Collection_Set"); var an = Find("Blood_Analyzer"); var sh = Find("Sharps_Container");
        var bin = Find("Medical_Waste_Bin");
        Vector3 tc = MeshBounds(table).center; Vector3 cartCenter = new Vector3(2.10f, tc.y, 6.20f);
        Rigid(table, new Vector3(tc.x, table.position.y, tc.z), 90f, new Vector3(cartCenter.x, table.position.y, cartCenter.z));
        void Item(Transform t, Vector3 at, params Transform[] followers)
        {
            if (!t) return;
            var b = MeshBounds(t); var piv = new Vector3(b.center.x, t.position.y, b.center.z); var np = new Vector3(at.x, t.position.y, at.z);
            foreach (var f in followers) if (f) Rigid(f, piv, 90f, np);
            Rigid(t, piv, 90f, np);
        }
        Item(set, new Vector3(1.72f, 0, 6.20f), c.tubeAtSet, Find("Arrow_Blood_Collection_Set"));
        Item(sh, new Vector3(2.17f, 0, 6.36f));
        Item(an, new Vector3(2.55f, 0, 6.20f), c.tubeAtAnalyzer, Find("Arrow_Blood_Analyzer"));
        if (bin) { var b = MeshBounds(bin); var d = new Vector3(1.05f - b.center.x, 0, 6.12f - b.center.z); Move(bin, d); Move(c.wastePoint, d); }
        log.AppendLine($"- cart {MeshBounds(table).center:F2} size {MeshBounds(table).size:F2}; tray set {MeshBounds(set).center:F2}; sharps {MeshBounds(sh).center:F2}; analyzer {MeshBounds(an).center:F2}; waste bin {MeshBounds(bin).center:F2}");

        // weight / height corner: 0.5 m along the front wall (away from the cart)
        var wd = new Vector3(-0.50f, 0, 0);
        foreach (var n in new[] { "Station_1_Weight_Height", "ScaleSpot", "StadiometerSpot", "Stadiometer_HeadPlate", "HeadPlate_Handle", "Scale_ControlBox", "Arrow_Station_1_Weight_Height" })
            Move(Find(n), wd);
        log.AppendLine($"- scale now {MeshBounds(Find("Digital_Scale")).center:F2}, stadiometer {MeshBounds(Find("Stadiometer")).center:F2}, console {Find("Scale_ControlBox").position:F2}");

        // station anchors = where the player stands to work there
        Undo.RecordObject(c, "clinic fix");
        var aa = Find("Anchor_Anthro"); Undo.RecordObject(aa, "clinic fix"); aa.position = new Vector3(1.05f, -2.30f, 7.45f);
        var ab = Find("Anchor_Blood"); Undo.RecordObject(ab, "clinic fix"); ab.position = new Vector3(1.05f, -2.30f, 5.30f);
        var az = new GameObject("Anchor_Analyzer").transform; Undo.RegisterCreatedObjectUndo(az.gameObject, "clinic fix");
        az.SetParent(stations, false); az.position = new Vector3(2.10f, -2.30f, 6.20f);
        c.anchorAnalyzer = az;
        c.stationRadius = 1.3f; c.stationKeepRadius = 2.6f;
        foreach (var (k, a) in new[] { ("anthro", aa), ("blood", ab), ("analyzer", az), ("bp", c.anchorBP) })
            log.AppendLine($"- anchor {k} {a.position:F2}");
        log.AppendLine($"- anthro↔blood {Flat(aa.position - ab.position):F2} m, anthro↔analyzer {Flat(aa.position - az.position):F2} m (station radius {c.stationRadius} m)");
    }

    static float Flat(Vector3 v) { v.y = 0; return v.magnitude; }

    // ---------------------------------------------------------------------------------------------- 2/8 panels
    static void Place(GameObject panel, Vector3 centre)
    {
        if (!panel) return;
        var rt = panel.GetComponent<RectTransform>();
        var cs = new Vector3[4]; rt.GetWorldCorners(cs);
        var cur = (cs[0] + cs[2]) * 0.5f;
        Undo.RecordObject(panel.transform, "clinic fix");
        panel.transform.position += centre - cur;
    }

    static void Panels(ExamStationsController c)
    {
        log.AppendLine("\n## 2/8 station panels");
        var spots = new (GameObject p, Vector3 centre, Transform anchor)[]
        {
            (c.panelAnthro, new Vector3(-0.05f, -1.62f, 8.50f), c.anchorAnthro),
            (c.panelBP, new Vector3(-2.62f, -1.50f, 4.70f), c.anchorBP),
            (c.panelBlood, new Vector3(2.10f, -1.55f, 6.78f), c.anchorBlood),
            (c.panelAnalyzer, new Vector3(2.10f, -1.55f, 6.78f), c.anchorAnalyzer),
        };
        foreach (var (p, centre, anchor) in spots)
        {
            if (!p) continue;
            // face the station's standing point (the panel turns towards the player at runtime)
            var look = centre - (anchor ? anchor.position : centre + Vector3.forward); look.y = 0;
            Undo.RecordObject(p.transform, "clinic fix");
            if (look.sqrMagnitude > 1e-4f) p.transform.rotation = Quaternion.LookRotation(look.normalized, Vector3.up);
            Place(p, centre);
            var fv = p.GetComponent<FaceViewer>();
            if (fv) { Undo.RecordObject(fv, "clinic fix"); fv.maxDistance = 0f; fv.pullIn = 0f; fv.maxSlide = 0.2f; fv.slideFrom = 1.2f; }
            var rt = p.GetComponent<RectTransform>(); var cs = new Vector3[4]; rt.GetWorldCorners(cs);
            log.AppendLine($"- {p.name}: centre {((cs[0] + cs[2]) * 0.5f):F2}, pivot {p.transform.position:F2} ({Flat((cs[0] + cs[2]) * 0.5f - p.transform.position):F2} m from the centre), {Vector3.Distance(cs[0], cs[3]):F2}×{Vector3.Distance(cs[0], cs[1]):F2} m, {(anchor ? Flat(anchor.position - (cs[0] + cs[2]) * 0.5f).ToString("F2") + " m from the standing point" : "")}; turns to the player, slides ≤ 20 cm, never follows");
        }
    }

    // ---------------------------------------------------------------------------------------------- 3 scale console
    static void Scale(ExamStationsController c)
    {
        log.AppendLine("\n## 3 scale console");
        var box = Find("Scale_ControlBox"); var key = Find("Scale_ZeroKey"); var zb = Find("ZeroButton");
        if (!box) { log.AppendLine("- console missing"); return; }
        var stand = c.anchorAnthro ? c.anchorAnthro.position : box.position + Vector3.back;
        // the floating ON/ZERO label: fixed, turned to where the nurse stands, a bit bigger
        if (key)
        {
            var fv = key.GetComponent<FaceViewer>(); if (fv) Undo.DestroyObjectImmediate(fv);
            Undo.RecordObject(key, "clinic fix");
            var d = key.position - new Vector3(stand.x, -1.6f, stand.z);
            var flat = new Vector3(d.x, 0, d.z);
            float pitch = Mathf.Clamp(-Mathf.Atan2(d.y, flat.magnitude) * Mathf.Rad2Deg, -35, 35);
            key.rotation = Quaternion.Euler(pitch, Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg, 0);
            if (!box.Find("Scale_FaceKey")) key.localScale *= 1.25f;
        }
        // the top of the box (with the green button) = one big key: laser + trigger or a fingertip anywhere on it
        var mf = box.GetComponent<MeshFilter>();
        var lb = mf && mf.sharedMesh ? mf.sharedMesh.bounds : new Bounds(Vector3.zero, new Vector3(0.12f, 0.06f, 0.16f));
        // the head of the box is the part above the pole: take the top 8 cm of the mesh
        var faceOld = box.Find("Scale_FaceKey"); if (faceOld) Undo.DestroyObjectImmediate(faceOld.gameObject);
        var face = new GameObject("Scale_FaceKey", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(VRCanvas));
        Undo.RegisterCreatedObjectUndo(face, "clinic fix");
        var ft = face.GetComponent<RectTransform>(); ft.SetParent(box, false);
        face.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        Vector3 ls = box.lossyScale;
        float wx = lb.size.x * Mathf.Abs(ls.x) * 1.25f, wz = lb.size.z * Mathf.Abs(ls.z) * 1.25f;
        ft.sizeDelta = new Vector2(wx * 1000f, wz * 1000f);
        ft.localScale = new Vector3(0.001f / Mathf.Abs(ls.x), 0.001f / Mathf.Abs(ls.z), 0.001f / Mathf.Abs(ls.y));
        ft.localPosition = new Vector3(lb.center.x, lb.max.y + 0.004f / Mathf.Abs(ls.y), lb.center.z);
        ft.localRotation = Quaternion.Euler(90, 0, 0);
        var hit = new GameObject("Hit", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(UnityEngine.UI.Button), typeof(UseToolButton));
        hit.transform.SetParent(ft, false);
        var hr = hit.GetComponent<RectTransform>(); hr.anchorMin = Vector2.zero; hr.anchorMax = Vector2.one; hr.offsetMin = hr.offsetMax = Vector2.zero;
        hit.GetComponent<Image>().color = new Color(1, 1, 1, 0.001f);
        var btn = hit.GetComponent<UnityEngine.UI.Button>(); btn.transition = Selectable.Transition.None;
        hit.GetComponent<UseToolButton>().action = "scale_zero";
        log.AppendLine($"- big key over the top of the console: {wx * 100:0}×{wz * 100:0} cm at {ft.position:F3} (laser stops on it, trigger = ON/ZERO)");
        if (zb)
        {
            var tb = zb.GetComponent<TouchButton3D>();
            if (tb) { Undo.RecordObject(tb, "clinic fix"); tb.radius = 0.065f; }
            log.AppendLine($"- fingertip ON/ZERO radius 6.5 cm (was 3.5 cm) at {zb.position:F3}");
        }
    }

    // ---------------------------------------------------------------------------------------------- 4 stadiometer
    static void Stadiometer(ExamStationsController c)
    {
        log.AppendLine("\n## 4 stadiometer");
        var hs = c.heightSlider; if (!hs) { log.AppendLine("- no HeightSlider"); return; }
        var names = new[] { "Stadio_Slider", "Stadio_HeadBoard", "Stadio_Pointer", "Stadio_ReadWindow" };
        var fol = names.Select(n => Find(n)).Where(t => t).ToArray();
        Undo.RecordObject(hs, "clinic fix");
        hs.followers = fol;
        log.AppendLine($"- the measuring arm of the model moves with the plate: {string.Join(", ", fol.Select(f => f.name))}");
        var h = hs.handle ? hs.handle.transform : null;
        var bc = h ? h.GetComponent<BoxCollider>() : null;
        if (bc)
        {
            // one grab box over the plate, the head board and the slider on the rod
            var pts = new List<Vector3> { hs.transform.position };
            foreach (var f in fol) pts.Add(new Vector3(f.position.x, hs.transform.position.y, MeshBounds(f).center.z));
            var b = new Bounds(pts[0], Vector3.zero); foreach (var p in pts) b.Encapsulate(p);
            b.Expand(new Vector3(0.24f, 0.14f, 0.12f));
            Undo.RecordObject(bc, "clinic fix");
            bc.center = h.InverseTransformPoint(b.center);
            var s = h.InverseTransformVector(b.size); bc.size = new Vector3(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z));
            log.AppendLine($"- grab box {b.size:F2} at {b.center:F3} (was 12×8×12 cm on the plate only)");
        }
    }

    // ---------------------------------------------------------------------------------------------- 6 grab boxes
    static void GrabBoxes()
    {
        log.AppendLine("\n## 6 instruments: grab boxes");
        foreach (var bt in Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!bt.gameObject.activeSelf && bt.tool != "tube") continue;
            var bc = bt.GetComponent<BoxCollider>(); if (!bc) continue;
            if (bt.tool == "gloves" || bt.tool == "tourniquet") continue;          // done before
            Undo.RecordObject(bc, "clinic fix");
            var s = bc.size; var before = s;
            if (bt.tool == "tube")
            {
                // the tube's transform is scaled: size the box in world units (6 × 13 × 6 cm)
                var ls = bt.transform.lossyScale;
                bc.size = new Vector3(0.06f / Mathf.Abs(ls.x), 0.13f / Mathf.Abs(ls.y), 0.06f / Mathf.Abs(ls.z)); bc.center = Vector3.zero;
                log.AppendLine($"- {PathOf(bt.transform)}: world box {bc.bounds.size:F3}");
                continue;
            }
            if (bt.transform.InverseTransformVector(Vector3.up * 0.08f).magnitude <= s.y + 1e-4f && s.y >= 0.079f) { log.AppendLine($"- {bt.name}: already enlarged"); continue; }
            float min = bt.tool == "cotton" ? 0.06f : 0.05f;
            s = new Vector3(Mathf.Max(s.x + 0.02f, min), Mathf.Max(s.y, 0.08f), Mathf.Max(s.z + 0.02f, min));
            if (bt.tool == "tube") s = new Vector3(0.06f, 0.13f, 0.06f);
            var lift = (s.y - before.y) * 0.4f;
            bc.size = s; bc.center += bt.tool == "tube" ? Vector3.zero : bt.transform.InverseTransformVector(Vector3.up * lift);
            log.AppendLine($"- {PathOf(bt.transform)}: {before:F3} → {s:F3}");
        }
    }

    // ---------------------------------------------------------------------------------------------- 9 BMI hint
    static void BmiHint(ExamStationsController c)
    {
        log.AppendLine("\n## 9 BMI hint");
        if (!c.panelAnthro) return;
        var old = c.panelAnthro.transform.Find("BmiHint");
        var src = c.panelAnthro.transform.Find("HandHint");
        if (!src) { log.AppendLine("- HandHint missing"); return; }
        var t = old ? old : Object.Instantiate(src.gameObject, src.parent).transform;
        if (!old) { Undo.RegisterCreatedObjectUndo(t.gameObject, "clinic fix"); t.name = "BmiHint"; }
        var rt = (RectTransform)t; var srt = (RectTransform)src;
        // the status box gets a bit shorter and the BMI line sits under it, above the end-exam bar
        var status = c.panelAnthro.transform.Find("Status") as RectTransform;
        if (status && status.sizeDelta.y > 140f) { Undo.RecordObject(status, "clinic fix"); status.sizeDelta = new Vector2(status.sizeDelta.x, 132f); }
        rt.anchoredPosition = status ? status.anchoredPosition + new Vector2(0, -(status ? status.rect.height : 132f) - 4f) : srt.anchoredPosition + new Vector2(0, -srt.rect.height - 6f);
        rt.sizeDelta = new Vector2(srt.sizeDelta.x, 52f);
        var tmp = t.GetComponent<TextMeshProUGUI>();
        tmp.text = "หลังบันทึกน้ำหนัก/ส่วนสูง ตรวจสอบค่า BMI ได้ที่หน้าจอแท็บเล็ต บนโต๊ะแพทย์";
        Undo.RecordObject(c, "clinic fix"); c.txtBmiHint = tmp;
        log.AppendLine($"- line under the hand hint: {rt.anchoredPosition} (hand hint {srt.anchoredPosition}, h {srt.rect.height})");
        foreach (Transform ch in c.panelAnthro.transform)
        {
            var r = ch as RectTransform; if (!r) continue;
            log.AppendLine($"  - {ch.name} {(ch.gameObject.activeSelf ? "" : "[off] ")}pos {r.anchoredPosition} size {r.rect.size}");
        }
    }

    // ---------------------------------------------------------------------------------------------- pictures
    [MenuItem("Tools/Claude Look/Exam: clinic pictures (Scene 04)")]
    static void Pictures()
    {
        Directory.CreateDirectory(OutDir);
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        var rig = Find("XR Rig Advanced"); var hide = rig ? rig.gameObject : null;
        var ceiling = new List<Renderer>();
        // top view without the ceiling
        Ortho(System.IO.Path.Combine(OutDir, "top.png"), new Vector3(0, 2f, 6.12f), 2.7f, hide);
        void Shot(string n, Vector3 eye, Vector3 at, float fov = 60f) => ClaudeSceneCapture.Capture(System.IO.Path.Combine(OutDir, n + ".png"), eye, Quaternion.LookRotation(at - eye), fov, hide);
        Shot("bp_from_nurse", new Vector3(-0.85f, -1.6f, 4.80f), new Vector3(-1.8f, -2.35f, 4.65f));
        Shot("anthro_from_nurse", new Vector3(1.05f, -1.6f, 7.30f), new Vector3(0.9f, -2.1f, 8.3f), 70f);
        Shot("blood_from_nurse", new Vector3(0.95f, -1.6f, 5.25f), new Vector3(1.9f, -2.3f, 6.0f), 70f);
        Shot("room_from_desk", new Vector3(-2.2f, -1.55f, 5.9f), new Vector3(1.8f, -2.4f, 6.8f), 75f);
        var box = Find("Scale_ControlBox"); if (box) Shot("scale_console", box.position + new Vector3(-0.25f, 0.35f, -0.35f), box.position, 50f);
        var st = Find("Stadiometer"); if (st) Shot("stadiometer", st.position + new Vector3(-0.9f, 1.5f, -1.1f), st.position + Vector3.up * 1.75f, 55f);
        var tray = Find("Alcohol_Tray"); if (tray) Shot("tray", tray.position + new Vector3(-0.45f, 0.4f, -0.25f), tray.position, 50f);
        var bodyBp = Find("BP_Body"); if (bodyBp) Shot("bp_monitor", bodyBp.position + new Vector3(0.6f, 0.3f, 0.15f), bodyBp.position, 50f);
    }

    static void Ortho(string file, Vector3 pos, float size, GameObject hideRig)
    {
        var go = new GameObject("__ortho") { hideFlags = HideFlags.HideAndDontSave };
        var cam = go.AddComponent<Camera>(); cam.orthographic = true; cam.orthographicSize = size;
        cam.transform.SetPositionAndRotation(pos, Quaternion.Euler(90, 0, 0));
        cam.nearClipPlane = 2.55f; cam.farClipPlane = 8f; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black;
        var rt = new RenderTexture(1400, 1200, 24) { antiAliasing = 4 }; cam.targetTexture = rt; cam.aspect = 1400f / 1200f;
        var hidden = new List<Renderer>();
        if (hideRig) foreach (var r in hideRig.GetComponentsInChildren<Renderer>()) if (r.enabled) { r.enabled = false; hidden.Add(r); }
        cam.Render();
        foreach (var r in hidden) r.enabled = true;
        RenderTexture.active = rt; var tex = new Texture2D(1400, 1200, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1400, 1200), 0, 0); tex.Apply(); RenderTexture.active = null;
        File.WriteAllBytes(file, tex.EncodeToPNG());
        Object.DestroyImmediate(tex); cam.targetTexture = null; rt.Release(); Object.DestroyImmediate(rt); Object.DestroyImmediate(go);
    }

    static void Write(string f) { File.WriteAllText(System.IO.Path.Combine(OutDir, f), log.ToString()); Debug.Log(log.ToString()); }
}
