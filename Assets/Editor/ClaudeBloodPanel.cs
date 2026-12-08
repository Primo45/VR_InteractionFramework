// Scene 04: the blood-draw panel (ExamStations/Station3_Blood_Panel) stayed where the blood table used to be.
// This moves only that panel: against the wall behind the blood table, at eye height, above the instruments
// (so it does not cover them), turned to face the room. Its show/hide logic, buttons and texts are not touched.
// Menu: Tools > Claude Signs > Blood panel to the blood table (Scene 04)
// Log + pictures: SceneCaptures/blood_panel.md, blood_panel.png
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeBloodPanel
{
    const float EyeY = -1.42f;          // a little above eye height, so the panel clears the "เจาะเลือด" sign over the table
    const float FromWall = 0.10f;       // gap between the panel and the wall

    [MenuItem("Tools/Claude Signs/Blood panel to the blood table (Scene 04)")]
    static void Run()
    {
        var log = new StringBuilder("# Blood panel\n\n");
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        var panel = all.FirstOrDefault(t => t.name == "Station3_Blood_Panel") as RectTransform;
        var set = all.FirstOrDefault(t => t.name == "Blood_Collection_Set");
        if (!panel || !set) { log.AppendLine($"- panel {(bool)panel}, set {(bool)set}: missing"); Save(log); return; }

        var rs = set.GetComponentsInChildren<Renderer>(true).Where(r => r.enabled && !r.GetComponentInParent<Canvas>(true)).ToList();
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        var c = new Vector3(b.center.x, b.max.y, b.center.z);
        log.AppendLine($"- blood set at {b.center:F2}, top {b.max.y:F2}");

        // the nearest wall behind the table
        Physics.SyncTransforms();
        Vector3 best = Vector3.zero, normal = Vector3.zero; float bestD = 99f; string wallName = "";
        for (int a = 0; a < 360; a += 15)
        {
            var dir = Quaternion.Euler(0, a, 0) * Vector3.forward;
            foreach (var h in Physics.RaycastAll(c + Vector3.up * 0.4f, dir, 1.5f, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance))
            {
                if (h.collider.attachedRigidbody || h.collider.GetComponentInParent<Canvas>(true) || h.collider.transform.IsChildOf(set)) continue;
                if (Mathf.Abs(h.normal.y) > 0.3f) continue;
                if (h.distance < bestD) { bestD = h.distance; best = h.point; normal = h.normal; wallName = h.collider.name; }
                break;
            }
        }
        if (bestD > 1.4f) { log.AppendLine("- no wall found near the blood table; panel not moved"); Save(log); return; }
        normal.y = 0; normal.Normalize();
        log.AppendLine($"- wall {wallName} {bestD:F2} m from the set, facing {normal:F2}");

        // in front of that wall, straight behind the set, eye height; the panel's front faces the room
        var along = Vector3.ProjectOnPlane(c - best, normal);                 // set position along the wall
        var p = best + along + normal * FromWall; p.y = EyeY;
        var oldPos = panel.position;
        Undo.RecordObject(panel, "blood panel");
        panel.SetPositionAndRotation(p, Quaternion.LookRotation(-normal, Vector3.up));
        var fv = panel.GetComponent<FaceViewer>();
        if (fv) { Undo.RecordObject(fv, "blood panel"); fv.SetHome(p); EditorUtility.SetDirty(fv); }
        EditorUtility.SetDirty(panel);
        float ph = panel.rect.height * panel.lossyScale.y, pw = panel.rect.width * panel.lossyScale.x;
        log.AppendLine($"- panel moved {oldPos:F2} → {p:F2} ({Vector3.Distance(oldPos, p):F2} m), {pw:F2} × {ph:F2} m, bottom edge {p.y - ph / 2:F2} (instruments top {b.max.y:F2})");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine("- Scene 04 saved");

        var eye = new Vector3(c.x, -1.57f, c.z) + normal * 1.6f;
        var rig = all.FirstOrDefault(t => t.name == "XR Rig Advanced");
        var outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        try { ClaudeSceneCapture.Capture(Path.Combine(outDir, "blood_panel.png"), eye, Quaternion.LookRotation(new Vector3(c.x, (EyeY + b.max.y) / 2, c.z) - eye), 75f, rig ? rig.gameObject : null); }
        catch (System.Exception e) { log.AppendLine("- picture failed: " + e.Message); }
        Save(log);
    }

    static void Save(StringBuilder log)
    {
        var outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        Directory.CreateDirectory(outDir);
        File.WriteAllText(Path.Combine(outDir, "blood_panel.md"), log.ToString());
        Debug.Log(log.ToString());
    }
}
