// Inspection dump for the fix round: patients' clothing meshes, Scene 04 instruments, Scene 05 room/door, Scene 06 tablet.
// Menu: Tools > Claude Look > Dump: fix round (patients, 04, 05, 06)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

public static class ClaudeBigDump
{
    static readonly StringBuilder log = new StringBuilder();
    static string OutDir => System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    [MenuItem("Tools/Claude Look/Dump: fix round (patients, 04, 05, 06)")]
    public static void Run()
    {
        log.Clear(); log.AppendLine("# Fix round dump\n");
        Directory.CreateDirectory(OutDir);
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        try { Types(); } catch (Exception e) { log.AppendLine("types failed " + e.Message); }
        try { Patients(); } catch (Exception e) { log.AppendLine("patients failed " + e); }
        try { Scene04(); } catch (Exception e) { log.AppendLine("04 failed " + e); }
        try { Scene05(); } catch (Exception e) { log.AppendLine("05 failed " + e); }
        try { Scene06(); } catch (Exception e) { log.AppendLine("06 failed " + e); }
        File.WriteAllText(System.IO.Path.Combine(OutDir, "big_dump.md"), log.ToString());
        Debug.Log("[ClaudeBigDump] written");
    }

    static void Types()
    {
        log.AppendLine("## Types with Zoom / Height / Crouch / Locomotion in the name");
        foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type[] ts; try { ts = a.GetTypes(); } catch { continue; }
            foreach (var t in ts)
            {
                if (!typeof(MonoBehaviour).IsAssignableFrom(t)) continue;
                var n = t.Name;
                if (n.Contains("Zoom") || n.Contains("Crouch") || n.Contains("PlayerHeight") || n.Contains("Locomotion") || n.Contains("PlayerTeleport") || n.Contains("Rotation") && t.Namespace == "BNG" || n.Contains("Climb") && t.Namespace == "BNG")
                    log.AppendLine($"- {t.FullName} ({a.GetName().Name})");
            }
        }
        log.AppendLine();
    }

    // ------------------------------------------------------------------ patients
    static void Patients()
    {
        log.AppendLine("## Patients (clothing meshes; vertices by dominant bone)");
        var guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Resources/Patients" });
        int n = 0;
        foreach (var g in guids)
        {
            var path = AssetDatabase.GUIDToAssetPath(g);
            var pf = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!pf) continue;
            var inst = (GameObject)Object.Instantiate(pf);
            try
            {
                var an = inst.GetComponentInChildren<Animator>();
                log.AppendLine($"### {pf.name} (source {AssetDatabase.GetAssetPath(PrefabUtility.GetCorrespondingObjectFromOriginalSource(pf))})");
                foreach (var r in inst.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    var m = r.sharedMesh; if (!m) continue;
                    var bones = r.bones;
                    int Count(HumanBodyBones hb)
                    {
                        var bt = an ? an.GetBoneTransform(hb) : null; if (!bt) return -1;
                        int bi = Array.IndexOf(bones, bt); if (bi < 0) return 0;
                        int c = 0; foreach (var w in m.boneWeights) if (w.boneIndex0 == bi && w.weight0 > 0.5f) c++;
                        return c;
                    }
                    string mats = string.Join(",", r.sharedMaterials.Select(x => x ? x.name : "null"));
                    log.AppendLine($"- {r.name} [{mats}] verts {m.vertexCount} active {r.gameObject.activeSelf}/{r.enabled}  R.up {Count(HumanBodyBones.RightUpperArm)} R.low {Count(HumanBodyBones.RightLowerArm)} R.hand {Count(HumanBodyBones.RightHand)} L.low {Count(HumanBodyBones.LeftLowerArm)} blendshapes {m.blendShapeCount} readable {m.isReadable}");
                }
            }
            finally { Object.DestroyImmediate(inst); }
            if (++n >= 30) break;
        }
        log.AppendLine();
    }

    // ------------------------------------------------------------------ scene 04
    static void Scene04()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_04_PhysicalExam.unity", OpenSceneMode.Single);
        log.AppendLine("## Scene 04");
        foreach (var n in new[] { "Station_1_Weight_Height", "Station_2_BP_EMR_Desk", "Station_3_Blood_Draw", "Station_4_Analyzer", "ExamStations", "BP_Monitor_Cuffs", "Blood_Collection_Set" })
        {
            var t = Find(n); if (!t) { log.AppendLine($"- {n}: missing"); continue; }
            log.AppendLine($"### {PathOf(t)}  bounds {B(t)}");
            foreach (Transform c in t) log.AppendLine($"  - {c.name} active {c.gameObject.activeSelf} pos {V(c.position)} bounds {B(c)} comps {Comps(c)}");
        }
        foreach (var n in new[] { "Medical_Waste_Bin", "Sharps_Container", "Sharps_Opening", "WastePoint", "BP_Btn_Start", "BP_Body", "BP_FrontPanel", "BP_Screen", "HeadPlate_Handle", "Stadiometer", "Chair_Doctor", "Chair_Patient", "Desk", "Exam_Bed" })
        {
            var t = Find(n); if (!t) { log.AppendLine($"- {n}: missing"); continue; }
            log.AppendLine($"- {PathOf(t)} pos {V(t.position)} rot {V(t.eulerAngles)} bounds {B(t)} comps {Comps(t)}");
        }
        var ctl = Object.FindFirstObjectByType<ExamStationsController>();
        if (ctl)
        {
            log.AppendLine($"- controller: headPlate {(ctl.headPlate ? PathOf(ctl.headPlate) : "-")} topY {ctl.headPlateTopY:F3} heightSlider {(ctl.heightSlider ? PathOf(ctl.heightSlider.transform) : "-")} tubeAtSet {(ctl.tubeAtSet ? V(ctl.tubeAtSet.position) : "-")} tubeAtAnalyzer {(ctl.tubeAtAnalyzer ? V(ctl.tubeAtAnalyzer.position) : "-")}");
            log.AppendLine($"- bedSeat {(ctl.bedSeat ? V(ctl.bedSeat.position) : "-")} bedFeet {(ctl.bedFeet ? V(ctl.bedFeet.position) : "-")} scaleSpot {(ctl.scaleSpot ? V(ctl.scaleSpot.position) : "-")} stadioSpot {(ctl.stadiometerSpot ? V(ctl.stadiometerSpot.position) : "-")}");
            log.AppendLine($"- cuffVisual {(ctl.cuffVisual ? PathOf(ctl.cuffVisual.transform) : "-")} tourniquetVisual {(ctl.tourniquetVisual ? PathOf(ctl.tourniquetVisual.transform) : "-")} tubeVisual {(ctl.tubeVisual ? PathOf(ctl.tubeVisual.transform) : "-")}");
            if (ctl.heightSlider) { var hs = ctl.heightSlider; log.AppendLine($"- slider topY {hs.topY:F3} plate pos {V(hs.transform.position)} bounds {B(hs.transform)} handle {(hs.handle ? PathOf(hs.handle.transform) + " " + B(hs.handle.transform) : "-")}"); }
        }
        var sp = Object.FindFirstObjectByType<CasePatientSpawner>();
        if (sp) log.AppendLine($"- spawner {V(sp.transform.position)} seat {(sp.seatPoint ? V(sp.seatPoint.position) + " fwd " + V(sp.seatPoint.forward) : "-")}");
        foreach (var b in Object.FindObjectsByType<TouchButton3D>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            log.AppendLine($"- TouchButton3D {PathOf(b.transform)} action {b.action} r {b.radius} pos {V(b.transform.position)}");
        foreach (var bt in Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            log.AppendLine($"- BloodTool {bt.tool} {PathOf(bt.transform)} pos {V(bt.transform.position)} bounds {B(bt.transform)} col {(bt.GetComponent<Collider>() ? bt.GetComponent<Collider>().bounds.size.ToString("F3") : "-")}");
        // rig: hand-related components
        var rig = Find("XR Rig Advanced");
        if (rig)
        {
            log.AppendLine($"### rig {V(rig.position)}");
            var types = rig.GetComponentsInChildren<MonoBehaviour>(true).Where(m => m).GroupBy(m => m.GetType().FullName).Select(g => $"{g.Key} x{g.Count()}");
            log.AppendLine("- types: " + string.Join(", ", types));
            foreach (var u in rig.GetComponentsInChildren<BNG.UITrigger>(true)) log.AppendLine($"- UITrigger {PathOf(u.transform)} active {u.gameObject.activeInHierarchy}");
            foreach (var g in rig.GetComponentsInChildren<BNG.Grabber>(true)) log.AppendLine($"- Grabber {PathOf(g.transform)} active {g.gameObject.activeInHierarchy}");
            foreach (var h in rig.GetComponentsInChildren<BNG.HandController>(true)) log.AppendLine($"- HandController {PathOf(h.transform)} active {h.gameObject.activeInHierarchy} smr {h.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length}");
            foreach (var s in rig.GetComponentsInChildren<SkinnedMeshRenderer>(true)) log.AppendLine($"- SMR {PathOf(s.transform)} active {s.gameObject.activeInHierarchy} mat {(s.sharedMaterial ? s.sharedMaterial.name : "-")}");
            foreach (var l in rig.GetComponentsInChildren<LineRenderer>(true)) log.AppendLine($"- Line {PathOf(l.transform)} active {l.gameObject.activeInHierarchy}");
            var input = Object.FindFirstObjectByType<BNG.InputBridge>(FindObjectsInactive.Include);
            if (input) log.AppendLine($"- InputBridge {PathOf(input.transform)} source {input.InputSource}");
            var pc = rig.GetComponentInChildren<BNG.BNGPlayerController>(true);
            if (pc) log.AppendLine($"- BNGPlayerController {PathOf(pc.transform)} CharacterControllerYOffset {pc.CharacterControllerYOffset} ElevateCameraHeight {pc.ElevateCameraHeight}");
        }
        // captures
        var sh = Object.FindFirstObjectByType<CasePatientSpawner>();
        var bp = Find("BP_Monitor_Cuffs"); var doc = Find("Chair_Doctor");
        if (bp && doc)
        {
            var eye = doc.position; eye.y = (sh ? sh.transform.position.y : 0) + 1.55f;
            Cap("dump04_bp.png", eye, B(bp).center, 55f, rig);
            Cap("dump04_bp_close.png", B(bp).center + (eye - B(bp).center).normalized * 0.6f + Vector3.up * 0.15f, B(bp).center, 55f, rig);
        }
        var set = Find("Blood_Collection_Set");
        if (set)
        {
            var c = B(set).center;
            var ctl2 = Object.FindFirstObjectByType<ExamStationsController>();
            Vector3 from = ctl2 && ctl2.anchorBlood ? ctl2.anchorBlood.position : c + Vector3.back;
            from.y = (sh ? sh.transform.position.y : 0) + 1.5f;
            Cap("dump04_tray.png", c + (from - c).normalized * 0.55f + Vector3.up * 0.25f, c, 55f, rig);
            if (ctl2 && ctl2.bedSeat) Cap("dump04_bed.png", from, ctl2.bedSeat.position, 65f, rig);
        }
        var stad = Object.FindFirstObjectByType<HeightSlider>();
        if (stad) Cap("dump04_stadio.png", stad.transform.position + new Vector3(0.9f, -0.5f, 0.9f), stad.transform.position + Vector3.down * 0.7f, 60f, rig);
        log.AppendLine();
    }

    // ------------------------------------------------------------------ scene 05
    static void Scene05()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_05_SelectPingPong.unity", OpenSceneMode.Single);
        log.AppendLine("## Scene 05");
        var shell = Find("Room_Shell");
        if (shell) { log.AppendLine($"### Room_Shell {PathOf(shell)} rot {V(shell.eulerAngles)}"); foreach (Transform c in shell) log.AppendLine($"  - {c.name} lp {V(c.localPosition)} ls {V(c.localScale)} bounds {B(c)}"); }
        var props = Find("HealthChoice_Props");
        if (props) { log.AppendLine("### props"); foreach (Transform c in props) log.AppendLine($"  - {c.name} bounds {B(c)} local-to-shell {(shell ? V(shell.InverseTransformPoint(B(c).center)) : "")}"); }
        foreach (var d in Object.FindObjectsByType<HealthRoomDoor>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            log.AppendLine($"- door {PathOf(d.transform)} pos {V(d.transform.position)} rot {V(d.transform.eulerAngles)} scale {V(d.transform.lossyScale)} bounds {B(d.transform)} hinge {V(d.hingeWorld)} open {d.openAngle} comps {Comps(d.transform)}");
            foreach (Transform c in d.transform) log.AppendLine($"  - {c.name} bounds {B(c)} comps {Comps(c)}");
            foreach (var col in d.GetComponentsInChildren<Collider>(true)) log.AppendLine($"  - collider {PathOf(col.transform)} {col.GetType().Name} {col.bounds.size.ToString("F2")} trigger {col.isTrigger}");
            var parent = d.transform.parent; if (parent) { log.AppendLine($"  parent {PathOf(parent)}"); foreach (Transform c in parent) log.AppendLine($"    - {c.name} bounds {B(c)}"); }
        }
        foreach (var t in scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Where(t => t.name.Contains("Sign") || t.name.Contains("Door") || t.name.Contains("RoomName") || t.name.Contains("3อ")))
            log.AppendLine($"- {PathOf(t)} pos {V(t.position)} bounds {B(t)} scale {V(t.lossyScale)} comps {Comps(t)}");
        var rig = Find("XR Rig Advanced");
        if (shell)
        {
            var c = shell.position;
            Cap("dump05_top.png", shell.TransformPoint(new Vector3(0, 6.5f, 5.6f)), shell.TransformPoint(new Vector3(0, 0, 5.6f)), 70f, rig);
            Cap("dump05_door_out.png", shell.TransformPoint(new Vector3(-1.45f, 1.6f, 1.3f)), shell.TransformPoint(new Vector3(-1.45f, 1.4f, 3.3f)), 70f, rig);
            Cap("dump05_inside.png", shell.TransformPoint(new Vector3(0, 1.6f, 3.6f)), shell.TransformPoint(new Vector3(0, 1.0f, 7f)), 80f, rig);
        }
        log.AppendLine();
    }

    // ------------------------------------------------------------------ scene 06
    static void Scene06()
    {
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_06_Result.unity", OpenSceneMode.Single);
        log.AppendLine("## Scene 06");
        var ctrl = Object.FindFirstObjectByType<ResultCaseController>();
        var rig = Find("XR Rig Advanced");
        if (ctrl && ctrl.txtName)
        {
            var screen = ctrl.txtName.canvas.rootCanvas.transform;
            log.AppendLine($"- screen {PathOf(screen)} pos {V(screen.position)} rot {V(screen.eulerAngles)} lossy {V(screen.lossyScale)} rect {((RectTransform)screen).rect.size}");
            var root = screen.root; log.AppendLine($"- root {PathOf(root)} bounds {B(root)}");
            for (var p = screen; p; p = p.parent) log.AppendLine($"  - up: {p.name} comps {Comps(p)}");
        }
        foreach (var t in scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Where(t => t.name.Contains("Wall") || t.name.Contains("Tablet") || t.name.Contains("PatientSpot")))
            log.AppendLine($"- {PathOf(t)} pos {V(t.position)} bounds {B(t)}");
        if (rig)
        {
            var eye = rig.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "CenterEyeAnchor");
            log.AppendLine($"- rig {V(rig.position)} rot {V(rig.eulerAngles)} eye {(eye ? V(eye.position) + " fwd " + V(eye.forward) : "-")}");
            if (eye) { var e = eye.position; e.y = rig.position.y + 1.6f; Cap("dump06_view.png", e, e + Flat(eye.forward), 90f, rig); }
        }
        log.AppendLine();
    }

    // ------------------------------------------------------------------ helpers
    static void Cap(string file, Vector3 eye, Vector3 target, float fov, Transform rig)
    {
        try { ClaudeSceneCapture.Capture(System.IO.Path.Combine(OutDir, file), eye, Quaternion.LookRotation(target - eye), fov, rig ? rig.gameObject : null); log.AppendLine($"- capture {file}"); }
        catch (Exception e) { log.AppendLine($"- capture {file} failed {e.Message}"); }
    }

    static Vector3 Flat(Vector3 v) { v.y = 0; return v.sqrMagnitude > 1e-5f ? v.normalized : Vector3.forward; }
    static string V(Vector3 v) => $"({v.x:F3},{v.y:F3},{v.z:F3})";
    static string PathOf(Transform t) { var s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
    static string Comps(Transform t) => string.Join(",", t.GetComponents<Component>().Where(c => c && !(c is Transform)).Select(c => c.GetType().Name));

    static Bounds B(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>(true).Where(r => !(r is ParticleSystemRenderer) && !r.GetComponentInParent<Canvas>(true)).ToArray();
        if (rs.Length == 0) return new Bounds(t.position, Vector3.zero);
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
    }

    static Transform Find(string name)
    {
        foreach (var r in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (r.name == name) return r.transform;
            var t = r.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == name);
            if (t) return t;
        }
        return null;
    }
}
