// Scene 04 audit for the 9-point clinic fix list: layout of every station, panels and how they follow the player,
// instrument colliders / grab setup, laser-pointer setup, plus pictures (top view + one per station from where the
// player stands).
// Menu: Tools > Claude Look > Exam: room audit (Scene 04)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using BNG;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeRoomAudit
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    static string OutDir => System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "audit");
    static string PathOf(Transform x) => x.parent ? PathOf(x.parent) + "/" + x.name : x.name;

    static string Bounds(GameObject g)
    {
        var rs = g.GetComponentsInChildren<Renderer>(true).Where(r => !(r is ParticleSystemRenderer) && !(r is LineRenderer) && !r.GetComponentInParent<Canvas>(true)).ToList();
        if (rs.Count == 0) return "no mesh";
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        return $"mesh c{b.center:F2} s{b.size:F2} (y {b.min.y:F2}..{b.max.y:F2})";
    }

    static string Comps(GameObject g) => string.Join(",", g.GetComponents<Component>().Where(c => c && !(c is Transform)).Select(c =>
    {
        var n = c.GetType().Name;
        if (c is Collider col) n += $"({(col.isTrigger ? "trig " : "")}{(col.enabled ? "" : "off ")}c{col.bounds.center:F2} s{col.bounds.size:F2})";
        if (c is Behaviour be && !be.enabled) n += "(disabled)";
        return n;
    }));

    static void Tree(StringBuilder log, Transform t, int depth, int max)
    {
        log.AppendLine($"{new string(' ', depth * 2)}- {t.name} {(t.gameObject.activeSelf ? "" : "[off] ")}pos{t.position:F2} rot{t.eulerAngles:F0} {Bounds(t.gameObject)} [{Comps(t.gameObject)}]");
        if (depth >= max) { if (t.childCount > 0) log.AppendLine($"{new string(' ', depth * 2 + 2)}… {t.childCount} children"); return; }
        foreach (Transform c in t) Tree(log, c, depth + 1, max);
    }

    static string Fields(Object o)
    {
        if (!o) return "-";
        var sb = new StringBuilder();
        foreach (var f in o.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance))
        {
            var v = f.GetValue(o);
            string s = v is Object uo ? (uo ? uo.name : "null") : v?.ToString();
            if (s != null && s.Length > 60) s = s.Substring(0, 60);
            sb.Append($"{f.Name}={s}; ");
        }
        return sb.ToString();
    }

    [MenuItem("Tools/Claude Look/Exam: room audit (Scene 04)")]
    static void Run()
    {
        Directory.CreateDirectory(OutDir);
        var log = new StringBuilder("# Scene 04 room audit\n\n");
        if (Application.isPlaying) { Debug.LogWarning("stop play"); return; }
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.path != Scene04) scene = EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        var c = Object.FindFirstObjectByType<ExamStationsController>(FindObjectsInactive.Include);

        log.AppendLine("## Controller fields");
        log.AppendLine(Fields(c));
        log.AppendLine();
        log.AppendLine("## Anchors / places");
        foreach (var (n, t) in new[] { ("anchorAnthro", c.anchorAnthro), ("anchorBP", c.anchorBP), ("anchorBlood", c.anchorBlood), ("anchorAnalyzer", c.anchorAnalyzer), ("scaleSpot", c.scaleSpot), ("stadiometerSpot", c.stadiometerSpot), ("bedSeat", c.bedSeat), ("bedFeet", c.bedFeet), ("headPlate", c.headPlate), ("alcoholBottleTop", c.alcoholBottleTop), ("wastePoint", c.wastePoint), ("sharpsPoint", c.sharpsPoint) })
            log.AppendLine($"- {n}: {(t ? PathOf(t) + " " + t.position.ToString("F2") : "null")}");
        var sp = c.spawner;
        if (sp) log.AppendLine($"- spawner: {Fields(sp)}");
        foreach (var f in sp.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance).Where(f => f.FieldType == typeof(Transform)))
        { var tt = f.GetValue(sp) as Transform; if (tt) log.AppendLine($"  - spawner.{f.Name} {tt.position:F2} rot{tt.eulerAngles:F0}"); }

        log.AppendLine("\n## Station panels");
        foreach (var (n, p) in new[] { ("panelAnthro", c.panelAnthro), ("panelBP", c.panelBP), ("panelBlood", c.panelBlood), ("panelAnalyzer", c.panelAnalyzer), ("panelEMR", c.panelEMR) })
        {
            if (!p) { log.AppendLine($"- {n}: null"); continue; }
            var rt = p.GetComponent<RectTransform>();
            log.AppendLine($"- {n}: {PathOf(p.transform)} pos{p.transform.position:F2} rot{p.transform.eulerAngles:F0} scale{p.transform.lossyScale.x:F4} size {(rt ? rt.rect.size.ToString("F0") : "-")} [{Comps(p)}]");
            foreach (var comp in p.GetComponentsInParent<MonoBehaviour>(true).Where(m => m is FaceViewer || m is GazeFollowPanel || m.GetType().Name.Contains("Follow")))
                log.AppendLine($"  - {comp.GetType().Name} on {comp.name}: {Fields(comp)}");
        }
        log.AppendLine("\n## All FaceViewer / GazeFollowPanel / CanvasFollowCamera in the scene");
        foreach (var m in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(m => m is FaceViewer || m is GazeFollowPanel || m is CanvasFollowCamera))
            log.AppendLine($"- {m.GetType().Name} {PathOf(m.transform)} pos{m.transform.position:F2} active {m.gameObject.activeInHierarchy}: {Fields(m)}");

        log.AppendLine("\n## Medical_Equipment");
        var me = all.FirstOrDefault(t => t.name == "Medical_Equipment" && t.parent == null);
        if (me) Tree(log, me, 0, 3);
        log.AppendLine("\n## ExamStations");
        var es = all.FirstOrDefault(t => t.name == "ExamStations" && t.parent == null);
        if (es) Tree(log, es, 0, 2);
        log.AppendLine("\n## NewDoc_Room (furniture)");
        var room = all.FirstOrDefault(t => t.name == "NewDoc_Room" && t.parent == null);
        if (room) Tree(log, room, 0, 1);
        foreach (var rn in new[] { "NewDoc_FrontWall", "NewDoc_BP_SideTable", "NewDoc_Chairs", "CasePatient", "HistoryFolder", "InstrumentArrows", "BMI_Pointer", "CuffHomeMarker", "ExamToolbar", "NextPanel" })
        { var t = all.FirstOrDefault(x => x.name == rn && x.parent == null); if (t) Tree(log, t, 0, 1); }

        log.AppendLine("\n## Scale / stadiometer / buttons (detail)");
        foreach (var t in all.Where(t => new[] { "Zero", "Scale", "Stadio", "HeadPlate", "Head_Plate", "Handle", "TouchButton", "Btn_On", "Green" }.Any(k => t.name.Contains(k))))
            log.AppendLine($"- {PathOf(t)} {(t.gameObject.activeInHierarchy ? "" : "[off] ")}pos{t.position:F3} rot{t.eulerAngles:F0} {Bounds(t.gameObject)} [{Comps(t.gameObject)}]");
        foreach (var tb in Object.FindObjectsByType<TouchButton3D>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            log.AppendLine($"- TouchButton3D {PathOf(tb.transform)} action {tb.action} radius {tb.radius} cap {(tb.cap ? tb.cap.name : "-")}");
        if (c.heightSlider) log.AppendLine($"- HeightSlider {PathOf(c.heightSlider.transform)} topY {c.heightSlider.topY:F3} handle {(c.heightSlider.handle ? PathOf(c.heightSlider.handle.transform) + " " + Comps(c.heightSlider.handle.gameObject) : "-")}");

        log.AppendLine("\n## Blood tools (BloodTool)");
        foreach (var bt in Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var g = bt.GetComponent<Grabbable>();
            log.AppendLine($"- {bt.tool} {PathOf(bt.transform)} {(bt.gameObject.activeInHierarchy ? "" : "[off] ")}pos{bt.transform.position:F3} {Bounds(bt.gameObject)} [{Comps(bt.gameObject)}]");
            if (g) log.AppendLine($"  grab: type {g.GrabButton}/{g.Grabtype} physics {g.GrabPhysics} mech {g.GrabMechanic} parentToHands {g.ParentToHands} snapHand {g.SnapHandModel} remote {g.RemoteGrabbable} points {g.GrabPoints?.Count}");
            log.AppendLine($"  fields: {Fields(bt)}");
        }

        log.AppendLine("\n## Laser pointer / UI input");
        foreach (var m in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(m => m.GetType().Name.Contains("UIPointer") || m.GetType().Name.Contains("VRUISystem") || m.GetType().Name.Contains("Raycaster") || m.GetType().Name.Contains("PointerEvents") || m.GetType().Name.Contains("UITrigger")))
            log.AppendLine($"- {m.GetType().Name} {PathOf(m.transform)} active {m.gameObject.activeInHierarchy} enabled {m.enabled}: {Fields(m)}");

        log.AppendLine("\n## Player rig start");
        var rig = all.FirstOrDefault(t => t.name == "XR Rig Advanced");
        if (rig) log.AppendLine($"- XR Rig Advanced {rig.position:F2} rot{rig.eulerAngles:F0}");
        Write(log, "audit.md");

        // pictures
        var hide = rig ? rig.gameObject : null;
        Vector3 rc = room ? room.position : Vector3.zero;
        var rr = room ? room.GetComponentsInChildren<Renderer>().Select(r => r.bounds).ToList() : new List<UnityEngine.Bounds>();
        if (rr.Count > 0) { var b = rr[0]; foreach (var x in rr) b.Encapsulate(x); rc = b.center; log.AppendLine($"- room bounds {b.center:F2} {b.size:F2}"); }
        ClaudeSceneCapture.Capture(System.IO.Path.Combine(OutDir, "top.png"), rc + Vector3.up * 5.5f, Quaternion.Euler(90, 0, 0), 60f, hide);
        foreach (var (n, a) in new[] { ("anthro", c.anchorAnthro), ("bp", c.anchorBP), ("blood", c.anchorBlood), ("analyzer", c.anchorAnalyzer) })
        {
            if (!a) continue;
            // eye 1.6 m above the floor, 1.2 m back from the anchor towards the room centre, looking at the anchor
            var floorY = rc.y - (rr.Count > 0 ? 1.4f : 0f);
            var dir = a.position - rc; dir.y = 0; if (dir.sqrMagnitude < 1e-3f) dir = Vector3.forward;
            var eye = a.position - dir.normalized * 1.3f; eye.y = a.position.y + 0.3f;
            ClaudeSceneCapture.Capture(System.IO.Path.Combine(OutDir, $"station_{n}.png"), eye, Quaternion.LookRotation(a.position - eye + Vector3.down * 0.25f), 70f, hide);
        }
        Write(log, "audit.md");
    }

    static void Write(StringBuilder log, string f) { File.WriteAllText(System.IO.Path.Combine(OutDir, f), log.ToString()); }
}
