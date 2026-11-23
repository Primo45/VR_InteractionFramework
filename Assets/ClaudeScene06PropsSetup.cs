#if UNITY_EDITOR
// Scene_06_SelectPingPong: add the PingPong7Colors props (3 cardboard boxes, clear glass vase, 105 balls)
// into the BrightCozyRoom. Boxes go against free wall spots, balls are put inside the boxes by colour,
// the vase stands next to the boxes. Existing game objects are not touched.
// Menu: Tools > Claude > Add PingPong Props (Scene 06)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class ClaudeScene06PropsSetup
{
    const string Root = "Assets/PingPong7Colors_Props";
    const string TexDir = Root + "/textures";
    const string MatDir = Root + "/Materials_Unity";
    static readonly string[] Models = { "CardboardBoxes_x3.fbx", "GlassVase_Clear.fbx", "PingPongBalls_7Colors_x105.fbx" };
    static readonly string[] Colors = { "White", "LightGreen", "DarkGreen", "Yellow", "Orange", "Red", "Black" };

    [MenuItem("Tools/Claude/Add PingPong Props (Scene 06)")]
    public static void Run()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(scene.path)) { Debug.LogError("[ClaudeProps] open Scene_06_SelectPingPong first"); return; }
        string bak = scene.path.Replace(".unity", "_backup_before_props.unity");
        if (!File.Exists(bak)) AssetDatabase.CopyAsset(scene.path, bak);      // copy of the last saved version
        EditorSceneManager.SaveScene(scene);
        bool urp = GraphicsSettings.currentRenderPipeline != null && GraphicsSettings.currentRenderPipeline.GetType().Name.Contains("Universal");

        // ---- 1. bring the files in from Desktop\PingPong7Colors_Props_FBX (same as Import New Asset)
        string src = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.DesktopDirectory), "PingPong7Colors_Props_FBX");
        if (!File.Exists(Root + "/" + Models[0]))
        {
            if (!Directory.Exists(src)) { Debug.LogError("[ClaudeProps] not found: " + src); return; }
            Directory.CreateDirectory(TexDir);
            foreach (var m in Models) File.Copy(Path.Combine(src, m), Root + "/" + m, true);
            foreach (var f in Directory.GetFiles(Path.Combine(src, "textures"))) File.Copy(f, TexDir + "/" + Path.GetFileName(f), true);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        }
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { TexDir }))
        {
            string p = AssetDatabase.GUIDToAssetPath(guid); var ti = AssetImporter.GetAtPath(p) as TextureImporter; if (ti == null) continue;
            string f = Path.GetFileNameWithoutExtension(p).ToLower(); bool ch = false;
            if (f.EndsWith("_normal") && ti.textureType != TextureImporterType.NormalMap) { ti.textureType = TextureImporterType.NormalMap; ch = true; }
            if (f.EndsWith("_roughness") && ti.sRGBTexture) { ti.sRGBTexture = false; ch = true; }
            if (ch) ti.SaveAndReimport();
        }

        // ---- 2. materials
        if (!AssetDatabase.IsValidFolder(MatDir)) AssetDatabase.CreateFolder(Root, "Materials_Unity");
        Shader sh = Shader.Find(urp ? "Universal Render Pipeline/Lit" : "Standard");
        var mats = new Dictionary<string, Material>();
        mats["M_Cardboard_Outer"] = Mat("M_Cardboard_Outer", sh, urp, "cardboard_outer_basecolor.jpg", "cardboard_normal.png", 0.5f, 0.12f, false, 1f);
        mats["M_Cardboard_Inner"] = Mat("M_Cardboard_Inner", sh, urp, "cardboard_inner_basecolor.jpg", "cardboard_normal.png", 0.8f, 0.1f, false, 1f);
        mats["M_Cardboard_Edge"] = Mat("M_Cardboard_Edge", sh, urp, "cardboard_edge_basecolor.jpg", "cardboard_edge_normal.png", 1f, 0.05f, false, 1f);
        mats["M_Glass_Clear"] = Mat("M_Glass_Clear", sh, urp, "glass_vase_basecolor.jpg", "glass_vase_normal.png", 0.15f, 0.95f, true, 0.18f);
        foreach (var c in Colors)
            mats["M_PingPong_" + c] = Mat("M_PingPong_" + c, sh, urp, "pingpong_" + c.ToLower() + "_basecolor.jpg", "pingpong_normal.png", 0.4f, 0.65f, false, 1f);
        AssetDatabase.SaveAssets();
        foreach (var m in Models)
        {
            var mi = AssetImporter.GetAtPath(Root + "/" + m) as ModelImporter; if (mi == null) { Debug.LogError("[ClaudeProps] missing " + m); return; }
            mi.importCameras = false; mi.importLights = false;
            mi.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            mi.materialLocation = ModelImporterMaterialLocation.InPrefab;
            foreach (var kv in mats) mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), kv.Key), kv.Value);
            mi.SaveAndReimport();
        }

        // ---- 3. room frame (BrightCozyRoom must already be in the scene)
        var roots = scene.GetRootGameObjects();
        var cozy = roots.FirstOrDefault(g => g.name == "BrightCozyRoom");
        if (cozy == null) { Debug.LogError("[ClaudeProps] BrightCozyRoom not in scene - run 'Setup Scene 06 Cozy Room' first"); return; }
        Transform floor = FindR(cozy.transform, "Floor"), rad = FindR(cozy.transform, "Radiator"), ext = FindR(cozy.transform, "Exterior_Garden_View");
        Bounds fb = WB(floor);
        Vector3 dir = Flat(WB(ext).center - WB(rad).center), right = Vector3.Cross(Vector3.up, dir).normalized;
        Vector3 c0 = new Vector3(fb.center.x, fb.max.y, fb.center.z);
        System.Func<float, float, Vector3> B2W = (bx, by) => c0 + right * bx + dir * by;
        float roomYaw = Vector3.SignedAngle(Vector3.forward, dir, Vector3.up);

        // remove a previous run
        foreach (var n in new[] { "PingPong7Colors_Props" }) { var o = roots.FirstOrDefault(g => g.name == n); if (o != null) Undo.DestroyObjectImmediate(o); }
        var group = new GameObject("PingPong7Colors_Props"); Undo.RegisterCreatedObjectUndo(group, "props");

        // ---- 4. instantiate the three models together (keeps the Blender layout: boxes behind, 7 rows of balls in front, vase at the side)
        var boxesGO = Inst(Root + "/CardboardBoxes_x3.fbx", group); var vaseGO = Inst(Root + "/GlassVase_Clear.fbx", group); var ballsGO = Inst(Root + "/PingPongBalls_7Colors_x105.fbx", group);
        var boxes = boxesGO.GetComponentsInChildren<MeshRenderer>().Where(r => r.name.StartsWith("CardboardBox")).Select(r => r.transform).OrderBy(t => t.name).ToList();
        var vase = vaseGO.GetComponentsInChildren<MeshRenderer>().First().transform;
        var balls = ballsGO.GetComponentsInChildren<MeshRenderer>().Select(r => r.transform).ToList();
        var box2 = boxes.FirstOrDefault(t => t.name == "CardboardBox_02");
        var ballRef = balls.FirstOrDefault(t => t.name == "PingPong_Black_08");
        if (box2 == null || ballRef == null) { Debug.LogError("[ClaudeProps] reference objects not found"); return; }

        // ---- 5. orient: balls toward the player, boxes toward the window
        Vector3 layoutFwd = Flat(box2.position - ballRef.position);
        float yaw = Vector3.SignedAngle(layoutFwd, dir, Vector3.up);
        group.transform.rotation = Quaternion.Euler(0f, yaw, 0f) * group.transform.rotation;
        // centre of the set -> room point (0.1, 0.45), standing on the floor
        Vector3 mid = (box2.position + ballRef.position) * 0.5f;
        Vector3 target = B2W(0.1f, 0.45f);
        float minY = boxes.Min(t => WB(t).min.y);
        group.transform.position += new Vector3(target.x - mid.x, c0.y - minY + 0.002f, target.z - mid.z);

        // ---- 6. colliders
        foreach (var b in boxes) AddMeshCollider(b);
        AddMeshCollider(vase);
        foreach (var ball in balls)
            if (ball.GetComponent<Collider>() == null) { var sc = Undo.AddComponent<SphereCollider>(ball.gameObject); sc.radius = 0.02f / Mathf.Max(0.0001f, ball.lossyScale.x); }

        // ---- 7. bring back room furniture hidden earlier, if it no longer collides with anything
        Bounds set = WB(group.transform); set.Expand(new Vector3(0.4f, 0f, 0.4f));
        var rig = roots.FirstOrDefault(g => g.name.Contains("XR Rig"));
        var others = roots.Where(g => g.activeInHierarchy && g != cozy && g != group && g.GetComponentInChildren<Renderer>() != null
                                      && !g.name.Contains("XR Rig") && !g.name.StartsWith("CozyRoom")).SelectMany(g => g.GetComponentsInChildren<Renderer>()).Select(r => r.bounds).ToList();
        var restored = new List<string>();
        string[] candidates = { "Armchair_Sage", "Dresser", "Floor_Cushion", "Floor_Cushion_Sky", "Pouf_Knit", "Side_Table", "Wicker_Basket_Blanket",
                                "Floor_Lamp", "Bench_Oak_FrontWall", "Plant_Big_Corner", "Plant_Big_RightWall", "Plant_Small_Dresser" };
        foreach (Transform t in cozy.GetComponentsInChildren<Transform>(true))
        {
            if (t.gameObject.activeSelf || !candidates.Contains(t.name)) continue;
            t.gameObject.SetActive(true);
            var b = WB(t);
            bool hit = Overlap(b, set) || others.Any(o => Overlap(b, o));
            if (rig != null)
            {
                Vector2 rp = new Vector2(rig.transform.position.x, rig.transform.position.z);
                Vector2 cp = new Vector2(Mathf.Clamp(rp.x, b.min.x, b.max.x), Mathf.Clamp(rp.y, b.min.z, b.max.z));
                if (Vector2.Distance(rp, cp) < 0.8f) hit = true;
            }
            if (hit) t.gameObject.SetActive(false); else { Undo.RecordObject(t.gameObject, "restore"); restored.Add(t.name); }
        }
        Debug.Log("[ClaudeProps] room furniture restored: " + string.Join(", ", restored));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = group;
        if (SceneView.lastActiveSceneView != null) SceneView.lastActiveSceneView.FrameSelected();
        Debug.Log("[ClaudeProps] DONE - " + boxes.Count + " boxes, vase and " + balls.Count + " balls placed. Scene saved (backup: " + bak + ")");
    }

    static GameObject Inst(string path, GameObject parent)
    {
        var a = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        var g = (GameObject)PrefabUtility.InstantiatePrefab(a, parent.scene);
        PrefabUtility.UnpackPrefabInstance(g, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
        g.transform.SetParent(parent.transform, true);
        return g;
    }

    static bool Overlap(Bounds a, Bounds b) => a.min.x < b.max.x && a.max.x > b.min.x && a.min.z < b.max.z && a.max.z > b.min.z;

    static bool FindSpot(System.Func<float, float, Vector3> B2W, Vector3 c0, List<Bounds> obst, float half, List<Vector3> placed, out Vector3 best, out Vector3 wallN)
    {
        best = Vector3.zero; wallN = Vector3.zero; float bestScore = float.MaxValue;
        for (float bx = -2.45f + half; bx <= 2.45f - half; bx += 0.1f)
            for (float by = -2.95f + half; by <= 2.95f - half; by += 0.1f)
            {
                Vector3 p = B2W(bx, by);
                var fp = new Bounds(p + Vector3.up * 0.3f, new Vector3(half * 2f, 0.6f, half * 2f));
                if (obst.Any(o => o.min.x < fp.max.x && o.max.x > fp.min.x && o.min.z < fp.max.z && o.max.z > fp.min.z)) continue;
                float dx = 2.5f - Mathf.Abs(bx), dy = 3.0f - Mathf.Abs(by);
                float score = Mathf.Min(dx, dy);
                if (placed.Count > 0) score += 0.6f * placed.Min(q => Vector3.Distance(q, p));
                if (score < bestScore)
                {
                    bestScore = score; best = p;
                    wallN = dx < dy ? (B2W(Mathf.Sign(bx), 0) - B2W(0, 0)).normalized : (B2W(0, Mathf.Sign(by)) - B2W(0, 0)).normalized;
                }
            }
        return bestScore < float.MaxValue;
    }

    static void PlaceOnFloor(Transform t, Vector3 p, float roomYaw, Vector3 wallN)
    {
        Undo.RecordObject(t, "place");
        Quaternion baseRot = t.rotation;
        Vector3 along = Vector3.Cross(Vector3.up, wallN).normalized;   // wall direction
        Quaternion bestQ = baseRot; float bestExt = -1f;
        foreach (float a in new[] { 0f, 90f })
        {
            t.rotation = Quaternion.Euler(0f, roomYaw + a, 0f) * baseRot;
            var b = WB(t); float ext = Mathf.Abs(along.x) * b.size.x + Mathf.Abs(along.z) * b.size.z;
            if (ext > bestExt) { bestExt = ext; bestQ = t.rotation; }
        }
        t.rotation = bestQ;
        var bb = WB(t);
        t.position += new Vector3(p.x - bb.center.x, p.y - bb.min.y + 0.001f, p.z - bb.center.z);
    }

    static void AddMeshCollider(Transform t)
    {
        var mf = t.GetComponent<MeshFilter>(); if (mf == null || t.GetComponent<Collider>() != null) return;
        var mc = Undo.AddComponent<MeshCollider>(t.gameObject); mc.sharedMesh = mf.sharedMesh;
    }

    static Material Mat(string name, Shader sh, bool urp, string tex, string nrm, float ns, float smooth, bool transparent, float alpha)
    {
        string mp = MatDir + "/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(mp);
        if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, mp); }
        m.shader = sh;
        var bt = AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + "/" + tex);
        var nt = AssetDatabase.LoadAssetAtPath<Texture2D>(TexDir + "/" + nrm);
        Color col = Color.white; col.a = alpha;
        if (urp) { m.SetColor("_BaseColor", col); m.SetTexture("_BaseMap", bt); if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", bt); m.SetFloat("_Smoothness", smooth); }
        else { m.SetColor("_Color", col); m.SetTexture("_MainTex", bt); m.SetFloat("_Glossiness", smooth); }
        m.SetFloat("_Metallic", 0f);
        if (nt != null) { m.SetTexture("_BumpMap", nt); m.SetFloat("_BumpScale", ns); m.EnableKeyword("_NORMALMAP"); }
        m.DisableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.black);
        m.DisableKeyword("_ALPHATEST_ON"); m.DisableKeyword("_ALPHAPREMULTIPLY_ON"); m.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
        if (!transparent)
        {
            if (urp) { m.SetFloat("_Surface", 0f); m.SetOverrideTag("RenderType", "Opaque"); m.SetFloat("_SrcBlend", 1f); m.SetFloat("_DstBlend", 0f); m.SetFloat("_ZWrite", 1f); m.renderQueue = (int)RenderQueue.Geometry; }
            else { m.SetFloat("_Mode", 0f); m.SetOverrideTag("RenderType", ""); m.SetInt("_SrcBlend", 1); m.SetInt("_DstBlend", 0); m.SetInt("_ZWrite", 1); m.renderQueue = -1; }
        }
        else if (urp)
        {
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f); m.SetOverrideTag("RenderType", "Transparent");
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0f);
            if (m.HasProperty("_SrcBlendAlpha")) m.SetFloat("_SrcBlendAlpha", 1f);
            if (m.HasProperty("_DstBlendAlpha")) m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)RenderQueue.Transparent;
        }
        else
        {
            m.SetFloat("_Mode", 3f); m.SetOverrideTag("RenderType", "Transparent"); m.SetInt("_SrcBlend", (int)BlendMode.One);
            m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha); m.SetInt("_ZWrite", 0); m.EnableKeyword("_ALPHAPREMULTIPLY_ON"); m.renderQueue = (int)RenderQueue.Transparent;
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    static Vector3 Flat(Vector3 v) { v.y = 0f; return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.zero; }
    static Transform FindR(Transform t, string name)
    {
        if (t.name == name && t.GetComponent<Renderer>() != null) return t;
        foreach (Transform ch in t) { var r = FindR(ch, name); if (r != null) return r; }
        return null;
    }
    static Bounds WB(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>(true);
        if (rs.Length == 0) return new Bounds(t.position, Vector3.zero);
        Bounds b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
    }
}
#endif
