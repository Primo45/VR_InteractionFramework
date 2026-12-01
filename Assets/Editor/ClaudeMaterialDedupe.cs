// Many scenery objects have their own copy of an identical material (same shader, colour, textures),
// so Unity cannot batch them. This makes identical materials shared (one per look) on static scenery,
// which lets static batching merge them into far fewer draw calls. Appearance does not change.
// Menu: Tools > Claude > Perf: Share identical materials (static scenery)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeMaterialDedupe
{
    [MenuItem("Tools/Claude/Perf: Share identical materials (static scenery)")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var log = new StringBuilder("# Material sharing " + System.DateTime.Now + "\n");
        var start = EditorSceneManager.GetActiveScene().path;
        foreach (var bs in EditorBuildSettings.scenes.Where(s => s.enabled))
        {
            var sc = EditorSceneManager.OpenScene(bs.path);
            var rends = sc.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<MeshRenderer>(true))
                .Where(r => GameObjectUtility.GetStaticEditorFlags(r.gameObject).HasFlag(StaticEditorFlags.BatchingStatic)).ToList();
            var canon = new Dictionary<string, Material>();
            var before = new HashSet<Material>();
            int swaps = 0;
            foreach (var r in rends)
            {
                var mats = r.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < mats.Length; i++)
                {
                    var m = mats[i];
                    if (m == null) continue;
                    before.Add(m);
                    var key = Key(m);
                    if (!canon.TryGetValue(key, out var c)) { canon[key] = m; continue; }
                    if (c != m) { mats[i] = c; changed = true; swaps++; }
                }
                if (changed) { Undo.RecordObject(r, "share materials"); r.sharedMaterials = mats; }
            }
            EditorSceneManager.MarkSceneDirty(sc);
            EditorSceneManager.SaveScene(sc);
            log.AppendLine($"{sc.name}: static renderers {rends.Count}, materials {before.Count} -> {canon.Count} ({swaps} swaps)");
        }
        File.WriteAllText(Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "perf_materials.md"), log.ToString());
        if (!string.IsNullOrEmpty(start)) EditorSceneManager.OpenScene(start);
        Debug.Log("[Perf] " + log);
    }

    static string Key(Material m)
    {
        var sb = new StringBuilder();
        sb.Append(m.shader ? m.shader.name : "null").Append('|').Append(m.renderQueue).Append('|');
        sb.Append(string.Join(",", m.shaderKeywords.OrderBy(k => k))).Append('|').Append(m.enableInstancing).Append('|');
        var so = new SerializedObject(m);
        var tex = so.FindProperty("m_SavedProperties.m_TexEnvs");
        for (int i = 0; i < tex.arraySize; i++)
        {
            var e = tex.GetArrayElementAtIndex(i);
            var t = e.FindPropertyRelative("second.m_Texture").objectReferenceValue;
            if (t == null) continue;
            sb.Append(e.FindPropertyRelative("first").stringValue).Append('=').Append(t.GetInstanceID())
              .Append(e.FindPropertyRelative("second.m_Scale").vector2Value).Append(e.FindPropertyRelative("second.m_Offset").vector2Value).Append(';');
        }
        var fl = so.FindProperty("m_SavedProperties.m_Floats");
        for (int i = 0; i < fl.arraySize; i++) { var e = fl.GetArrayElementAtIndex(i); sb.Append(e.FindPropertyRelative("first").stringValue).Append('=').Append(e.FindPropertyRelative("second").floatValue.ToString("F4")).Append(';'); }
        var co = so.FindProperty("m_SavedProperties.m_Colors");
        for (int i = 0; i < co.arraySize; i++) { var e = co.GetArrayElementAtIndex(i); var c = e.FindPropertyRelative("second").colorValue; sb.Append(e.FindPropertyRelative("first").stringValue).Append('=').Append($"{c.r:F3},{c.g:F3},{c.b:F3},{c.a:F3}").Append(';'); }
        return sb.ToString();
    }
}
