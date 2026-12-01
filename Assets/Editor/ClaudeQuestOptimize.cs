// Optimises every build scene for standalone Quest without changing how the game plays.
//  - Quest quality level: skip LOD0 (characters use their lighter LOD1 meshes), lower LOD bias
//  - marks non-moving scenery as Batching Static so Unity merges it into far fewer draw calls
//  - ForcePixel task lights -> Auto (they ignored the Quest per-pixel light limit)
//  - Scene 00: turns off the invisible helper meshes of the crowd (eye AO, tear film, shadow caster)
// Menu: Tools > Claude > Perf: Optimize scenes for Quest
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeQuestOptimize
{
    [MenuItem("Tools/Claude/Perf: Optimize scenes for Quest")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var log = new StringBuilder("# Quest optimisation " + System.DateTime.Now + "\n");

        // quality level "Quest"
        var qso = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]);
        var qs = qso.FindProperty("m_QualitySettings");
        for (int i = 0; i < qs.arraySize; i++)
        {
            var q = qs.GetArrayElementAtIndex(i);
            if (!q.FindPropertyRelative("name").stringValue.Contains("Quest")) continue;
            q.FindPropertyRelative("maximumLODLevel").intValue = 1;
            q.FindPropertyRelative("lodBias").floatValue = 0.5f;
            q.FindPropertyRelative("pixelLightCount").intValue = 1;
            q.FindPropertyRelative("shadows").intValue = 0;
            q.FindPropertyRelative("realtimeReflectionProbes").boolValue = false;
            log.AppendLine($"quality Q{i} Quest: maxLOD 1, lodBias 0.5, pixelLights 1, no shadows, no realtime probes");
        }
        qso.ApplyModifiedProperties();

        var start = EditorSceneManager.GetActiveScene().path;
        foreach (var bs in EditorBuildSettings.scenes.Where(s => s.enabled))
        {
            var sc = EditorSceneManager.OpenScene(bs.path);
            int made = 0, already = 0, skipped = 0, lights = 0, hidden = 0;
            foreach (var r in sc.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Renderer>(true)))
            {
                var go = r.gameObject;
                var flags = GameObjectUtility.GetStaticEditorFlags(go);
                if (flags.HasFlag(StaticEditorFlags.BatchingStatic)) { already++; continue; }
                if (!CanBeStatic(r)) { skipped++; continue; }
                GameObjectUtility.SetStaticEditorFlags(go, flags | StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
                made++;
            }
            foreach (var l in sc.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Light>(true)))
                if (l.renderMode == LightRenderMode.ForcePixel) { l.renderMode = LightRenderMode.Auto; lights++; }
            foreach (var r in sc.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Renderer>(true)))
                if (r.enabled && r.sharedMaterials.Length > 0 && r.sharedMaterials.All(m => m != null && m.shader != null && m.shader.name == "Claude/Invisible"))
                { r.enabled = false; hidden++; }
            EditorSceneManager.MarkSceneDirty(sc);
            EditorSceneManager.SaveScene(sc);
            log.AppendLine($"{sc.name}: +{made} static (already {already}, kept dynamic {skipped}), ForcePixel->Auto {lights}, invisible renderers off {hidden}");
        }
        AssetDatabase.SaveAssets();
        File.WriteAllText(Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "perf_optimize.md"), log.ToString());
        if (!string.IsNullOrEmpty(start)) EditorSceneManager.OpenScene(start);
        Debug.Log("[Perf] " + log);
    }

    /// Scenery only: nothing that is animated, physical, grabbable, UI, a character, or driven by a script.
    static bool CanBeStatic(Renderer r)
    {
        if (r is SkinnedMeshRenderer || r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) return false;
        if (r.GetComponent<MeshFilter>() == null) return false;
        if (r.GetComponent("TMP_Text") != null || r.GetComponent<TextMesh>() != null) return false;
        for (var t = r.transform; t != null; t = t.parent)
        {
            if (t.GetComponent<Rigidbody>() || t.GetComponent<Animator>() || t.GetComponent<Animation>() || t.GetComponent<Canvas>() || t.GetComponent<LODGroup>()) return false;
            foreach (var mb in t.GetComponents<MonoBehaviour>())
            {
                if (mb == null) continue;
                var ns = mb.GetType().Namespace ?? "";
                if (ns.StartsWith("UnityEngine")) continue;   // built-in helpers don't move things
                return false;                                   // any game / VRIF script: leave it dynamic
            }
            var n = t.name;
            if (n.StartsWith("XR Rig") || n == "LobbyCrowd" || n.Contains("Ball") || n.Contains("Jar") || n.Contains("Clipboard")) return false;
        }
        return true;
    }
}
