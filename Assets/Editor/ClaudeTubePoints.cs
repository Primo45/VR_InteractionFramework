// Scene 04: the blood-tube places (ExamStations/TubeAtSet = where the filled tube stands after the draw,
// ExamStations/TubeAtAnalyzer = the tube inside the analyzer) stayed where the blood table used to be.
// This puts them back on the blood collection set (in the tube rack) and on the analyzer, and makes them children of
// that equipment, so they move together with it from now on.
// Menu: Tools > Claude Signs > Tube places follow the equipment (Scene 04)
// Log: SceneCaptures/tube_points.md
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeTubePoints
{
    [MenuItem("Tools/Claude Signs/Tube places follow the equipment (Scene 04)")]
    static void Run()
    {
        var log = new StringBuilder("# Tube places\n\n");
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        Transform F(string n) => all.FirstOrDefault(t => t && t.name == n);
        var c = Object.FindFirstObjectByType<ExamStationsController>(FindObjectsInactive.Include);
        var set = F("Blood_Collection_Set"); var rack = F("Tube_Rack"); var an = F("Blood_Analyzer");
        var atSet = c ? c.tubeAtSet : F("TubeAtSet"); var atAn = c ? c.tubeAtAnalyzer : F("TubeAtAnalyzer");
        var tube = F("BloodTube");
        log.AppendLine($"- set {(bool)set}, rack {(bool)rack}, analyzer {(bool)an}, tube {(bool)tube}, points {(bool)atSet}/{(bool)atAn}");
        if (!set || !atSet || !atAn) { Save(log); return; }

        // how far the tube's pivot is above its bottom (so a tube placed at a point stands on the surface)
        float pivotUp = 0.05f;
        if (tube)
        {
            var rs = tube.GetComponentsInChildren<Renderer>(true).Where(r => r.enabled && !r.GetComponentInParent<Canvas>(true)).ToList();
            if (rs.Count > 0) { var tb = rs[0].bounds; foreach (var r in rs) tb.Encapsulate(r.bounds); pivotUp = Mathf.Clamp(tube.position.y - tb.min.y, 0f, 0.12f); }
        }
        log.AppendLine($"- tube pivot {pivotUp * 100:0.0} cm above its bottom");

        // in the rack of the blood set (or on the set's tray when there is no rack)
        var holder = rack ? rack : set;
        var hb = Bounds(holder);
        Undo.SetTransformParent(atSet, set, "tube places");
        Undo.RecordObject(atSet, "tube places");
        atSet.position = new Vector3(hb.center.x, hb.min.y + 0.01f + pivotUp, hb.center.z);
        log.AppendLine($"- TubeAtSet → in {holder.name} at {atSet.position:F2} (child of {set.name})");

        if (an)
        {
            var ab = Bounds(an);
            Undo.SetTransformParent(atAn, an, "tube places");
            Undo.RecordObject(atAn, "tube places");
            atAn.position = new Vector3(ab.center.x, ab.max.y + pivotUp, ab.center.z);
            log.AppendLine($"- TubeAtAnalyzer → on top of {an.name} at {atAn.position:F2} (child of {an.name})");
        }
        else log.AppendLine("- no Blood_Analyzer found: TubeAtAnalyzer left where it was");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine("- Scene 04 saved");
        Save(log);
    }

    static Bounds Bounds(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>(true).Where(r => r.enabled && !r.GetComponentInParent<Canvas>(true)).ToList();
        if (rs.Count == 0) return new Bounds(t.position, Vector3.one * 0.05f);
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    static void Save(StringBuilder log)
    {
        var outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        Directory.CreateDirectory(outDir);
        File.WriteAllText(Path.Combine(outDir, "tube_points.md"), log.ToString());
        Debug.Log(log.ToString());
    }
}
