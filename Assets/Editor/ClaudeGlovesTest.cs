#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BNG;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Play test (Scene 04 in Play mode): picks the gloves up with the real right-hand grabber (as a player does)
/// and writes whether they go on (SceneCaptures/gloves_test.md).
/// </summary>
public static class ClaudeGlovesTest
{
    static IEnumerator<float> run; static float waitUntil; static StringBuilder log;

    [MenuItem("Tools/Claude Props/Gloves test (Scene 04 playing)")]
    static void Start()
    {
        if (!Application.isPlaying) { Debug.LogError("[Claude] press Play in Scene 04 first"); return; }
        log = new StringBuilder("# Gloves test\n\n");
        run = Steps(); waitUntil = 0;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (!Application.isPlaying || run == null) { EditorApplication.update -= Tick; return; }
        if (Time.realtimeSinceStartup < waitUntil) return;
        bool more;
        try { more = run.MoveNext(); } catch (System.Exception e) { Note("EXCEPTION " + e); more = false; }
        if (!more) { EditorApplication.update -= Tick; Directory.CreateDirectory("SceneCaptures"); File.WriteAllText("SceneCaptures/gloves_test.md", log.ToString()); Debug.Log("[Claude] gloves test finished"); return; }
        waitUntil = Time.realtimeSinceStartup + run.Current;
    }

    static void Note(string s) => log.Append("- ").Append(s).Append('\n');

    static IEnumerator<float> Steps()
    {
        var c = ExamStationsController.Instance;
        if (!c) { Note("no controller"); yield break; }
        var gl = Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(b => b.tool == "gloves");
        if (!gl) { Note("no gloves"); yield break; }
        var g = gl.GetComponent<Grabbable>();
        Note($"case {ExamSession.PatientCode}, needs blood {ExamSession.NeedsBlood}; history saved {HistorySession.AllSaved}");
        Note($"gloves {gl.name} active {gl.gameObject.activeInHierarchy}, grabbable {(g ? g.enabled.ToString() : "none")}, used {gl.Used}, gloves on {ExamSession.Gloves}");
        for (int t = 0; t < HistorySession.TopicCount; t++) HistorySession.Save(t);
        typeof(HistoryTakingPanel).GetProperty("FolderClosed")?.GetSetMethod(true)?.Invoke(null, new object[] { true });
        yield return 0.5f;

        var hand = Object.FindObjectsByType<Grabber>(FindObjectsSortMode.None).FirstOrDefault(x => x.HandSide == ControllerHand.Right && x.isActiveAndEnabled);
        if (!hand) { Note("no right-hand grabber"); yield break; }
        var mover = hand.transform.parent;
        // the hand goes to the gloves on the table
        mover.position += (gl.Tip() + Vector3.up * 0.03f) - hand.transform.position;
        yield return 0.3f;
        g.Grabtype = HoldType.Toggle;
        hand.GrabGrabbable(g);
        yield return 0.3f;
        Note($"grabbed: held {g.BeingHeld}, hand holds {(hand.HeldGrabbable ? hand.HeldGrabbable.name : "nothing")}");
        yield return 1.2f;
        Note($"1.5 s later: gloves on {ExamSession.Gloves}, gloves object active {gl.gameObject.activeInHierarchy}, blood steps [{string.Join(",", ExamSession.BloodSteps)}]");
        Note($"blood status \"{(c.txtBloodStatus ? c.txtBloodStatus.text.Replace("\n", " / ") : "")}\"");
        Note($"errors: {(ExamSession.Errors.Count == 0 ? "none" : string.Join(" | ", ExamSession.Errors))}");
        Note((ExamSession.Gloves ? "PASS" : "FAIL") + " the gloves go on when picked up");
    }
}
#endif
