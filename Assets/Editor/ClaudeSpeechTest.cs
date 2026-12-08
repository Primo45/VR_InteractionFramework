#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Play test (Scene 04 in Play mode, before the history is taken): asks a question, then saves every topic through the
/// folder, and checks that the patient's speech bubble over the head is gone once the history is done.
/// </summary>
public static class ClaudeSpeechTest
{
    static IEnumerator<float> run; static float waitUntil; static StringBuilder log;

    [MenuItem("Tools/Claude Props/Speech bubble test (Scene 04 playing)")]
    static void Start()
    {
        if (!Application.isPlaying) { Debug.LogError("[Claude] press Play in Scene 04 first"); return; }
        log = new StringBuilder("# Speech bubble test\n\n");
        run = Steps(); waitUntil = 0;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (!Application.isPlaying || run == null) { EditorApplication.update -= Tick; return; }
        if (Time.realtimeSinceStartup < waitUntil) return;
        bool more;
        try { more = run.MoveNext(); } catch (System.Exception e) { Note("EXCEPTION " + e); more = false; }
        if (!more) { EditorApplication.update -= Tick; Directory.CreateDirectory("SceneCaptures"); File.WriteAllText("SceneCaptures/speech_test.md", log.ToString()); Debug.Log("[Claude] speech test finished"); return; }
        waitUntil = Time.realtimeSinceStartup + run.Current;
    }

    static void Note(string s) => log.Append("- ").Append(s).Append('\n');

    static IEnumerator<float> Steps()
    {
        var p = Object.FindFirstObjectByType<HistoryTakingPanel>();
        if (!p) { Note("no history folder (already done?)"); yield break; }
        Note($"history saved at start {HistorySession.AllSaved}");
        p.Select(0); p.Ask(0);
        yield return 1.5f;
        Note($"after asking: bubble shown {(p.speechRoot && p.speechRoot.activeInHierarchy)}");
        for (int t = 0; t < HistorySession.TopicCount; t++) { p.Select(t); p.Ask(1); yield return 0.2f; p.SaveTopic(); yield return 0.2f; }
        Note($"all topics saved {HistorySession.AllSaved}; bubble right after the last save {(p.speechRoot && p.speechRoot.activeInHierarchy)}");
        yield return p.bannerSeconds + 1.5f;
        bool shown = p.speechRoot && p.speechRoot.activeInHierarchy;
        Note($"{(!shown ? "PASS" : "FAIL")} the speech bubble over the head is gone after the history is done (folder closed {HistoryTakingPanel.FolderClosed})");
    }
}
#endif
