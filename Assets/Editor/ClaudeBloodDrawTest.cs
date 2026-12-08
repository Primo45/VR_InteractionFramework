#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Play test (Scene 04 in Play mode): runs the whole blood draw with the new syringe, the way a player does it,
/// and writes SceneCaptures/blood_draw_test.md + pictures. The syringe is "held" with BloodTool.debugHeld and moved
/// by the test exactly where a hand would put it: its needle tip onto the target on the arm, then into the sharps bin.
/// </summary>
public static class ClaudeBloodDrawTest
{
    static IEnumerator<float> run; static float waitUntil; static StringBuilder log;

    [MenuItem("Tools/Claude Props/Blood draw test (Scene 04 playing)")]
    static void Start()
    {
        if (!Application.isPlaying) { Debug.LogError("[Claude] press Play in Scene 04 first"); return; }
        log = new StringBuilder("# Blood draw test (new syringe)\n\n");
        run = Steps(); waitUntil = 0;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (!Application.isPlaying || run == null) { EditorApplication.update -= Tick; return; }
        if (Time.realtimeSinceStartup < waitUntil) return;
        bool more;
        try { more = run.MoveNext(); }
        catch (System.Exception e) { Note("EXCEPTION " + e); more = false; }
        if (!more) { EditorApplication.update -= Tick; Save(); Debug.Log("[Claude] blood draw test finished"); return; }
        waitUntil = Time.realtimeSinceStartup + run.Current;
    }

    static void Note(string s) { log.Append("- ").Append(s).Append('\n'); }
    static void Check(string what, bool ok) => Note((ok ? "PASS " : "FAIL ") + what);
    static void G(ExamStationsController c, string when, string expect)
    {
        var g = c.GetComponent<BloodStepGuide>();
        if (!g) { Note("FAIL no red guide arrow component"); return; }
        bool ok = g.Showing && g.Step.Contains(expect);
        Note($"{(ok ? "PASS" : "FAIL")} red arrow {when}: \"{g.Step}\" (shown {g.Showing}, at {g.Target:F2}; expected \"{expect}\")");
    }
    static void Save() { Directory.CreateDirectory("SceneCaptures"); File.WriteAllText("SceneCaptures/blood_draw_test.md", log.ToString()); }

    static IEnumerator<float> Steps()
    {
        var c = ExamStationsController.Instance;
        if (!c) { Note("no ExamStationsController"); yield break; }
        var needle = Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(b => b.tool == "needle");
        if (!needle) { Note("no needle BloodTool"); yield break; }
        var fill = needle.GetComponent<SyringeFill>();
        Note($"needle object {needle.name}, has needle tip {needle.HasNeedleTip}, SyringeFill {(fill ? "yes" : "NO")}");
        Check("old butterfly / holder meshes are gone", !needle.GetComponentsInChildren<Transform>(true).Any(t => t.name.StartsWith("Butterfly") || t.name.StartsWith("Holder")));
        Vector3 home = needle.HomePosition;
        Note($"syringe waits in the stainless tray at {home:F3}");

        // a case that needs blood, and the history done (the test only)
        if (!ExamSession.NeedsBlood)
        {
            foreach (var p in PatientRecordDatabase.AllPatients)
            {
                ExamSession.Begin(p.Code);
                if (ExamSession.NeedsBlood) break;
            }
        }
        Note($"case {ExamSession.PatientCode}, needs blood {ExamSession.NeedsBlood}");
        if (!ExamSession.NeedsBlood) yield break;
        for (int t = 0; t < HistorySession.TopicCount; t++) HistorySession.Save(t);
        typeof(HistoryTakingPanel).GetProperty("FolderClosed")?.GetSetMethod(true)?.Invoke(null, new object[] { true });
        { var cam0 = Camera.main; if (cam0 && c.anchorBlood) { var d0 = c.anchorBlood.position - cam0.transform.position; d0.y = 0; cam0.transform.root.position += d0; } }
        yield return 1f;
        G(c, "at the blood table, nothing done yet", "gloves");
        { var gl = Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(b => b.tool == "gloves"); if (gl) gl.debugHeld = true; }
        yield return 0.8f;
        { var gl = Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(b => b.tool == "gloves"); if (gl) gl.debugHeld = false; }
        Check("gloves go on when picked up", ExamSession.Gloves);
        yield return 0.3f;
        G(c, "gloves on, patient not at the bed", "bed");

        // patient to the bed
        c.btnGoBed.onClick.Invoke();
        float until = Time.time + 25f;
        while (!c.AtBedPublic && Time.time < until) yield return 0.25f;
        yield return 4f;                                       // arm straight, sleeve rolled up
        Check("patient sits at the bed with the arm out", c.AtBedPublic && c.HasPatientArm);

        c.UseTool("gloves"); yield return 0.3f;
        G(c, "patient at the bed", "tourniquet");
        c.UseTool("tourniquet"); yield return 0.3f;
        G(c, "tourniquet on", "cotton");
        c.UseTool("alcohol"); yield return 0.3f;
        Check("gloves, tourniquet, alcohol done", ExamSession.Gloves && ExamSession.Tourniquet && ExamSession.Alcohol);

        // pick the syringe up: no blood yet
        G(c, "skin cleaned", "syringe");
        needle.debugHeld = true; yield return 0.3f;
        G(c, "syringe in the hand", "target on the arm");
        Check("syringe is empty before the draw", fill == null || fill.Fill < 0.01f);

        // bring the needle tip to the target on the skin (a hand moves in small steps)
        Vector3 site = c.SitePoint();
        Vector3 start = needle.Tip();
        for (int i = 1; i <= 20; i++)
        {
            Vector3 want = Vector3.Lerp(start, site, i / 20f);
            needle.transform.position += want - needle.Tip();
            yield return 0.05f;
            if (ExamSession.Drawn || !needle.debugHeld) break;
        }
        Note($"needle tip {Vector3.Distance(needle.Tip(), site) * 100f:F1} cm from the target when it touched");
        // the controller now holds the needle in the arm (PlaceAt drops it from the hand)
        yield return 1.1f;
        Check("blood is coming into the syringe during the draw", fill != null && fill.Fill > 0.2f && fill.Fill < 1f);
        Note($"fill during the draw {(fill ? fill.Fill : 0):F2}");
        Shot(c, needle, "SceneCaptures/blood_draw_during.png");
        until = Time.time + 6f;
        while (!ExamSession.Drawn && Time.time < until) yield return 0.2f;
        yield return 0.3f;
        Check("blood drawn", ExamSession.Drawn);
        Check("syringe is full of blood", fill != null && fill.Fill > 0.99f);
        Check("blood column visible", fill != null && fill.blood && fill.blood.gameObject.activeInHierarchy);
        Check("needle tip is in the vein (under the skin at the target)", Vector3.Distance(needle.Tip(), site) < 0.012f);
        Note($"needle tip {Vector3.Distance(needle.Tip(), site) * 100f:F1} cm from the target after the draw");
        Check("blood tube is out, ready to pick up", c.tubeVisual && c.tubeVisual.activeInHierarchy);
        var status = (c.txtBloodStatus ? c.txtBloodStatus.text : "").Replace("\u200B", "");
        Check("status says the draw is done", status.Contains("เจาะเลือดเสร็จแล้ว"));
        Shot(c, needle, "SceneCaptures/blood_draw_done.png");

        G(c, "blood drawn", "out of the arm");
        // take the syringe out of the arm
        needle.debugHeld = true; yield return 0.4f;
        G(c, "syringe pulled out, in the hand", "sharps");
        Check("needle out of the arm when the syringe is picked up", ExamSession.NeedleOut);
        // move it away and let go somewhere: it goes back into the stainless tray (not left floating at the arm)
        needle.transform.position += Vector3.up * 0.25f;
        yield return 0.2f;
        needle.debugHeld = false; yield return 1.2f;
        Check("used syringe let go anywhere goes back into its tray", Vector3.Distance(needle.transform.position, home) < 0.02f);
        Check("blood still in the used syringe", fill != null && fill.Fill > 0.99f);
        G(c, "used syringe back in its tray", "dry cotton");

        // pick it up again and put it into the sharps container
        needle.debugHeld = true; yield return 0.3f;
        if (c.sharpsPoint)
        {
            Vector3 s0 = needle.Tip(), s1 = c.sharpsPoint.position;
            for (int i = 1; i <= 20 && needle.gameObject.activeInHierarchy; i++)
            {
                needle.transform.position += Vector3.Lerp(s0, s1, i / 20f) - needle.Tip();
                yield return 0.05f;
            }
        }
        yield return 0.4f;
        Check("syringe thrown into the sharps container", ExamSession.Disposed);
        Check("syringe gone from the hand/table after disposal", !needle.gameObject.activeInHierarchy);
        Note("errors recorded in this run: " + (ExamSession.Errors.Count == 0 ? "none" : string.Join(" | ", ExamSession.Errors)));
    }

    static void Shot(ExamStationsController c, BloodTool needle, string file)
    {
        Vector3 at = c.SitePoint();
        var go = new GameObject("tmpcam"); var cam = go.AddComponent<Camera>();
        cam.transform.position = at + new Vector3(0.25f, 0.28f, -0.25f); cam.transform.LookAt(at);
        cam.fieldOfView = 40; cam.nearClipPlane = 0.01f;
        var rt = new RenderTexture(1280, 800, 24); cam.targetTexture = rt; cam.Render();
        RenderTexture.active = rt; var tex = new Texture2D(1280, 800, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 800), 0, 0); tex.Apply(); RenderTexture.active = null;
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllBytes(file, tex.EncodeToPNG());
        cam.targetTexture = null; Object.Destroy(rt); Object.Destroy(go); Object.Destroy(tex);
    }
}
#endif
