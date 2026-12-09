#if UNITY_EDITOR
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Scene 04, blood analyzer only: the analyzer canvas (Station4_Analyzer_Panel) is fixed flat on the wall, in the
/// same wall spot as the blood-draw canvas (the game shows only one of the two at a time: the blood canvas at the
/// blood table, the analyzer canvas while the tube goes into the analyzer). Its FaceViewer (turn / slide toward the
/// player) is switched off for this one panel; every other panel is left exactly as it is.
/// The wall right behind the analyzer is covered by the X-ray light box and the IV pole, so that spot is not used.
/// </summary>
public static class ClaudeAnalyzerPanelWall
{
    [MenuItem("Tools/Claude Props/Analyzer canvas flat on the wall (Scene 04)")]
    public static void Run()
    {
        var log = new StringBuilder("# Analyzer canvas on the wall\n\n");
        var scene = EditorSceneManager.GetActiveScene();
        if (!scene.name.Contains("Scene_04")) { Debug.LogError("[Claude] open Scene_04_PhysicalExam first"); return; }
        var c = Object.FindFirstObjectByType<ExamStationsController>(FindObjectsInactive.Include);
        var panel = c ? c.panelAnalyzer : null;
        var blood = c ? c.panelBlood : null;
        if (!panel || !blood) { Debug.LogError("[Claude] analyzer / blood panel not found"); return; }
        var t = panel.transform; var b = blood.transform;
        log.Append($"- {panel.name} before: {t.position:F3} rot {t.eulerAngles:F0}\n");
        log.Append($"- blood-draw canvas on the wall: {b.position:F3} rot {b.eulerAngles:F0}\n");

        Undo.RecordObject(t, "analyzer canvas on the wall");
        // same wall spot and facing; 4 mm further into the room so the two never fight for the same plane
        t.rotation = b.rotation;
        t.position = b.position - b.forward * 0.004f;
        var fv = panel.GetComponent<FaceViewer>();
        if (fv) { Undo.RecordObject(fv, "no turn"); fv.enabled = false; fv.SetHome(t.position); log.Append("- FaceViewer switched off for the analyzer canvas only (stays flat on the wall)\n"); }
        var gf = panel.GetComponent<GazeFollowPanel>();
        if (gf && gf.enabled) { Undo.RecordObject(gf, "no follow"); gf.enabled = false; log.Append("- GazeFollowPanel switched off for the analyzer canvas only\n"); }

        var an = GameObject.Find("Blood_Analyzer");
        if (an) { var d = t.position - an.transform.position; d.y = 0; log.Append($"- {d.magnitude:F2} m (flat) from the analyzer (the game re-places it only beyond {c.panelFollowDistance:F1} m)\n"); }
        var rt = (RectTransform)t; var cs = new Vector3[4]; rt.GetWorldCorners(cs);
        log.Append($"- after: {t.position:F3} rot {t.eulerAngles:F0}; bottom y {Mathf.Min(cs[0].y, cs[3].y):F3}, top y {Mathf.Max(cs[1].y, cs[2].y):F3}, {Vector3.Distance(cs[0], cs[3]):F2} m wide\n");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.Append($"- {scene.name} saved\n");

        // picture as the player sees it at the blood table (only the analyzer canvas shown)
        bool wasA = panel.activeSelf, wasB = blood.activeSelf;
        panel.SetActive(true); blood.SetActive(false);
        var stand = c.anchorAnalyzer ? c.anchorAnalyzer.position : c.anchorBlood ? c.anchorBlood.position : t.position - t.forward * 1.2f;
        var eye = new Vector3(stand.x, t.position.y - 0.15f, stand.z);
        Shot(eye, t.position + Vector3.down * 0.35f, "SceneCaptures/analyzer_panel_wall.png");
        panel.SetActive(wasA); blood.SetActive(wasB);
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/analyzer_panel_wall.md", log.ToString());
        Debug.Log("[Claude] analyzer canvas on the wall");
    }

    static void Shot(Vector3 eye, Vector3 at, string file)
    {
        Directory.CreateDirectory("SceneCaptures");
        var go = new GameObject("tmpcam"); var cam = go.AddComponent<Camera>();
        cam.transform.position = eye; cam.transform.LookAt(at); cam.fieldOfView = 75; cam.nearClipPlane = 0.02f;
        var rt = new RenderTexture(1280, 1000, 24); cam.targetTexture = rt; cam.Render();
        RenderTexture.active = rt; var tex = new Texture2D(1280, 1000, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 1000), 0, 0); tex.Apply(); RenderTexture.active = null;
        File.WriteAllBytes(file, tex.EncodeToPNG());
        cam.targetTexture = null; Object.DestroyImmediate(rt); Object.DestroyImmediate(go); Object.DestroyImmediate(tex);
    }
}
#endif
