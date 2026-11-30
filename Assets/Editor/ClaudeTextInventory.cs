// Lists every text component (TextMeshPro, legacy UI Text, TextMesh) in all Build Settings scenes
// and writes SceneCaptures/text_inventory.tsv. Read-only: does not modify scenes.
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;

public static class ClaudeTextInventory
{
    [MenuItem("Tools/Claude/Text Inventory (all scenes)")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string prev = EditorSceneManager.GetActiveScene().path;
        var sb = new StringBuilder();
        sb.AppendLine("scene\tpath\ttype\tfont\tactive\tfontSize\trectW\trectH\ttext");
        foreach (var s in EditorBuildSettings.scenes)
        {
            if (!s.enabled) continue;
            var scene = EditorSceneManager.OpenScene(s.path, OpenSceneMode.Single);
            string sn = Path.GetFileNameWithoutExtension(s.path);
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var t in root.GetComponentsInChildren<TMP_Text>(true))
                    Add(sb, sn, t.gameObject, t is TextMeshProUGUI ? "TMPUGUI" : "TMP3D",
                        t.font ? t.font.name : "-", t.fontSize, t.text);
                foreach (var t in root.GetComponentsInChildren<UnityEngine.UI.Text>(true))
                    Add(sb, sn, t.gameObject, "UIText", t.font ? t.font.name : "-", t.fontSize, t.text);
                foreach (var t in root.GetComponentsInChildren<TextMesh>(true))
                    Add(sb, sn, t.gameObject, "TextMesh", t.font ? t.font.name : "-", t.fontSize, t.text);
            }
        }
        string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        Directory.CreateDirectory(outDir);
        File.WriteAllText(Path.Combine(outDir, "text_inventory.tsv"), sb.ToString(), new UTF8Encoding(false));
        if (!string.IsNullOrEmpty(prev)) EditorSceneManager.OpenScene(prev, OpenSceneMode.Single);
        Debug.Log("[TextInventory] done -> SceneCaptures/text_inventory.tsv");
    }

    static void Add(StringBuilder sb, string scene, GameObject go, string type, string font, float size, string text)
    {
        var rt = go.GetComponent<RectTransform>();
        string w = rt ? rt.rect.width.ToString("0") : "-", h = rt ? rt.rect.height.ToString("0") : "-";
        sb.Append(scene).Append('\t').Append(GetPath(go.transform)).Append('\t').Append(type).Append('\t')
          .Append(font).Append('\t').Append(go.activeInHierarchy ? "1" : "0").Append('\t')
          .Append(size.ToString("0.##")).Append('\t').Append(w).Append('\t').Append(h).Append('\t')
          .Append((text ?? "").Replace("\\", "\\\\").Replace("\t", "\\t").Replace("\r", "").Replace("\n", "\\n"))
          .AppendLine();
    }

    static string GetPath(Transform t)
    {
        var parts = new List<string>();
        while (t != null) { parts.Insert(0, t.name); t = t.parent; }
        return string.Join("/", parts);
    }
}
