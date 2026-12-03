// Second look: tables under the BP monitor and the blood set, top-down shots of both corners (Scene 04).
// Menu: Tools > Claude Look > Dump: tables + top views (Scene 04)
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeBigDump2
{
    static string OutDir => System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    [MenuItem("Tools/Claude Look/Dump: tables + top views (Scene 04)")]
    public static void Run()
    {
        var log = new StringBuilder("# tables + top views\n\n");
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene("Assets/_Scenes/Scene_04_PhysicalExam.unity", OpenSceneMode.Single);
        var rig = GameObject.Find("XR Rig Advanced");
        var ctl = Object.FindFirstObjectByType<ExamStationsController>();
        log.AppendLine($"- anchors: anthro {P(ctl.anchorAnthro)} bp {P(ctl.anchorBP)} blood {P(ctl.anchorBlood)} analyzer {P(ctl.anchorAnalyzer)}");
        foreach (var n in new[] { "BP_Body", "Blood_Collection_Set", "Blood_Analyzer", "Sharps_Container", "Medical_Waste_Bin", "Digital_Scale", "Stadiometer" })
        {
            var t = All().FirstOrDefault(x => x.name == n); if (!t) continue;
            var b = B(t);
            var under = Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)
                .Where(r => !r.transform.IsChildOf(t) && !t.IsChildOf(r.transform) && r.bounds.min.x <= b.center.x && r.bounds.max.x >= b.center.x && r.bounds.min.z <= b.center.z && r.bounds.max.z >= b.center.z && r.bounds.max.y <= b.min.y + 0.03f && r.bounds.max.y >= b.min.y - 0.12f)
                .OrderBy(r => r.bounds.size.x * r.bounds.size.z).Take(4);
            log.AppendLine($"### {n} bounds {b.center:F3} size {b.size:F3}");
            foreach (var r in under) log.AppendLine($"  - under: {Path(r.transform)} top {r.bounds.max.y:F3} bounds min {r.bounds.min:F3} max {r.bounds.max:F3} col {(r.GetComponent<Collider>() ? r.GetComponent<Collider>().GetType().Name : "-")}");
        }
        // everything with colliders near the BP corner and blood corner (for the walkway)
        foreach (var (name, c) in new[] { ("bp", new Vector3(-1.6f, -3.195f, 5.0f)), ("blood", new Vector3(2.0f, -3.195f, 7.3f)) })
        {
            Cap($"top04_{name}.png", c + Vector3.up * 4.2f + new Vector3(0, 0, -0.01f), c, 60f, rig);
            log.AppendLine($"### renderers within 1.6 m of the {name} corner (top > floor+0.3)");
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Where(r => r.enabled && Vector2.Distance(new Vector2(r.bounds.center.x, r.bounds.center.z), new Vector2(c.x, c.z)) < 1.6f && r.bounds.size.magnitude > 0.25f && r.bounds.max.y > c.y + 0.3f && r.bounds.size.magnitude < 4f))
                log.AppendLine($"  - {Path(r.transform)} min {r.bounds.min:F2} max {r.bounds.max:F2}");
        }
        var sp = Object.FindFirstObjectByType<CasePatientSpawner>();
        if (sp && sp.seatPoint) Cap("top04_patient.png", sp.seatPoint.position + new Vector3(0, 3.6f, -0.01f), sp.seatPoint.position, 70f, rig);
        File.WriteAllText(System.IO.Path.Combine(OutDir, "dump2.md"), log.ToString());
        Debug.Log("[ClaudeBigDump2] written");
    }

    static System.Collections.Generic.IEnumerable<Transform> All() => UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true));
    static string P(Transform t) => t ? t.position.ToString("F3") : "-";
    static string Path(Transform t) { var s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
    static Bounds B(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>(true).Where(r => !r.GetComponentInParent<Canvas>(true)).ToArray();
        if (rs.Length == 0) return new Bounds(t.position, Vector3.zero);
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
    }
    static void Cap(string file, Vector3 eye, Vector3 target, float fov, GameObject rig)
    {
        ClaudeSceneCapture.Capture(System.IO.Path.Combine(OutDir, file), eye, Quaternion.LookRotation(target - eye, Vector3.forward), fov, rig);
    }
}
