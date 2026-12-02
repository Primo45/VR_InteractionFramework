using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// Scene 04: swap the old exam_room for the NewDoc DoctorOfficeRoom.fbx (medical equipment stays).
public static class ClaudeScene04NewRoom
{
    const string ScenePath = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    const string FbxPath = "Assets/Model/NewDoc/DoctorOfficeRoom.fbx";
    static StringBuilder log;
    static bool inStep2;

    [MenuItem("Tools/Claude Look/Scene 04 new room (step 1)")]
    public static void Step1()
    {
        if (log == null || !inStep2) log = new StringBuilder("# Scene 04 new room — step 1\n\n");
        var imp = (ModelImporter)AssetImporter.GetAtPath(FbxPath);
        imp.generateSecondaryUV = true; imp.importCameras = false; imp.importLights = false;
        imp.animationType = ModelImporterAnimationType.None; imp.importAnimation = false;
        imp.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
        imp.SaveAndReimport();

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var old = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "NewDoc_Room");
        if (old) Object.DestroyImmediate(old);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
        var room = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        room.name = "NewDoc_Room";
        var baseRot = prefab.transform.rotation;                 // keeps the FBX's Z-up → Y-up correction
        room.transform.SetPositionAndRotation(Vector3.zero, baseRot);
        log.AppendLine($"- fbx root rotation {baseRot.eulerAngles}");
        Physics.SyncTransforms();

        Bounds All() { var rs = room.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b; }
        Bounds Of(string n) { var t = room.GetComponentsInChildren<Transform>().First(x => x.name == n); var rs = t.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b; }

        var b0 = All();
        log.AppendLine($"- raw bounds c={b0.center} s={b0.size}");
        // pick the yaw that puts the door on the player's right (-x) near the front (+z) and the window on +x
        Vector3 wantDoor = new Vector3(-3f, 0, 1.4f), wantWin = new Vector3(3f, 0, 1.2f);
        float best = 1e9f; int bestYaw = 0;
        for (int yaw = 0; yaw < 360; yaw += 90)
        {
            room.transform.rotation = Quaternion.Euler(0, yaw, 0) * baseRot; Physics.SyncTransforms();
            var c = Of("Room_Shell").center;
            var dd = Of("Door").center - c; var dw = Of("Window_Blinds").center - c; dd.y = dw.y = 0;
            float e = (dd - wantDoor).sqrMagnitude + (dw - wantWin).sqrMagnitude;
            log.AppendLine($"  yaw {yaw}: door {dd} window {dw} err {e:F2}");
            if (e < best) { best = e; bestYaw = yaw; }
        }
        room.transform.rotation = Quaternion.Euler(0, bestYaw, 0) * baseRot; Physics.SyncTransforms();
        var b = Of("Room_Shell");
        // floor top of the old room = -3.195, centre (0, 6.11)
        room.transform.position += new Vector3(0f - b.center.x, -3.195f - b.min.y, 6.11f - b.center.z);
        Physics.SyncTransforms();
        b = Of("Room_Shell");
        log.AppendLine($"- yaw {bestYaw} (err {best:F2}); placed bounds c={b.center} s={b.size}");

        // old room off (kept in the scene, disabled, so nothing is lost)
        var examRoom = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "exam_room");
        if (examRoom) examRoom.SetActive(false);

        foreach (Transform c in room.transform)
        {
            var bb = Of(c.name);
            log.AppendLine($"- {c.name}: c=({bb.center.x:F2},{bb.center.y:F2},{bb.center.z:F2}) s=({bb.size.x:F2},{bb.size.y:F2},{bb.size.z:F2})");
            foreach (Transform cc in c)
            {
                var rs = cc.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) continue;
                var b2 = rs[0].bounds; foreach (var r in rs) b2.Encapsulate(r.bounds);
                log.AppendLine($"    - {cc.name}: c=({b2.center.x:F2},{b2.center.y:F2},{b2.center.z:F2}) s=({b2.size.x:F2},{b2.size.y:F2},{b2.size.z:F2})");
            }
        }
        foreach (var st in new[] { "Station_1_Weight_Height", "Station_2_BP_EMR_Desk", "Station_3_Blood_Draw" })
        {
            var t = GameObject.Find(st); if (!t) continue;
            var rs = t.GetComponentsInChildren<Renderer>(); var b3 = rs[0].bounds; foreach (var r in rs) b3.Encapsulate(r.bounds);
            log.AppendLine($"- STATION {st}: c=({b3.center.x:F2},{b3.center.y:F2},{b3.center.z:F2}) s=({b3.size.x:F2},{b3.size.y:F2},{b3.size.z:F2})");
        }
        var deco = room.GetComponentsInChildren<MeshFilter>().FirstOrDefault(m => m.name == "Wall_Decor_Equipment");
        if (deco)
        {
            var v = deco.sharedMesh.vertices; var M = deco.transform.localToWorldMatrix; float fy = b.min.y;
            var low = v.Select(x => M.MultiplyPoint3x4(x)).Where(p => p.y < fy - 0.05f || p.y > b.max.y + 0.05f).ToList();
            log.AppendLine($"- decor verts outside the room height: {low.Count} / {v.Length}" + (low.Count > 0 ? $" e.g. {low[0]} .. {low[low.Count - 1]}" : ""));
        }
        var mats = room.GetComponentsInChildren<Renderer>().SelectMany(r => r.sharedMaterials).Where(m => m).Distinct().ToList();
        log.AppendLine($"- materials {mats.Count}: " + string.Join(", ", mats.Select(m => m.name + (m.mainTexture ? "*" : ""))));

        var rig = GameObject.Find("XR Rig Advanced");
        Vector3 rp = rig ? rig.transform.position : new Vector3(0, -2.7f, 8f);
        var eye = new Vector3(rp.x, -3.195f + 1.6f, rp.z + 0.3f);
        ClaudeSceneCapture.Capture("SceneCaptures/s04new_1_player.png", eye, Quaternion.LookRotation(new Vector3(0, -2.3f, 4f) - eye), 80, rig);
        var eye2 = new Vector3(0, -0.55f, 6.11f);
        ClaudeSceneCapture.Capture("SceneCaptures/s04new_2_top.png", eye2, Quaternion.LookRotation(Vector3.down, Vector3.back), 105, rig);
        if (!inStep2) { File.WriteAllText("SceneCaptures/s04new_step1.md", log.ToString()); Debug.Log("[S04 new room] step 1 done (scene NOT saved)"); }
    }

    // ======================================================================= step 2: materials, layout, lights, bake
    const string MatDir = "Assets/Model/NewDoc/Materials";
    const string TexDir = "Assets/Model/NewDoc/textures";
    const float FloorY = -3.195f, CX = 0f, CZ = 6.11f;

    static readonly Dictionary<string, string> NormalOf = new Dictionary<string, string> {
        { "floor_tile", "floor_tile_normal" }, { "wall_paint2", "wall_paint2_normal" }, { "ceiling_tile", "ceiling_tile_normal" },
        { "curtain2", "curtain2_normal" }, { "vinyl2", "vinyl2_normal" }, { "wood2", "wood2_normal" }, { "laminate", "wood2_normal" }, { "brushed_metal", "brushed_metal_normal" } };
    static readonly Dictionary<string, float> EmitOf = new Dictionary<string, float> {
        { "pc_screen", 1.0f }, { "xray2", 1.2f }, { "window_view", 1.4f }, { "monitor_screen2", 1.4f }, { "ceiling_light", 1.6f }, { "led_green", 1.5f } };

    [MenuItem("Tools/Claude Look/Scene 04 new room (step 2: finish + bake)")]
    public static void Step2()
    {
        log = new StringBuilder("# Scene 04 new room — step 2\n\n");
        inStep2 = true;
        try { Materials(); Step1(); } finally { inStep2 = false; }                                    // re-place the room fresh (also re-reads the remapped materials)
        log.AppendLine("\n## step 2");
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var room = GameObject.Find("NewDoc_Room");

        // static + colliders on the new room
        foreach (var t in room.GetComponentsInChildren<Transform>(true))
        {
            GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.ContributeGI | StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic | StaticEditorFlags.ReflectionProbeStatic);
            var mf = t.GetComponent<MeshFilter>();
            if (mf && mf.sharedMesh && !t.GetComponent<Collider>()) t.gameObject.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh;
        }
        FrontWall();
        // floor collider resized to the new room
        var fc = GameObject.Find("ExamRoom_FloorCollider");
        if (fc)
        {
            fc.transform.SetPositionAndRotation(new Vector3(CX, FloorY - 0.025f, CZ), Quaternion.identity); fc.transform.localScale = Vector3.one;
            var bc = fc.GetComponent<BoxCollider>(); bc.center = Vector3.zero; bc.size = new Vector3(6.06f, 0.05f, 5.03f);
        }
        Physics.SyncTransforms();

        // ---- medical equipment (kept) placed into the new room
        bool placedBefore = GameObject.Find("NewDoc_BP_SideTable") != null;   // stations already turned on an earlier run
        void Turn(Transform t, float yaw) { if (!placedBefore) RotateAboutCenter(t, yaw); }
        var st1 = GameObject.Find("Station_1_Weight_Height").transform;
        var st2 = GameObject.Find("Station_2_BP_EMR_Desk").transform;
        var st3 = GameObject.Find("Station_3_Blood_Draw").transform;

        // Station 1 (stadiometer + scale): against the front wall, left of the player, facing into the room
        Turn(st1, -90f);
        var b1 = B(st1); st1.position += new Vector3(1.70f - b1.center.x, FloorY - b1.min.y, 8.52f - b1.max.z);
        log.AppendLine($"- Station_1 -> {B(st1).center} size {B(st1).size}");

        // Station 3 (blood draw table): under the window on the left wall, facing the room; waste bin beside it
        Turn(st3, 180f);
        var table = st3.Find("Exam_Table"); var bin = st3.Find("Medical_Waste_Bin");
        var bt = B(table);
        st3.position += new Vector3(2.86f - bt.max.x, FloorY - bt.min.y, 7.58f - bt.center.z);
        if (bin) { var bb = B(bin); bin.position += new Vector3(1.95f - bb.center.x, FloorY - bb.min.y, 6.95f - bb.center.z); }
        log.AppendLine($"- Station_3 table -> {B(table).center} size {B(table).size}");

        // Station 2: BP monitor on a new side table at the end of the doctor's desk, EMR tablet on the desk
        var side = SideTable(room.transform.parent, new Vector3(-2.0f, FloorY, 4.70f));
        float sideTop = FloorY + 0.75f;
        var bp = st2.Find("BP_Monitor_Cuffs"); var emr = st2.Find("07_EMR_Tablet_BMI");
        if (bp) { Turn(bp, 90f); var bb = B(bp); bp.position += new Vector3(-2.0f - bb.center.x, sideTop - bb.min.y + 0.002f, 4.70f - bb.center.z); }
        if (emr)
        {
            Turn(emr, 90f);
            float deskTop = SurfaceY(new Vector3(-1.72f, 0f, 6.36f), FloorY + 0.74f);
            var be = B(emr); emr.position += new Vector3(-1.72f - be.center.x, deskTop - be.min.y + 0.002f, 6.36f - be.center.z);
        }
        log.AppendLine($"- BP -> {(bp ? B(bp).center.ToString() : "-")}, EMR -> {(emr ? B(emr).center.ToString() : "-")}");

        // ---- lights follow the new ceiling panels and stations
        var rigL = GameObject.Find("Lighting_Rig").transform;
        var panels = new[] { new Vector3(1.2f, 0, 5.31f), new Vector3(-1.3f, 0, 5.31f), new Vector3(1.2f, 0, 7.31f), new Vector3(-1.3f, 0, 7.31f) };
        for (int i = 1; i <= 4; i++)
        {
            var al = rigL.Find("Ceiling_Panels/AreaLight_" + i); var cp = rigL.Find("Ceiling_Panels/CeilingPanel_" + i);
            if (cp) cp.gameObject.SetActive(false);                     // the new room has its own light panels
            if (al) al.position = new Vector3(panels[i - 1].x, FloorY + 2.8f - 0.04f, panels[i - 1].z);
        }
        void Task(string n, Vector3 at) { var t = rigL.Find("Task_Lights/" + n); if (t) t.position = new Vector3(at.x, FloorY + 2.55f, at.z); }
        Task("Task_Desk_BP", new Vector3(-1.9f, 0, 5.4f)); Task("Task_BloodDraw_Table", B(table).center); Task("Task_Weight_Height", B(st1).center + new Vector3(0, 0, -0.75f));   // a bit into the room: no hot spot on the wall
        var fills = rigL.Find("Realtime_Fill");
        if (fills) { int k = 0; foreach (Transform f in fills) f.position = new Vector3(k++ == 0 ? -1.3f : 1.3f, FloorY + 2.4f, CZ); }
        var rp = rigL.Find("ReflectionProbe_Room")?.GetComponent<ReflectionProbe>();
        if (rp) { rp.transform.position = new Vector3(CX, FloorY + 1.4f, CZ); rp.center = Vector3.zero; rp.size = new Vector3(6.0f, 2.8f, 5.0f); }
        var lpg = rigL.Find("LightProbes_Room")?.GetComponent<LightProbeGroup>();
        if (lpg)
        {
            var pts = new List<Vector3>();
            for (int ix = 0; ix < 6; ix++) for (int iz = 0; iz < 5; iz++) foreach (float h in new[] { 0.3f, 1.2f, 2.3f })
                pts.Add(lpg.transform.InverseTransformPoint(new Vector3(-2.7f + ix * 1.08f, FloorY + h, 3.85f + iz * 1.06f)));
            lpg.probePositions = pts.ToArray();
        }

        ClaudeScene04Chairs.Run(false);                  // separate chairs, facing the desk
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        var rig = GameObject.Find("XR Rig Advanced");
        var rigLights = new List<Light>();
        if (rig) foreach (var l in rig.GetComponentsInChildren<Light>(true)) if (l.enabled) { rigLights.Add(l); l.enabled = false; }
        var t0 = System.DateTime.Now; bool ok = Lightmapping.Bake();
        foreach (var l in rigLights) if (l) l.enabled = true;
        log.AppendLine($"- bake ok={ok} in {(System.DateTime.Now - t0).TotalSeconds:F0}s");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Vector3 rp0 = rig ? rig.transform.position : new Vector3(0, -2.7f, 8f);
        var eye = new Vector3(rp0.x, FloorY + 1.6f, rp0.z + 0.3f);
        ClaudeSceneCapture.Capture("SceneCaptures/s04new_3_player.png", eye, Quaternion.LookRotation(new Vector3(0, FloorY + 1.0f, 4f) - eye), 80, rig);
        var e2 = new Vector3(-0.3f, FloorY + 1.6f, 4.3f);
        ClaudeSceneCapture.Capture("SceneCaptures/s04new_4_back.png", e2, Quaternion.LookRotation(new Vector3(0.3f, FloorY + 0.9f, 8.0f) - e2), 80, rig);
        var e3 = new Vector3(0.2f, FloorY + 1.5f, 6.9f);
        ClaudeSceneCapture.Capture("SceneCaptures/s04new_5_desk.png", e3, Quaternion.LookRotation(new Vector3(-2.0f, FloorY + 0.8f, 5.3f) - e3), 70, rig);
        ClaudeSceneCapture.Capture("SceneCaptures/s04new_6_left.png", e3, Quaternion.LookRotation(new Vector3(2.4f, FloorY + 0.9f, 7.3f) - e3), 75, rig);
        File.WriteAllText("SceneCaptures/s04new_step2.md", log.ToString());
        Debug.Log("[S04 new room] step 2 done");
    }

    /// The model has only 3 walls (open toward the camera): close the player's side with a matching wall.
    static void FrontWall()
    {
        var old = GameObject.Find("NewDoc_FrontWall"); if (old) Object.DestroyImmediate(old);
        var root = new GameObject("NewDoc_FrontWall").transform;
        Material Tiled(string src, string dst, Vector2 tiling)
        {
            var s0 = AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/{src}.mat");
            var path = $"{MatDir}/{dst}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!m) { m = new Material(s0); AssetDatabase.CreateAsset(m, path); } else m.CopyPropertiesFromMaterial(s0);
            m.mainTextureScale = tiling; m.SetTextureScale("_BumpMap", tiling); EditorUtility.SetDirty(m); return m;
        }
        var paint = Tiled("M_wall_paint2", "M_wall_paint2_front", new Vector2(3f, 0.93f));
        var lam = Tiled("M_laminate", "M_laminate_front", new Vector2(4f, 0.63f));
        var white = AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/M_white.mat");
        const float zIn = 8.625f, W = 6.1f;
        void Part(string n, float y0, float h, float depth, float zFace, Material m)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = n; g.transform.SetParent(root, false);
            g.transform.position = new Vector3(CX, FloorY + y0 + h / 2, zFace + depth / 2); g.transform.localScale = new Vector3(W, h, depth);
            g.GetComponent<Renderer>().sharedMaterial = m;
            GameObjectUtility.SetStaticEditorFlags(g, StaticEditorFlags.ContributeGI | StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.ReflectionProbeStatic);
        }
        Part("Wall_Upper", 0.95f, 1.85f, 0.12f, zIn, paint);
        Part("Wall_Wainscot", 0f, 0.95f, 0.12f, zIn, lam);
        Part("Rail", 0.91f, 0.04f, 0.03f, zIn - 0.025f, white);
        Part("Skirting", 0f, 0.11f, 0.025f, zIn - 0.02f, white);
        log.AppendLine("- front wall added (the model is open on the player's side)");
    }

    static Bounds B(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
    }

    static void RotateAboutCenter(Transform t, float yaw)
    {
        var c = B(t).center; t.RotateAround(c, Vector3.up, yaw); Physics.SyncTransforms();
    }

    static float SurfaceY(Vector3 at, float fallback)
    {
        Physics.SyncTransforms();
        if (Physics.Raycast(new Vector3(at.x, FloorY + 2.5f, at.z), Vector3.down, out var h, 3f, ~0, QueryTriggerInteraction.Ignore)) return h.point.y;
        return fallback;
    }

    /// Small white medical side table (0.75 x 0.55, h 0.75) for the BP monitor.
    static Transform SideTable(Transform parent, Vector3 floorPos)
    {
        var old = GameObject.Find("NewDoc_BP_SideTable"); if (old) Object.DestroyImmediate(old);
        var root = new GameObject("NewDoc_BP_SideTable").transform;
        root.position = floorPos;
        var white = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/M_white.mat");
        var metal = AssetDatabase.LoadAssetAtPath<Material>(MatDir + "/M_brushed_metal.mat");
        GameObject Part(PrimitiveType p, Vector3 lp, Vector3 sc, Material m)
        {
            var g = GameObject.CreatePrimitive(p); g.transform.SetParent(root, false); g.transform.localPosition = lp; g.transform.localScale = sc;
            if (m) g.GetComponent<Renderer>().sharedMaterial = m;
            GameObjectUtility.SetStaticEditorFlags(g, StaticEditorFlags.ContributeGI | StaticEditorFlags.BatchingStatic | StaticEditorFlags.ReflectionProbeStatic);
            return g;
        }
        Part(PrimitiveType.Cube, new Vector3(0, 0.735f, 0), new Vector3(0.75f, 0.03f, 0.55f), white).name = "Top";
        Part(PrimitiveType.Cube, new Vector3(0, 0.25f, 0), new Vector3(0.7f, 0.02f, 0.5f), white).name = "Shelf";
        int k = 0;
        foreach (var (x, z) in new[] { (-0.34f, -0.24f), (0.34f, -0.24f), (-0.34f, 0.24f), (0.34f, 0.24f) })
            Part(PrimitiveType.Cylinder, new Vector3(x, 0.36f, z), new Vector3(0.03f, 0.36f, 0.03f), metal).name = "Leg_" + k++;
        return root;
    }

    static void Materials()
    {
        if (!AssetDatabase.IsValidFolder(MatDir)) AssetDatabase.CreateFolder("Assets/Model/NewDoc", "Materials");
        // normal maps
        foreach (var n in NormalOf.Values.Distinct())
        {
            var ti = AssetImporter.GetAtPath($"{TexDir}/{n}.png") as TextureImporter;
            if (ti && ti.textureType != TextureImporterType.NormalMap) { ti.textureType = TextureImporterType.NormalMap; ti.SaveAndReimport(); }
        }
        var imp = (ModelImporter)AssetImporter.GetAtPath(FbxPath);
        foreach (var kv in imp.GetExternalObjectMap().ToList()) imp.RemoveRemap(kv.Key);
        imp.SaveAndReimport();
        var srcMats = AssetDatabase.LoadAllAssetsAtPath(FbxPath).OfType<Material>().ToList();
        var standard = Shader.Find("Standard");
        foreach (var src in srcMats)
        {
            string key = src.name.StartsWith("M_") ? src.name.Substring(2) : src.name;
            string path = $"{MatDir}/{src.name}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!m) { m = new Material(standard); AssetDatabase.CreateAsset(m, path); }
            m.shader = standard;
            Color col = src.HasProperty("_Color") ? src.GetColor("_Color") : Color.white;
            col.a = 1f;
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexDir}/{key}_basecolor.jpg");
            m.SetTexture("_MainTex", tex);
            m.SetColor("_Color", tex ? Color.white : col);
            bool metal = key == "chrome" || key == "mirror" || key == "brushed_metal";
            m.SetFloat("_Metallic", metal ? (key == "brushed_metal" ? 0.8f : 1f) : 0f);
            m.SetFloat("_Glossiness", key == "chrome" ? 0.85f : key == "mirror" ? 0.95f : key.Contains("screen") || key == "glass" ? 0.8f : key == "floor_tile" ? 0.55f : 0.35f);
            if (NormalOf.TryGetValue(key, out var nn))
            {
                var nt = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TexDir}/{nn}.png");
                if (nt) { m.SetTexture("_BumpMap", nt); m.SetFloat("_BumpScale", 0.6f); m.EnableKeyword("_NORMALMAP"); }
            }
            else { m.SetTexture("_BumpMap", null); m.DisableKeyword("_NORMALMAP"); }
            if (EmitOf.TryGetValue(key, out var e))
            {
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                m.SetTexture("_EmissionMap", tex);
                m.SetColor("_EmissionColor", (tex ? Color.white : col) * e * 0.6f);
            }
            else { m.DisableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.black); }
            if (key == "glass")
            {
                m.SetFloat("_Mode", 3); m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One); m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                m.SetInt("_ZWrite", 0); m.DisableKeyword("_ALPHATEST_ON"); m.DisableKeyword("_ALPHABLEND_ON"); m.EnableKeyword("_ALPHAPREMULTIPLY_ON");
                m.renderQueue = 3000; m.SetColor("_Color", new Color(col.r, col.g, col.b, 0.3f));
            }
            EditorUtility.SetDirty(m);
            imp.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), src.name), m);
        }
        AssetDatabase.SaveAssets();
        imp.SaveAndReimport();
        log.AppendLine($"- materials remapped: {srcMats.Count}");
    }
}
