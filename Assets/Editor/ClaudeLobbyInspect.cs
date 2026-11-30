// Read-only report for the lobby NPC work -> SceneCaptures/lobby_inspect.txt
// Menu: Tools > Claude > Debug: Lobby inspect
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeLobbyInspect
{
    [MenuItem("Tools/Claude/Debug: Lobby inspect")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var sb = new StringBuilder();
        // character dependencies already in this project?
        foreach (var g in new[] { "284185ec1f1e5c6409bed7bc27c6c215", "6370c09295ab73f448a562ea0caab9f2", "28ef3379f58b3794e89784905cfcd993", "210f5e4a5896aff42b22fd33bb545a97", "45ac6d9553a0d774c88a59058782b2d7" })
            sb.AppendLine($"guid {g}: {AssetDatabase.GUIDToAssetPath(g)}");
        // humanoid avatars + clips
        foreach (var g in AssetDatabase.FindAssets("t:Avatar"))
        {
            var p = AssetDatabase.GUIDToAssetPath(g);
            foreach (var a in AssetDatabase.LoadAllAssetsAtPath(p).OfType<Avatar>()) sb.AppendLine($"avatar {p} :: {a.name} human={a.isHuman} valid={a.isValid}");
        }
        foreach (var g in AssetDatabase.FindAssets("t:AnimationClip"))
        {
            var p = AssetDatabase.GUIDToAssetPath(g);
            foreach (var c in AssetDatabase.LoadAllAssetsAtPath(p).OfType<AnimationClip>().Where(c => !c.name.StartsWith("__preview")))
                sb.AppendLine($"clip {p} :: {c.name} human={c.humanMotion} len={c.length:0.00}");
        }
        // lobby layout
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_00_Launcher.unity", OpenSceneMode.Single);
        foreach (var root in scene.GetRootGameObjects())
        {
            sb.AppendLine($"ROOT {root.name} active={root.activeSelf} pos={root.transform.position}");
            if (root.name != "MedicalReception" && root.name != "XR Rig Advanced" && root.name != "Plane" && root.name != "Canvas") continue;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t == root.transform) continue;
                int depth = 0; var x = t; while (x.parent != null && x.parent != root.transform) { depth++; x = x.parent; }
                if (depth > 2) continue;
                var r = t.GetComponent<Renderer>();
                string b = r ? $" c{r.bounds.center} s{r.bounds.size}" : "";
                var col = t.GetComponent<Collider>();
                sb.AppendLine(new string(' ', depth * 2 + 2) + t.name + b + (col ? " [col]" : ""));
            }
        }
        var outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        File.WriteAllText(Path.Combine(outDir, "lobby_inspect.txt"), sb.ToString(), new UTF8Encoding(false));
        Debug.Log("[LobbyInspect] written");
    }
}
