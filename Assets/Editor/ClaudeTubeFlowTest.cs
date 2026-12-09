#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Play test (Scene 04 in Play mode): the end of the blood draw, the way a player does it — the circle on the arm
/// where the dry cotton goes, the cotton press, the blood going into the sample tube, the red arrow on the used
/// cotton, then on the tube, the tube into the analyzer and the test run.
/// Writes SceneCaptures/tube_flow_test.md + pictures.
/// Menu: Tools > Claude Props > Blood tube flow test (Scene 04 playing)
/// </summary>
public static class ClaudeTubeFlowTest
{
    static IEnumerator<float> run; static float waitUntil; static StringBuilder log;

    [MenuItem("Tools/Claude Props/Blood tube flow test (Scene 04 playing)")]
    public static void Start()
    {
        if (!Application.isPlaying) { Debug.LogError("[Claude] press Play in Scene 04 first"); return; }
        log = new StringBuilder("# Blood tube flow test\n\n");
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
        if (!more) { EditorApplication.update -= Tick; Save(); Debug.Log("[Claude] tube flow test finished"); return; }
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
    static void Save() { Directory.CreateDirectory("SceneCaptures"); File.WriteAllText("SceneCaptures/tube_flow_test.md", log.ToString()); }
    static BloodTool[] All() => Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None);

    static IEnumerator<float> Steps()
    {
        var c = ExamStationsController.Instance;
        if (!c) { Note("no ExamStationsController"); yield break; }
        var needle = All().FirstOrDefault(b => b.tool == "needle");
        var tube = c.tubeVisual ? c.tubeVisual.GetComponent<BloodTool>() : null;
        var tubeFill = c.tubeVisual ? c.tubeVisual.GetComponent<TubeBloodFill>() : null;
        Note($"needle {(needle ? needle.name : "NONE")}, tube {(tube ? tube.name : "NONE")}, TubeBloodFill {(tubeFill ? "yes" : "NO")}");
        var tubeBlood = c.tubeVisual ? c.tubeVisual.transform.Find("TubeBlood") : null;
        Check("blood tube is see-through with a blood column inside", tubeBlood != null);
        if (!needle) yield break;

        if (!ExamSession.NeedsBlood)
            foreach (var p in PatientRecordDatabase.AllPatients) { ExamSession.Begin(p.Code); if (ExamSession.NeedsBlood) break; }
        Note($"case {ExamSession.PatientCode}, needs blood {ExamSession.NeedsBlood}, test {ExamSession.Vitals?.BloodTest}");
        if (!ExamSession.NeedsBlood) yield break;
        for (int t = 0; t < HistorySession.TopicCount; t++) HistorySession.Save(t);
        typeof(HistoryTakingPanel).GetProperty("FolderClosed")?.GetSetMethod(true)?.Invoke(null, new object[] { true });
        { var cam0 = Camera.main; if (cam0 && c.anchorBlood) { var d0 = c.anchorBlood.position - cam0.transform.position; d0.y = 0; cam0.transform.root.position += d0; } }
        yield return 1f;
        c.UseTool("gloves"); yield return 0.3f;
        c.btnGoBed.onClick.Invoke();
        float until = Time.time + 25f;
        while (!c.AtBedPublic && Time.time < until) yield return 0.25f;
        yield return 4f;
        Check("patient sits at the bed with the arm out", c.AtBedPublic && c.HasPatientArm);
        c.UseTool("tourniquet"); yield return 0.3f;
        c.UseTool("alcohol"); yield return 0.3f;

        // the draw with the syringe
        needle.debugHeld = true; yield return 0.3f;
        Vector3 site = c.SitePoint(), start = needle.Tip();
        for (int i = 1; i <= 20; i++)
        {
            needle.transform.position += Vector3.Lerp(start, site, i / 20f) - needle.Tip();
            yield return 0.05f;
            if (ExamSession.Drawn || !needle.debugHeld) break;
        }
        until = Time.time + 6f;
        while (!ExamSession.Drawn && Time.time < until) yield return 0.2f;
        yield return 0.3f;
        Check("blood drawn", ExamSession.Drawn);
        Note($"tube at {(c.tubeVisual ? c.tubeVisual.transform.position.ToString("F3") : "-")}, TubeAtSet {(c.tubeAtSet ? c.tubeAtSet.position.ToString("F3") : "NULL")}, parent {(c.tubeVisual && c.tubeVisual.transform.parent ? c.tubeVisual.transform.parent.name : "-")}, kinematic {(c.tubeVisual && c.tubeVisual.GetComponent<Rigidbody>() ? c.tubeVisual.GetComponent<Rigidbody>().isKinematic.ToString() : "-")}");
        Check("blood tube stands in the tube rack after the draw", c.tubeVisual && c.tubeAtSet && Vector3.Distance(c.tubeVisual.transform.position, c.tubeAtSet.position) < 0.03f);
        Check("blood tube comes out empty after the draw", c.tubeVisual && c.tubeVisual.activeInHierarchy && tubeFill && tubeFill.Fill < 0.01f);
        Check("tube cannot go into the analyzer while empty", !c.TubeFilled);
        Check("no circle on the arm while the needle is in", !(c.aimReticle && c.aimReticle.activeInHierarchy));

        // needle out, syringe let go -> back in its tray
        needle.debugHeld = true; yield return 0.4f;
        Check("needle out", ExamSession.NeedleOut);
        needle.transform.position += Vector3.up * 0.25f; yield return 0.2f;
        needle.debugHeld = false; yield return 1.2f;

        // the dry-cotton press: a circle on the arm shows where
        yield return 0.3f;
        Check("circle on the arm where the dry cotton goes", c.aimReticle && c.aimReticle.activeInHierarchy);
        if (c.aimReticle) Note($"circle at {c.aimReticle.transform.position:F3}, {Vector3.Distance(c.aimReticle.transform.position, site) * 100f:F1} cm from the puncture site, colour {(c.aimReticleImage ? c.aimReticleImage.color.ToString("F2") : "-")}");
        G(c, "needle out, nothing in the hand", "dry cotton");
        var cotton = All().Where(b => b.tool == "cotton" && b.gameObject.activeInHierarchy && !b.Used && b.cotton == BloodTool.Cotton.Dry).OrderBy(b => b.name).FirstOrDefault();
        Check("a dry cotton ball is there", cotton);
        if (!cotton) yield break;
        cotton.debugHeld = true; yield return 0.3f;
        G(c, "dry cotton in the hand", "press dry cotton");
        Shot(site, new Vector3(0.22f, 0.25f, -0.22f), "SceneCaptures/tube_flow_1_press_circle.png");
        Vector3 c0 = cotton.Tip();
        for (int i = 1; i <= 20 && !ExamSession.Released; i++)
        {
            cotton.transform.position += Vector3.Lerp(c0, site, i / 20f) - cotton.Tip();
            yield return 0.05f;
            if (i == 18 && c.aimReticleImage) Note($"circle colour with the cotton on the spot {c.aimReticleImage.color:F2}");
        }
        Check("site pressed with dry cotton", ExamSession.Released);
        yield return 0.2f;
        Check("circle gone after the press", !(c.aimReticle && c.aimReticle.activeInHierarchy));
        Check("cotton is now a used (bloody) cotton", cotton.cotton == BloodTool.Cotton.UsedPress);
        yield return 0.6f;
        Note($"tube fill 0.8 s after the press: {(tubeFill ? tubeFill.Fill : -1):F2}");
        Check("blood is going into the tube", tubeFill && tubeFill.Fill > 0.05f);
        until = Time.time + 3f;
        while (!c.TubeFilled && Time.time < until) yield return 0.2f;
        Note($"tube at {(c.tubeVisual ? c.tubeVisual.transform.position.ToString("F3") : "-")} after the press");
        Check("tube full of blood", c.TubeFilled && tubeFill && tubeFill.Fill > 0.99f);
        Check("blood column visible in the tube", tubeBlood && tubeBlood.gameObject.activeInHierarchy);
        if (c.tubeVisual) Shot(c.tubeVisual.transform.position, new Vector3(0.12f, 0.08f, -0.12f), "SceneCaptures/tube_flow_2_tube_full.png");

        // the used cotton: arrow to the bin while held, on the cotton when it lies on the arm
        G(c, "used cotton still in the hand", "infectious-waste bin");
        cotton.debugHeld = false; yield return 1.2f;
        G(c, "used cotton let go (lies at the arm)", "used cotton");
        c.UseTool("waste_cotton"); cotton.Gone(); yield return 0.3f;
        Check("used cotton in the infectious-waste bin", ExamSession.CottonBinned);

        // syringe into the sharps container
        G(c, "cotton binned", "syringe");
        c.UseTool("dispose"); needle.Gone(); yield return 0.3f;
        Check("syringe in the sharps container", ExamSession.Disposed);

        // label, then the tube
        G(c, "syringe disposed", "label");
        if (c.btnLabels != null && c.btnLabels.Length > 1 && c.btnLabels[1]) c.btnLabels[1].onClick.Invoke();
        yield return 0.3f;
        Check("tube labelled", ExamSession.Labeled);
        Note($"tube at {(c.tubeVisual ? c.tubeVisual.transform.position.ToString("F3") : "-")} when labelled");
        Check("blood tube still in the tube rack, ready to pick up", c.tubeVisual && c.tubeAtSet && Vector3.Distance(c.tubeVisual.transform.position, c.tubeAtSet.position) < 0.03f);
        G(c, "tube labelled", "blood tube");
        if (!tube) yield break;
        tube.debugHeld = true; yield return 0.3f;
        G(c, "tube in the hand", "analyzer");
        if (c.tubeAtAnalyzer)
        {
            Vector3 t0 = tube.Tip(), t1 = c.tubeAtAnalyzer.position;
            for (int i = 1; i <= 20 && !ExamSession.TubeLoaded; i++) { tube.transform.position += Vector3.Lerp(t0, t1, i / 20f) - tube.Tip(); yield return 0.05f; }
        }
        tube.debugHeld = false; yield return 0.4f;
        Check("tube in the analyzer", ExamSession.TubeLoaded);
        Check("blood still visible in the tube in the analyzer", tubeBlood && tubeBlood.gameObject.activeInHierarchy && tubeFill.Fill > 0.99f);
        if (c.tubeAtAnalyzer) Shot(c.tubeAtAnalyzer.position, new Vector3(0.15f, 0.12f, -0.18f), "SceneCaptures/tube_flow_3_analyzer.png");

        // the test (the right one for this patient) and the run
        var test = ExamSession.Vitals?.BloodTest;
        var b = test == "lipid" ? c.btnTestLipid : c.btnTestGlucose;
        if (b) b.onClick.Invoke();
        yield return 0.3f;
        G(c, "test chosen", "run the analyzer");
        if (c.btnRunTest) c.btnRunTest.onClick.Invoke();
        until = Time.time + 8f;
        while (!ExamSession.ResultReady && Time.time < until) yield return 0.3f;
        Check("analyzer gives the blood result", ExamSession.ResultReady);
        G(c, "result ready", "save the blood result");
        Note("errors recorded in this run: " + (ExamSession.Errors.Count == 0 ? "none" : string.Join(" | ", ExamSession.Errors)));
    }

    static void Shot(Vector3 at, Vector3 off, string file)
    {
        var go = new GameObject("tmpcam"); var cam = go.AddComponent<Camera>();
        cam.transform.position = at + off; cam.transform.LookAt(at);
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
