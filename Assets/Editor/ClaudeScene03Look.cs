#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Tools > Claude > Scene03: Floor + baked lighting
// - new hospital sheet-vinyl floor (sage teal with flecks) for Scene 03 only
// - darker teal skirting to frame the floor
// - all room lights baked (soft shadows + AO + bounce light), light probes + baked reflection probe
//   so it looks good on Quest (no realtime light cost)
public static class ClaudeScene03Look
{
    const string ScenePath = "Assets/_Scenes/Scene_03_Tutorial.unity";
    const string Dir = "Assets/_Scenes/Scene03_Look";

    static readonly Color VinylBase = new Color(0.43f, 0.615f, 0.59f);
    static readonly Color FleckLight = new Color(0.66f, 0.79f, 0.77f);
    static readonly Color FleckDark = new Color(0.27f, 0.41f, 0.40f);
    static readonly Color SkirtingCol = new Color(0.20f, 0.36f, 0.355f);

    [MenuItem("Tools/Claude/Scene03: Floor + baked lighting")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var log = new StringBuilder("# Scene 03 look\n\n");
        if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder("Assets/_Scenes", "Scene03_Look");

        var rig = scene.GetRootGameObjects().FirstOrDefault(g => g.activeInHierarchy && g.name.Contains("XR Rig"));
        if (!File.Exists("SceneCaptures/s03_before_1_player.png")) Shoot("s03_before", rig);
        foreach (var p in new[] { Dir + "/S03_Floor_Vinyl.mat", Dir + "/S03_Skirting.mat", Dir + "/S03_Floor_Vinyl.png", Dir + "/Scene_03_Tutorial_Lighting.lighting" }) AssetDatabase.DeleteAsset(p);

        // ---------- floor ----------
        var floor = GameObject.Find("exam_room/Floor");
        if (floor)
        {
            var tex = MakeVinylTexture();
            var mat = new Material(Shader.Find("Standard")) { name = "S03_Floor_Vinyl" };
            mat.mainTexture = tex;
            mat.color = Color.white;
            mat.SetFloat("_Glossiness", 0.55f);
            mat.SetFloat("_Metallic", 0f);
            var mesh = floor.GetComponent<MeshFilter>().sharedMesh;
            var uvs = mesh.uv;
            float ux = uvs.Length > 0 ? uvs.Max(u => u.x) - uvs.Min(u => u.x) : 1f;
            float uy = uvs.Length > 0 ? uvs.Max(u => u.y) - uvs.Min(u => u.y) : 1f;
            var b = floor.GetComponent<Renderer>().bounds.size;
            // one texture repeat ~ every 1.2 m
            mat.mainTextureScale = new Vector2(b.x / 1.2f / Mathf.Max(ux, 0.001f), b.z / 1.2f / Mathf.Max(uy, 0.001f));
            AssetDatabase.CreateAsset(mat, Dir + "/S03_Floor_Vinyl.mat");
            floor.GetComponent<Renderer>().sharedMaterial = mat;
            log.AppendLine($"- floor: new vinyl material, uv range ({ux:F2},{uy:F2}), tiling {mat.mainTextureScale}");
        }
        else log.AppendLine("- floor object exam_room/Floor NOT found");

        // skirting (scene-local material)
        var skirtMat = new Material(Shader.Find("Standard")) { name = "S03_Skirting" };
        skirtMat.color = SkirtingCol; skirtMat.SetFloat("_Glossiness", 0.45f);
        AssetDatabase.CreateAsset(skirtMat, Dir + "/S03_Skirting.mat");
        int sk = 0;
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            if (r.name.Contains("Skirting") || r.sharedMaterials.Any(m => m && m.name == "Room_SkirtingTeal"))
            { r.sharedMaterials = Enumerable.Repeat(skirtMat, r.sharedMaterials.Length).ToArray(); sk++; }
        log.AppendLine($"- skirting renderers recoloured: {sk}");

        // ---------- lights ----------
        var rigLights = new List<Light>();
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (rig && l.transform.IsChildOf(rig.transform)) { if (l.enabled) { rigLights.Add(l); l.enabled = false; } continue; }
            l.lightmapBakeType = LightmapBakeType.Baked;
            l.shadows = LightShadows.Soft;
            if (l.type == LightType.Directional)
            {
                l.intensity = 0.7f;         // daylight through the window
                l.shadowAngle = 3f;
            }
            else if (l.type == LightType.Rectangle) { l.intensity = 3.4f; l.color = new Color(1f, 0.965f, 0.92f); }
            else if (l.type == LightType.Spot) { l.shadowRadius = 0.15f; l.intensity = Mathf.Min(l.intensity, 1.4f); }
            else if (l.type == LightType.Point) { l.intensity = 0.45f; l.shadowRadius = 0.2f; } // soft fill only
            log.AppendLine($"- light {l.name} {l.type} -> Baked int {l.intensity}");
        }

        // ambient (indoor, a bit lower: bounce light does the rest)
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.50f, 0.53f, 0.57f);
        RenderSettings.ambientEquatorColor = new Color(0.42f, 0.42f, 0.42f);
        RenderSettings.ambientGroundColor = new Color(0.24f, 0.25f, 0.25f);
        RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;

        foreach (var p in Object.FindObjectsByType<ReflectionProbe>(FindObjectsSortMode.None))
        { p.mode = ReflectionProbeMode.Baked; p.boxProjection = true; p.resolution = 128; }

        // lighting settings: own asset for this scene
        var ls = new LightingSettings();
        ls.name = "Scene_03_Tutorial_Lighting";
        ls.bakedGI = true; ls.realtimeGI = false;
        ls.lightmapper = LightingSettings.Lightmapper.ProgressiveGPU;
        ls.lightmapResolution = 20f;
        ls.lightmapPadding = 2;
        ls.lightmapMaxSize = 1024;
        ls.lightmapCompression = LightmapCompression.HighQuality;
        ls.directionalityMode = LightmapsMode.NonDirectional;
        ls.ao = true; ls.aoMaxDistance = 0.6f; ls.aoExponentDirect = 0f; ls.aoExponentIndirect = 1.2f;
        ls.maxBounces = 3;
        ls.directSampleCount = 64; ls.indirectSampleCount = 1024; ls.environmentSampleCount = 256;
        ls.filteringMode = LightingSettings.FilterMode.Advanced;
        ls.denoiserTypeDirect = LightingSettings.DenoiserType.OpenImage;
        ls.denoiserTypeIndirect = LightingSettings.DenoiserType.OpenImage;
        ls.denoiserTypeAO = LightingSettings.DenoiserType.OpenImage;
        ls.filterTypeDirect = LightingSettings.FilterType.Gaussian; ls.filteringGaussianRadiusDirect = 1;
        ls.filterTypeIndirect = LightingSettings.FilterType.Gaussian; ls.filteringGaussianRadiusIndirect = 3;
        ls.filterTypeAO = LightingSettings.FilterType.Gaussian; ls.filteringGaussianRadiusAO = 2;
        AssetDatabase.CreateAsset(ls, Dir + "/Scene_03_Tutorial_Lighting.lighting");
        Lightmapping.lightingSettings = ls;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // ---------- bake (blocking) ----------
        var t0 = System.DateTime.Now;
        bool ok = Lightmapping.Bake();
        log.AppendLine($"- bake ok={ok} in {(System.DateTime.Now - t0).TotalSeconds:F0}s, lightmaps {LightmapSettings.lightmaps.Length}");

        foreach (var l in rigLights) if (l) l.enabled = true;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Shoot("s03_after", rig);
        File.WriteAllText("SceneCaptures/scene03_look.md", log.ToString());
        Debug.Log("[S03Look] done");
    }

    static void Shoot(string name, GameObject rig)
    {
        Vector3 rp = rig ? rig.transform.position : Vector3.zero;
        Vector3 fwd = rig ? rig.transform.forward : Vector3.forward; fwd.y = 0; if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward; fwd.Normalize();
        float floorY = -3.2f;
        var eye = new Vector3(rp.x, floorY + 1.6f, rp.z);
        string dir = Path.GetFullPath("SceneCaptures");
        Directory.CreateDirectory(dir);
        ClaudeSceneCapture.Capture(Path.Combine(dir, name + "_1_player.png"), eye, Quaternion.LookRotation(Quaternion.AngleAxis(12f, Vector3.Cross(Vector3.up, fwd)) * fwd), 75f, rig);
        // from the far corner looking back at the room
        var corner = new Vector3(2.2f, floorY + 1.7f, 8.1f);
        var look = new Vector3(-0.8f, floorY + 0.6f, 4.8f) - corner;
        ClaudeSceneCapture.Capture(Path.Combine(dir, name + "_2_corner.png"), corner, Quaternion.LookRotation(look), 75f, rig);
    }

    static Texture2D MakeVinylTexture()
    {
        const int N = 1024;
        var rnd = new System.Random(7);
        var px = new Color[N * N];
        // gentle large-scale mottling so it doesn't look flat
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                float n = Mathf.PerlinNoise(x * 0.012f, y * 0.012f) * 0.6f + Mathf.PerlinNoise(x * 0.05f + 31, y * 0.05f + 17) * 0.4f;
                px[y * N + x] = VinylBase * (0.94f + 0.1f * n);
            }
        // flecks (tileable: wrap coordinates)
        int flecks = 9000;
        for (int i = 0; i < flecks; i++)
        {
            int cx = rnd.Next(N), cy = rnd.Next(N);
            double r = rnd.NextDouble();
            Color c = r < 0.45 ? FleckLight : r < 0.9 ? FleckDark : new Color(0.93f, 0.95f, 0.94f);
            int s = rnd.Next(1, 4);
            for (int dy = 0; dy < s; dy++)
                for (int dx = 0; dx < s; dx++)
                {
                    int xx = (cx + dx) % N, yy = (cy + dy) % N;
                    px[yy * N + xx] = Color.Lerp(px[yy * N + xx], c, 0.75f);
                }
        }
        var tex = new Texture2D(N, N, TextureFormat.RGB24, true);
        tex.SetPixels(px); tex.Apply();
        string path = Dir + "/S03_Floor_Vinyl.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.wrapMode = TextureWrapMode.Repeat;
        imp.mipmapEnabled = true;
        imp.anisoLevel = 4;
        imp.maxTextureSize = 1024;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }
}
#endif
