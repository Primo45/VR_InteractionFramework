#if UNITY_EDITOR
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Scene 04: dump of the room layout (to plan making the room smaller). Writes SceneCaptures/room04_dump.md.</summary>
public static class ClaudeRoomDump04
{
    [MenuItem("Tools/Claude Props/Room layout dump (Scene 04)")]
    public static void Run()
    {
        var sb = new StringBuilder("# Scene 04 room layout\n\n");
        var scene = EditorSceneManager.GetActiveScene();
        sb.Append($"- scene {scene.name}, lightmaps {LightmapSettings.lightmaps.Length}, lightmap mode {Lightmapping.lightingDataAsset?.name}\n");
        var nav = UnityEngine.AI.NavMesh.CalculateTriangulation();
        sb.Append($"- navmesh triangles {nav.indices.Length / 3}\n");
        foreach (var root in scene.GetRootGameObjects()) Walk(root.transform, 0, sb);
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/room04_dump.md", sb.ToString());
        Debug.Log("[Claude] room dump written");
    }

    static void Walk(Transform t, int depth, StringBuilder sb)
    {
        var rs = t.GetComponentsInChildren<Renderer>(true).Where(r => !(r is ParticleSystemRenderer)).ToArray();
        string b = "";
        if (rs.Length > 0)
        {
            var bb = rs[0].bounds; foreach (var r in rs) bb.Encapsulate(r.bounds);
            b = $" c=({bb.center.x:F2},{bb.center.y:F2},{bb.center.z:F2}) s=({bb.size.x:F2},{bb.size.y:F2},{bb.size.z:F2})";
        }
        var comps = string.Join(",", t.GetComponents<Component>().Where(c => c && !(c is Transform)).Select(c => c.GetType().Name).Take(6));
        var mf = t.GetComponent<MeshFilter>();
        string mesh = mf && mf.sharedMesh ? $" mesh={mf.sharedMesh.name}({mf.sharedMesh.vertexCount}v,{mf.sharedMesh.subMeshCount}sm,{AssetDatabase.GetAssetPath(mf.sharedMesh)})" : "";
        bool stat = GameObjectUtility.GetStaticEditorFlags(t.gameObject) != 0;
        sb.Append(new string(' ', depth * 2)).Append($"{t.name}{(t.gameObject.activeSelf ? "" : " (off)")}{(stat ? " [static]" : "")} pos=({t.position.x:F2},{t.position.y:F2},{t.position.z:F2}) rot={t.eulerAngles.y:F0} scl=({t.lossyScale.x:F2},{t.lossyScale.y:F2},{t.lossyScale.z:F2}) [{comps}]{b}{mesh} n={t.childCount}\n");
        // go deeper only into containers; stop at depth 3 or big lists
        if (depth >= 3) return;
        if (t.childCount > 60) { sb.Append(new string(' ', depth * 2 + 2)).Append($"... {t.childCount} children\n"); if (depth >= 1) return; }
        if (t.GetComponent<Canvas>() || t.GetComponent<Animator>() || t.name.StartsWith("XR Rig")) return;
        for (int i = 0; i < t.childCount; i++) Walk(t.GetChild(i), depth + 1, sb);
    }
}
#endif
