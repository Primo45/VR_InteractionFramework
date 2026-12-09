#if UNITY_EDITOR
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Scene 04 after the room was made smaller: a panel / point that followed its furniture but ended up inside or behind
/// a wall (it hung on the old wall, further out than its furniture) is brought back in front of the new wall, keeping
/// its old distance from the wall. Log: SceneCaptures/room80_fix.md
/// </summary>
public static class ClaudeRoomFix04
{
    const float nLx = -2.40f, nRx = 2.40f, nLz = 4.12f, nRz = 8.12f;
    const float Lx = -3.00f, Rx = 3.00f, Lz = 3.62f, Rz = 8.62f;

    [MenuItem("Tools/Claude Props/Room 80 - panels inside the walls (Scene 04)")]
    public static void Run()
    {
        var log = new StringBuilder("# Room 80: panels and points inside the new walls\n\n");
        var scene = EditorSceneManager.GetActiveScene();
        var roots = scene.GetRootGameObjects();
        var list = roots.Where(g => g.name == "ExamStations" || g.name == "InstrumentArrows").SelectMany(g => g.transform.Cast<Transform>())
            .Concat(roots.Where(g => new[] { "XR Rig Advanced", "CasePatient", "HistoryFolder", "HistoryReadyBanner", "BMI_Pointer", "CaseAnalysis", "CuffHomeMarker", "ExamToolbar", "NextPanel" }.Contains(g.name)).Select(g => g.transform));
        int n = 0;
        foreach (var t in list)
        {
            var p = t.position;
            if (p.sqrMagnitude < 1e-4f) continue;
            var q = p;
            // how far it hung in front of the old wall is kept in front of the new one
            if (q.x < nLx - 0.005f) q.x = nLx + Mathf.Max(0.05f, q.x - Lx);
            if (q.x > nRx + 0.005f) q.x = nRx - Mathf.Max(0.05f, Rx - q.x);
            if (q.z < nLz - 0.005f) q.z = nLz + Mathf.Max(0.05f, q.z - Lz);
            if (q.z > nRz + 0.005f) q.z = nRz - Mathf.Max(0.05f, Rz - q.z);
            if ((q - p).sqrMagnitude < 1e-6f) continue;
            Undo.RecordObject(t, "room 80 fix"); t.position = q;
            var fv = t.GetComponent<FaceViewer>(); if (fv) fv.SetHome(q);
            log.Append($"- {t.name}: {p:F2} -> {q:F2}\n"); n++;
        }
        log.Append($"- {n} moved back inside\n");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/room80_fix.md", log.ToString());
        Debug.Log("[Claude] room 80 fix: " + n);
    }
}
#endif
