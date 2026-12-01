#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Tools > Claude > Scene04: Match Scene 03 look (bake)
// Tools > Claude > Scene05: Fix lighting + floor (bake)
public static class ClaudeSceneLook45
{
    const string S03Dir = "Assets/_Scenes/Scene03_Look";
    const string S05Dir = "Assets/_Scenes/Scene05_Look";

    // ------------------------------------------------------------ Scene 04
    [MenuItem("Tools/Claude/Scene04: Match Scene 03 look (bake)")]
    [MenuItem("Tools/Claude Look/Scene 04 (match 03)")]
    public static void Scene04()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_04_PhysicalExam.unity", OpenSceneMode.Single);
        var log = new StringBuilder("# Scene 04 look\n\n");
        var rig = Rig(scene);
        ShootRoom("s04_before", rig);

        var floorMat = AssetDatabase.LoadAssetAtPath<Material>(S03Dir + "/S03_Floor_Vinyl.mat");
        var skirtMat = AssetDatabase.LoadAssetAtPath<Material>(S03Dir + "/S03_Skirting.mat");
        var floor = GameObject.Find("exam_room/Floor");
        if (floor && floorMat) { floor.GetComponent<Renderer>().sharedMaterial = floorMat; log.AppendLine("- floor -> S03_Floor_Vinyl"); }
        else log.AppendLine("- floor or material missing!");
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            if (skirtMat && (r.name.Contains("Skirting") || r.sharedMaterials.Any(m => m && m.name == "Room_SkirtingTeal")))
            { r.sharedMaterials = Enumerable.Repeat(skirtMat, r.sharedMaterials.Length).ToArray(); log.AppendLine("- skirting " + r.name); }

        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (rig && l.transform.IsChildOf(rig.transform)) continue;
            l.lightmapBakeType = LightmapBakeType.Baked;
            l.shadows = LightShadows.Soft;
            if (l.type == LightType.Directional) { l.intensity = 0.7f; l.shadowAngle = 3f; }
            else if (l.type == LightType.Rectangle) { l.intensity = 3.4f; l.color = new Color(1f, 0.965f, 0.92f); }
            else if (l.type == LightType.Spot) { l.shadowRadius = 0.15f; l.intensity = Mathf.Min(l.intensity, 1.4f); }
            else if (l.type == LightType.Point) { l.intensity = 0.45f; l.shadowRadius = 0.2f; }
            log.AppendLine($"- light {l.name} {l.type} int {l.intensity}");
        }
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.50f, 0.53f, 0.57f);
        RenderSettings.ambientEquatorColor = new Color(0.42f, 0.42f, 0.42f);
        RenderSettings.ambientGroundColor = new Color(0.24f, 0.25f, 0.25f);
        foreach (var p in Object.FindObjectsByType<ReflectionProbe>(FindObjectsSortMode.None))
        { p.mode = ReflectionProbeMode.Baked; p.boxProjection = true; p.resolution = 128; }

        var ls = AssetDatabase.LoadAssetAtPath<LightingSettings>(S03Dir + "/Scene_03_Tutorial_Lighting.lighting");
        Lightmapping.lightingSettings = ls ? ls : MakeSettings(S03Dir + "/Scene_03_Tutorial_Lighting.lighting", 20f);

        BakeAndSave(scene, rig, log);
        ShootRoom("s04_after", rig);
        File.WriteAllText("SceneCaptures/scene04_look.md", log.ToString());
        Debug.Log("[Look45] Scene 04 done");
    }

    // ------------------------------------------------------------ Scene 05
    [MenuItem("Tools/Claude/Scene05: Fix lighting + floor (bake)")]
    [MenuItem("Tools/Claude Look/Scene 05 fix")]
    public static void Scene05()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_05_SelectPingPong.unity", OpenSceneMode.Single);
        var log = new StringBuilder("# Scene 05 look\n\n");
        if (!AssetDatabase.IsValidFolder(S05Dir)) AssetDatabase.CreateFolder("Assets/_Scenes", "Scene05_Look");
        var rig = Rig(scene);
        if (!File.Exists("SceneCaptures/s05_before_1_player.png")) ShootPlayer("s05_before", rig);

        var cozy = GameObject.Find("BrightCozyRoom");
        var health = GameObject.Find("HealthChoice_Room");

        // 1) lightmap UVs for the cozy room model(s)
        if (cozy)
        {
            var paths = cozy.GetComponentsInChildren<MeshFilter>(true).Where(f => f.sharedMesh)
                .Select(f => AssetDatabase.GetAssetPath(f.sharedMesh)).Where(p => p.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase)).Distinct().ToList();
            foreach (var p in paths)
            {
                var mi = AssetImporter.GetAtPath(p) as ModelImporter;
                if (mi && !mi.generateSecondaryUV) { mi.generateSecondaryUV = true; mi.SaveAndReimport(); log.AppendLine("- lightmap UVs generated for " + p); }
            }
            // static GI for the room shell + furniture (props/pingpong stuff live elsewhere)
            int n = 0;
            foreach (var r in cozy.GetComponentsInChildren<MeshRenderer>(true))
            {
                var go = r.gameObject;
                var f = GameObjectUtility.GetStaticEditorFlags(go);
                GameObjectUtility.SetStaticEditorFlags(go, f | StaticEditorFlags.ContributeGI | StaticEditorFlags.ReflectionProbeStatic | StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
                r.receiveGI = ReceiveGI.Lightmaps;
                r.shadowCastingMode = ShadowCastingMode.On;
                float sz = r.bounds.size.magnitude;
                var so = new SerializedObject(r);
                var sp = so.FindProperty("m_ScaleInLightmap");
                if (sp != null) { sp.floatValue = sz < 0.4f ? 0.25f : sz < 1.2f ? 0.6f : 1f; so.ApplyModifiedPropertiesWithoutUndo(); }
                n++;
            }
            log.AppendLine($"- cozy room renderers set to static GI: {n}");
        }

        // 2) floor + rug colours (scene-local material copies)
        var floor = GameObject.Find("BrightCozyRoom/Architecture/Floor");
        if (floor)
        {
            var r = floor.GetComponent<Renderer>();
            var src = r.sharedMaterial;
            if (!src) src = FindMat("M_Floor_Oak_Planks");
            var m = new Material(src) { name = "S05_Floor_Walnut" };
            AssetDatabase.DeleteAsset(S05Dir + "/S05_Floor_Walnut.mat");
            m.color = new Color(0.70f, 0.55f, 0.43f);   // warm walnut tone on the plank texture
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.38f);
            AssetDatabase.CreateAsset(m, S05Dir + "/S05_Floor_Walnut.mat");
            r.sharedMaterial = m;
            log.AppendLine("- floor -> walnut tint of " + (src ? src.name : "null"));
        }
        var rug = GameObject.Find("BrightCozyRoom/Decor/Rug");
        if (rug)
        {
            var r = rug.GetComponent<Renderer>();
            var rsrc = r.sharedMaterial ? r.sharedMaterial : FindMat("M_Rug_Berber");
            var m = new Material(rsrc) { name = "S05_Rug" };
            AssetDatabase.DeleteAsset(S05Dir + "/S05_Rug.mat");
            m.color = new Color(0.56f, 0.68f, 0.74f);    // soft blue-grey rug, contrasts with the wood
            AssetDatabase.CreateAsset(m, S05Dir + "/S05_Rug.mat");
            r.sharedMaterial = m;
            log.AppendLine("- rug -> blue-grey");
        }

        // 3) lights
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (rig && l.transform.IsChildOf(rig.transform)) continue;
            if (l.name == "Spot Light" && l.transform.parent == null)
            { l.gameObject.SetActive(false); log.AppendLine("- disabled stray 'Spot Light' above the ceiling (washed the room out)"); continue; }
            if (!l.gameObject.activeInHierarchy) continue;
            l.lightmapBakeType = LightmapBakeType.Baked;
            l.shadows = LightShadows.Soft;
            string path = l.transform.parent ? l.transform.parent.name + "/" + l.name : l.name;
            switch (l.type)
            {
                case LightType.Directional: l.intensity = 1.1f; l.color = new Color(1f, 0.93f, 0.82f); l.shadowAngle = 2f; break;
                case LightType.Point:
                    l.shadowRadius = 0.15f;
                    if (l.name.StartsWith("Fill")) l.intensity = 0.35f;
                    break;
            }
            log.AppendLine($"- light {path} {l.type} -> Baked int {l.intensity}");
        }

        // ceiling panels (soft overhead light, baked) for the cozy room
        var lightsRoot = GameObject.Find("CozyRoom_Lights");
        if (cozy && lightsRoot)
        {
            var old = lightsRoot.transform.Find("Ceiling_Panels"); if (old) Object.DestroyImmediate(old.gameObject);
            var panels = new GameObject("Ceiling_Panels"); panels.transform.SetParent(lightsRoot.transform, false);
            var ceil = GameObject.Find("BrightCozyRoom/Architecture/Ceiling");
            var fl = floor ? floor.GetComponent<Renderer>().bounds : new Bounds(new Vector3(-0.1f, -1.38f, 1.57f), new Vector3(5f, 0, 6f));
            float cy = ceil ? ceil.GetComponent<Renderer>().bounds.center.y - 0.03f : 1.39f;
            foreach (float z in new[] { fl.center.z - 1.3f, fl.center.z + 1.3f })
            {
                var go = new GameObject("CeilingArea"); go.transform.SetParent(panels.transform, false);
                go.transform.position = new Vector3(fl.center.x, cy, z);
                go.transform.rotation = Quaternion.Euler(90, 0, 0);
                var l = go.AddComponent<Light>();
                l.type = LightType.Rectangle; l.areaSize = new Vector2(1.2f, 1.2f);
                l.lightmapBakeType = LightmapBakeType.Baked; l.intensity = 3.1f; l.color = new Color(1f, 0.965f, 0.92f);
                l.range = 8f; l.shadows = LightShadows.Soft;
            }
            log.AppendLine($"- added 2 baked ceiling area lights at y {cy:F2}");

            // light probes for the cozy room (dynamic things: hands, balls, jars)
            var oldp = lightsRoot.transform.Find("CozyRoom_LightProbes"); if (oldp) Object.DestroyImmediate(oldp.gameObject);
            var pg = new GameObject("CozyRoom_LightProbes"); pg.transform.SetParent(lightsRoot.transform, false);
            var lpg = pg.AddComponent<LightProbeGroup>();
            var pts = new List<Vector3>();
            for (int ix = 0; ix < 5; ix++) for (int iz = 0; iz < 6; iz++) foreach (float hy in new[] { 0.25f, 1.1f, 2.3f })
                        pts.Add(new Vector3(fl.min.x + 0.3f + ix * (fl.size.x - 0.6f) / 4f, fl.min.y + hy, fl.min.z + 0.3f + iz * (fl.size.z - 0.6f) / 5f));
            lpg.probePositions = pts.Select(p => pg.transform.InverseTransformPoint(p)).ToArray();
            log.AppendLine($"- cozy room light probes: {pts.Count}");
        }

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.58f, 0.58f, 0.58f);
        RenderSettings.ambientEquatorColor = new Color(0.48f, 0.47f, 0.45f);
        RenderSettings.ambientGroundColor = new Color(0.22f, 0.20f, 0.18f);
        RenderSettings.reflectionIntensity = 0.7f;
        foreach (var p in Object.FindObjectsByType<ReflectionProbe>(FindObjectsSortMode.None))
        { p.mode = ReflectionProbeMode.Baked; p.boxProjection = true; }

        Lightmapping.lightingSettings = MakeSettings(S05Dir + "/Scene_05_Lighting.lighting", 14f);

        BakeAndSave(scene, rig, log);
        ShootPlayer("s05_after", rig);
        File.WriteAllText("SceneCaptures/scene05_look.md", log.ToString());
        Debug.Log("[Look45] Scene 05 done");
    }

    // ------------------------------------------------------------ helpers
    static Material FindMat(string name) =>
        AssetDatabase.FindAssets(name + " t:Material").Select(g => AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g)))
            .FirstOrDefault(m => m && m.name == name);

    static GameObject Rig(UnityEngine.SceneManagement.Scene s) =>
        s.GetRootGameObjects().FirstOrDefault(g => g.activeInHierarchy && g.name.Contains("XR Rig"));

    static LightingSettings MakeSettings(string path, float res)
    {
        AssetDatabase.DeleteAsset(path);
        var ls = new LightingSettings();
        ls.bakedGI = true; ls.realtimeGI = false;
        ls.lightmapper = LightingSettings.Lightmapper.ProgressiveGPU;
        ls.lightmapResolution = res; ls.lightmapPadding = 2; ls.lightmapMaxSize = 1024;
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
        AssetDatabase.CreateAsset(ls, path);
        return ls;
    }

    static void BakeAndSave(UnityEngine.SceneManagement.Scene scene, GameObject rig, StringBuilder log)
    {
        var rigLights = new List<Light>();
        if (rig) foreach (var l in rig.GetComponentsInChildren<Light>(true)) if (l.enabled) { rigLights.Add(l); l.enabled = false; }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        var t0 = System.DateTime.Now;
        bool ok = Lightmapping.Bake();
        log.AppendLine($"- bake ok={ok} in {(System.DateTime.Now - t0).TotalSeconds:F0}s, lightmaps {LightmapSettings.lightmaps.Length}");
        foreach (var l in rigLights) if (l) l.enabled = true;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static float FloorY(GameObject rig)
    {
        Vector3 rp = rig ? rig.transform.position : Vector3.zero;
        Physics.SyncTransforms();
        var hh = Physics.RaycastAll(rp + Vector3.up * 0.5f, Vector3.down, 20f, ~0, QueryTriggerInteraction.Ignore)
            .Where(h => !rig || !h.collider.transform.IsChildOf(rig.transform)).OrderBy(h => h.distance).ToList();
        return hh.Count > 0 ? hh[0].point.y : rp.y;
    }

    static void ShootPlayer(string name, GameObject rig)
    {
        Vector3 rp = rig ? rig.transform.position : Vector3.zero;
        Vector3 fwd = rig ? rig.transform.forward : Vector3.forward; fwd.y = 0; if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward; fwd.Normalize();
        float fy = FloorY(rig);
        var eye = new Vector3(rp.x, fy + 1.6f, rp.z);
        string dir = Path.GetFullPath("SceneCaptures"); Directory.CreateDirectory(dir);
        ClaudeSceneCapture.Capture(Path.Combine(dir, name + "_1_player.png"), eye, Quaternion.LookRotation(Quaternion.AngleAxis(12f, Vector3.Cross(Vector3.up, fwd)) * fwd), 80f, rig);
        ClaudeSceneCapture.Capture(Path.Combine(dir, name + "_2_back.png"), eye, Quaternion.LookRotation(Quaternion.AngleAxis(10f, Vector3.Cross(Vector3.up, -fwd)) * -fwd), 80f, rig);
    }

    static void ShootRoom(string name, GameObject rig)
    {
        ShootPlayer(name, rig);
        float floorY = -3.2f;
        var corner = new Vector3(2.2f, floorY + 1.7f, 8.1f);
        var look = new Vector3(-0.8f, floorY + 0.6f, 4.8f) - corner;
        ClaudeSceneCapture.Capture(Path.Combine(Path.GetFullPath("SceneCaptures"), name + "_3_corner.png"), corner, Quaternion.LookRotation(look), 75f, rig);
    }
}
#endif
