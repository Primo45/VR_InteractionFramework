// Scene 01 Login + 02 Register  <- lobby room of Scene 00 (MedicalReception, lights, floor, render settings)
// Scene 03 Tutorial             <- exam room of Scene 04; player locked behind the doctor's desk facing the PC,
//                                  tutorial Canvas placed on the PC monitor screen.
// Backups of the three target scenes are written to Assets/_Scenes/_Backups first.
// Menu: Tools > Claude > Rooms: Lobby -> 01/02, Exam Room -> 03
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public static class ClaudeSceneRoomCopy
{
    const string Dir = "Assets/_Scenes/";
    const string S0 = Dir + "Scene_00_Launcher.unity";
    const string S1 = Dir + "Scene_01_Login.unity";
    const string S2 = Dir + "Scene_02_Register.unity";
    const string S3 = Dir + "Scene_03_Tutorial.unity";
    const string S4 = Dir + "Scene_04_PhysicalExam.unity";

    static readonly string[] LobbyRoots = { "MedicalReception", "Lobby_Interior_Lights", "Plane" };
    static readonly string[] ExamRoots = { "exam_room", "Medical_Equipment", "Lighting_Rig", "ExamRoom_FloorCollider" };

    [MenuItem("Tools/Claude/Rooms: Lobby -> 01,02 / Exam Room -> 03")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string prev = EditorSceneManager.GetActiveScene().path;

        if (!AssetDatabase.IsValidFolder("Assets/_Scenes/_Backups")) AssetDatabase.CreateFolder("Assets/_Scenes", "_Backups");
        // tidy up a duplicate backup folder made by an earlier run
        if (AssetDatabase.IsValidFolder("Assets/_Scenes/_Backups 1"))
        {
            foreach (var g in AssetDatabase.FindAssets("", new[] { "Assets/_Scenes/_Backups 1" }))
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                AssetDatabase.MoveAsset(p, "Assets/_Scenes/_Backups/" + System.IO.Path.GetFileName(p));
            }
            AssetDatabase.DeleteAsset("Assets/_Scenes/_Backups 1");
        }
        string stamp = System.DateTime.Now.ToString("yyyyMMdd_HHmm");
        foreach (var p in new[] { S1, S2, S3 })
            AssetDatabase.CopyAsset(p, Dir + "_Backups/" + System.IO.Path.GetFileNameWithoutExtension(p) + "_beforeRoomCopy_" + stamp + ".unity");

        var log = new List<string>();
        CopyRoom(S0, S1, LobbyRoots, new[] { "Plane" }, false, log);
        CopyRoom(S0, S2, LobbyRoots, new[] { "Plane" }, false, log);
        CopyRoom(S4, S3, ExamRoots, new[] { "Plane" }, true, log);

        AssetDatabase.SaveAssets();
        if (!string.IsNullOrEmpty(prev)) EditorSceneManager.OpenScene(prev, OpenSceneMode.Single);
        Debug.Log("[RoomCopy] done\n" + string.Join("\n", log));
    }

    static void CopyRoom(string srcPath, string dstPath, string[] roots, string[] removeInDst, bool examTutorial, List<string> log)
    {
        var src = EditorSceneManager.OpenScene(srcPath, OpenSceneMode.Single);
        var dst = EditorSceneManager.OpenScene(dstPath, OpenSceneMode.Additive);

        // --- capture source settings while source is active
        SceneManager.SetActiveScene(src);
        var rs = new RS();
        rs.Read();
        LightingSettings srcLighting = null;
        try { srcLighting = Lightmapping.lightingSettings; } catch { }
        var srcSun = FindRoot(src, "Directional Light")?.GetComponent<Light>();
        var srcRig = FindRoot(src, "XR Rig Advanced");

        SceneManager.SetActiveScene(dst);

        // --- remove the old environment of the target
        foreach (var n in removeInDst)
            foreach (var go in dst.GetRootGameObjects().Where(g => g.name == n).ToArray())
                Object.DestroyImmediate(go);
        foreach (var n in roots)
            foreach (var go in dst.GetRootGameObjects().Where(g => g.name == n).ToArray())
                Object.DestroyImmediate(go);

        // --- copy the room
        foreach (var n in roots)
        {
            var s = FindRoot(src, n);
            if (s == null) { log.Add($"{dstPath}: source root '{n}' not found"); continue; }
            var c = Object.Instantiate(s);
            c.name = s.name;
            SceneManager.MoveGameObjectToScene(c, dst);
            c.transform.SetPositionAndRotation(s.transform.position, s.transform.rotation);
            c.transform.localScale = s.transform.localScale;
            c.SetActive(s.activeSelf);
            MakeSelfContained(c);
            StripScripts(c);
            log.Add($"{System.IO.Path.GetFileNameWithoutExtension(dstPath)}: copied {n}");
        }

        // --- lights & render settings
        var dstSun = FindRoot(dst, "Directional Light")?.GetComponent<Light>();
        if (srcSun != null && dstSun != null)
        {
            dstSun.transform.SetPositionAndRotation(srcSun.transform.position, srcSun.transform.rotation);
            EditorUtility.CopySerialized(srcSun, dstSun);
        }
        foreach (var l in dst.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Light>(true)))
            if (l.type == LightType.Directional && l != dstSun && l.transform.root.name != "Lighting_Rig" && l.transform.root.name != "Lobby_Interior_Lights")
                l.gameObject.SetActive(false);
        rs.Write();
        if (srcLighting != null) Lightmapping.lightingSettings = srcLighting;

        var rig = FindRoot(dst, "XR Rig Advanced");
        if (!examTutorial)
        {
            // stand where the player stands in the lobby
            if (rig != null && srcRig != null)
                rig.transform.SetPositionAndRotation(srcRig.transform.position, srcRig.transform.rotation);
            // an extra scene camera would fight the rig camera on desktop
            var mainCam = FindRoot(dst, "Main Camera");
            if (mainCam != null && rig != null) mainCam.SetActive(false);
        }
        else
        {
            SetupTutorialDesk(dst, rig, log);
        }

        EditorSceneManager.MarkSceneDirty(dst);
        EditorSceneManager.SaveScene(dst);
        EditorSceneManager.CloseScene(dst, true);
    }

    static void SetupTutorialDesk(Scene dst, GameObject rig, List<string> log)
    {
        var room = FindRoot(dst, "exam_room");
        var screen = room ? room.transform.Find("Monitor_Screen") : null;
        var chair = room ? room.transform.Find("DocChair_Seat") : null;
        var floor = FindRoot(dst, "ExamRoom_FloorCollider");
        if (screen == null || chair == null || rig == null) { log.Add("Tutorial: monitor/chair/rig not found"); return; }

        // --- monitor screen frame (thin axis = normal, facing the doctor's chair)
        var mf = screen.GetComponent<MeshFilter>();
        Bounds lb = mf.sharedMesh.bounds;
        var t = screen.transform;
        Vector3[] axes = { t.right, t.up, t.forward };
        float[] sizes = { lb.size.x * t.lossyScale.x, lb.size.y * t.lossyScale.y, lb.size.z * t.lossyScale.z };
        Vector3 center = t.TransformPoint(lb.center);
        Vector3 chairPos = chair.GetComponent<Renderer>().bounds.center;
        int thin = 0; for (int i = 1; i < 3; i++) if (Mathf.Abs(sizes[i]) < Mathf.Abs(sizes[thin])) thin = i;
        Vector3 n = axes[thin].normalized;
        if (Vector3.Dot(n, chairPos - center) < 0) n = -n;
        int a = (thin + 1) % 3, b = (thin + 2) % 3;
        int hAx = Mathf.Abs(Vector3.Dot(axes[a].normalized, Vector3.up)) < Mathf.Abs(Vector3.Dot(axes[b].normalized, Vector3.up)) ? a : b;
        int vAx = hAx == a ? b : a;
        float W = Mathf.Abs(sizes[hAx]), H = Mathf.Abs(sizes[vAx]);
        Vector3 up = axes[vAx].normalized; if (Vector3.Dot(up, Vector3.up) < 0) up = -up;

        // --- player: behind the desk at the doctor's chair, facing the PC, movement locked
        float floorY = floor ? floor.GetComponent<Collider>().bounds.max.y : rig.transform.position.y;
        Vector3 flatToScreen = center - chairPos; flatToScreen.y = 0; flatToScreen.Normalize();
        Vector3 standPos = chairPos - flatToScreen * 0.15f; standPos.y = floorY;
        rig.transform.rotation = Quaternion.LookRotation(flatToScreen, Vector3.up);
        var pc = rig.transform.Find("PlayerController");
        Vector3 offset = pc ? pc.position - rig.transform.position : Vector3.zero; offset.y = 0;
        rig.transform.position = standPos - offset;
        if (pc)
        {
            foreach (var mb in pc.GetComponents<MonoBehaviour>())
            {
                string tn = mb.GetType().Name;
                if (tn == "SmoothLocomotion" || tn == "PlayerTeleport" || tn == "PlayerRotation" || tn == "LocomotionManager")
                {
                    mb.enabled = false;
                    EditorUtility.SetDirty(mb);
                }
            }
        }

        // --- canvas onto the monitor screen
        var canvasGo = FindRoot(dst, "Canvas");
        var canvas = canvasGo ? canvasGo.GetComponent<Canvas>() : null;
        if (canvas == null) { log.Add("Tutorial: Canvas not found"); return; }
        var follow = canvasGo.GetComponent("CanvasFollowCamera") as Behaviour;
        if (follow) { follow.enabled = false; EditorUtility.SetDirty(follow); }
        canvas.renderMode = RenderMode.WorldSpace;
        var rt = (RectTransform)canvasGo.transform;
        Vector2 sz = rt.sizeDelta;
        float scale = Mathf.Min(W * 0.96f / sz.x, H * 0.96f / sz.y);
        rt.localScale = Vector3.one * scale;
        rt.SetPositionAndRotation(center + n * (Mathf.Abs(sizes[thin]) * 0.5f + 0.004f), Quaternion.LookRotation(-n, up));
        EditorUtility.SetDirty(rt);
        log.Add($"Tutorial: screen {W:0.00}x{H:0.00} m, canvas {sz.x}x{sz.y} scale {scale:0.00000}, player at {standPos}");
    }

    // ---------- helpers
    static GameObject FindRoot(Scene s, string name) => s.GetRootGameObjects().FirstOrDefault(g => g.name == name);

    // Meshes/materials/textures created by scripts live inside the source scene file; give the copy its own.
    static void MakeSelfContained(GameObject root)
    {
        var meshMap = new Dictionary<Mesh, Mesh>();
        var matMap = new Dictionary<Material, Material>();
        var texMap = new Dictionary<Texture, Texture>();
        Mesh M(Mesh m)
        {
            if (m == null || AssetDatabase.Contains(m)) return m;
            if (!meshMap.TryGetValue(m, out var c)) { c = Object.Instantiate(m); c.name = m.name; meshMap[m] = c; }
            return c;
        }
        Texture T(Texture tx)
        {
            if (tx == null || AssetDatabase.Contains(tx)) return tx;
            if (!texMap.TryGetValue(tx, out var c)) { c = Object.Instantiate(tx); c.name = tx.name; texMap[tx] = c; }
            return c;
        }
        Material Mt(Material m)
        {
            if (m == null || AssetDatabase.Contains(m)) return m;
            if (!matMap.TryGetValue(m, out var c))
            {
                c = new Material(m) { name = m.name };
                foreach (var p in c.GetTexturePropertyNames()) c.SetTexture(p, T(c.GetTexture(p)));
                matMap[m] = c;
            }
            return c;
        }
        foreach (var f in root.GetComponentsInChildren<MeshFilter>(true)) f.sharedMesh = M(f.sharedMesh);
        foreach (var mc in root.GetComponentsInChildren<MeshCollider>(true)) mc.sharedMesh = M(mc.sharedMesh);
        foreach (var r in root.GetComponentsInChildren<Renderer>(true))
        {
            if (r is SkinnedMeshRenderer smr) smr.sharedMesh = M(smr.sharedMesh);
            r.sharedMaterials = r.sharedMaterials.Select(Mt).ToArray();
        }
    }

    // Copies are scenery: remove gameplay scripts (they referenced objects in the other scene).
    static void StripScripts(GameObject root)
    {
        for (int pass = 0; pass < 4; pass++)
        {
            foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (mb == null || mb is TMP_Text || mb is TMP_SubMesh || mb is TMP_SubMeshUI) continue;
                if (mb is UnityEngine.EventSystems.UIBehaviour) continue;
                var asm = mb.GetType().Assembly.GetName().Name;
                if (asm.StartsWith("Unity.") || asm.StartsWith("UnityEngine")) continue;
                Object.DestroyImmediate(mb);
            }
        }
        foreach (var rb in root.GetComponentsInChildren<Rigidbody>(true)) rb.isKinematic = true;
    }

    class RS
    {
        Material sky; UnityEngine.Rendering.AmbientMode mode; Color sk, eq, gr, amb; float ai, ri;
        bool fog; Color fc; FogMode fm; float fd, fs, fe; Light sun; UnityEngine.Rendering.DefaultReflectionMode drm;
        Cubemap cube; Color shadowCol;
        public void Read()
        {
            sky = RenderSettings.skybox; mode = RenderSettings.ambientMode; sk = RenderSettings.ambientSkyColor;
            eq = RenderSettings.ambientEquatorColor; gr = RenderSettings.ambientGroundColor; amb = RenderSettings.ambientLight;
            ai = RenderSettings.ambientIntensity; ri = RenderSettings.reflectionIntensity; fog = RenderSettings.fog;
            fc = RenderSettings.fogColor; fm = RenderSettings.fogMode; fd = RenderSettings.fogDensity;
            fs = RenderSettings.fogStartDistance; fe = RenderSettings.fogEndDistance; drm = RenderSettings.defaultReflectionMode;
            try { cube = RenderSettings.customReflection as Cubemap; } catch { cube = null; }
            shadowCol = RenderSettings.subtractiveShadowColor;
        }
        public void Write()
        {
            RenderSettings.skybox = sky; RenderSettings.ambientMode = mode; RenderSettings.ambientSkyColor = sk;
            RenderSettings.ambientEquatorColor = eq; RenderSettings.ambientGroundColor = gr; RenderSettings.ambientLight = amb;
            RenderSettings.ambientIntensity = ai; RenderSettings.reflectionIntensity = ri; RenderSettings.fog = fog;
            RenderSettings.fogColor = fc; RenderSettings.fogMode = fm; RenderSettings.fogDensity = fd;
            RenderSettings.fogStartDistance = fs; RenderSettings.fogEndDistance = fe; RenderSettings.defaultReflectionMode = drm;
            if (cube) { try { RenderSettings.customReflection = cube; } catch { } }
            RenderSettings.subtractiveShadowColor = shadowCol;
        }
    }
}
