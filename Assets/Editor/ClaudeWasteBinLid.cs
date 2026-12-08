#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Scene 04: the waste bin's lid must be able to move, so it is taken out of static batching (a batched mesh is frozen
/// in place while playing). Its lighting flags stay as they are. Only WasteBin_Lid is changed.
/// </summary>
public static class ClaudeWasteBinLid
{
    [MenuItem("Tools/Claude Props/Waste bin lid can move (Scene 04)")]
    static void Run()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (!scene.name.Contains("Scene_04")) { Debug.LogError("[Claude] open Scene_04_PhysicalExam first"); return; }
        GameObject lid = null;
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == "WasteBin_Lid" && t.parent && t.parent.name == "Medical_Waste_Bin") { lid = t.gameObject; break; }
        if (!lid) { Debug.LogError("[Claude] WasteBin_Lid not found"); return; }
        var before = GameObjectUtility.GetStaticEditorFlags(lid);
        var after = before & ~StaticEditorFlags.BatchingStatic;
        Undo.RecordObject(lid, "lid not batched");
        GameObjectUtility.SetStaticEditorFlags(lid, after);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/waste_bin_lid.md", $"# Waste bin lid\n\n- static flags before: {before}\n- after: {after}\n- {scene.name} saved\n");
        Debug.Log("[Claude] waste bin lid can move");
    }
}
#endif
