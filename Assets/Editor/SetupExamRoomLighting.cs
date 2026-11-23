// Lighting setup for Scene_05_PhysicalExam (Built-in RP, VR / Quest friendly: baked lighting + probes).
// Menu: Tools > Exam Room Lighting > Setup + Bake
// Re-running replaces the "Lighting_Rig" group. The original "Spot Light" is only disabled, not deleted.
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class SetupExamRoomLighting
{
    const string RigName = "Lighting_Rig";
    static Vector3 O, R, B; static float S = 1f;
    static Transform room;

    static readonly Color PanelWhite = new Color(1.00f, 0.96f, 0.90f); // ~4500K neutral clinic white
    static readonly Color SunWarm    = new Color(1.00f, 0.92f, 0.80f);

    [MenuItem("Tools/Exam Room Lighting/Setup + Bake")]
    public static void SetupAndBake() { if (Lightmapping.isRunning) Lightmapping.Cancel(); if (Setup()) Lightmapping.BakeAsync(); }

    // Works without lightmaps: realtime sun + realtime task spots + realtime room probe, area lights stay for a later bake.
    [MenuItem("Tools/Exam Room Lighting/Realtime Mode (no bake needed)")]
    public static void RealtimeMode()
    {
        if (Lightmapping.isRunning) Lightmapping.Cancel();
        if (!Setup()) return;
        var rig = GameObject.Find(RigName);
        foreach (var l in rig.GetComponentsInChildren<Light>(true))
        {
            if (l.type == LightType.Spot) { l.lightmapBakeType = LightmapBakeType.Realtime; l.shadows = LightShadows.None; l.renderMode = LightRenderMode.ForcePixel; }
        }
        // two soft realtime fill lights (no shadows) so the room is lit evenly before any bake
        var fill = new GameObject("Realtime_Fill"); Undo.RegisterCreatedObjectUndo(fill, "fill");
        fill.transform.SetParent(rig.transform, false);
        foreach (var p in new[] { new Vector2(-1.2f, 0.1f), new Vector2(1.2f, 0.1f) })
        {
            var l = NewLight(fill, "Fill_Point", LightType.Point, P(p.x, p.y, 2.4f), Quaternion.identity, PanelWhite, 0.9f, 4.2f * S);
            l.shadows = LightShadows.None; l.lightmapBakeType = LightmapBakeType.Realtime;
        }
        var sun = GameObject.Find("Directional Light");
        if (sun) sun.GetComponent<Light>().lightmapBakeType = LightmapBakeType.Realtime;
        var rp = rig.GetComponentInChildren<ReflectionProbe>();
        if (rp) { rp.mode = ReflectionProbeMode.Realtime; rp.refreshMode = ReflectionProbeRefreshMode.OnAwake; rp.timeSlicingMode = ReflectionProbeTimeSlicingMode.IndividualFaces; }
        RenderSettings.ambientSkyColor     = new Color(0.72f, 0.75f, 0.80f);
        RenderSettings.ambientEquatorColor = new Color(0.56f, 0.57f, 0.58f);
        RenderSettings.ambientGroundColor  = new Color(0.32f, 0.31f, 0.30f);
        EditorSceneManager.MarkSceneDirty(rig.scene);
        Debug.Log("[ExamRoomLighting] Realtime mode — ใช้ได้ทันทีโดยไม่ต้อง bake (กด Setup + Bake ภายหลังเพื่อคุณภาพดีขึ้นและประหยัดเครื่อง Quest)");
    }

    [MenuItem("Tools/Exam Room Lighting/Setup Only (no bake)")]
    public static void SetupOnly() { Setup(); }

    static bool Setup()
    {
        var roomGo = GameObject.Find("exam_room");
        if (!roomGo) { EditorUtility.DisplayDialog("Lighting", "ไม่พบ exam_room ในซีน", "OK"); return false; }
        room = roomGo.transform;
        if (!InitFrame()) return false;

        EnsureLightmapUVs();

        var scene = room.gameObject.scene;
        var old = GameObject.Find(RigName);
        if (old) Undo.DestroyObjectImmediate(old);
        var rig = new GameObject(RigName);
        Undo.RegisterCreatedObjectUndo(rig, "Lighting Rig");

        // ---------- 1) Ceiling light panels: emissive mesh + baked area light ----------
        var gCeil = Child(rig, "Ceiling_Panels");
        var panelMat = PanelMaterial();
        float ceilZ = 2.79f;
        var panelSpots = new[] {
            new Vector2(-1.35f, -1.05f), new Vector2(1.35f, -1.05f),
            new Vector2(-1.35f,  1.25f), new Vector2(1.35f,  1.25f),
        };
        int i = 1;
        foreach (var p in panelSpots)
        {
            var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Undo.RegisterCreatedObjectUndo(panel, "panel");
            panel.name = "CeilingPanel_" + i;
            panel.transform.SetParent(gCeil.transform, false);
            panel.transform.position = P(p.x, p.y, ceilZ - 0.01f);
            panel.transform.rotation = Quaternion.LookRotation(B, Vector3.up);
            panel.transform.localScale = new Vector3(0.62f, 0.02f, 0.62f) * S;
            Object.DestroyImmediate(panel.GetComponent<Collider>());
            var mr = panel.GetComponent<MeshRenderer>();
            mr.sharedMaterial = panelMat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            GameObjectUtility.SetStaticEditorFlags(panel, StaticEditorFlags.ContributeGI | StaticEditorFlags.BatchingStatic | StaticEditorFlags.ReflectionProbeStatic);

            var area = NewLight(gCeil, "AreaLight_" + i, LightType.Rectangle, P(p.x, p.y, ceilZ - 0.03f),
                                Quaternion.LookRotation(Vector3.down, B), PanelWhite, 3.2f, 6f * S);
            area.areaSize = new Vector2(0.6f, 0.6f) * S;
            area.lightmapBakeType = LightmapBakeType.Baked;
            i++;
        }

        // ---------- 2) Task lights over the stations (baked spots) ----------
        var gTask = Child(rig, "Task_Lights");
        Spot(gTask, "Task_Desk_BP",         -0.45f, 1.00f, 2.6f, 0.75f, 70f, 1.6f);
        Spot(gTask, "Task_BloodDraw_Table",  2.15f, 0.15f, 2.6f, 0.77f, 75f, 2.0f);
        Spot(gTask, "Task_Weight_Height",   -2.15f, -1.20f, 2.6f, 0.0f, 80f, 1.4f);

        // ---------- 3) Sunlight through the back window (existing Directional Light) ----------
        var sunGo = GameObject.Find("Directional Light");
        if (sunGo)
        {
            var sun = sunGo.GetComponent<Light>();
            Undo.RecordObject(sun, "Sun"); Undo.RecordObject(sunGo.transform, "Sun");
            Vector3 dir = (-B * 1.0f + Vector3.down * 0.75f - R * 0.25f).normalized; // from window, into room, downward
            sunGo.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
            sun.color = SunWarm;
            sun.intensity = 0.9f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.7f;
            sun.lightmapBakeType = LightmapBakeType.Mixed;
            sun.bounceIntensity = 1f;
        }
        var spotGo = FindInScene("Spot Light");
        if (spotGo) { Undo.RecordObject(spotGo, "Spot"); spotGo.SetActive(false); }

        // ---------- 4) Ambient / environment ----------
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor     = new Color(0.60f, 0.64f, 0.70f);
        RenderSettings.ambientEquatorColor = new Color(0.46f, 0.47f, 0.48f);
        RenderSettings.ambientGroundColor  = new Color(0.25f, 0.24f, 0.23f);
        RenderSettings.ambientIntensity = 1f;
        RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
        RenderSettings.reflectionIntensity = 0.8f;
        RenderSettings.fog = false;

        // ---------- 5) Reflection probe + light probes (for VR hands / grabbable items) ----------
        var rpGo = new GameObject("ReflectionProbe_Room");
        Undo.RegisterCreatedObjectUndo(rpGo, "rp");
        rpGo.transform.SetParent(rig.transform, false);
        rpGo.transform.position = P(0f, 0.15f, 1.4f);
        var rp = rpGo.AddComponent<ReflectionProbe>();
        rp.mode = ReflectionProbeMode.Baked;
        rp.boxProjection = true;
        rp.size = Abs(R * 5.2f * S + B * 4.7f * S) + Vector3.up * 2.8f * S;
        rp.resolution = 128;
        rp.intensity = 1f;

        var lpGo = new GameObject("LightProbes_Room");
        Undo.RegisterCreatedObjectUndo(lpGo, "lp");
        lpGo.transform.SetParent(rig.transform, false);
        var lpg = lpGo.AddComponent<LightProbeGroup>();
        var pts = new System.Collections.Generic.List<Vector3>();
        foreach (float bx in new[] { -2.3f, -1.15f, 0f, 1.15f, 2.3f })
        foreach (float by in new[] { -1.9f, -0.9f, 0.1f, 1.1f, 2.1f })
        foreach (float bz in new[] { 0.25f, 1.1f, 1.9f, 2.6f })
            pts.Add(lpGo.transform.InverseTransformPoint(P(bx, by, bz)));
        lpg.probePositions = pts.ToArray();

        // ---------- 6) Static flags for baking ----------
        var staticFlags = StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic
                        | StaticEditorFlags.BatchingStatic | StaticEditorFlags.ReflectionProbeStatic;
        foreach (var t in room.GetComponentsInChildren<Transform>(true))
            GameObjectUtility.SetStaticEditorFlags(t.gameObject, staticFlags);
        var equip = GameObject.Find("Medical_Equipment");
        if (equip)
        {
            // big, fixed furniture is baked; small handheld items stay dynamic (lit by light probes)
            string[] fixedItems = { "Exam_Table", "Stadiometer", "Digital_Scale", "Medical_Waste_Bin" };
            foreach (var t in equip.GetComponentsInChildren<Transform>(true))
            {
                var top = TopItem(t, equip.transform);
                bool isFixed = top && fixedItems.Contains(top.name);
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, isFixed ? staticFlags : 0);
                foreach (var r in t.GetComponents<Renderer>())
                    r.lightProbeUsage = isFixed ? LightProbeUsage.Off : LightProbeUsage.BlendProbes;
            }
        }

        // ---------- 7) Lightmapping settings (Quest-friendly) ----------
        const string lsPath = "Assets/_Scenes/Scene_05_PhysicalExam_Lighting.lighting";
        var ls = AssetDatabase.LoadAssetAtPath<LightingSettings>(lsPath);
        if (ls == null)
        {
            ls = new LightingSettings { name = "Scene_05_PhysicalExam_Lighting" };
            AssetDatabase.CreateAsset(ls, lsPath);
        }
        Lightmapping.lightingSettings = ls;
        ls.bakedGI = true;
        ls.realtimeGI = false;
        ls.mixedBakeMode = MixedLightingMode.Subtractive;
        ls.lightmapper = LightingSettings.Lightmapper.ProgressiveGPU;
        ls.lightmapResolution = Mathf.Max(4f, 20f / S); // texels per world unit (room is scaled up)
        ls.lightmapPadding = 4;
        ls.lightmapMaxSize = 1024;
        ls.directionalityMode = LightmapsMode.NonDirectional;
        ls.lightmapCompression = LightmapCompression.NormalQuality;
        ls.ao = true; ls.aoMaxDistance = 0.6f * S; ls.aoExponentIndirect = 1f; ls.aoExponentDirect = 0f;
        ls.directSampleCount = 32;
        ls.indirectSampleCount = 128;
        ls.environmentSampleCount = 128;
        ls.maxBounces = 3;
        ls.filteringMode = LightingSettings.FilterMode.Auto;
        ls.indirectScale = 1.1f;
        ls.albedoBoost = 1f;
        EditorUtility.SetDirty(ls);

        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = rig;
        Debug.Log("[ExamRoomLighting] ตั้งค่าแสงเรียบร้อย — กำลัง bake lightmap");
        return true;
    }

    // ---------------- helpers ----------------
    static bool InitFrame()
    {
        Bounds floor = Bn("Floor"), wl = Bn("Wall_Left"), wr = Bn("Wall_Right"), wb = Bn("Wall_Back");
        if (floor.size == Vector3.zero || wl.size == Vector3.zero) { Debug.LogError("exam_room parts not found"); return false; }
        R = Flat(wr.center - wl.center); S = R.magnitude / 5.3f; R.Normalize();
        B = Flat(wb.center - floor.center).normalized;
        O = floor.center - B * (0.15f * S); O.y = floor.max.y;
        return true;
    }

    // room (Blender) coords -> world. x: toward right wall, y: toward back wall, z: up from floor
    static Vector3 P(float x, float y, float z) => O + R * (x * S) + B * (y * S) + Vector3.up * (z * S);

    static void Spot(GameObject parent, string name, float x, float y, float z, float targetZ, float angle, float intensity)
    {
        var l = NewLight(parent, name, LightType.Spot, P(x, y, z), Quaternion.LookRotation(Vector3.down, B),
                         PanelWhite, intensity, (z - targetZ + 1.2f) * S);
        l.spotAngle = angle; l.innerSpotAngle = angle * 0.55f;
        l.lightmapBakeType = LightmapBakeType.Baked;
        l.shadows = LightShadows.Soft;
    }

    static Light NewLight(GameObject parent, string name, LightType type, Vector3 pos, Quaternion rot, Color c, float intensity, float range)
    {
        var go = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(go, name);
        go.transform.SetParent(parent.transform, false);
        go.transform.SetPositionAndRotation(pos, rot);
        var l = go.AddComponent<Light>();
        l.type = type; l.color = c; l.intensity = intensity; l.range = range;
        l.shadows = LightShadows.Soft; l.bounceIntensity = 1f;
        return l;
    }

    static Material PanelMaterial()
    {
        const string path = "Assets/Model/Mat_CeilingLightPanel.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m)
        {
            m = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(m, path);
        }
        m.color = Color.white;
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", PanelWhite * 1.6f);
        m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
        EditorUtility.SetDirty(m);
        return m;
    }

    static void EnsureLightmapUVs()
    {
        var paths = new[] { "Assets/Model/exam_room.fbx" }
            .Concat(AssetDatabase.FindAssets("t:Model", new[] { "Assets/Model/Medical_Devices_FBX" }).Select(AssetDatabase.GUIDToAssetPath));
        foreach (var p in paths)
        {
            var mi = AssetImporter.GetAtPath(p) as ModelImporter;
            if (mi && !mi.generateSecondaryUV) { mi.generateSecondaryUV = true; mi.SaveAndReimport(); }
        }
    }

    static Transform TopItem(Transform t, Transform equipRoot)
    {
        // equipRoot / Station_x / Item / ...
        while (t && t.parent && t.parent.parent != equipRoot) t = t.parent;
        return t && t.parent && t.parent.parent == equipRoot ? t : null;
    }

    static GameObject Child(GameObject parent, string name)
    {
        var g = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(g, name);
        g.transform.SetParent(parent.transform, false);
        return g;
    }

    static GameObject FindInScene(string name) =>
        Resources.FindObjectsOfTypeAll<GameObject>().FirstOrDefault(g => g.name == name && g.scene.IsValid() && g.hideFlags == HideFlags.None);

    static Bounds Bn(string child)
    {
        var c = room.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == child);
        if (!c) return new Bounds();
        var rs = c.GetComponentsInChildren<Renderer>(true);
        if (rs.Length == 0) return new Bounds();
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
    }

    static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
    static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
}
