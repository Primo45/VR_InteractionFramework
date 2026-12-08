#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Scene 06: makes the result tablet ("สรุปผลการประเมิน") bigger so it is easy to read.
/// Only the tablet's own scale changes (layout and texts stay as they are), and the patient keep-clear angle
/// grows with it so the bigger tablet still does not cover the patient. Safe to run again (sets, never multiplies twice).
/// </summary>
public static class ClaudeResultBigger
{
    const float OriginalScale = 1.9585f;
    const float Factor = 1.45f;
    const float OriginalClear = 24f;

    [MenuItem("Tools/Claude Result/Make the tablet bigger (Scene 06)")]
    static void Run()
    {
        var scene = EditorSceneManager.GetActiveScene();
        var log = new System.Text.StringBuilder("# Result tablet bigger\n\n");
        var tab = GameObject.Find("ResultTabletPivot/ResultTablet");
        if (!tab) { Debug.LogError("[Claude] ResultTablet not found — open Scene 06 first"); return; }
        Undo.RecordObject(tab.transform, "Result tablet bigger");
        log.Append($"- scale before {tab.transform.localScale.x:F4}\n");
        tab.transform.localScale = Vector3.one * OriginalScale * Factor;
        log.Append($"- scale now {tab.transform.localScale.x:F4} (×{Factor})\n");

        var follow = tab.transform.parent.GetComponent<GazeFollowPanel>();
        if (follow)
        {
            Undo.RecordObject(follow, "Result tablet bigger");
            // half the extra width (0.85 m → 1.23 m) at 0.9 m is about 9°
            follow.clearAngle = OriginalClear + 9f;
            log.Append($"- keep-clear angle from the patient {follow.clearAngle}°\n");
        }
        var screen = tab.transform.Find("Screen") as RectTransform;
        if (screen)
        {
            var w = Vector3.Scale(screen.rect.size, screen.lossyScale);
            log.Append($"- screen now {w.x:F2} × {w.y:F2} m\n");
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.Append($"- {scene.name} saved\n");
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/result_bigger.md", log.ToString());
        Debug.Log("[Claude] result tablet bigger");
    }

    [MenuItem("Tools/Claude Result/Tablet always in front of the patient (Scene 06)")]
    static void InFront()
    {
        var scene = EditorSceneManager.GetActiveScene();
        var pivot = GameObject.Find("ResultTabletPivot");
        var follow = pivot ? pivot.GetComponent<GazeFollowPanel>() : null;
        if (!follow) { Debug.LogError("[Claude] ResultTabletPivot / GazeFollowPanel not found — open Scene 06 first"); return; }
        Undo.RecordObject(follow, "Tablet in front of the patient");
        follow.stayInFrontOfPatient = true;
        follow.patientGap = 0.15f;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/result_infront.md", $"# Tablet in front of the patient\n\n- stayInFrontOfPatient {follow.stayInFrontOfPatient}, gap {follow.patientGap} m, min distance {follow.minDistance} m\n- {scene.name} saved\n");
        Debug.Log("[Claude] tablet stays in front of the patient");
    }
}
#endif
