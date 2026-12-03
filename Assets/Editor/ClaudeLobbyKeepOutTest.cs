// Plays Scene 00 for ~45 s and checks that no lobby walker enters the box between the player and the title sign.
// Menu: Tools > Claude Look > Lobby: keep-out test (Scene 00)
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeLobbyKeepOutTest
{
    const string Scene00 = "Assets/_Scenes/Scene_00_Launcher.unity";
    static double start, nextSample; static int samples, inside, shots, walkingInside; static StringBuilder log;
    static string OutDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    [MenuItem("Tools/Claude Look/Lobby: keep-out test (Scene 00)")]
    public static void Run()
    {
        if (EditorApplication.isPlaying) return;
        EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        EditorSceneManager.OpenScene(Scene00, OpenSceneMode.Single);
        log = new StringBuilder("# Lobby keep-out test\n\n");
        samples = inside = shots = walkingInside = 0;
        SessionState.SetBool("ClaudeLobbyKO", true);
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        start = -1;
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    static void Resume() { if (SessionState.GetBool("ClaudeLobbyKO", false)) { if (log == null) log = new StringBuilder("# Lobby keep-out test\n\n"); EditorApplication.update -= Tick; EditorApplication.update += Tick; start = -1; } }

    static void Tick()
    {
        if (!EditorApplication.isPlaying) return;
        if (start < 0) { start = EditorApplication.timeSinceStartup; nextSample = start + 3; return; }
        double t = EditorApplication.timeSinceStartup - start;
        if (EditorApplication.timeSinceStartup < nextSample) return;
        nextSample = EditorApplication.timeSinceStartup + 0.25;
        var m = Object.FindFirstObjectByType<LobbyCrowdManager>();
        if (m == null) { log.AppendLine("- no LobbyCrowdManager in Scene 00"); Finish(); return; }
        if (samples == 0)
        {
            foreach (var o in m.keepOut) log.AppendLine($"- keep-out box '{o.name}' at {o.transform.position} size {o.size} rotY {o.transform.eulerAngles.y:F0}");
            foreach (var s in m.seats) if (s && m.InKeepOut(s.position)) log.AppendLine($"  ! seat {s.name} inside the box");
            foreach (var w in m.wanderPoints) if (w && m.InKeepOut(w.position)) log.AppendLine($"  ! wander point {w.name} inside the box");
        }
        foreach (var n in Object.FindObjectsByType<LobbyNpc>(FindObjectsSortMode.None))
        {
            samples++;
            if (m.InKeepOut(n.transform.position)) { inside++; if (n.GetComponent<UnityEngine.AI.NavMeshAgent>().enabled) walkingInside++; if (inside <= 12) log.AppendLine($"  ! {n.name} inside at {n.transform.position} (t={t:F1}s, walking {n.GetComponent<UnityEngine.AI.NavMeshAgent>().enabled})"); }
        }
        if (shots < 3 && t > 8 + shots * 14)
        {
            var cam = Camera.main;
            if (cam) ClaudeSceneCapture.Capture(Path.Combine(OutDir, $"lobby_keepout_{shots}.png"), cam.transform.position, cam.transform.rotation, 90f, null);
            shots++;
        }
        if (t > 45) { log.AppendLine($"- {samples} NPC position samples over 45 s, inside the keep-out area: {inside} (walking {walkingInside})"); Finish(); }
    }

    static void Finish()
    {
        EditorApplication.update -= Tick;
        SessionState.SetBool("ClaudeLobbyKO", false);
        File.WriteAllText(Path.Combine(OutDir, "lobby_keepout.md"), log.ToString());
        Debug.Log("[LobbyKO]\n" + log);
        EditorApplication.ExitPlaymode();
    }
}
