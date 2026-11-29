// When testing in the Editor without a headset, VRIF keeps the camera on the floor unless
// "Elevate Player Height On Disconnect" (VR Emulator) / "Elevate Camera If No HMD Present" are on.
// With a headset connected VRIF turns the elevation off by itself, so this only affects desktop testing.
using BNG;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeFixDesktopCameraHeight
{
    [MenuItem("Tools/Claude/Fix Camera Height (no headset)")]
    public static void Run()
    {
        int n = 0;
        foreach (var e in Object.FindObjectsOfType<VREmulator>(true))
        { Undo.RecordObject(e, "emu"); e.ElevatePlayerHeightOnDisconnect = true; EditorUtility.SetDirty(e); PrefabUtility.RecordPrefabInstancePropertyModifications(e); n++; }
        foreach (var p in Object.FindObjectsOfType<BNGPlayerController>(true))
        { Undo.RecordObject(p, "player"); p.ElevateCameraIfNoHMDPresent = true; if (p.ElevateCameraHeight < 1f) p.ElevateCameraHeight = 1.65f; EditorUtility.SetDirty(p); PrefabUtility.RecordPrefabInstancePropertyModifications(p); n++; }
        var scene = EditorSceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[ClaudeFixCamera] updated {n} components in {scene.name} — camera stays at 1.65 m when no headset is connected");
    }
}
