// Scene 04 (physical exam) had no way to continue to Scene 05: no button or event loaded the next scene.
// Copies the working laser-clickable panel from Scene 03 into Scene 04 as a small floating panel with
// "ไปเลือกลูกปิงปอง" (-> Scene_05_SelectPingPong) in front of the player.
// Menu: Tools > Claude > Fix: Scene 04 next button
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ClaudeScene04NextButton
{
    const string S3 = "Assets/_Scenes/Scene_03_Tutorial.unity";
    const string S4 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";

    [MenuItem("Tools/Claude/Fix: Scene 04 next button")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var s4 = EditorSceneManager.OpenScene(S4, OpenSceneMode.Single);
        var old = s4.GetRootGameObjects().FirstOrDefault(g => g.name == "NextPanel");
        if (old) Object.DestroyImmediate(old);
        var s3 = EditorSceneManager.OpenScene(S3, OpenSceneMode.Additive);
        var src = s3.GetRootGameObjects().First(g => g.name == "Canvas");
        var panel = Object.Instantiate(src);
        panel.name = "NextPanel";
        SceneManager.MoveGameObjectToScene(panel, s4);
        EditorSceneManager.CloseScene(s3, true);

        foreach (var z in panel.GetComponentsInChildren<Component>(true).Where(c => c != null && c.GetType().Name == "CanvasZoomOnClick").ToList()) Object.DestroyImmediate(z);
        var hint = panel.transform.Find("ZoomHint"); if (hint) Object.DestroyImmediate(hint.gameObject);
        // the copied back button pointed at Scene 03's SceneLoader (lost across scenes): remove it
        foreach (var b in panel.GetComponentsInChildren<UnityEngine.UI.Button>(true).Where(b => b.name != "Btn_Start").ToList()) Object.DestroyImmediate(b.gameObject);

        var title = panel.GetComponentsInChildren<TMP_Text>(true).FirstOrDefault(t => t.name == "Title_Text");
        if (title) title.text = "ตรวจร่างกายเสร็จแล้ว";
        var btn = panel.GetComponentsInChildren<UnityEngine.UI.Button>(true).First(b => b.name == "Btn_Start");
        var label = btn.GetComponentInChildren<TMP_Text>(true);
        if (label) label.text = "ไปเลือกลูกปิงปอง";
        btn.transform.localScale = Vector3.one * 2.6f;   // easier to hit with the laser
        var brt = btn.GetComponent<RectTransform>(); brt.anchoredPosition = new Vector2(brt.anchoredPosition.x, brt.anchoredPosition.y + 120f);
        if (title) title.transform.localScale = Vector3.one * 1.3f;
        var loader = Object.FindObjectsOfType<SceneLoader>(true).First(l => l.gameObject.scene == s4);
        while (btn.onClick.GetPersistentEventCount() > 0) UnityEventTools.RemovePersistentListener(btn.onClick, 0);
        UnityEventTools.AddStringPersistentListener(btn.onClick, loader.LoadSceneByName, "Scene_05_SelectPingPong");

        // place it in front of the player, a little below eye level and to the right
        var cc = Object.FindObjectsOfType<CharacterController>(true).First(c => c.gameObject.scene == s4);
        var eye = Object.FindObjectsOfType<Camera>(true).FirstOrDefault(c => c.gameObject.scene == s4 && c.name.Contains("CenterEye"));
        var fwd = (eye ? eye.transform.forward : cc.transform.forward); fwd.y = 0; fwd.Normalize();
        var right = Vector3.Cross(Vector3.up, fwd);
        float floorY = cc.transform.position.y - 0.5f;
        var rt = panel.GetComponent<RectTransform>();
        float width = 0.7f;
        float s = width / Mathf.Max(1f, rt.sizeDelta.x);
        panel.transform.localScale = Vector3.one * s;
        panel.transform.position = new Vector3(cc.transform.position.x, floorY + 1.25f, cc.transform.position.z) + fwd * 1.1f + right * 0.45f;
        panel.transform.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(panel.transform.position - new Vector3(cc.transform.position.x, floorY + 1.5f, cc.transform.position.z), Vector3.up).normalized);
        if (eye) { var c = panel.GetComponent<Canvas>(); if (c) c.worldCamera = eye; }

        EditorSceneManager.MarkSceneDirty(s4);
        EditorSceneManager.SaveScene(s4);
        Selection.activeGameObject = panel;
        Debug.Log($"[Scene04] NextPanel at {panel.transform.position}, scale {s:F5}, button -> Scene_05_SelectPingPong");

        var pos = new Vector3(cc.transform.position.x, floorY + 1.5f, cc.transform.position.z);
        ClaudeSceneCapture.Capture(Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "scene04_next_panel.png"),
            pos, Quaternion.LookRotation(fwd), 80f, GameObject.Find("XR Rig Advanced"));
    }
}
