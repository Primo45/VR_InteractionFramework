// Fixes from the automated game test (2026-12-01):
//  - Scene 00: NPC NavMeshAgents start disabled (LobbyNpc enables them once the navmesh is loaded)
//  - Scene 06: player started inside the floor and fell out of the room (same fix as Scenes 03/04)
// Menu: Tools > Claude > Fix: Test findings (Scene 00 agents, Scene 06 floor)
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

public static class ClaudeTestFixes
{
    [MenuItem("Tools/Claude/Fix: Test findings (Scene 00 agents, Scene 06 floor)")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var s0 = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_00_Launcher.unity");
        int n = 0;
        foreach (var npc in Object.FindObjectsOfType<LobbyNpc>(true))
        {
            var ag = npc.GetComponent<NavMeshAgent>();
            if (ag != null && ag.enabled) { ag.enabled = false; n++; }
        }
        EditorSceneManager.MarkSceneDirty(s0);
        EditorSceneManager.SaveScene(s0);
        Debug.Log("[TestFix] Scene 00 agents disabled at start: " + n);

        EditorSceneManager.OpenScene("Assets/_Scenes/Scene_06_Result.unity");
        ClaudePlayerFloorFix.Run();
    }
}
