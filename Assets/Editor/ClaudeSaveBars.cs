#if UNITY_EDITOR
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Scene 04: puts the green "บันทึกข้อมูล" bar (SaveExamButton) back on every station panel that lost it, copied from
/// the one still on the BP panel. It sits on the same row as the red "สิ้นสุดการตรวจร่างกาย" bar, side by side
/// (the red bar stays; both are scaled down a little only where the panel is too narrow for two).
/// Safe to run again: a panel that already has its bar is left alone.
/// </summary>
public static class ClaudeSaveBars
{
    [MenuItem("Tools/Claude Props/Green save button on every station panel (Scene 04)")]
    static void Run()
    {
        var log = new StringBuilder("# Green save bars\n\n");
        var scene = EditorSceneManager.GetActiveScene();
        if (!scene.name.Contains("Scene_04")) { Debug.LogError("[Claude] open Scene_04_PhysicalExam first"); return; }
        var c = Object.FindFirstObjectByType<ExamStationsController>(FindObjectsInactive.Include);
        var template = Object.FindObjectsByType<SaveExamButton>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
        if (!c || !template) { Debug.LogError("[Claude] controller / a green save bar to copy not found"); return; }
        log.Append($"- copying {Path(template.transform)}\n");
        var trt = (RectTransform)template.transform;
        float barW = trt.sizeDelta.x;

        foreach (var panel in new[] { c.panelAnthro, c.panelBP, c.panelBlood, c.panelAnalyzer })
        {
            if (!panel) continue;
            if (panel.GetComponentInChildren<SaveExamButton>(true)) { log.Append($"- {panel.name}: has its green bar already\n"); continue; }
            var end = panel.transform.Find("EndExamBar") as RectTransform;
            if (!end) { log.Append($"- {panel.name}: no EndExamBar, skipped\n"); continue; }
            var prt = (RectTransform)panel.transform;
            float W = prt.rect.width;

            var copy = Object.Instantiate(template.gameObject, panel.transform, false);
            Undo.RegisterCreatedObjectUndo(copy, "save bar");
            copy.name = "SaveExamBar";
            var srt = (RectTransform)copy.transform;
            srt.anchorMin = end.anchorMin; srt.anchorMax = end.anchorMax; srt.pivot = end.pivot;
            srt.sizeDelta = new Vector2(barW, end.sizeDelta.y);
            // just above the confirm overlay in drawing order, like on the BP panel: keep it right after the red bar
            copy.transform.SetSiblingIndex(end.GetSiblingIndex() + 1);

            const float gap = 24f, margin = 30f;
            float need = end.sizeDelta.x + barW + gap;
            float s = Mathf.Min(1f, (W - 2f * margin) / need);
            Undo.RecordObject(end, "end bar");
            end.localScale = Vector3.one * s;
            srt.localScale = Vector3.one * s;
            float left = (W - need * s) / 2f;                                  // the pair, centred on the panel
            float endX = left + end.pivot.x * end.sizeDelta.x * s;
            float saveX = left + (end.sizeDelta.x + gap) * s + srt.pivot.x * barW * s;
            // anchoredPosition is measured from the anchor; the bars are anchored at the panel's left (or centre)
            float anchorX = end.anchorMin.x * W;
            end.anchoredPosition = new Vector2(endX - anchorX, end.anchoredPosition.y);
            srt.anchoredPosition = new Vector2(saveX - anchorX, end.anchoredPosition.y);
            var sb = copy.GetComponent<SaveExamButton>();
            log.Append($"- {panel.name} (width {W:F0}): green bar added beside the red one, scale {s:F2}; red at x {end.anchoredPosition.x:F0}, green at x {srt.anchoredPosition.x:F0}, y {end.anchoredPosition.y:F0}; button {(sb && sb.button ? sb.button.name : "MISSING")}, feedback {(sb && sb.feedback ? sb.feedback.name : "MISSING")}\n");
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.Append($"- {scene.name} saved\n");

        // pictures of each panel (all switched on just for the picture)
        foreach (var panel in new[] { c.panelAnthro, c.panelBP, c.panelBlood, c.panelAnalyzer })
        {
            if (!panel) continue;
            bool was = panel.activeSelf; panel.SetActive(true);
            var conf = panel.transform.Find("EndExamConfirm"); bool confWas = conf && conf.gameObject.activeSelf; if (conf) conf.gameObject.SetActive(false);
            var bars = panel.GetComponentsInChildren<SaveExamButton>(true);
            foreach (var b in bars) if (b.button) b.button.gameObject.SetActive(true);
            Canvas.ForceUpdateCanvases();
            var rt = (RectTransform)panel.transform; var cs = new Vector3[4]; rt.GetWorldCorners(cs);
            var mid = (cs[0] + cs[2]) / 2f; float h = Vector3.Distance(cs[0], cs[1]);
            Shot(mid - panel.transform.forward * h * 1.3f, mid, $"SceneCaptures/save_bar_{panel.name}.png");
            if (conf) conf.gameObject.SetActive(confWas);
            panel.SetActive(was);
        }
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/save_bars.md", log.ToString());
        Debug.Log("[Claude] green save bars");
    }

    static string Path(Transform t) { var s = t.name; while (t.parent) { t = t.parent; s = t.name + "/" + s; } return s; }

    static void Shot(Vector3 eye, Vector3 at, string file)
    {
        Directory.CreateDirectory("SceneCaptures");
        var go = new GameObject("tmpcam"); var cam = go.AddComponent<Camera>();
        cam.transform.position = eye; cam.transform.LookAt(at); cam.fieldOfView = 50; cam.nearClipPlane = 0.01f;
        var rt = new RenderTexture(1000, 1000, 24); cam.targetTexture = rt; cam.Render();
        RenderTexture.active = rt; var tex = new Texture2D(1000, 1000, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1000, 1000), 0, 0); tex.Apply(); RenderTexture.active = null;
        File.WriteAllBytes(file, tex.EncodeToPNG());
        cam.targetTexture = null; Object.DestroyImmediate(rt); Object.DestroyImmediate(go); Object.DestroyImmediate(tex);
    }
}
#endif
