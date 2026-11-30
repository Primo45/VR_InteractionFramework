// Scene_03_Tutorial: adds CanvasZoomOnClick to the monitor Canvas (laser + trigger on the screen = zoom in/out),
// makes the background/panel clickable, adds a Thai hint line, and captures a preview of the zoomed view.
// Menu: Tools > Claude > Tutorial: Laser Zoom on Monitor Canvas
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PhEngine.ThaiTextCare;

public static class ClaudeTutorialZoomSetup
{
    const string FontPath = "Packages/com.phengine.thaitextcare/Examples/Fonts/Mitr-Regular SDF.asset";

    [MenuItem("Tools/Claude/Tutorial: Laser Zoom on Monitor Canvas")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_03_Tutorial.unity", OpenSceneMode.Single);
        GameObject R(string n) => scene.GetRootGameObjects().FirstOrDefault(g => g.name == n);
        var canvasGo = R("Canvas");
        var rig = R("XR Rig Advanced");
        if (!canvasGo) { Debug.LogError("[TutorialZoom] Canvas not found"); return; }

        var zoom = canvasGo.GetComponent<CanvasZoomOnClick>();
        if (zoom == null) zoom = canvasGo.AddComponent<CanvasZoomOnClick>();
        var eye = rig ? rig.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "CenterEyeAnchor") : null;
        if (eye) zoom.eye = eye;
        EditorUtility.SetDirty(zoom);

        // clicks on empty screen areas must hit something that is a raycast target
        foreach (var n in new[] { "Background_Image", "Tutorial_Panel" })
        {
            var img = canvasGo.transform.Find(n)?.GetComponent<Image>();
            if (img) { img.raycastTarget = true; EditorUtility.SetDirty(img); }
        }

        // solid screen-like backdrop so the zoomed screen is easy to read (it was see-through)
        var bgImg = canvasGo.transform.Find("Background_Image")?.GetComponent<Image>();
        if (bgImg) { bgImg.sprite = null; bgImg.color = new Color(0.11f, 0.12f, 0.15f, 1f); EditorUtility.SetDirty(bgImg); }

        // hint line at the bottom of the screen
        var hintT = canvasGo.transform.Find("ZoomHint");
        TextMeshProUGUI hint;
        if (hintT == null)
        {
            var go = new GameObject("ZoomHint", typeof(RectTransform));
            go.layer = canvasGo.layer;
            go.transform.SetParent(canvasGo.transform, false);
            hint = go.AddComponent<TextMeshProUGUI>();
            go.AddComponent<ThaiTextNurse>();
        }
        else hint = hintT.GetComponent<TextMeshProUGUI>();
        var hrt = hint.rectTransform;
        hrt.anchorMin = new Vector2(0, 0); hrt.anchorMax = new Vector2(1, 0);
        hrt.pivot = new Vector2(0.5f, 0); hrt.anchoredPosition = new Vector2(0, 8); hrt.sizeDelta = new Vector2(-40, 44);
        hint.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        hint.text = "ชี้เลเซอร์ที่หน้าจอแล้วกดไกเพื่อขยาย · กดอีกครั้งเพื่อย่อกลับ";
        hint.fontSize = 26; hint.color = new Color(1, 1, 1, 0.75f);
        hint.alignment = TextAlignmentOptions.Center;
        hint.raycastTarget = false;
        hrt.SetAsLastSibling();
        EditorUtility.SetDirty(hint);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // preview: where the canvas will be when zoomed (same maths as CanvasZoomOnClick.ZoomIn), from the player's eyes
        var rt = (RectTransform)canvasGo.transform;
        Vector3 hp = rt.position; Quaternion hr = rt.rotation; Vector3 hs = rt.localScale;
        var pc = rig ? rig.transform.Find("PlayerController") : null;
        Vector3 eyePos = (pc ? pc.position : rig.transform.position) + Vector3.up * 1.6f;
        Vector3 fwd = rig ? rig.transform.forward : Vector3.forward; fwd.y = 0; fwd.Normalize();
        string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        rt.position = eyePos + fwd * zoom.zoomDistance + Vector3.up * zoom.zoomHeightOffset;
        rt.rotation = Quaternion.LookRotation(fwd, Vector3.up);
        rt.localScale = Vector3.one * (zoom.zoomWidth / rt.rect.width);
        Canvas.ForceUpdateCanvases();
        ClaudeSceneCapture.Capture(Path.Combine(outDir, "Tutorial_zoomed_preview.png"), eyePos, Quaternion.LookRotation(fwd + Vector3.down * 0.08f), 75f, rig);
        rt.SetPositionAndRotation(hp, hr); rt.localScale = hs;
        Canvas.ForceUpdateCanvases();
        ClaudeSceneCapture.Capture(Path.Combine(outDir, "Tutorial_normal_preview.png"), eyePos, Quaternion.LookRotation(fwd + Vector3.down * 0.35f), 75f, rig);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[TutorialZoom] done");
    }
}
