#if UNITY_EDITOR
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

// Tools > Claude Look > Place Christmas tree (Scene 00)
public static class ClaudeXmasTreePlace
{
    const string Fbx = "Assets/LobbyDecor/ChristmasTree_Set.fbx";
    static readonly Vector3 Pos = new Vector3(-4.45f, -2f, 5.3f);   // back-left of the lobby, clear of benches/reception


    // Give every FBX material its texture: external material assets + importer remaps.
    static void RemapMaterials(ModelImporter mi, StringBuilder log)
    {
        const string matDir = "Assets/LobbyDecor/Materials";
        if (!AssetDatabase.IsValidFolder(matDir)) AssetDatabase.CreateFolder("Assets/LobbyDecor", "Materials");
        var embedded = AssetDatabase.LoadAllAssetsAtPath(Fbx).OfType<Material>().ToList();
        int n = 0;
        foreach (var src in embedded)
        {
            string key = src.name.ToLowerInvariant();
            if (key.StartsWith("m_")) key = key.Substring(2);
            if (key.StartsWith("xmas_")) key = key.Substring(5);
            if (key == "pineneedles") key = "pine_needles";
            if (key == "tinsel") key = "tinsel_silver";
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/LobbyDecor/textures/" + key + "_basecolor.jpg");
            string path = matDir + "/" + src.name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!mat) { mat = new Material(src); AssetDatabase.CreateAsset(mat, path); }
            mat.shader = Shader.Find("Standard");
            if (tex) { mat.mainTexture = tex; mat.color = Color.white; }
            if (src.name.Contains("Star")) { mat.EnableKeyword("_EMISSION"); mat.SetColor("_EmissionColor", new Color(1f, 0.85f, 0.45f) * 1.2f); mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; }
            if (src.name.Contains("Ball") || src.name.Contains("Gold") || src.name.Contains("Cap")) mat.SetFloat("_Glossiness", 0.75f);
            else mat.SetFloat("_Glossiness", 0.2f);
            EditorUtility.SetDirty(mat);
            mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), src.name), mat);
            log.AppendLine($"- material {src.name} -> {(tex ? tex.name : "colour only")} ({src.color})");
            n++;
        }
        AssetDatabase.SaveAssets();
        if (n > 0) mi.SaveAndReimport();
    }

    [MenuItem("Tools/Claude Look/Place Christmas tree (Scene 00)")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var log = new StringBuilder("# Christmas tree\n\n");

        // import settings
        var mi = AssetImporter.GetAtPath(Fbx) as ModelImporter;
        if (mi)
        {
            bool dirty = false;
            if (mi.materialImportMode != ModelImporterMaterialImportMode.ImportStandard) { mi.materialImportMode = ModelImporterMaterialImportMode.ImportStandard; dirty = true; }
            if (mi.importAnimation) { mi.importAnimation = false; dirty = true; }
            if (mi.animationType != ModelImporterAnimationType.None) { mi.animationType = ModelImporterAnimationType.None; dirty = true; }
            if (mi.importCameras || mi.importLights) { mi.importCameras = false; mi.importLights = false; dirty = true; }
            if (dirty) mi.SaveAndReimport();
            RemapMaterials(mi, log);
        }
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Fbx);
        if (!prefab) { Debug.LogError("[Xmas] FBX not found at " + Fbx); return; }

        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_00_Launcher.unity", OpenSceneMode.Single);
        foreach (var old in scene.GetRootGameObjects().Where(g => g.name.StartsWith("ChristmasTree_Set")).ToList()) Object.DestroyImmediate(old);

        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
        go.name = "ChristmasTree_Set";
        go.transform.position = Pos;
        // face the player start (0,0,0) / room centre
        var toPlayer = new Vector3(0f - Pos.x, 0, 0.5f - Pos.z);
        go.transform.rotation = Quaternion.Euler(0f, Quaternion.LookRotation(toPlayer.normalized, Vector3.up).eulerAngles.y, 0f) * prefab.transform.rotation;

        var rs = go.GetComponentsInChildren<Renderer>();
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        log.AppendLine($"- set bounds c={b.center:F2} s={b.size:F2}, renderers {rs.Length}, materials {rs.SelectMany(r => r.sharedMaterials).Distinct().Count()}");

        // sit exactly on the floor
        float minY = b.min.y;
        go.transform.position += Vector3.up * (-2f - minY);
        b.center += Vector3.up * (-2f - minY);

        // static (batching + occlusion), shadows on
        foreach (var t in go.GetComponentsInChildren<Transform>())
            GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic | StaticEditorFlags.OccluderStatic);

        // a solid collider for the tree itself (so players/teleport can't pass through)
        var tree = go.transform.GetComponentsInChildren<Transform>().FirstOrDefault(t => t.name == "XmasTree");
        Bounds tb = b;
        if (tree)
        {
            var trs = tree.GetComponentsInChildren<Renderer>();
            if (trs.Length > 0) { tb = trs[0].bounds; foreach (var r in trs) tb.Encapsulate(r.bounds); }
        }
        var colGo = new GameObject("Xmas_Collider");
        colGo.transform.SetParent(go.transform, false);
        colGo.transform.position = new Vector3(tb.center.x, tb.center.y, tb.center.z);
        colGo.transform.rotation = Quaternion.identity;
        var bc = colGo.AddComponent<BoxCollider>();
        bc.size = new Vector3(tb.size.x * 0.65f, tb.size.y, tb.size.z * 0.65f);
        log.AppendLine($"- tree bounds c={tb.center:F2} s={tb.size:F2}");

        // NPCs walk around it
        var obs = go.AddComponent<NavMeshObstacle>();
        obs.shape = NavMeshObstacleShape.Box;
        obs.carving = true; obs.carveOnlyStationary = true;
        obs.center = go.transform.InverseTransformPoint(b.center);
        var ls = go.transform.InverseTransformVector(b.size);
        obs.size = new Vector3(Mathf.Abs(ls.x) * 0.9f, Mathf.Abs(ls.y), Mathf.Abs(ls.z) * 0.9f);

        // overlap check with other furniture
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (r.transform.IsChildOf(go.transform) || r is SkinnedMeshRenderer) continue;
            if (r.name == "Floor" || r.name == "Plane" || r.name == "Walls" || r.name == "Ceiling" || r.name == "Skirting" || r.bounds.size.magnitude > 9f) continue;
            if (r.bounds.Intersects(b)) log.AppendLine($"- OVERLAP with {r.name} {r.bounds.center:F2} {r.bounds.size:F2}");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // pictures
        var rig = scene.GetRootGameObjects().FirstOrDefault(g => g.activeInHierarchy && g.name.Contains("XR Rig"));
        string dir = Path.GetFullPath("SceneCaptures"); Directory.CreateDirectory(dir);
        var eye = new Vector3(0, -0.4f, 0);
        ClaudeSceneCapture.Capture(Path.Combine(dir, "xmas_1_player_forward.png"), eye, Quaternion.LookRotation(new Vector3(0, -0.15f, 1)), 80f, rig);
        ClaudeSceneCapture.Capture(Path.Combine(dir, "xmas_2_player_look.png"), eye, Quaternion.LookRotation((b.center - eye).normalized), 70f, rig);
        var close = b.center + new Vector3(2.2f, 0.4f, -2.6f);
        ClaudeSceneCapture.Capture(Path.Combine(dir, "xmas_3_close.png"), close, Quaternion.LookRotation((b.center - close).normalized), 60f, rig);
        File.WriteAllText("SceneCaptures/xmas_place.md", log.ToString());
        Debug.Log("[Xmas] placed");
    }
}
#endif
