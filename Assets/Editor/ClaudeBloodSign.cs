// Scene 04: the "เจาะเลือด" guide arrow + sign (InstrumentArrows/Arrow_Blood_Collection_Set) still floated where the
// blood set used to be. This puts it straight above the blood collection set on the blood table, where it is now.
// Only that one arrow moves (its rotation, size, bob and text stay the same).
// Menu: Tools > Claude Signs > Blood sign over the blood table (Scene 04)
// Log + picture: SceneCaptures/blood_sign.md, blood_sign.png
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeBloodSign
{
    const float Above = 0.35f;   // metres above the top of the blood set (same height the arrows had over their tools)

    [MenuItem("Tools/Claude Signs/Blood sign over the blood table (Scene 04)")]
    static void Run()
    {
        var log = new StringBuilder("# Blood sign\n\n");
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        var arrow = all.FirstOrDefault(t => t.name == "Arrow_Blood_Collection_Set" && t.parent && t.parent.name == "InstrumentArrows");
        var set = all.FirstOrDefault(t => t.name == "Blood_Collection_Set");
        if (!arrow || !set) { log.AppendLine($"- arrow {(bool)arrow}, set {(bool)set}: missing"); Save(log); return; }

        // the set's own meshes (not its name tags / canvases / guide arrows)
        var rs = set.GetComponentsInChildren<Renderer>(true)
            .Where(r => r.enabled && !(r is ParticleSystemRenderer) && !r.GetComponentInParent<Canvas>(true) && !r.GetComponentInParent<GuideArrow>(true))
            .ToList();
        if (rs.Count == 0) { log.AppendLine("- blood set has no meshes"); Save(log); return; }
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        var old = arrow.position;
        var p = new Vector3(b.center.x, b.max.y + Above, b.center.z);
        Undo.RecordObject(arrow, "blood sign");
        arrow.position = p;
        EditorUtility.SetDirty(arrow);
        log.AppendLine($"- blood set now at {b.center:F2} (top {b.max.y:F2}), size {b.size:F2}");
        log.AppendLine($"- sign moved {old:F2} → {p:F2} ({Vector3.Distance(old, p):F2} m)");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine("- Scene 04 saved");

        // picture from in front of the table, at eye height
        var fwd = Vector3.ProjectOnPlane(arrow.forward, Vector3.up).normalized;
        if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward;
        var eye = new Vector3(b.center.x, b.max.y + 0.75f, b.center.z) - fwd * 1.8f;
        var rig = all.FirstOrDefault(t => t.name == "XR Rig Advanced");
        var outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        try { ClaudeSceneCapture.Capture(Path.Combine(outDir, "blood_sign.png"), eye, Quaternion.LookRotation(b.center - eye), 70f, rig ? rig.gameObject : null); }
        catch (System.Exception e) { log.AppendLine("- picture failed: " + e.Message); }
        // a second view from the other side, in case the sign faces away from that camera
        var eye2 = new Vector3(b.center.x, b.max.y + 0.75f, b.center.z) + fwd * 1.8f;
        try { ClaudeSceneCapture.Capture(Path.Combine(outDir, "blood_sign_2.png"), eye2, Quaternion.LookRotation(b.center - eye2), 70f, rig ? rig.gameObject : null); }
        catch (System.Exception e) { log.AppendLine("- picture 2 failed: " + e.Message); }
        Save(log);
    }

    static void Save(StringBuilder log)
    {
        var outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        Directory.CreateDirectory(outDir);
        File.WriteAllText(Path.Combine(outDir, "blood_sign.md"), log.ToString());
        Debug.Log(log.ToString());
    }
}
