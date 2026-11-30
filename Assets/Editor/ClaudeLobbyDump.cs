// Dumps the active scene hierarchy (depth<=5) with world positions and bounds.
// Menu: Tools > Claude > Debug: Dump Active Scene
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeLobbyDump
{
    [MenuItem("Tools/Claude/Debug: Dump Active Scene")]
    public static void Run()
    {
        var sc = EditorSceneManager.GetActiveScene();
        var sb = new StringBuilder();
        sb.AppendLine("Scene: " + sc.path);
        foreach (var r in sc.GetRootGameObjects()) Walk(r.transform, 0, sb);
        var dir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "scene_dump.txt"), sb.ToString());
        Debug.Log("[Dump] done " + sb.Length);
    }

    static void Walk(Transform t, int d, StringBuilder sb)
    {
        var p = t.position; var e = t.eulerAngles;
        string b = "";
        var rs = t.GetComponentsInChildren<Renderer>(true);
        if (rs.Length > 0)
        {
            var bb = rs[0].bounds; foreach (var r in rs) bb.Encapsulate(r.bounds);
            b = $" B[c({bb.center.x:F2},{bb.center.y:F2},{bb.center.z:F2}) s({bb.size.x:F2},{bb.size.y:F2},{bb.size.z:F2})]";
        }
        var cols = t.GetComponent<Collider>() ? " col" : "";
        sb.AppendLine($"{new string(' ', d * 2)}{t.name}{(t.gameObject.activeSelf ? "" : " (off)")} p({p.x:F2},{p.y:F2},{p.z:F2}) ry{e.y:F0}{b}{cols} n{t.childCount}");
        if (d >= 5 || t.childCount > 60) return;
        foreach (Transform c in t) Walk(c, d + 1, sb);
    }
}
