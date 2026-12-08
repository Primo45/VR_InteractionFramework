#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Play test (Scene 04 in Play mode): the blood station's arrow, sign and canvas in the current case.
/// Finishes the history (test only), walks the player to the blood table and back, and writes SceneCaptures/blood_station_test.md.
/// </summary>
public static class ClaudeBloodStationTest
{
    static IEnumerator<float> run; static float waitUntil; static StringBuilder log;

    [MenuItem("Tools/Claude Props/Blood station test (Scene 04 playing)")]
    static void Start()
    {
        if (!Application.isPlaying) { Debug.LogError("[Claude] press Play in Scene 04 first"); return; }
        log = new StringBuilder("# Blood station test\n\n");
        run = Steps(); waitUntil = 0;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (!Application.isPlaying || run == null) { EditorApplication.update -= Tick; return; }
        if (Time.realtimeSinceStartup < waitUntil) return;
        bool more;
        try { more = run.MoveNext(); } catch (System.Exception e) { Note("EXCEPTION " + e); more = false; }
        if (!more) { EditorApplication.update -= Tick; Directory.CreateDirectory("SceneCaptures"); File.WriteAllText("SceneCaptures/blood_station_test.md", log.ToString()); Debug.Log("[Claude] blood station test finished"); return; }
        waitUntil = Time.realtimeSinceStartup + run.Current;
    }

    static void Note(string s) => log.Append("- ").Append(s).Append('\n');
    static void Check(string what, bool ok) => Note((ok ? "PASS " : "FAIL ") + what);

    static IEnumerator<float> Steps()
    {
        var c = ExamStationsController.Instance;
        if (!c) { Note("no controller"); yield break; }
        if (ExamSession.NeedsBlood)
            foreach (var pr in PatientRecordDatabase.AllPatients) { ExamSession.Begin(pr.Code); if (!ExamSession.NeedsBlood) break; }
        Note($"case {ExamSession.PatientCode}, needs blood {ExamSession.NeedsBlood} (a case without a blood test, the one that lost its station)");
        for (int t = 0; t < HistorySession.TopicCount; t++) HistorySession.Save(t);
        var p = typeof(HistoryTakingPanel).GetProperty("FolderClosed");
        p?.GetSetMethod(true)?.Invoke(null, new object[] { true });
        yield return 0.5f;
        Check("history done, exam phase", ExamStationsController.ExamPhase);
        Note("(arrows live under InstrumentArrows, switched on by the history folder; the test checks the arrow itself)");
        Check("blood arrow + sign shown before going to the table", c.arrowBlood && c.arrowBlood.activeSelf);

        var cam = Camera.main; var rig = cam ? cam.transform.root : null;
        if (!rig || !c.anchorBlood) { Note("no rig / blood anchor"); yield break; }
        Vector3 start = rig.position;
        Vector3 d = c.anchorBlood.position - cam.transform.position; d.y = 0;
        rig.position += d;                                  // the player walks up to the table
        yield return 1.0f;
        Check("blood canvas opens at the blood table", c.panelBlood && c.panelBlood.activeInHierarchy);
        var txt = c.txtBloodStatus ? c.txtBloodStatus.text.Replace("​", "") : "";
        if (!ExamSession.NeedsBlood) Check("canvas says this case needs no blood draw", txt.Contains("ไม่ต้องเจาะเลือด"));
        Check("red end-exam button still on the blood canvas", c.panelBlood && c.panelBlood.GetComponentInChildren<EndExamButton>(true));
        yield return 0.5f;
        if (!ExamSession.NeedsBlood) Check("arrow gone once the player has been to the table (no blood needed)", !c.arrowBlood.activeSelf);
        else Check("arrow stays until the blood is drawn", c.arrowBlood.activeSelf);
        Vector3 panelAtTable = c.panelBlood.transform.position;
        rig.position = start;
        yield return 1.0f;
        Check("canvas closes after walking away", !c.panelBlood.activeInHierarchy);

        // the blood canvas stays on the wall (never slides out over the instruments)
        var fv = c.panelBlood.GetComponent<FaceViewer>();
        Check("blood canvas does not turn / slide toward the player", !fv || !fv.enabled);
        Note($"blood canvas at the table {panelAtTable:F3}");

        // ---- BP in a case without BP
        foreach (var pr in PatientRecordDatabase.AllPatients) { ExamSession.Begin(pr.Code); if (!ExamSession.NeedsBP) break; }
        for (int t = 0; t < HistorySession.TopicCount; t++) HistorySession.Save(t);
        yield return 0.5f;
        Note($"case {ExamSession.PatientCode}, needs BP {ExamSession.NeedsBP}");
        Check("BP arrow + sign shown before going to the BP table", c.arrowBP && c.arrowBP.activeSelf);
        if (c.anchorBP)
        {
            d = c.anchorBP.position - cam.transform.position; d.y = 0;
            rig.position += d;
            yield return 1.0f;
            Check("BP canvas opens at the BP table", c.panelBP && c.panelBP.activeInHierarchy);
            var bt = c.txtBPStatus ? c.txtBPStatus.text.Replace("\u200B", "") : "";
            if (!ExamSession.NeedsBP) Check("BP canvas says this case needs no BP", bt.Contains("ไม่ต้องวัดความดัน"));
            Check("red end-exam button on the BP canvas", c.panelBP.GetComponentInChildren<EndExamButton>(true));
            Check("green save button on the BP canvas", c.panelBP.GetComponentInChildren<SaveExamButton>(true));
            yield return 0.5f;
            if (!ExamSession.NeedsBP) Check("BP arrow gone once the player has been there (no BP needed)", !c.arrowBP.activeSelf);
            rig.position = start;
            yield return 1.0f;
            Check("BP canvas closes after walking away", !c.panelBP.activeInHierarchy);
        }
    }
}
#endif
