#if UNITY_EDITOR
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeHealthRoomDump
{
    [MenuItem("Tools/Claude Look/Health room dump (Scene 05)")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_05_SelectPingPong.unity", OpenSceneMode.Single);
        var sb = new StringBuilder("# HealthChoice_Room\n\n");
        var root = GameObject.Find("HealthChoice_Room");
        void Walk(Transform t, int d)
        {
            var rs = t.GetComponentsInChildren<Renderer>(true);
            Bounds b = rs.Length > 0 ? rs[0].bounds : new Bounds(t.position, Vector3.zero);
            foreach (var r in rs) b.Encapsulate(r.bounds);
            var comps = string.Join(",", t.GetComponents<Component>().Where(c => c && !(c is Transform) && !(c is MeshFilter)).Select(c => c.GetType().Name));
            var mr = t.GetComponent<Renderer>();
            string mats = mr ? string.Join("|", mr.sharedMaterials.Select(m => m ? m.name + (m.HasProperty("_Color") ? "(" + ColorUtility.ToHtmlStringRGB(m.color) + ")" : "") + (m.mainTexture ? "[" + m.mainTexture.name + "]" : "") : "null")) : "";
            sb.AppendLine($"{new string(' ', d * 2)}{t.name}{(t.gameObject.activeSelf ? "" : " (off)")} lp={t.localPosition.ToString("F2")} lr={t.localEulerAngles.ToString("F0")} ls={t.localScale.ToString("F2")} b.c={b.center.ToString("F2")} b.s={b.size.ToString("F2")} [{comps}] {mats}");
            if (d < 5) foreach (Transform c in t) Walk(c, d + 1);
        }
        if (root) Walk(root.transform, 0); else sb.AppendLine("HealthChoice_Room not found");
        sb.AppendLine("\n## Lights");
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            sb.AppendLine($"- {l.name} parent={(l.transform.parent ? l.transform.parent.name : "-")} {l.type} {l.lightmapBakeType} int={l.intensity} range={l.range} col={ColorUtility.ToHtmlStringRGB(l.color)} pos={l.transform.position.ToString("F2")} active={l.gameObject.activeInHierarchy}");
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/health_room_dump.md", sb.ToString());
        Debug.Log("[HCDump] written");
    }
}
#endif
