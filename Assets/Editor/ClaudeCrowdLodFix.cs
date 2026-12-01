// The CharacterCustomizer prefabs only put the body/head in their LODGroup; clothes, hair, shoes and
// glasses had every LOD level (_LOD0.._LOD4) drawing at the same time. This rebuilds one LODGroup per
// crowd character that holds every part, so only one level of each part is drawn.
// Menu: Tools > Claude > Perf: Fix crowd LODs (Scene 00)
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeCrowdLodFix
{
    static readonly Regex Lod = new Regex(@"^(.*)_LOD(\d)$");

    [MenuItem("Tools/Claude/Perf: Fix crowd LODs (Scene 00)")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var sc = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_00_Launcher.unity");
        int npcs = 0, before = 0, after = 0;
        foreach (var npc in Object.FindObjectsOfType<LobbyNpc>(true))
        {
            var rends = npc.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(r => r.enabled).ToList();
            before += rends.Count;
            var parts = new Dictionary<string, SortedDictionary<int, Renderer>>();
            foreach (var r in rends)
            {
                var m = Lod.Match(r.name);
                if (!m.Success) continue;
                var key = m.Groups[1].Value;
                if (!parts.TryGetValue(key, out var d)) parts[key] = d = new SortedDictionary<int, Renderer>();
                d[int.Parse(m.Groups[2].Value)] = r;
            }
            if (parts.Count == 0) continue;
            int levels = parts.Values.Max(d => d.Keys.Max()) + 1;
            levels = Mathf.Min(levels, 4);
            var lods = new LOD[levels];
            float[] heights = { 0.5f, 0.25f, 0.1f, 0.01f };
            for (int k = 0; k < levels; k++)
            {
                var list = new List<Renderer>();
                foreach (var kv in parts)
                {
                    bool small = kv.Key.Contains("Teeth") || kv.Key.Contains("Tongue") || kv.Key.Contains("Eye") || kv.Key.Contains("Lash");
                    int best = kv.Value.Keys.Where(i => i <= k).DefaultIfEmpty(-1).Max();
                    if (best < 0 || (small && best < k && k > 1)) continue;
                    list.Add(kv.Value[best]);
                }
                lods[k] = new LOD(k == levels - 1 ? heights[3] : heights[k], list.ToArray());
            }
            foreach (var g in npc.GetComponentsInChildren<LODGroup>(true)) if (g.gameObject != npc.gameObject) g.enabled = false;
            var lg = npc.GetComponent<LODGroup>() ?? npc.gameObject.AddComponent<LODGroup>();
            lg.enabled = true;
            lg.fadeMode = LODFadeMode.None;
            lg.SetLODs(lods);
            lg.RecalculateBounds();
            after += lods[0].renderers.Length;
            npcs++;
        }
        EditorSceneManager.MarkSceneDirty(sc);
        EditorSceneManager.SaveScene(sc);
        Debug.Log($"[Perf] crowd LODs rebuilt for {npcs} characters: {before} skinned renderers, LOD0 now draws {after}");
    }
}
