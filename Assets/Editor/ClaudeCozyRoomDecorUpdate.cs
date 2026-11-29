// Scene_06 cozy room: anatomy posters in the 4 frames, sky + garden view outside the window, dark-brown rug.
// Menu: Tools > Claude > Cozy Room: Posters + Sky + Rug   (safe to re-run)
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class ClaudeCozyRoomDecorUpdate
{
    const string Room = "Assets/CozyRoom_FBX";
    const string Custom = Room + "/Custom";
    const string Mats = Room + "/Materials_Unity";

    [MenuItem("Tools/Claude/Cozy Room: Posters + Sky + Rug")]
    public static void Run()
    {
        var scene = EditorSceneManager.GetActiveScene();
        var roomGo = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "BrightCozyRoom");
        if (!roomGo) { EditorUtility.DisplayDialog("Cozy Room", "ไม่พบ BrightCozyRoom ในซีนนี้", "OK"); return; }

        AssetDatabase.Refresh();
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Custom }))
        {
            var ti = AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid)) as TextureImporter; if (!ti) continue;
            ti.textureType = TextureImporterType.Default; ti.maxTextureSize = 2048; ti.mipmapEnabled = true;
            ti.anisoLevel = 8; ti.wrapMode = TextureWrapMode.Clamp; ti.textureCompression = TextureImporterCompression.CompressedHQ;
            ti.SaveAndReimport();
        }

        // 1) posters (frame UVs are 0..1; images were padded to each frame's aspect)
        SetTex("M_Poster_Whale", "Poster_Muscles_Whale.png");
        SetTex("M_Poster_Elephant", "Poster_Skeleton_Elephant.png");
        SetTex("M_Poster_Deer", "Poster_Organs_Deer.png");
        SetTex("M_Poster_Bunny", "Poster_Arm_Bunny.png");

        // 3) rug -> dark brown (texture pattern kept, tinted)
        var rug = AssetDatabase.LoadAssetAtPath<Material>(Mats + "/M_Rug_Berber.mat");
        if (rug) { Undo.RecordObject(rug, "rug"); rug.color = new Color(0.36f, 0.23f, 0.15f); rug.SetFloat("_Glossiness", 0.05f); EditorUtility.SetDirty(rug); }

        // 2) sky view outside the window
        Transform win = Find(roomGo.transform, "Window.001") ?? Find(roomGo.transform, "Window");
        Transform floor = Find(roomGo.transform, "Floor");
        if (win && floor)
        {
            Bounds wb = WB(win), fb = WB(floor);
            Vector3 dir = wb.center - fb.center; dir.y = 0; dir.Normalize();          // from room centre toward the window wall
            var old = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "CozyRoom_WindowSky");
            if (old) Undo.DestroyObjectImmediate(old);
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Undo.RegisterCreatedObjectUndo(q, "sky");
            q.name = "CozyRoom_WindowSky";
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.transform.position = wb.center + dir * 1.4f - Vector3.up * 0.7f;
            q.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);          // front face looks back into the room
            q.transform.localScale = new Vector3(9f, 4.5f, 1f);
            var mr = q.GetComponent<MeshRenderer>();
            mr.shadowCastingMode = ShadowCastingMode.Off; mr.receiveShadows = false;
            mr.lightProbeUsage = LightProbeUsage.Off; mr.reflectionProbeUsage = ReflectionProbeUsage.Off;
            string mp = Custom + "/M_Window_SkyGarden.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(mp);
            if (!m) { m = new Material(Shader.Find("Unlit/Texture")); AssetDatabase.CreateAsset(m, mp); }
            m.shader = Shader.Find("Unlit/Texture");
            m.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Custom + "/Window_SkyGarden.png");
            EditorUtility.SetDirty(m);
            mr.sharedMaterial = m;
            var ext = Find(roomGo.transform, "Exterior_Garden_View");
            if (ext) { Undo.RecordObject(ext.gameObject, "ext"); ext.gameObject.SetActive(false); }   // old one-sided backdrop
        }
        else Debug.LogWarning("[CozyDecor] Window/Floor not found — sky view skipped");

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[CozyDecor] posters, window sky and rug updated");
    }

    static void SetTex(string mat, string tex)
    {
        var m = AssetDatabase.LoadAssetAtPath<Material>(Mats + "/" + mat + ".mat");
        var t = AssetDatabase.LoadAssetAtPath<Texture2D>(Custom + "/" + tex);
        if (!m || !t) { Debug.LogWarning("[CozyDecor] missing " + mat + " / " + tex); return; }
        Undo.RecordObject(m, "poster"); m.mainTexture = t; m.color = Color.white; EditorUtility.SetDirty(m);
    }

    static Transform Find(Transform root, string name) =>
        root.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == name);

    // world bounds from mesh data, works for inactive (hidden) objects too
    static Bounds WB(Transform t)
    {
        bool first = true; var b = new Bounds(t.position, Vector3.zero);
        foreach (var mf in t.GetComponentsInChildren<MeshFilter>(true))
        {
            if (!mf.sharedMesh) continue;
            var mb = mf.sharedMesh.bounds;
            for (int i = 0; i < 8; i++)
            {
                var c = mb.center + Vector3.Scale(mb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                var w = mf.transform.TransformPoint(c);
                if (first) { b = new Bounds(w, Vector3.zero); first = false; } else b.Encapsulate(w);
            }
        }
        return b;
    }
}
