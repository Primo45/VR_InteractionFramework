using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeScene04Dump
{
    [MenuItem("Tools/Claude Look/Scene 04 dump")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_04_PhysicalExam.unity", OpenSceneMode.Single);
        var sb = new StringBuilder("# Scene 04 dump\n\n");
        foreach (var r in scene.GetRootGameObjects()) Walk(r.transform, 0, sb, r.name == "exam_room" || r.name == "Medical_Equipment" ? 3 : 2);
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/scene04_dump.md", sb.ToString());
        Debug.Log("[S04] dump written");
    }

    static void Walk(Transform t, int d, StringBuilder sb, int max)
    {
        var rs = t.GetComponentsInChildren<Renderer>(true);
        string b = "";
        if (rs.Length > 0) { var bb = rs[0].bounds; foreach (var r in rs) bb.Encapsulate(r.bounds); b = $" c=({bb.center.x:F2},{bb.center.y:F2},{bb.center.z:F2}) s=({bb.size.x:F2},{bb.size.y:F2},{bb.size.z:F2})"; }
        var comps = string.Join(",", t.GetComponents<Component>().Where(c => c && !(c is Transform) && !(c is MeshFilter) && !(c is MeshRenderer)).Select(c => c.GetType().Name));
        var src = "";
        var mf = t.GetComponent<MeshFilter>(); if (mf && mf.sharedMesh) src = " mesh=" + Path.GetFileName(AssetDatabase.GetAssetPath(mf.sharedMesh));
        var pr = PrefabUtility.GetCorrespondingObjectFromSource(t.gameObject); if (pr && d == 0) src += " prefab=" + AssetDatabase.GetAssetPath(pr);
        sb.AppendLine($"{new string(' ', d * 2)}{t.name}{(t.gameObject.activeSelf ? "" : " (off)")} [{comps}]{b}{src} n={t.childCount}");
        if (d + 1 > max) return;
        foreach (Transform c in t) Walk(c, d + 1, sb, max);
    }
}
