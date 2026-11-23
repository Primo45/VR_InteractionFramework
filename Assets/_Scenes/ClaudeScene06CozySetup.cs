#if UNITY_EDITOR
// Scene_06_SelectPingPong: use the BrightCozyRoom model as the set, keep the existing game objects
// (desks, Moonjars, basket, monitor, ping-pong balls) and place them inside the room.
// Menu: Tools > Claude > Setup Scene 06 Cozy Room
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class ClaudeScene06CozySetup
{
    const string Root = "Assets/CozyRoom_FBX";
    const string TexDir = Root + "/textures";
    const string MatDir = Root + "/Materials_Unity";
    const string ModelPath = Root + "/BrightCozyRoom.fbx";
    enum Mode { Opaque, Cutout, Transparent }
    class Spec
    {
        public string name, tex, normal; public Color color = Color.white; public float nScale = 1f, smooth = 0.3f, metal = 0f;
        public bool emitTex; public Color emitColor = Color.black; public float emit = 0f; public Mode mode = Mode.Opaque; public float alpha = 1f;
    }
    static Spec T(string n, string tex, float smooth, string normal = null, float ns = 1f) => new Spec { name = n, tex = tex, smooth = smooth, normal = normal, nScale = ns };
    static Spec C(string n, float r, float g, float b, float smooth, float metal = 0f) => new Spec { name = n, color = new Color(r, g, b).gamma, smooth = smooth, metal = metal };

    static List<Spec> Specs()
    {
        var L = new List<Spec>
        {
            T("M_Floor_Oak_Planks", "floor_wood_basecolor.jpg", 0.5f, "floor_wood_normal.png", 0.5f),
            T("M_Wall_Cream", "wall_cream_basecolor.jpg", 0.15f, "wall_normal.png", 0.3f),
            T("M_Wall_Sage", "wall_sage_basecolor.jpg", 0.15f, "wall_normal.png", 0.3f),
            T("M_Paint_White", "ceiling_white_basecolor.jpg", 0.4f, "wall_normal.png", 0.2f),
            T("M_Oak_Light", "oak_basecolor.jpg", 0.45f, "oak_normal.png", 0.4f),
            T("M_Walnut_Painted", "walnut_basecolor.jpg", 0.5f, "oak_normal.png", 0.3f),
            T("M_Fabric_Cream", "fabric_cream_basecolor.jpg", 0.1f, "fabric_normal.png", 0.7f),
            T("M_Fabric_Sage", "fabric_sage_basecolor.jpg", 0.1f, "fabric_normal.png", 0.7f),
            T("M_Fabric_Peach", "fabric_peach_basecolor.jpg", 0.1f, "fabric_normal.png", 0.7f),
            T("M_Fabric_SkyBlue", "fabric_skyblue_basecolor.jpg", 0.1f, "fabric_normal.png", 0.7f),
            T("M_Fabric_Blind", "fabric_blind_basecolor.jpg", 0.05f, "fabric_normal.png", 0.4f),
            T("M_Lampshade_Linen", "fabric_cream_basecolor.jpg", 0.1f, "fabric_normal.png", 0.4f),
            T("M_Rug_Berber", "rug_basecolor.jpg", 0.02f, "rug_normal.png", 0.9f),
            T("M_Wicker", "wicker_basecolor.jpg", 0.3f, "wicker_normal.png", 0.9f),
            T("M_Rattan_Lattice", "rattan_lattice_basecolor.png", 0.3f),
            T("M_Macrame", "macrame_basecolor.png", 0.05f),
            T("M_Poster_Elephant", "poster_elephant_basecolor.jpg", 0.3f),
            T("M_Poster_Deer", "poster_deer_basecolor.jpg", 0.3f),
            T("M_Poster_Bunny", "poster_bunny_basecolor.jpg", 0.3f),
            T("M_Poster_Whale", "poster_whale_basecolor.jpg", 0.3f),
            T("M_Exterior_Garden", "exterior_garden_basecolor.jpg", 0f),
            T("M_Leaf_Big", "leaf_big_basecolor.png", 0.5f),
            T("M_Leaf_Heart", "leaf_heart_basecolor.png", 0.5f),
            C("M_Ceramic_White", 0.95f, 0.94f, 0.92f, 0.65f), C("M_Soil", 0.22f, 0.15f, 0.1f, 0.05f),
            C("M_Plant_Stem", 0.3f, 0.5f, 0.25f, 0.3f), C("M_Metal_Black", 0.05f, 0.05f, 0.055f, 0.6f, 0.6f),
            C("M_Glass_Window", 0.9f, 0.97f, 1f, 0.97f), C("M_Cloud_Lamp", 1f, 0.97f, 0.95f, 0.4f),
            C("M_Cloud_Lamp_Peach", 1f, 0.88f, 0.84f, 0.4f), C("M_Star_Yellow", 1f, 0.85f, 0.35f, 0.5f),
            C("M_String", 0.9f, 0.88f, 0.84f, 0.1f), C("M_Bulb_Warm", 1f, 0.9f, 0.75f, 0.7f), C("M_Paper", 0.96f, 0.95f, 0.92f, 0.2f),
            C("M_Book_1", 0.95f, 0.72f, 0.66f, 0.4f), C("M_Book_2", 0.62f, 0.78f, 0.86f, 0.4f), C("M_Book_3", 0.98f, 0.88f, 0.62f, 0.4f),
            C("M_Book_4", 0.7f, 0.8f, 0.66f, 0.4f), C("M_Book_5", 0.86f, 0.76f, 0.9f, 0.4f), C("M_Book_6", 0.96f, 0.95f, 0.9f, 0.4f),
        };
        var d = L.ToDictionary(s => s.name);
        foreach (var n in new[] { "M_Rattan_Lattice", "M_Macrame", "M_Leaf_Big", "M_Leaf_Heart" }) d[n].mode = Mode.Cutout;
        d["M_Glass_Window"].mode = Mode.Transparent; d["M_Glass_Window"].alpha = 0.12f;
        d["M_Exterior_Garden"].emitTex = true; d["M_Exterior_Garden"].emit = 0.9f;
        d["M_Cloud_Lamp"].emitColor = new Color(1f, 0.93f, 0.88f); d["M_Cloud_Lamp"].emit = 0.6f;
        d["M_Cloud_Lamp_Peach"].emitColor = new Color(1f, 0.86f, 0.8f); d["M_Cloud_Lamp_Peach"].emit = 0.5f;
        d["M_Star_Yellow"].emitColor = new Color(1f, 0.8f, 0.3f); d["M_Star_Yellow"].emit = 0.8f;
        d["M_Bulb_Warm"].emitColor = new Color(1f, 0.85f, 0.65f); d["M_Bulb_Warm"].emit = 1.8f;
        return L;
    }

    static bool IsURP() { var rp = GraphicsSettings.currentRenderPipeline; return rp != null && rp.GetType().Name.Contains("Universal"); }

    [MenuItem("Tools/Claude/Setup Scene 06 Cozy Room")]
    public static void Run()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(scene.path)) { Debug.LogError("[ClaudeCozy] open Scene_06_SelectPingPong first"); return; }
        if (!scene.name.Contains("06")) Debug.LogWarning("[ClaudeCozy] active scene is " + scene.name + " (expected Scene_06)");
        EditorSceneManager.SaveScene(scene);
        string bak = scene.path.Replace(".unity", "_backup_before_cozyroom.unity");
        if (!File.Exists(bak)) AssetDatabase.CopyAsset(scene.path, bak);
        Debug.Log("[ClaudeCozy] scene backup: " + bak);
        bool urp = IsURP();

        // ---- bring the room files in from Desktop\CozyRoom_FBX (same as Assets > Import New Asset)
        if (!File.Exists(ModelPath))
        {
            string src = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.DesktopDirectory), "CozyRoom_FBX");
            if (!File.Exists(Path.Combine(src, "BrightCozyRoom.fbx"))) { Debug.LogError("[ClaudeCozy] not found: " + src + "\\BrightCozyRoom.fbx"); return; }
            Directory.CreateDirectory(TexDir);
            File.Copy(Path.Combine(src, "BrightCozyRoom.fbx"), ModelPath, true);
            foreach (var f in Directory.GetFiles(Path.Combine(src, "textures"))) File.Copy(f, TexDir + "/" + Path.GetFileName(f), true);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("[ClaudeCozy] imported room files from " + src);
        }

        // ---- textures + materials
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { TexDir }))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid);
            var ti = AssetImporter.GetAtPath(p) as TextureImporter; if (ti == null) continue;
            string f = Path.GetFileNameWithoutExtension(p).ToLower(); bool ch = false;
            if (f.EndsWith("_normal") && ti.textureType != TextureImporterType.NormalMap) { ti.textureType = TextureImporterType.NormalMap; ch = true; }
            if (f.EndsWith("_roughness") && ti.sRGBTexture) { ti.sRGBTexture = false; ch = true; }
            if (p.ToLower().EndsWith(".png") && !f.EndsWith("_normal") && !ti.alphaIsTransparency) { ti.alphaIsTransparency = true; ch = true; }
            if (ch) ti.SaveAndReimport();
        }
        if (!AssetDatabase.IsValidFolder(MatDir)) AssetDatabase.CreateFolder(Root, "Materials_Unity");
        Shader sh = Shader.Find(urp ? "Universal Render Pipeline/Lit" : "Standard");
        var mats = new Dictionary<string, Material>();
        foreach (var s in Specs())
        {
            string mp = MatDir + "/" + s.name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(mp);
            if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, mp); }
            m.shader = sh;
            var bt = s.tex != null ? AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + "/" + s.tex) : null;
            var nt = s.normal != null ? AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + "/" + s.normal) : null;
            SetupMat(m, s, bt, nt, urp); EditorUtility.SetDirty(m); mats[s.name] = m;
        }
        AssetDatabase.SaveAssets();
        var mi = AssetImporter.GetAtPath(ModelPath) as ModelImporter;
        if (mi == null) { Debug.LogError("[ClaudeCozy] model not found: " + ModelPath); return; }
        mi.importCameras = false; mi.importLights = false;
        mi.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
        mi.materialLocation = ModelImporterMaterialLocation.InPrefab;
        foreach (var kv in mats) mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), kv.Key), kv.Value);
        mi.SaveAndReimport();

        // ---- instance
        var roots = scene.GetRootGameObjects();
        GameObject inst = roots.FirstOrDefault(g => g.name == "BrightCozyRoom");
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
        if (inst == null) { inst = (GameObject)PrefabUtility.InstantiatePrefab(asset, scene); inst.name = "BrightCozyRoom"; Undo.RegisterCreatedObjectUndo(inst, "cozy"); }
        Quaternion baseRot = asset.transform.localRotation;
        inst.transform.position = Vector3.zero; inst.transform.rotation = baseRot;

        // ---- old room off (kept in scene)
        foreach (var g in roots.Where(g => g.name.ToLower() == "room")) { Undo.RecordObject(g, "room"); g.SetActive(false); Debug.Log("[ClaudeCozy] hid old '" + g.name + "'"); }

        // ---- gameplay objects
        string[] keys = { "desk", "moonjar", "basket", "monitor", "pingpong", "ping pong" };
        var game = roots.Where(g => g.activeInHierarchy && keys.Any(k => g.name.ToLower().StartsWith(k))).ToList();
        GameObject rig = roots.FirstOrDefault(g => g.name.Contains("XR Rig")) ?? roots.FirstOrDefault(g => g.name.ToLower().Contains("rig"));
        Vector3 rigPos = rig != null ? rig.transform.position : Vector3.zero;
        Bounds gb = new Bounds(rigPos + (rig != null ? rig.transform.forward : Vector3.forward) * 1.5f, Vector3.one * 0.5f);
        bool first = true;
        foreach (var g in game)
            foreach (var r in g.GetComponentsInChildren<Renderer>())
            {
                if (first) { gb = r.bounds; first = false; } else gb.Encapsulate(r.bounds);
            }
        float floorY = rigPos.y;
        var deskRs = game.Where(g => g.name.ToLower().StartsWith("desk")).SelectMany(g => g.GetComponentsInChildren<Renderer>()).ToList();
        if (deskRs.Count > 0) floorY = deskRs.Min(r => r.bounds.min.y);
        Vector3 G = gb.center;
        Debug.Log("[ClaudeCozy] gameplay objects: " + game.Count + ", center " + G + ", floor " + floorY.ToString("F3"));

        // ---- orientation: player looks toward the window wall
        Transform rad = FindDeep(inst.transform, "Radiator"), ext = FindDeep(inst.transform, "Exterior_Garden_View"), floor = FindDeep(inst.transform, "Floor");
        if (rad == null || ext == null || floor == null) { Debug.LogError("[ClaudeCozy] room children not found"); return; }
        Vector3 t = Flat(G - rigPos); if (t == Vector3.zero) t = Flat(rig != null ? rig.transform.forward : Vector3.forward);
        Vector3 dir = Flat(WB(ext).center - WB(rad).center);
        float yaw = Vector3.SignedAngle(dir, t, Vector3.up);
        inst.transform.rotation = Quaternion.Euler(0f, yaw, 0f) * baseRot;
        dir = Flat(WB(ext).center - WB(rad).center);
        Vector3 right = Vector3.Cross(Vector3.up, dir).normalized;
        // room coordinates (Blender metres): x right, y toward window, z up; floor centre = (0,0,0)
        System.Func<float, float, float, Vector3> B2W = (bx, by, bz) =>
        {
            Bounds fb = WB(floor); Vector3 c = new Vector3(fb.center.x, fb.max.y, fb.center.z);
            return c + right * bx + dir * by + Vector3.up * bz;
        };
        // gameplay centre -> room point (0.1, 0.6)
        Vector3 off = G - B2W(0.1f, 0.6f, 0f); off.y = floorY - WB(floor).max.y;
        inst.transform.position += off;
        // keep the player inside (front wall at y=-3, side walls at x=+-2.5)
        Vector3 c0 = B2W(0, 0, 0);
        float sy = Vector3.Dot(rigPos - c0, dir), sx = Vector3.Dot(rigPos - c0, right);
        Vector3 shift = Vector3.zero;
        if (sy < -2.4f) shift += dir * (sy + 2.4f);
        if (sx < -2.0f) shift += right * (sx + 2.0f); else if (sx > 2.0f) shift += right * (sx - 2.0f);
        if (shift != Vector3.zero) { inst.transform.position += shift; Debug.Log("[ClaudeCozy] room shifted to keep the player inside: " + shift); }
        Debug.Log("[ClaudeCozy] room yaw " + yaw.ToString("F1") + " pos " + inst.transform.position);

        // ---- hide room furniture that collides with the game area or the player spot
        string[] keep = { "Floor", "Ceiling", "Walls", "Trim_Skirting_Crown", "Door", "Window", "Radiator", "Exterior_Garden_View", "Rug",
                          "Wardrobe_Shelving", "Floating_Shelves", "Wall_Stars", "Macrame_Wall_Hanging", "Pendant_Rattan", "Plant_Pothos_Wardrobe", "Plant_Pothos_Shelf" };
        Bounds safe = gb; safe.Expand(new Vector3(0.6f, 0f, 0.6f));
        var hidden = new List<string>();
        foreach (var mr in inst.GetComponentsInChildren<MeshRenderer>(true))
        {
            string n = mr.gameObject.name;
            if (keep.Contains(n) || n.StartsWith("Art_") || n.StartsWith("Cloud_Lamp")) continue;
            Bounds b = mr.bounds;
            bool hitGame = b.min.x < safe.max.x && b.max.x > safe.min.x && b.min.z < safe.max.z && b.max.z > safe.min.z;
            Vector2 rp = new Vector2(rigPos.x, rigPos.z), bc = new Vector2(Mathf.Clamp(rp.x, b.min.x, b.max.x), Mathf.Clamp(rp.y, b.min.z, b.max.z));
            bool hitPlayer = Vector2.Distance(rp, bc) < 0.8f;
            if (hitGame || hitPlayer) { Undo.RecordObject(mr.gameObject, "hide"); mr.gameObject.SetActive(false); hidden.Add(n); }
        }
        Debug.Log("[ClaudeCozy] hidden room items (overlapping game area/player): " + string.Join(", ", hidden));

        // ---- colliders
        string[] solid = { "Floor", "Walls", "Wardrobe_Shelving", "Dresser", "Armchair_Sage", "Bench_Oak_FrontWall", "Side_Table", "Door", "Radiator", "Pouf_Knit" };
        foreach (var mf in inst.GetComponentsInChildren<MeshFilter>(true))
            if (solid.Contains(mf.gameObject.name) && mf.GetComponent<Collider>() == null) { var mc = Undo.AddComponent<MeshCollider>(mf.gameObject); mc.sharedMesh = mf.sharedMesh; }
        var oldSlab = roots.FirstOrDefault(g => g.name == "CozyRoom_FloorCollider"); if (oldSlab != null) Undo.DestroyObjectImmediate(oldSlab);
        var slab = new GameObject("CozyRoom_FloorCollider"); Undo.RegisterCreatedObjectUndo(slab, "slab");
        slab.transform.position = B2W(0, 0, -0.25f); slab.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
        var bc2 = slab.AddComponent<BoxCollider>(); bc2.size = new Vector3(5.2f, 0.5f, 6.2f);

        // ---- lighting (bright, cozy, VR friendly)
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.93f, 0.92f, 0.9f);
        RenderSettings.ambientEquatorColor = new Color(0.8f, 0.77f, 0.72f);
        RenderSettings.ambientGroundColor = new Color(0.5f, 0.46f, 0.42f);
        RenderSettings.ambientIntensity = 1f; RenderSettings.fog = false;
        var extR = ext.GetComponent<Renderer>(); if (extR != null) extR.shadowCastingMode = ShadowCastingMode.Off;
        foreach (var l in Object.FindObjectsOfType<Light>())
            if (l.type == LightType.Directional)
            {
                Undo.RecordObject(l, "sun"); Undo.RecordObject(l.transform, "sun");
                l.intensity = 0.9f; l.color = new Color(1f, 0.95f, 0.86f); l.shadows = LightShadows.Soft; l.shadowStrength = 0.55f;
                l.transform.rotation = Quaternion.LookRotation((-dir * 0.75f + Vector3.down * 0.66f + right * 0.15f).normalized, Vector3.up);
            }
        var oldG = roots.FirstOrDefault(g => g.name == "CozyRoom_Lights"); if (oldG != null) Undo.DestroyObjectImmediate(oldG);
        var grp = new GameObject("CozyRoom_Lights"); Undo.RegisterCreatedObjectUndo(grp, "lights");
        P(grp, "Fill_Left", B2W(-1.2f, 0.4f, 2.45f), 0.55f, 6f, new Color(1f, 0.96f, 0.9f));
        P(grp, "Fill_Right", B2W(1.2f, 0.4f, 2.45f), 0.55f, 6f, new Color(1f, 0.96f, 0.9f));
        P(grp, "Pendant_Warm", B2W(0.1f, 0.25f, 2.15f), 0.7f, 4.5f, new Color(1f, 0.86f, 0.68f));
        P(grp, "FloorLamp_Warm", B2W(-2.15f, -2.6f, 1.45f), 0.5f, 3f, new Color(1f, 0.85f, 0.65f));
        P(grp, "Window_Bounce", B2W(0.2f, 2.5f, 1.6f), 0.45f, 4f, new Color(0.92f, 0.96f, 1f));
        var pg = new GameObject("CozyRoom_ReflectionProbe"); pg.transform.SetParent(grp.transform); pg.transform.position = B2W(0, 0, 1.4f);
        var probe = pg.AddComponent<ReflectionProbe>(); probe.mode = ReflectionProbeMode.Baked; probe.boxProjection = true; probe.resolution = 128;
        probe.size = new Vector3(5.2f, 3.0f, 6.2f); probe.center = new Vector3(0f, 0.0f, 0f);
        pg.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
        EditorSceneManager.MarkSceneDirty(scene);
        try { Lightmapping.BakeReflectionProbe(probe, Root + "/CozyRoom_ReflectionProbe.exr"); } catch (System.Exception e) { Debug.LogWarning("[ClaudeCozy] probe bake skipped: " + e.Message); }
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = inst;
        Debug.Log("[ClaudeCozy] DONE - scene saved. Game objects untouched, old room hidden.");
    }

    static void P(GameObject parent, string n, Vector3 pos, float intensity, float range, Color col)
    {
        var go = new GameObject(n); go.transform.SetParent(parent.transform); go.transform.position = pos;
        var l = go.AddComponent<Light>(); l.type = LightType.Point; l.intensity = intensity; l.range = range; l.color = col; l.shadows = LightShadows.None;
    }
    static Vector3 Flat(Vector3 v) { v.y = 0f; return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.zero; }
    static Transform FindDeep(Transform t, string name)
    {
        if (t.name == name && t.GetComponent<Renderer>() != null) return t;
        foreach (Transform ch in t) { var r = FindDeep(ch, name); if (r != null) return r; }
        return null;
    }
    static Bounds WB(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>(true);
        if (rs.Length == 0) return new Bounds(t.position, Vector3.zero);
        Bounds b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
    }
    static void SetupMat(Material m, Spec s, Texture2D bt, Texture2D nt, bool urp)
    {
        Color col = bt != null ? Color.white : s.color; col.a = s.alpha;
        Color ec = s.emitTex ? Color.white * s.emit : s.emitColor * s.emit;
        if (urp) { m.SetColor("_BaseColor", col); m.SetTexture("_BaseMap", bt); if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", bt); m.SetFloat("_Smoothness", s.smooth); }
        else { m.SetColor("_Color", col); m.SetTexture("_MainTex", bt); m.SetFloat("_Glossiness", s.smooth); }
        m.SetFloat("_Metallic", s.metal);
        if (nt != null) { m.SetTexture("_BumpMap", nt); m.SetFloat("_BumpScale", s.nScale); m.EnableKeyword("_NORMALMAP"); } else { m.SetTexture("_BumpMap", null); m.DisableKeyword("_NORMALMAP"); }
        if (s.emit > 0f) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", ec); m.SetTexture("_EmissionMap", s.emitTex ? bt : null); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; }
        else { m.DisableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.black); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack; }
        m.DisableKeyword("_ALPHATEST_ON"); m.DisableKeyword("_ALPHABLEND_ON"); m.DisableKeyword("_ALPHAPREMULTIPLY_ON"); m.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
        if (urp)
        {
            m.SetFloat("_Surface", s.mode == Mode.Transparent ? 1f : 0f); m.SetFloat("_Blend", 0f); m.SetFloat("_AlphaClip", s.mode == Mode.Cutout ? 1f : 0f);
            if (m.HasProperty("_Cutoff")) m.SetFloat("_Cutoff", 0.5f);
            if (s.mode == Mode.Transparent)
            {
                m.SetOverrideTag("RenderType", "Transparent"); m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                if (m.HasProperty("_SrcBlendAlpha")) m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
                if (m.HasProperty("_DstBlendAlpha")) m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
                m.SetFloat("_ZWrite", 0f); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)RenderQueue.Transparent;
            }
            else
            {
                m.SetOverrideTag("RenderType", s.mode == Mode.Cutout ? "TransparentCutout" : "Opaque");
                m.SetFloat("_SrcBlend", (float)BlendMode.One); m.SetFloat("_DstBlend", (float)BlendMode.Zero); m.SetFloat("_ZWrite", 1f);
                if (s.mode == Mode.Cutout) { m.EnableKeyword("_ALPHATEST_ON"); m.renderQueue = (int)RenderQueue.AlphaTest; } else m.renderQueue = (int)RenderQueue.Geometry;
            }
        }
        else
        {
            if (s.mode == Mode.Opaque) { m.SetFloat("_Mode", 0f); m.SetOverrideTag("RenderType", ""); m.SetInt("_SrcBlend", 1); m.SetInt("_DstBlend", 0); m.SetInt("_ZWrite", 1); m.renderQueue = -1; }
            else if (s.mode == Mode.Cutout) { m.SetFloat("_Mode", 1f); m.SetOverrideTag("RenderType", "TransparentCutout"); m.SetInt("_SrcBlend", 1); m.SetInt("_DstBlend", 0); m.SetInt("_ZWrite", 1); m.SetFloat("_Cutoff", 0.5f); m.EnableKeyword("_ALPHATEST_ON"); m.renderQueue = (int)RenderQueue.AlphaTest; }
            else { m.SetFloat("_Mode", 3f); m.SetOverrideTag("RenderType", "Transparent"); m.SetInt("_SrcBlend", (int)BlendMode.One); m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha); m.SetInt("_ZWrite", 0); m.EnableKeyword("_ALPHAPREMULTIPLY_ON"); m.renderQueue = (int)RenderQueue.Transparent; }
        }
    }
}
#endif
