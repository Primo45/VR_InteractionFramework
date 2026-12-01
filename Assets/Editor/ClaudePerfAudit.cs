// Performance audit of every build scene for standalone Quest.
// Menu: Tools > Claude > Perf: Audit scenes
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class ClaudePerfAudit
{
    [MenuItem("Tools/Claude/Perf: Audit scenes")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var sb = new StringBuilder("# Perf audit " + System.DateTime.Now + "\n");
        sb.AppendLine($"build target {EditorUserBuildSettings.activeBuildTarget}, static batching(android) ?, colorSpace {PlayerSettings.colorSpace}");
        var names = QualitySettings.names;
        sb.AppendLine("quality levels: " + string.Join(", ", names.Select((n, i) => i + ":" + n)) + $"  current {QualitySettings.GetQualityLevel()}");
        foreach (var bt in new[] { "Android", "Standalone" })
        {
            var so = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]);
            var per = so.FindProperty("m_PerPlatformDefaultQuality");
            for (int i = 0; i < per.arraySize; i++) { var e = per.GetArrayElementAtIndex(i); if (e.FindPropertyRelative("first").stringValue == bt) sb.AppendLine($"default quality for {bt}: {e.FindPropertyRelative("second").intValue}"); }
        }
        var qso = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]);
        var qs = qso.FindProperty("m_QualitySettings");
        for (int i = 0; i < qs.arraySize; i++)
        {
            var q = qs.GetArrayElementAtIndex(i);
            sb.AppendLine($"  Q{i} {q.FindPropertyRelative("name").stringValue}: pixelLights {q.FindPropertyRelative("pixelLightCount").intValue}, shadows {q.FindPropertyRelative("shadows").intValue}, shadowRes {q.FindPropertyRelative("shadowResolution").intValue}, shadowDist {q.FindPropertyRelative("shadowDistance").floatValue}, msaa {q.FindPropertyRelative("antiAliasing").intValue}, lodBias {q.FindPropertyRelative("lodBias").floatValue}, maxLOD {q.FindPropertyRelative("maximumLODLevel").intValue}, realtimeReflProbes {q.FindPropertyRelative("realtimeReflectionProbes").boolValue}, softParticles {q.FindPropertyRelative("softParticles").boolValue}");
        }
        var pso = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        var bb = pso.FindProperty("m_BuildTargetBatching");
        if (bb != null) for (int i = 0; i < bb.arraySize; i++) { var e = bb.GetArrayElementAtIndex(i); sb.AppendLine($"batching {e.FindPropertyRelative("m_BuildTarget").stringValue}: static {e.FindPropertyRelative("m_StaticBatching").boolValue} dynamic {e.FindPropertyRelative("m_DynamicBatching").boolValue}"); }

        var start = EditorSceneManager.GetActiveScene().path;
        foreach (var bs in EditorBuildSettings.scenes.Where(s => s.enabled))
        {
            var sc = EditorSceneManager.OpenScene(bs.path);
            sb.AppendLine("\n## " + sc.name);
            var rends = sc.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Renderer>(false)).Where(r => r.enabled).ToList();
            var mats = rends.SelectMany(r => r.sharedMaterials).Where(m => m).Distinct().ToList();
            int stat = rends.Count(r => GameObjectUtility.GetStaticEditorFlags(r.gameObject).HasFlag(StaticEditorFlags.BatchingStatic));
            long tris = 0;
            foreach (var r in rends)
            {
                var mf = r.GetComponent<MeshFilter>(); var sm = r as SkinnedMeshRenderer;
                var mesh = mf ? mf.sharedMesh : sm ? sm.sharedMesh : null;
                if (mesh && mesh.isReadable || mesh) tris += mesh ? (long)mesh.triangles.Length / 3 : 0;
            }
            sb.AppendLine($"- renderers {rends.Count} (skinned {rends.Count(r => r is SkinnedMeshRenderer)}), batching-static {stat}, materials {mats.Count}, tris (all LODs) {tris / 1000}k, LODGroups {sc.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<LODGroup>()).Count()}");
            sb.AppendLine($"- shaders: " + string.Join(", ", mats.GroupBy(m => m.shader.name).OrderByDescending(g => g.Count()).Take(8).Select(g => g.Key + " x" + g.Count())));
            foreach (var l in sc.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Light>(false)).Where(l => l.enabled))
                sb.AppendLine($"- light {l.name} {l.type} mode={l.lightmapBakeType} shadows={l.shadows} render={l.renderMode} range={l.range:F1} int={l.intensity:F2}");
            foreach (var p in sc.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<ReflectionProbe>(false)))
                sb.AppendLine($"- reflection probe {p.name} mode={p.mode} refresh={p.refreshMode} res={p.resolution}");
            var top = rends.Select(r => new { r, m = r.GetComponent<MeshFilter>() ? r.GetComponent<MeshFilter>().sharedMesh : (r as SkinnedMeshRenderer)?.sharedMesh })
                .Where(x => x.m).OrderByDescending(x => x.m.triangles.Length).Take(8);
            foreach (var x in top) sb.AppendLine($"  - big mesh {x.m.triangles.Length / 3000}k tris: {Path(x.r.transform)}");
            sb.AppendLine($"- lightmaps {LightmapSettings.lightmaps.Length}, fog {RenderSettings.fog}");
        }
        File.WriteAllText(System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "perf_audit.md"), sb.ToString());
        if (!string.IsNullOrEmpty(start)) EditorSceneManager.OpenScene(start);
        Debug.Log("[Perf] audit written");
    }

    static string Path(Transform t) { var s = t.name; while (t.parent) { t = t.parent; s = t.name + "/" + s; } return s; }
}
