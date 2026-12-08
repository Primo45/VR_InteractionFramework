#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Play test (Scene 04 in Play mode): the blood-pressure station from start to end, pressing the panel buttons the
/// way a player does, and writing what the LCD and the status line show after each press (SceneCaptures/bp_test.md).
/// </summary>
public static class ClaudeBPTest
{
    static IEnumerator<float> run; static float waitUntil; static StringBuilder log;

    [MenuItem("Tools/Claude Props/BP test (Scene 04 playing)")]
    static void Start()
    {
        if (!Application.isPlaying) { Debug.LogError("[Claude] press Play in Scene 04 first"); return; }
        log = new StringBuilder("# BP station test\n\n");
        run = Steps(); waitUntil = 0;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (!Application.isPlaying || run == null) { EditorApplication.update -= Tick; return; }
        if (Time.realtimeSinceStartup < waitUntil) return;
        bool more;
        try { more = run.MoveNext(); } catch (System.Exception e) { Note("EXCEPTION " + e); more = false; }
        if (!more) { EditorApplication.update -= Tick; Directory.CreateDirectory("SceneCaptures"); File.WriteAllText("SceneCaptures/bp_test.md", log.ToString()); Debug.Log("[Claude] BP test finished"); return; }
        waitUntil = Time.realtimeSinceStartup + run.Current;
    }

    static void Note(string s) => log.Append("- ").Append(s).Append('\n');
    static string T(TMPro.TextMeshProUGUI t) => t ? t.text.Replace("​", "").Replace("\n", " / ") : "(none)";
    static void State(ExamStationsController c, string after)
        => Note($"after {after}: LCD \"{T(c.txtBPLcd)}\" | status \"{T(c.txtBPStatus)}\" | readings {ExamSession.Readings.Count}, cuff on {ExamSession.CuffOn} ({ExamSession.Cuff}), rested {ExamSession.Rested}, positioned {ExamSession.Positioned}, on chair {c.spawner && c.spawner.OnMainChair}, moving {c.spawner && c.spawner.Moving}");

    static IEnumerator<float> Steps()
    {
        var c = ExamStationsController.Instance;
        if (!c) { Note("no controller"); yield break; }
        Note($"case at start {ExamSession.PatientCode}, needs BP {ExamSession.NeedsBP}");
        if (!ExamSession.NeedsBP)
            foreach (var p in PatientRecordDatabase.AllPatients) { ExamSession.Begin(p.Code); if (ExamSession.NeedsBP) break; }
        Note($"test case {ExamSession.PatientCode}, needs BP {ExamSession.NeedsBP}, correct cuff {ExamSession.Vitals?.CorrectCuff}");
        for (int t = 0; t < HistorySession.TopicCount; t++) HistorySession.Save(t);
        typeof(HistoryTakingPanel).GetProperty("FolderClosed")?.GetSetMethod(true)?.Invoke(null, new object[] { true });
        float until = Time.time + 20f;
        while (c.spawner && (!c.spawner.OnMainChair || c.spawner.Moving) && Time.time < until) yield return 0.3f;
        State(c, "the patient sat down");

        var cam = Camera.main; var rig = cam ? cam.transform.root : null;
        if (rig && c.anchorBP) { var d = c.anchorBP.position - cam.transform.position; d.y = 0; rig.position += d; }
        yield return 1f;
        Note($"BP canvas open {c.panelBP && c.panelBP.activeInHierarchy}");

        // what a player does first: press the measure button right away
        c.btnStartBP.onClick.Invoke(); yield return 0.5f;
        State(c, "pressing 'วัดความดัน' first, before anything else");

        c.btnRest.onClick.Invoke(); yield return 0.5f;
        State(c, "'นั่งพัก'");
        until = Time.time + c.restSeconds + 3f;
        while (!ExamSession.Rested && Time.time < until) yield return 0.5f;
        State(c, "the rest time");
        c.btnPosition.onClick.Invoke(); yield return 0.8f;
        State(c, "'จัดท่า'");
        c.UseTool("cuff_" + ExamSession.Vitals.CorrectCuff); yield return 1f;
        State(c, $"wrapping cuff {ExamSession.Vitals.CorrectCuff} on the arm");

        c.btnStartBP.onClick.Invoke(); yield return 0.5f;
        State(c, "'วัดความดัน' (1) +0.5 s");
        yield return 6.5f;
        State(c, "'วัดความดัน' (1) +7 s");
        c.btnStartBP.onClick.Invoke(); yield return 7f;
        State(c, "'วัดความดัน' (2) +7 s");
        c.btnSaveBP.onClick.Invoke(); yield return 0.5f;
        State(c, "'บันทึกค่าเฉลี่ย'");
        Note($"BP saved {ExamSession.BPSaved}; errors: {(ExamSession.Errors.Count == 0 ? "none" : string.Join(" | ", ExamSession.Errors))}");
    }
}
#endif
