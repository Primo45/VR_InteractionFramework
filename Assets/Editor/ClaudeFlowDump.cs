#if UNITY_EDITOR
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeFlowDump
{
    [MenuItem("Tools/Claude Look/Flow dump (Scene 05)")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene("Assets/_Scenes/Scene_05_SelectPingPong.unity", OpenSceneMode.Single);
        var sb = new StringBuilder();
        void Walk(Transform t, int d, int max)
        {
            var comps = t.GetComponents<Component>().Where(c => c && !(c is Transform)).Select(c =>
            {
                string s = c.GetType().Name;
                if (c is TMPro.TMP_Text tx) s += $"(\"{tx.text.Replace("\n", " ")}\" font={(tx.font ? tx.font.name : "-")} size={tx.fontSize} col={ColorUtility.ToHtmlStringRGB(tx.color)})";
                if (c is RectTransform rt) s += $"(size={rt.sizeDelta} piv={rt.pivot})";
                if (c is Canvas cv) s += $"(mode={cv.renderMode} cam={(cv.worldCamera ? cv.worldCamera.name : "-")})";
                if (c is UnityEngine.UI.Image im) s += $"(sprite={(im.sprite ? im.sprite.name : "-")} col={ColorUtility.ToHtmlStringRGBA(im.color)} type={im.type})";
                if (c is Collider co) s += $"(trig={co.isTrigger})";
                if (c is Rigidbody rb) s += $"(kin={rb.isKinematic} grav={rb.useGravity})";
                return s;
            });
            var r = t.GetComponent<Renderer>();
            sb.AppendLine($"{new string(' ', d * 2)}{t.name}{(t.gameObject.activeSelf ? "" : " (off)")} layer={LayerMask.LayerToName(t.gameObject.layer)} pos={t.position.ToString("F2")} lp={t.localPosition.ToString("F3")} lr={t.localEulerAngles.ToString("F0")} ls={t.localScale.ToString("F3")} {(r ? "b=" + r.bounds.center.ToString("F2") + "/" + r.bounds.size.ToString("F2") : "")} [{string.Join(", ", comps)}]");
            if (d < max) foreach (Transform c in t) Walk(c, d + 1, max);
        }
        foreach (var path in new[] { "PingPongTable_Setup", "XR Rig Advanced", "SceneManager", "BrightCozyRoom/Architecture/Door" })
        {
            var go = GameObject.Find(path) ?? Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault(g => g.name == path.Split('/').Last() && g.scene.IsValid());
            sb.AppendLine("\n## " + path);
            if (go) Walk(go.transform, 0, path == "XR Rig Advanced" ? 2 : 6); else sb.AppendLine("not found");
        }
        var props = Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault(g => g.name == "PingPong7Colors_Props" && g.scene.IsValid());
        sb.AppendLine("\n## PingPong7Colors_Props (2 levels)");
        if (props) Walk(props.transform, 0, 2);
        // one ball, full detail
        var ball = Object.FindObjectsByType<PingPongBallItem>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
        if (ball)
        {
            sb.AppendLine("\n## a ball: " + ball.name);
            var g = ball.GetComponent<BNG.Grabbable>();
            if (g) sb.AppendLine(EditorJsonUtility.ToJson(g, true));
            Walk(ball.transform, 0, 2);
        }
        var hcDoor = GameObject.Find("HealthChoice_Room/Room_Shell/Doorway_Floor");
        if (hcDoor) sb.AppendLine($"\nHC doorway floor {hcDoor.transform.position} bounds {hcDoor.GetComponent<Renderer>().bounds}");
        var shell = GameObject.Find("HealthChoice_Room/Room_Shell");
        if (shell) sb.AppendLine($"HC shell pos {shell.transform.position} rot {shell.transform.eulerAngles}");
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/flow_dump.md", sb.ToString());
        Debug.Log("[FlowDump] written");
    }
}
#endif
