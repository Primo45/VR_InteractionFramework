#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Scene 04: bakes the lighting again (the room was made smaller, the old lightmaps still had the shadows of the
/// furniture at its old places), saves the scene and renders pictures of the room.
/// Log: SceneCaptures/bake04.md, pictures bake04_*.png
/// </summary>
public static class ClaudeBake04
{
    static double started;

    [MenuItem("Tools/Claude Props/Bake lighting + pictures (Scene 04)")]
    public static void Run()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (!scene.name.Contains("Scene_04")) { Debug.LogError("[Claude] open Scene_04_PhysicalExam first"); return; }
        if (Lightmapping.isRunning) { Debug.LogError("[Claude] a bake is already running"); return; }
        EditorSceneManager.SaveScene(scene);
        started = EditorApplication.timeSinceStartup;
        Lightmapping.bakeCompleted -= Done; Lightmapping.bakeCompleted += Done;
        bool ok = Lightmapping.BakeAsync();
        Debug.Log("[Claude] bake started: " + ok);
        if (!ok) { Lightmapping.bakeCompleted -= Done; Write($"- bake could not start\n"); }
    }

    static void Done()
    {
        Lightmapping.bakeCompleted -= Done;
        var scene = EditorSceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        float secs = (float)(EditorApplication.timeSinceStartup - started);
        Pictures();
        Write($"- bake finished in {secs:F0} s, lightmaps {LightmapSettings.lightmaps.Length}\n- {scene.name} saved\n- pictures: bake04_top.png, bake04_back.png, bake04_front.png, bake04_left.png, bake04_right.png\n");
        Debug.Log("[Claude] bake finished");
    }

    [MenuItem("Tools/Claude Props/Room pictures (Scene 04)")]
    public static void Pictures()
    {
        const float cx = 0f, cz = 6.12f, nLx = -2.40f, nRx = 2.40f, nLz = 4.12f, nRz = 8.12f, floorY = -3.20f;
        var top = new GameObject("tmpcam"); var cam = top.AddComponent<Camera>();
        cam.orthographic = true; cam.orthographicSize = 2.9f; cam.transform.position = new Vector3(cx, -0.55f, cz);
        cam.transform.rotation = Quaternion.Euler(90, 0, 0); cam.nearClipPlane = 0.01f; cam.farClipPlane = 6f;
        Shot(cam, "SceneCaptures/bake04_top.png"); Object.DestroyImmediate(top);
        View(new Vector3(cx, floorY + 1.6f, nRz - 0.2f), new Vector3(cx, floorY + 0.9f, nLz), "SceneCaptures/bake04_back.png");
        View(new Vector3(cx, floorY + 1.6f, nLz + 0.2f), new Vector3(cx, floorY + 0.9f, nRz), "SceneCaptures/bake04_front.png");
        View(new Vector3(nRx - 0.2f, floorY + 1.6f, cz), new Vector3(nLx, floorY + 0.9f, cz), "SceneCaptures/bake04_left.png");
        View(new Vector3(nLx + 0.2f, floorY + 1.6f, cz), new Vector3(nRx, floorY + 0.9f, cz), "SceneCaptures/bake04_right.png");
    }

    static void View(Vector3 eye, Vector3 at, string file)
    {
        var go = new GameObject("tmpcam"); var cam = go.AddComponent<Camera>();
        cam.transform.position = eye; cam.transform.LookAt(at); cam.fieldOfView = 80; cam.nearClipPlane = 0.02f;
        Shot(cam, file); Object.DestroyImmediate(go);
    }
    static void Shot(Camera cam, string file)
    {
        Directory.CreateDirectory("SceneCaptures");
        var rt = new RenderTexture(1280, 1000, 24); cam.targetTexture = rt; cam.Render();
        RenderTexture.active = rt; var tex = new Texture2D(1280, 1000, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 1000), 0, 0); tex.Apply(); RenderTexture.active = null;
        File.WriteAllBytes(file, tex.EncodeToPNG());
        cam.targetTexture = null; Object.DestroyImmediate(rt); Object.DestroyImmediate(tex);
    }
    static void Write(string s) { Directory.CreateDirectory("SceneCaptures"); File.WriteAllText("SceneCaptures/bake04.md", "# Scene 04 lighting bake\n\n" + s); }
}
#endif
