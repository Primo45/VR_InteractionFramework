#if UNITY_EDITOR
// Setup for Scene_00_Launcher: hospital reception model (MedicalReception) as the lobby.
// Menu: Tools > Claude > Setup Lobby Reception (Scene 00)
// - removes Blender lights/cameras from the model import
// - builds Unity materials from Assets/MedicalReception_FBX/textures (Built-in Standard or URP Lit, auto)
// - soft, glare-free lighting for VR (ambient + a few point lights + reflection probe)
// - rotates/moves the room so the XR Rig stands inside the entrance facing the reception desk
// - adds colliders to floor / walls / furniture; keeps the existing Canvas untouched
// - backs up the scene first (Scene_00_Launcher_backup_before_reception.unity)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class ClaudeLobbyReceptionSetup
{
    const string Root = "Assets/MedicalReception_FBX";
    const string TexDir = Root + "/textures";
    const string MatDir = Root + "/Materials_Unity";
    enum Mode { Opaque, Cutout, Transparent }

    class Spec
    {
        public string name, tex, normal; public Color color = Color.white; public float nScale = 1f, smooth = 0.3f, metal = 0f;
        public bool emitTex; public Color emitColor = Color.black; public float emit = 0f; public Mode mode = Mode.Opaque; public float alpha = 1f;
    }
    static Spec T(string n, string tex, float smooth, string normal = null, float ns = 1f, float metal = 0f)
        => new Spec { name = n, tex = tex, smooth = smooth, normal = normal, nScale = ns, metal = metal };
    static Spec C(string n, float r, float g, float b, float smooth, float metal = 0f)
        => new Spec { name = n, color = new Color(r, g, b).gamma, smooth = smooth, metal = metal };

    static List<Spec> Specs()
    {
        var L = new List<Spec>
        {
            T("M_FloorTile", "floor_tile_basecolor.jpg", 0.72f, "floor_tile_normal.png", 0.6f),
            T("M_WallPaint_White", "wall_paint_white_basecolor.jpg", 0.2f, "wall_paint_normal.png", 0.3f),
            T("M_WallPaint_Mint", "wall_paint_mint_basecolor.jpg", 0.2f, "wall_paint_normal.png", 0.3f),
            T("M_WoodSlats", "wood_slats_basecolor.jpg", 0.4f, "wood_slats_normal.png", 1f),
            T("M_WoodVeneer", "wood_veneer_basecolor.jpg", 0.45f, "wood_veneer_normal.png", 0.5f),
            T("M_Quartz_White", "quartz_white_basecolor.jpg", 0.82f),
            T("M_CeilingTile", "ceiling_tile_basecolor.jpg", 0.08f, "ceiling_tile_normal.png", 0.7f),
            T("M_Fabric_Teal", "fabric_teal_basecolor.jpg", 0.1f, "fabric_normal.png", 0.8f),
            T("M_Fabric_Blind", "fabric_blind_basecolor.jpg", 0.08f, "fabric_normal.png", 0.3f),
            T("M_Leather_Black", "leather_black_basecolor.jpg", 0.5f, "leather_normal.png", 0.6f),
            T("M_Metal_Brushed", "metal_brushed_basecolor.jpg", 0.6f, "metal_brushed_normal.png", 0.2f, 0.75f),
            T("M_Plastic_White", "plastic_white_basecolor.jpg", 0.62f, "plastic_normal.png", 0.2f),
            T("M_Plastic_Black", "plastic_black_basecolor.jpg", 0.55f, "plastic_normal.png", 0.2f),
            T("M_Laminate_White", "laminate_white_basecolor.jpg", 0.68f, "plastic_normal.png", 0.15f),
            T("M_Ceramic_Charcoal", "ceramic_charcoal_basecolor.jpg", 0.45f, "plastic_normal.png", 0.4f),
            T("M_Soil", "soil_basecolor.jpg", 0.05f, "soil_normal.png", 1f),
            T("M_Keyboard", "keyboard_basecolor.jpg", 0.4f),
            T("M_Logo_Cross", "logo_cross_basecolor.png", 0.6f),
            T("M_Sign_Bulkhead", "bulkhead_sign_basecolor.jpg", 0.5f),
            T("M_Sign_ExamRooms", "sign_direction_basecolor.jpg", 0.55f),
            T("M_Sign_Restroom", "sign_direction2_basecolor.jpg", 0.55f),
            T("M_Poster_Handwash", "poster_handwash_basecolor.jpg", 0.6f),
            T("M_Poster_Checkup", "poster_checkup_basecolor.jpg", 0.6f),
            T("M_Art_Canvas", "art_canvas_basecolor.jpg", 0.15f),
            T("M_Clock_Face", "clock_face_basecolor.jpg", 0.75f),
            T("M_Entrance_Mat", "entrance_mat_basecolor.jpg", 0.05f),
            T("M_Magazine_1", "magazine_1_basecolor.jpg", 0.6f),
            T("M_Magazine_2", "magazine_2_basecolor.jpg", 0.6f),
            T("M_Magazine_3", "magazine_3_basecolor.jpg", 0.6f),
            T("M_Leaf_Broad", "leaf_broad_basecolor.png", 0.5f),
            T("M_Leaf_Long", "leaf_long_basecolor.png", 0.45f),
            T("M_Glass_Band", "glass_band_basecolor.png", 0.6f),
            T("M_Sign_Letters", "sign_letters_basecolor.png", 0.6f),
            T("M_Screen_HIS", "screen_his_basecolor.jpg", 0.85f),
            T("M_Screen_QueueTV", "screen_queue_tv_basecolor.jpg", 0.85f),
            T("M_Screen_Kiosk", "screen_kiosk_basecolor.jpg", 0.85f),
            T("M_Exterior_View", "exterior_view_basecolor.jpg", 0f),
            C("M_Trunk", 0.22f, 0.15f, 0.09f, 0.2f),
            C("M_Binder_Teal", 0f, 0.42f, 0.4f, 0.5f), C("M_Binder_Navy", 0.06f, 0.12f, 0.3f, 0.5f),
            C("M_Binder_Orange", 0.85f, 0.45f, 0.08f, 0.5f), C("M_Paper", 0.93f, 0.93f, 0.9f, 0.15f),
            C("M_Red", 0.75f, 0.08f, 0.06f, 0.55f), C("M_Blue", 0.05f, 0.25f, 0.75f, 0.55f),
            C("M_Succulent", 0.2f, 0.45f, 0.25f, 0.35f), C("M_Rubber_Dark", 0.03f, 0.03f, 0.035f, 0.15f),
            C("M_Glass_Clear", 0.86f, 0.95f, 0.95f, 0.95f), C("M_Glass_WaterBottle", 0.45f, 0.7f, 0.95f, 0.9f),
            C("M_Neon_Teal", 0f, 1f, 0.82f, 0.5f), C("M_LightPanel", 1f, 1f, 1f, 0.3f),
            C("M_LED_Warm", 1f, 0.9f, 0.75f, 0.3f), C("M_LED_Teal", 0f, 0.9f, 0.8f, 0.3f), C("M_Downlight", 1f, 0.95f, 0.85f, 0.3f),
        };
        var d = L.ToDictionary(s => s.name);
        foreach (var n in new[] { "M_Leaf_Broad", "M_Leaf_Long", "M_Sign_Letters", "M_Logo_Cross" }) d[n].mode = Mode.Cutout;
        d["M_Glass_Band"].mode = Mode.Transparent;
        d["M_Glass_Clear"].mode = Mode.Transparent; d["M_Glass_Clear"].alpha = 0.16f;
        d["M_Glass_WaterBottle"].mode = Mode.Transparent; d["M_Glass_WaterBottle"].alpha = 0.5f;
        // emission (kept moderate so nothing glares in the headset)
        foreach (var n in new[] { "M_Screen_HIS", "M_Screen_QueueTV", "M_Screen_Kiosk" }) { d[n].emitTex = true; d[n].emit = 0.9f; }
        d["M_Exterior_View"].emitTex = true; d["M_Exterior_View"].emit = 0.85f;
        d["M_Sign_Letters"].emitTex = true; d["M_Sign_Letters"].emit = 0.35f;
        d["M_Neon_Teal"].emitColor = new Color(0f, 1f, 0.82f); d["M_Neon_Teal"].emit = 2.2f;
        d["M_LightPanel"].emitColor = new Color(1f, 0.97f, 0.92f); d["M_LightPanel"].emit = 1.3f;
        d["M_LED_Warm"].emitColor = new Color(1f, 0.85f, 0.65f); d["M_LED_Warm"].emit = 1.4f;
        d["M_LED_Teal"].emitColor = new Color(0f, 0.9f, 0.8f); d["M_LED_Teal"].emit = 1.4f;
        d["M_Downlight"].emitColor = new Color(1f, 0.92f, 0.8f); d["M_Downlight"].emit = 1.6f;
        return L;
    }

    static bool IsURP()
    {
        var rp = GraphicsSettings.currentRenderPipeline;
        return rp != null && rp.GetType().Name.Contains("Universal");
    }

    [MenuItem("Tools/Claude/Setup Lobby Reception (Scene 00)")]
    public static void Run()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(scene.path)) { Debug.LogError("[ClaudeLobby] Save/open Scene_00_Launcher first."); return; }
        // ---- 0. backup scene
        EditorSceneManager.SaveScene(scene);
        string bak = scene.path.Replace(".unity", "_backup_before_reception.unity");
        if (!File.Exists(bak)) AssetDatabase.CopyAsset(scene.path, bak);
        Debug.Log("[ClaudeLobby] scene backup: " + bak);

        bool urp = IsURP();
        Debug.Log("[ClaudeLobby] render pipeline: " + (urp ? "URP" : "Built-in"));

        // ---- 1. textures
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { TexDir }))
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                var ti = AssetImporter.GetAtPath(p) as TextureImporter; if (ti == null) continue;
                string f = Path.GetFileNameWithoutExtension(p).ToLower();
                bool changed = false;
                if (f.EndsWith("_normal") && ti.textureType != TextureImporterType.NormalMap) { ti.textureType = TextureImporterType.NormalMap; changed = true; }
                if (f.EndsWith("_roughness") && ti.sRGBTexture) { ti.sRGBTexture = false; changed = true; }
                if (p.ToLower().EndsWith(".png") && !f.EndsWith("_normal") && !ti.alphaIsTransparency) { ti.alphaIsTransparency = true; changed = true; }
                if (ti.maxTextureSize > 2048) { ti.maxTextureSize = 2048; changed = true; }
                if (changed) ti.SaveAndReimport();
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }

        // ---- 2. materials
        if (!AssetDatabase.IsValidFolder(MatDir)) AssetDatabase.CreateFolder(Root, "Materials_Unity");
        var mats = new Dictionary<string, Material>();
        Shader sh = Shader.Find(urp ? "Universal Render Pipeline/Lit" : "Standard");
        foreach (var s in Specs())
        {
            string mp = MatDir + "/" + s.name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(mp);
            if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, mp); }
            m.shader = sh;
            Texture2D bt = s.tex != null ? AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + "/" + s.tex) : null;
            Texture2D nt = s.normal != null ? AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + "/" + s.normal) : null;
            if (s.tex != null && bt == null) Debug.LogWarning("[ClaudeLobby] missing texture " + s.tex);
            Setup(m, s, bt, nt, urp);
            EditorUtility.SetDirty(m);
            mats[s.name] = m;
        }
        AssetDatabase.SaveAssets();

        // ---- 3. model asset: prefer the FBX, strip lights/cameras, remap materials
        string fbxPath = Root + "/MedicalReception.fbx";
        GameObject inst = scene.GetRootGameObjects().FirstOrDefault(g => g.name.StartsWith("MedicalReception"));
        string srcPath = null;
        if (inst != null)
        {
            var src = PrefabUtility.GetCorrespondingObjectFromOriginalSource(inst);
            if (src != null) srcPath = AssetDatabase.GetAssetPath(src);
        }
        string modelPath = File.Exists(fbxPath) ? fbxPath : srcPath;
        if (string.IsNullOrEmpty(modelPath)) { Debug.LogError("[ClaudeLobby] MedicalReception model not found under " + Root); return; }
        foreach (var p in new[] { modelPath, srcPath }.Where(x => !string.IsNullOrEmpty(x)).Distinct())
        {
            var mi = AssetImporter.GetAtPath(p) as ModelImporter; if (mi == null) continue;
            mi.importCameras = false; mi.importLights = false;
            mi.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            mi.materialLocation = ModelImporterMaterialLocation.InPrefab;
            foreach (var kv in mats) mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), kv.Key), kv.Value);
            mi.SaveAndReimport();
            Debug.Log("[ClaudeLobby] reimported " + p + " (no lights/cameras, " + mats.Count + " materials remapped)");
        }

        // ---- 4. scene instance (switch to FBX if it came from the .blend)
        Vector3 keepPos = Vector3.zero;
        if (inst != null && srcPath != modelPath)
        {
            Undo.DestroyObjectImmediate(inst); inst = null;
        }
        if (inst == null)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            inst.name = "MedicalReception";
        }
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        Quaternion baseRot = asset.transform.localRotation;
        inst.transform.position = Vector3.zero; inst.transform.rotation = baseRot; inst.transform.localScale = asset.transform.localScale;

        Transform entr = FindDeep(inst.transform, "Entrance_GlassDoors");
        Transform desk = FindDeep(inst.transform, "Reception_Counter");
        Transform floor = FindDeep(inst.transform, "Floor");
        Transform walls = FindDeep(inst.transform, "Walls");
        Transform ceil = FindDeep(inst.transform, "Ceiling");
        if (entr == null || desk == null || floor == null || walls == null) { Debug.LogError("[ClaudeLobby] expected child objects not found in model"); return; }

        // XR rig as the spawn reference
        GameObject rig = scene.GetRootGameObjects().FirstOrDefault(g => g.name.Contains("XR Rig")) ?? scene.GetRootGameObjects().FirstOrDefault(g => g.name.ToLower().Contains("rig"));
        Vector3 rigPos = rig != null ? rig.transform.position : Vector3.zero;
        Vector3 rigFwd = rig != null ? Flat(rig.transform.forward) : Vector3.forward;
        if (rigFwd.sqrMagnitude < 0.01f) rigFwd = Vector3.forward;

        Vector3 E = WB(entr).center, D = WB(desk).center;
        Vector3 dir = Flat(D - E);
        float yaw = Vector3.SignedAngle(dir, rigFwd, Vector3.up);
        inst.transform.rotation = Quaternion.Euler(0f, yaw, 0f) * baseRot;
        E = WB(entr).center; D = WB(desk).center; dir = Flat(D - E);
        Vector3 spawn = E + dir * 2.3f;
        float floorTop = WB(floor).max.y;
        inst.transform.position += new Vector3(rigPos.x - spawn.x, rigPos.y - floorTop, rigPos.z - spawn.z);
        Debug.Log("[ClaudeLobby] room placed: yaw " + yaw.ToString("F1") + " pos " + inst.transform.position);

        // ---- 5. colliders (walkable floor, solid walls / furniture)
        string[] solid = { "Floor", "Walls", "Reception_Counter", "Back_Credenza", "Entrance_GlassDoors", "Door_ExamCorridor", "Window_Left",
                           "Queue_Kiosk", "Water_Dispenser", "Side_Table_Magazines_L", "Side_Table_Magazines_R", "Office_Chair_1", "Office_Chair_2" };
        int nc = 0;
        foreach (var mf in inst.GetComponentsInChildren<MeshFilter>(true))
        {
            string n = mf.gameObject.name;
            if (solid.Contains(n) || n.StartsWith("Waiting_Bench") || n.StartsWith("Plant_"))
            {
                if (mf.GetComponent<Collider>() == null) { var mc = Undo.AddComponent<MeshCollider>(mf.gameObject); mc.sharedMesh = mf.sharedMesh; nc++; }
            }
        }
        // the scene's ground plane would z-fight with the room floor: hide it but keep its collider
        var plane = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "Plane");
        if (plane != null && plane.GetComponent<MeshRenderer>() != null) plane.GetComponent<MeshRenderer>().enabled = false;
        Debug.Log("[ClaudeLobby] colliders added: " + nc);

        // ---- 6. lighting (soft, VR-friendly, realtime)
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.82f, 0.84f, 0.86f);
        RenderSettings.ambientEquatorColor = new Color(0.66f, 0.66f, 0.64f);
        RenderSettings.ambientGroundColor = new Color(0.4f, 0.38f, 0.36f);
        RenderSettings.ambientIntensity = 1f;
        RenderSettings.fog = false;
        foreach (var l in Object.FindObjectsOfType<Light>())
        {
            if (l.type == LightType.Directional)
            {
                Undo.RecordObject(l, "sun"); Undo.RecordObject(l.transform, "sun");
                l.intensity = 0.75f; l.color = new Color(1f, 0.96f, 0.9f); l.shadows = LightShadows.Soft; l.shadowStrength = 0.6f;
                l.transform.rotation = Quaternion.Euler(48f, yaw - 35f, 0f);
            }
        }
        var old = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "Lobby_Interior_Lights");
        if (old != null) Undo.DestroyObjectImmediate(old);
        var grp = new GameObject("Lobby_Interior_Lights"); Undo.RegisterCreatedObjectUndo(grp, "lights");
        Bounds wb = WB(walls);
        float ceilY = ceil != null ? WB(ceil).center.y : floorTop + 3.2f;
        // 2 x 2 soft fill lights + one over the desk
        Vector3 c = wb.center; Vector3 right = Vector3.Cross(Vector3.up, dir).normalized;
        float hx = wb.extents.magnitude * 0.25f;
        int k = 0;
        foreach (var a in new[] { -1f, 1f })
            foreach (var b in new[] { -1f, 1f })
                MakePoint(grp.transform, "Fill_" + (k++), new Vector3(c.x, ceilY - 0.45f, c.z) + right * a * 2.6f + dir * b * 2.0f, 0.85f, 7.5f, new Color(1f, 0.96f, 0.9f));
        MakePoint(grp.transform, "Desk_Light", new Vector3(D.x, ceilY - 0.6f, D.z) - dir * 0.5f, 0.7f, 4.5f, new Color(1f, 0.9f, 0.78f));
        // reflection probe for glass / metal / glossy floor
        var probeGO = new GameObject("Lobby_ReflectionProbe"); probeGO.transform.SetParent(grp.transform);
        probeGO.transform.position = new Vector3(c.x, floorTop + 1.6f, c.z);
        var probe = probeGO.AddComponent<ReflectionProbe>();
        probe.mode = ReflectionProbeMode.Baked; probe.boxProjection = true; probe.resolution = 128;
        probe.size = new Vector3(wb.size.x, ceilY - floorTop + 0.2f, wb.size.z);
        probe.center = new Vector3(0f, (ceilY - floorTop) * 0.5f - 1.6f + floorTop - floorTop, 0f);
        EditorSceneManager.MarkSceneDirty(scene);
        try { Lightmapping.BakeReflectionProbe(probe, Root + "/Lobby_ReflectionProbe.exr"); } catch (System.Exception e) { Debug.LogWarning("[ClaudeLobby] probe bake skipped: " + e.Message); }

        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = inst;
        if (SceneView.lastActiveSceneView != null) SceneView.lastActiveSceneView.FrameSelected();
        Debug.Log("[ClaudeLobby] DONE - Scene saved. Canvas left unchanged.");
    }

    static void MakePoint(Transform parent, string n, Vector3 pos, float intensity, float range, Color col)
    {
        var go = new GameObject(n); go.transform.SetParent(parent); go.transform.position = pos;
        var l = go.AddComponent<Light>(); l.type = LightType.Point; l.intensity = intensity; l.range = range; l.color = col;
        l.shadows = LightShadows.None; l.renderMode = LightRenderMode.Auto;
    }

    static Vector3 Flat(Vector3 v) { v.y = 0f; return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.zero; }

    static Transform FindDeep(Transform t, string name)
    {
        if (t.name == name) return t;
        foreach (Transform ch in t) { var r = FindDeep(ch, name); if (r != null) return r; }
        return null;
    }

    static Bounds WB(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>(true);
        if (rs.Length == 0) return new Bounds(t.position, Vector3.zero);
        Bounds b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
    }

    static void Setup(Material m, Spec s, Texture2D bt, Texture2D nt, bool urp)
    {
        Color col = bt != null ? Color.white : s.color; col.a = s.alpha;
        bool emits = s.emit > 0f;
        Color ec = s.emitTex ? Color.white * s.emit : s.emitColor * s.emit;
        if (urp)
        {
            m.SetColor("_BaseColor", col); m.SetTexture("_BaseMap", bt); if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", bt);
            m.SetFloat("_Smoothness", s.smooth); m.SetFloat("_Metallic", s.metal);
        }
        else
        {
            m.SetColor("_Color", col); m.SetTexture("_MainTex", bt);
            m.SetFloat("_Glossiness", s.smooth); m.SetFloat("_Metallic", s.metal);
        }
        if (nt != null) { m.SetTexture("_BumpMap", nt); m.SetFloat("_BumpScale", s.nScale); m.EnableKeyword("_NORMALMAP"); }
        else { m.SetTexture("_BumpMap", null); m.DisableKeyword("_NORMALMAP"); }
        if (emits)
        {
            m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", ec); m.SetTexture("_EmissionMap", s.emitTex ? bt : null);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        }
        else { m.DisableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.black); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack; }

        m.DisableKeyword("_ALPHATEST_ON"); m.DisableKeyword("_ALPHABLEND_ON"); m.DisableKeyword("_ALPHAPREMULTIPLY_ON"); m.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
        if (urp)
        {
            m.SetFloat("_Surface", s.mode == Mode.Transparent ? 1f : 0f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_AlphaClip", s.mode == Mode.Cutout ? 1f : 0f);
            if (m.HasProperty("_Cutoff")) m.SetFloat("_Cutoff", 0.5f);
            if (s.mode == Mode.Transparent)
            {
                m.SetOverrideTag("RenderType", "Transparent");
                m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                if (m.HasProperty("_SrcBlendAlpha")) m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
                if (m.HasProperty("_DstBlendAlpha")) m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
                m.SetFloat("_ZWrite", 0f); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.renderQueue = (int)RenderQueue.Transparent;
            }
            else
            {
                m.SetOverrideTag("RenderType", s.mode == Mode.Cutout ? "TransparentCutout" : "Opaque");
                m.SetFloat("_SrcBlend", (float)BlendMode.One); m.SetFloat("_DstBlend", (float)BlendMode.Zero); m.SetFloat("_ZWrite", 1f);
                if (s.mode == Mode.Cutout) { m.EnableKeyword("_ALPHATEST_ON"); m.renderQueue = (int)RenderQueue.AlphaTest; }
                else m.renderQueue = (int)RenderQueue.Geometry;
            }
        }
        else
        {
            switch (s.mode)
            {
                case Mode.Opaque:
                    m.SetFloat("_Mode", 0f); m.SetOverrideTag("RenderType", "");
                    m.SetInt("_SrcBlend", (int)BlendMode.One); m.SetInt("_DstBlend", (int)BlendMode.Zero); m.SetInt("_ZWrite", 1);
                    m.renderQueue = -1; break;
                case Mode.Cutout:
                    m.SetFloat("_Mode", 1f); m.SetOverrideTag("RenderType", "TransparentCutout");
                    m.SetInt("_SrcBlend", (int)BlendMode.One); m.SetInt("_DstBlend", (int)BlendMode.Zero); m.SetInt("_ZWrite", 1);
                    m.SetFloat("_Cutoff", 0.5f); m.EnableKeyword("_ALPHATEST_ON"); m.renderQueue = (int)RenderQueue.AlphaTest; break;
                case Mode.Transparent:
                    m.SetFloat("_Mode", 3f); m.SetOverrideTag("RenderType", "Transparent");
                    m.SetInt("_SrcBlend", (int)BlendMode.One); m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha); m.SetInt("_ZWrite", 0);
                    m.EnableKeyword("_ALPHAPREMULTIPLY_ON"); m.renderQueue = (int)RenderQueue.Transparent; break;
            }
        }
    }
}
#endif
