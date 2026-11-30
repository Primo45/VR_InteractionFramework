// Scene_05_SelectPingPong: builds a second room next to the cozy room (through the cozy room's door)
// and places HealthChoice_All.fbx (7 tables + 103 models + whiteboard with post-its) inside it.
// The cozy room door panel is hidden so the doorway is open. Captures preview images to SceneCaptures/.
// Menu: Tools > Claude > Health Choice Room (Scene 05)   (re-running rebuilds "HealthChoice_Room")
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class ClaudeHealthRoomSetup
{
    const string Dir = "Assets/HealthChoice_Props";
    const string Fbx = Dir + "/HealthChoice_All.fbx";
    const string RootName = "HealthChoice_Room";

    [MenuItem("Tools/Claude/Health Choice Room (Scene 05)")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        PrepareImport();
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_05_SelectPingPong.unity", OpenSceneMode.Single);
        var roots = scene.GetRootGameObjects();
        var cozy = roots.FirstOrDefault(g => g.name == "BrightCozyRoom");
        if (!cozy) { Debug.LogError("BrightCozyRoom not found"); return; }

        // --- cozy room frame (Blender coords of the cozy FBX: x right, y toward window, door wall at y = -3.2)
        Bounds floor = WB(Find(cozy.transform, "Floor")), win = WB(Find(cozy.transform, "Window.001")), door = WB(Find(cozy.transform, "Door"));
        Vector3 B = Flat(win.center - floor.center).normalized;                    // +y (toward window)
        Vector3 R = Flat(door.center - floor.center); R = (R - Vector3.Dot(R, B) * B).normalized;   // +x (door side)
        Vector3 O = new Vector3(floor.center.x, floor.max.y, floor.center.z);
        Vector3 P(float x, float y, float z) => O + R * x + B * y + Vector3.up * z;

        var old = roots.FirstOrDefault(g => g.name == RootName);
        if (old) Object.DestroyImmediate(old);
        var root = new GameObject(RootName).transform;
        root.SetPositionAndRotation(P(0, 0, 0), Quaternion.LookRotation(-B, Vector3.up));   // local +z = away from cozy room

        // --- props: whiteboard at the far end
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Fbx);
        var hc = (GameObject)PrefabUtility.InstantiatePrefab(asset, scene);
        hc.name = "HealthChoice_Props";
        Transform board = Find(hc.transform, "WhiteBoard");
        Bounds hb = WB(hc.transform);
        Vector3 hcFwd = Flat(WB(board).center - hb.center).normalized;              // direction the board sits in
        hc.transform.rotation = Quaternion.FromToRotation(hcFwd, -B) * hc.transform.rotation;
        hb = WB(hc.transform);
        float len = Mathf.Abs(Vector3.Dot(hb.size, B)), wid = Mathf.Abs(Vector3.Dot(hb.size, R));
        len = Vector3.Dot(Abs(hb.size), Abs(B)); wid = Vector3.Dot(Abs(hb.size), Abs(R));
        const float wallY = -3.2f, t = 0.1f, gapDoor = 1.3f, gapBoard = 0.35f, side = 0.45f, H = 2.8f;
        float nearY = wallY - t, farY = nearY - gapDoor - len - gapBoard;
        float halfW = Mathf.Max(wid / 2 + side, 3.4f);
        Vector3 target = P(0, nearY - gapDoor - len / 2, 0);
        hc.transform.position += new Vector3(target.x - hb.center.x, O.y - hb.min.y + 0.002f, target.z - hb.center.z);
        hc.transform.SetParent(root, true);

        // --- room shell
        var mFloor = Mat("M_HealthRoom_Floor", new Color(0.80f, 0.78f, 0.74f), 0.25f);
        var mWall = Mat("M_HealthRoom_Wall", new Color(0.96f, 0.95f, 0.92f), 0.1f);
        var mCeil = Mat("M_HealthRoom_Ceiling", new Color(0.98f, 0.98f, 0.97f), 0.0f);
        var mTrim = Mat("M_HealthRoom_Trim", new Color(0.55f, 0.42f, 0.30f), 0.3f);
        var mPanel = Mat("M_HealthRoom_LightPanel", Color.white, 0f);
        mPanel.EnableKeyword("_EMISSION"); mPanel.SetColor("_EmissionColor", new Color(1f, 0.97f, 0.92f) * 1.4f);
        var shell = new GameObject("Room_Shell").transform; shell.SetParent(root, false);
        float cy = (nearY + farY) / 2, L = nearY - farY;
        Box(shell, "Floor", P(0, cy, -0.05f), new Vector3(halfW * 2 + 0.2f, 0.1f, L + 0.2f), mFloor, true);
        Box(shell, "Ceiling", P(0, cy, H + 0.05f), new Vector3(halfW * 2 + 0.2f, 0.1f, L + 0.2f), mCeil, false);
        Box(shell, "Wall_Far", P(0, farY - t / 2, H / 2), new Vector3(halfW * 2 + 0.2f, H, t), mWall, true);
        Box(shell, "Wall_Left", P(-halfW - t / 2, cy, H / 2), new Vector3(t, H, L + 0.2f), mWall, true);
        Box(shell, "Wall_Right", P(halfW + t / 2, cy, H / 2), new Vector3(t, H, L + 0.2f), mWall, true);
        // near wall with the doorway lined up with the cozy room's door (door x 0.93..1.97, h 2.17 in cozy coords)
        float dx0 = 0.95f, dx1 = 1.95f, dh = 2.17f, ny = nearY + t / 2;
        Box(shell, "Wall_Near_L", P((-halfW + dx0) / 2, ny, H / 2), new Vector3(dx0 + halfW, H, t), mWall, true);
        Box(shell, "Wall_Near_R", P((dx1 + halfW) / 2, ny, H / 2), new Vector3(halfW - dx1, H, t), mWall, true);
        Box(shell, "Wall_Near_Top", P((dx0 + dx1) / 2, ny, (dh + H) / 2), new Vector3(dx1 - dx0, H - dh, t), mWall, true);
        Box(shell, "Doorway_Floor", P((dx0 + dx1) / 2, wallY + 0.05f, -0.05f), new Vector3(dx1 - dx0, 0.1f, 0.45f), mFloor, true);
        foreach (var (n, x0, y0, sx, sy) in new[] { ("Skirting_Far", 0f, farY, halfW * 2, 0.02f), ("Skirting_Left", -halfW, cy, 0.02f, L), ("Skirting_Right", halfW, cy, 0.02f, L) })
            Box(shell, n, P(x0 + (n.EndsWith("Left") ? 0.01f : n.EndsWith("Right") ? -0.01f : 0), y0 + (n.EndsWith("Far") ? 0.01f : 0), 0.05f), Rot(new Vector3(sx, 0.1f, sy)), mTrim, false);

        // --- lights: emissive ceiling panels + realtime points (no shadows, cheap for Quest)
        var lights = new GameObject("Room_Lights").transform; lights.SetParent(root, false);
        int rows = Mathf.Max(2, Mathf.RoundToInt(L / 3.2f));
        for (int i = 0; i < rows; i++)
        {
            float y = nearY - (i + 0.5f) * L / rows;
            foreach (float x in new[] { -halfW / 2, halfW / 2 })
            {
                Box(lights, "Panel", P(x, y, H - 0.01f), new Vector3(1.2f, 0.02f, 0.6f), mPanel, false).GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
                var lg = new GameObject("Point").AddComponent<Light>(); lg.transform.SetParent(lights, false);
                lg.transform.position = P(x, y, H - 0.35f);
                lg.type = LightType.Point; lg.range = 5.5f; lg.intensity = 0.9f; lg.color = new Color(1f, 0.97f, 0.92f); lg.shadows = LightShadows.None;
            }
        }
        var probe = new GameObject("LightProbes").AddComponent<LightProbeGroup>(); probe.transform.SetParent(lights, false);
        var pts = new System.Collections.Generic.List<Vector3>();
        for (float y = nearY - 0.5f; y > farY; y -= 2f) foreach (float x in new[] { -halfW + 0.5f, 0f, halfW - 0.5f }) foreach (float z in new[] { 0.5f, 1.6f, 2.5f })
            pts.Add(probe.transform.InverseTransformPoint(P(x, y, z)));
        probe.probePositions = pts.ToArray();

        // --- open the cozy room door
        var doorGo = Find(cozy.transform, "Door");
        if (doorGo) doorGo.gameObject.SetActive(false);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Selection.activeGameObject = root.gameObject;

        // --- preview images
        string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "SceneCaptures"));
        Directory.CreateDirectory(outDir);
        Vector3 fromDoor = P((dx0 + dx1) / 2, nearY - 0.4f, 1.6f);
        ClaudeSceneCapture.Capture(Path.Combine(outDir, "HealthRoom_1_from_door.png"), fromDoor, Quaternion.LookRotation((P(0, farY + 1f, 0.9f) - fromDoor).normalized), 80f, null);
        Vector3 mid = P(0, nearY - 1.2f, 1.6f);
        ClaudeSceneCapture.Capture(Path.Combine(outDir, "HealthRoom_2_tables.png"), mid, Quaternion.LookRotation((P(-halfW + 0.6f, cy, 0.8f) - mid).normalized), 75f, null);
        Vector3 back = P(0, farY + 1.0f, 1.6f);
        ClaudeSceneCapture.Capture(Path.Combine(outDir, "HealthRoom_3_toward_door.png"), back, Quaternion.LookRotation((P(0, nearY, 1.0f) - back).normalized), 80f, null);
        var ceilR = Find(shell, "Ceiling").GetComponent<Renderer>(); ceilR.enabled = false;
        var cozyCeil = cozy.GetComponentsInChildren<Renderer>().Where(r => r.name.Contains("Ceiling") || r.name.Contains("Cloud") || r.name.Contains("Pendant")).ToList();
        cozyCeil.ForEach(r => r.enabled = false);
        Vector3 top = P(0, (3f + farY) / 2, 13f);
        ClaudeSceneCapture.Capture(Path.Combine(outDir, "HealthRoom_4_top.png"), top, Quaternion.LookRotation(Vector3.down, B), 70f, null);
        ceilR.enabled = true; cozyCeil.ForEach(r => r.enabled = true);
        Debug.Log($"[HealthRoom] built: room {halfW * 2:F1} x {L:F1} m, props placed, door opened. Previews -> {outDir}");
    }

    static void PrepareImport()
    {
        AssetDatabase.Refresh();
        foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { Dir }))
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(g));
            ti.maxTextureSize = 4096; ti.anisoLevel = 4; ti.textureCompression = TextureImporterCompression.CompressedHQ; ti.SaveAndReimport();
        }
        var mi = (ModelImporter)AssetImporter.GetAtPath(Fbx);
        if (mi.materialLocation != ModelImporterMaterialLocation.External || mi.importCameras || mi.importLights)
        {
            mi.materialLocation = ModelImporterMaterialLocation.External;
            mi.materialSearch = ModelImporterMaterialSearch.Everywhere;
            mi.importCameras = false; mi.importLights = false;
            mi.SaveAndReimport();
        }
        foreach (var g in AssetDatabase.FindAssets("t:Material", new[] { Dir }))
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g));
            if (!m.name.Contains("Glass")) continue;
            var c = m.color; c.a = Mathf.Min(c.a, 0.45f); m.color = c;
            m.SetFloat("_Mode", 3f); m.SetInt("_SrcBlend", (int)BlendMode.One); m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0); m.DisableKeyword("_ALPHATEST_ON"); m.DisableKeyword("_ALPHABLEND_ON"); m.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            m.SetFloat("_Glossiness", 0.9f); m.renderQueue = (int)RenderQueue.Transparent; EditorUtility.SetDirty(m);
        }
        AssetDatabase.SaveAssets();
    }

    static Material Mat(string n, Color c, float smooth)
    {
        string p = Dir + "/" + n + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(p);
        if (!m) { m = new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m, p); }
        m.color = c; m.SetFloat("_Glossiness", smooth); EditorUtility.SetDirty(m); return m;
    }

    static Vector3 rotB, rotR; // set in Box via Rot
    static Vector3 Rot(Vector3 v) => v;

    // boxes are axis-aligned to the cozy frame: size.x along R, size.z along B
    static Transform Box(Transform parent, string n, Vector3 pos, Vector3 size, Material m, bool collider)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = n;
        g.transform.SetParent(parent, true);
        g.transform.position = pos;
        g.transform.rotation = parent.root.rotation;            // root forward = -B, right = -R  -> sizes are symmetric so sign doesn't matter
        g.transform.localScale = Vector3.one;
        var ls = parent.lossyScale; g.transform.localScale = new Vector3(size.x / ls.x, size.y / ls.y, size.z / ls.z);
        if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
        g.GetComponent<MeshRenderer>().sharedMaterial = m;
        GameObjectUtility.SetStaticEditorFlags(g, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ContributeGI | StaticEditorFlags.ReflectionProbeStatic);
        return g.transform;
    }

    static Transform Find(Transform r, string n) => r.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == n);
    static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
    static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

    // world bounds from mesh data (works for hidden objects)
    static Bounds WB(Transform t)
    {
        bool first = true; var b = new Bounds(t ? t.position : Vector3.zero, Vector3.zero);
        if (!t) return b;
        foreach (var mf in t.GetComponentsInChildren<MeshFilter>(true))
        {
            if (!mf.sharedMesh) continue; var mb = mf.sharedMesh.bounds;
            for (int i = 0; i < 8; i++)
            {
                var w = mf.transform.TransformPoint(mb.center + Vector3.Scale(mb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1)));
                if (first) { b = new Bounds(w, Vector3.zero); first = false; } else b.Encapsulate(w);
            }
        }
        return b;
    }
}
