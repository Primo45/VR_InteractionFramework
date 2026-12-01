#if UNITY_EDITOR
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

public static class ClaudeLobbyLayoutDump
{
    [MenuItem("Tools/Claude Look/Lobby layout dump (Scene 00)")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_00_Launcher.unity", OpenSceneMode.Single);
        var sb = new StringBuilder("# Scene 00 layout\n\n");
        var rig = scene.GetRootGameObjects().FirstOrDefault(g => g.activeInHierarchy && g.name.Contains("XR Rig"));
        if (rig) sb.AppendLine($"rig pos {rig.transform.position} fwd {rig.transform.forward}");
        void Walk(Transform t, int d)
        {
            if (!t.gameObject.activeInHierarchy) return;
            var rs = t.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0 && t.childCount == 0) return;
            Bounds b = rs.Length > 0 ? rs[0].bounds : new Bounds(t.position, Vector3.zero);
            foreach (var r in rs) b.Encapsulate(r.bounds);
            sb.AppendLine($"{new string(' ', d * 2)}{t.name} pos={t.position.ToString("F2")} b.c={b.center.ToString("F2")} b.s={b.size.ToString("F2")} n={t.childCount}");
            if (d < 2 && t.name != "LobbyCrowd") foreach (Transform c in t) Walk(c, d + 1);
        }
        foreach (var g in scene.GetRootGameObjects()) Walk(g.transform, 0);
        var tri = NavMesh.CalculateTriangulation();
        if (tri.vertices.Length > 0)
        {
            var nb = new Bounds(tri.vertices[0], Vector3.zero); foreach (var v in tri.vertices) nb.Encapsulate(v);
            sb.AppendLine($"\nnavmesh bounds c={nb.center} s={nb.size} verts={tri.vertices.Length}");
        }
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/lobby_layout.md", sb.ToString());
        Debug.Log("[LobbyDump] written");
    }
}
#endif
