#if UNITY_EDITOR
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeSceneInspect45
{

    static string P(Transform t) { var s = t.name; while (t.parent) { t = t.parent; s = t.name + "/" + s; } return s; }

    [MenuItem("Tools/Claude/Scene04+05: Inspect lighting + floor")]
    public static void RunBoth()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Run("Assets/_Scenes/Scene_04_PhysicalExam.unity", "scene04_inspect.md");
        Run("Assets/_Scenes/Scene_05_SelectPingPong.unity", "scene05_inspect.md");
    }

    public static void Run(string ScenePath, string outFile)
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var sb = new StringBuilder("# " + ScenePath + "\n\n");

        sb.AppendLine("## RenderSettings");
        sb.AppendLine($"ambientMode {RenderSettings.ambientMode} sky {RenderSettings.ambientSkyColor} eq {RenderSettings.ambientEquatorColor} ground {RenderSettings.ambientGroundColor} light {RenderSettings.ambientLight} intensity {RenderSettings.ambientIntensity}");
        sb.AppendLine($"skybox {(RenderSettings.skybox ? RenderSettings.skybox.name : "none")} sun {(RenderSettings.sun ? RenderSettings.sun.name : "none")} fog {RenderSettings.fog} reflMode {RenderSettings.defaultReflectionMode} reflInt {RenderSettings.reflectionIntensity}");
        LightingSettings ls = null; try { ls = Lightmapping.lightingSettings; } catch { }
        sb.AppendLine("lightingSettings: " + (ls ? $"{ls.name} baked={ls.bakedGI} realtime={ls.realtimeGI} mixed={ls.mixedBakeMode} res={ls.lightmapResolution} max={ls.lightmapMaxSize} AO={ls.ao}" : "none"));
        sb.AppendLine("lightmaps in scene: " + LightmapSettings.lightmaps.Length);

        sb.AppendLine("\n## Lights");
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            sb.AppendLine($"- {P(l.transform)} active={l.gameObject.activeInHierarchy} type={l.type} mode={l.lightmapBakeType} int={l.intensity} range={l.range} col={l.color} shadows={l.shadows} render={l.renderMode} pos={l.transform.position} rot={l.transform.eulerAngles}");

        sb.AppendLine("\n## Probes");
        foreach (var r in Object.FindObjectsByType<ReflectionProbe>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            sb.AppendLine($"- refl {P(r.transform)} mode={r.mode} size={r.size}");
        foreach (var g in Object.FindObjectsByType<LightProbeGroup>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            sb.AppendLine($"- lpg {P(g.transform)} n={g.probePositions.Length}");

        // Rig + floor
        var rig = scene.GetRootGameObjects().FirstOrDefault(g => g.activeInHierarchy && g.name.Contains("XR Rig"));
        Vector3 rp = rig ? rig.transform.position : Vector3.zero;
        sb.AppendLine($"\n## Rig {rp}");
        Physics.SyncTransforms();
        foreach (var off in new[] { Vector3.zero, new Vector3(1, 0, 0), new Vector3(-1, 0, 1), new Vector3(0, 0, -1.5f) })
        {
            var hits = Physics.RaycastAll(rp + off + Vector3.up * 0.5f, Vector3.down, 20f, ~0, QueryTriggerInteraction.Ignore)
                .Where(h => !rig || !h.collider.transform.IsChildOf(rig.transform)).OrderBy(h => h.distance).ToList();
            foreach (var h in hits.Take(2))
            {
                var r = h.collider.GetComponent<Renderer>();
                sb.AppendLine($"- floor hit at {h.point} by {P(h.collider.transform)} mat={(r ? string.Join(",", r.sharedMaterials.Select(m => m ? m.name + "[" + m.shader.name + "]" : "null")) : "no renderer")}");
            }
        }

        sb.AppendLine("\n## Renderers (bounds > 1.5 m)");
        int stat = 0, noUv2 = 0;
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            var mf = r.GetComponent<MeshFilter>();
            var mesh = mf ? mf.sharedMesh : null;
            bool isStatic = GameObjectUtility.GetStaticEditorFlags(r.gameObject).HasFlag(StaticEditorFlags.ContributeGI);
            bool hasUv2 = mesh && mesh.uv2 != null && mesh.uv2.Length > 0;
            if (isStatic) { stat++; if (!hasUv2) noUv2++; }
            var b = r.bounds;
            if (b.size.magnitude > 1.5f)
            {
                string mp = mesh ? AssetDatabase.GetAssetPath(mesh) : "";
                sb.AppendLine($"- {P(r.transform)} size={b.size} c={b.center} GI={isStatic} uv2={hasUv2} mesh={(mesh ? mesh.name : "none")} ({mp}) mats={string.Join(",", r.sharedMaterials.Select(m => m ? m.name + "[" + m.shader.name + "] col=" + (m.HasProperty("_Color") ? m.color.ToString() : "-") + " tex=" + (m.HasProperty("_MainTex") && m.mainTexture ? m.mainTexture.name : "-") : "null"))}");
            }
        }
        sb.AppendLine($"\nstatic(GI) renderers {stat}, without uv2 {noUv2}");

        // emissive / light panel guesses
        sb.AppendLine("\n## Emissive or 'light' named objects");
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
        {
            bool em = r.sharedMaterials.Any(m => m && m.IsKeywordEnabled("_EMISSION"));
            if (em || r.name.ToLower().Contains("light") || r.name.ToLower().Contains("lamp"))
                sb.AppendLine($"- {P(r.transform)} c={r.bounds.center} size={r.bounds.size} em={em}");
        }

        Directory.CreateDirectory("SceneCaptures");
        {
            Vector3 fwd = rig ? rig.transform.forward : Vector3.forward; fwd.y = 0; fwd.Normalize();
            var hh = Physics.RaycastAll(rp + Vector3.up * 0.5f, Vector3.down, 20f, ~0, QueryTriggerInteraction.Ignore).Where(h => !rig || !h.collider.transform.IsChildOf(rig.transform)).OrderBy(h => h.distance).ToList();
            float fy = hh.Count > 0 ? hh[0].point.y : rp.y;
            ClaudeSceneCapture.Capture(Path.GetFullPath("SceneCaptures/" + outFile.Replace(".md", "_player.png")), new Vector3(rp.x, fy + 1.6f, rp.z), Quaternion.LookRotation(Quaternion.AngleAxis(12f, Vector3.Cross(Vector3.up, fwd)) * fwd), 80f, rig);
            ClaudeSceneCapture.Capture(Path.GetFullPath("SceneCaptures/" + outFile.Replace(".md", "_back.png")), new Vector3(rp.x, fy + 1.6f, rp.z), Quaternion.LookRotation(Quaternion.AngleAxis(12f, Vector3.Cross(Vector3.up, -fwd)) * -fwd), 80f, rig);
        }
        File.WriteAllText("SceneCaptures/" + outFile, sb.ToString());
        Debug.Log("[S03] inspect written");
    }
}
#endif
