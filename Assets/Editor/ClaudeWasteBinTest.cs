#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Play test (Scene 04 in Play mode): the infectious-waste bin. Walks the player up to it (lid opens) and away (lid
/// closes), lets go of cotton above it (goes in, counted), lets go of the syringe above it (refused), and takes pictures.
/// Writes SceneCaptures/waste_bin_test.md.
/// </summary>
public static class ClaudeWasteBinTest
{
    static IEnumerator<float> run; static float waitUntil; static StringBuilder log;

    [MenuItem("Tools/Claude Props/Waste bin test (Scene 04 playing)")]
    static void Start()
    {
        if (!Application.isPlaying) { Debug.LogError("[Claude] press Play in Scene 04 first"); return; }
        log = new StringBuilder("# Waste bin test\n\n");
        run = Steps(); waitUntil = 0;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (!Application.isPlaying || run == null) { EditorApplication.update -= Tick; return; }
        if (Time.realtimeSinceStartup < waitUntil) return;
        bool more;
        try { more = run.MoveNext(); } catch (System.Exception e) { Note("EXCEPTION " + e); more = false; }
        if (!more) { EditorApplication.update -= Tick; Directory.CreateDirectory("SceneCaptures"); File.WriteAllText("SceneCaptures/waste_bin_test.md", log.ToString()); Debug.Log("[Claude] waste bin test finished"); return; }
        waitUntil = Time.realtimeSinceStartup + run.Current;
    }

    static void Note(string s) => log.Append("- ").Append(s).Append('\n');
    static void Check(string what, bool ok) => Note((ok ? "PASS " : "FAIL ") + what);

    static float LidTop(InfectiousWasteBin b) { var l = b.transform.Find("WasteBin_Lid"); var r = l ? l.GetComponent<Renderer>() : null; return r ? r.bounds.max.y : 0; }

    static IEnumerator<float> Steps()
    {
        var c = ExamStationsController.Instance;
        var bin = InfectiousWasteBin.Instance;
        if (!c || !bin) { Note($"controller {(bool)c}, waste bin {(bool)bin}"); yield break; }
        for (int t = 0; t < HistorySession.TopicCount; t++) HistorySession.Save(t);
        typeof(HistoryTakingPanel).GetProperty("FolderClosed")?.GetSetMethod(true)?.Invoke(null, new object[] { true });
        Check("the exam's waste point is at the bin's opening", c.wastePoint && Vector3.Distance(c.wastePoint.position, bin.Opening) < 0.01f);

        var cam = Camera.main; var rig = cam.transform.root;
        Vector3 start = rig.position;
        float closed = LidTop(bin);
        Note($"lid top while the player is away: y {closed:F3}, open {bin.IsOpen}");

        // walk up to the front of the bin (the circled spot)
        var body = bin.transform.Find("WasteBin_Body").GetComponent<Renderer>().bounds;
        var lid = bin.transform.Find("WasteBin_Lid"); var hinge = bin.transform.Find("WasteBin_LidHinge");
        var front = lid.position - hinge.position; front.y = 0; front.Normalize();
        Vector3 stand = body.center + front * 0.6f;
        var d = stand - cam.transform.position; d.y = 0; rig.position += d;
        yield return 1.2f;
        float open = LidTop(bin);
        Check("lid opens when the player stands in front of the bin", bin.IsOpen && open > closed + 0.12f);
        Note($"lid top when open: y {open:F3}");
        Shot(cam.transform.position + Vector3.down * 0.15f, body.center + Vector3.up * 0.2f, "SceneCaptures/waste_bin_open.png");

        // a used alcohol cotton, let go above the opening
        var balls = Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(b => b.tool == "cotton" && b.gameObject.activeInHierarchy && !b.Used).OrderBy(b => b.name).ToList();
        if (balls.Count >= 2)
        {
            var a = balls[0];
            a.cotton = BloodTool.Cotton.UsedWipe;
            a.debugHeld = true; yield return 0.2f;
            a.transform.position += (bin.Opening + Vector3.up * 0.12f) - a.Tip();
            yield return 0.2f;
            a.debugHeld = false; yield return 0.5f;
            Check("used alcohol cotton let go above the bin goes in (gone)", !a.gameObject.activeInHierarchy);
            Check("…and counts as binned by the exam", ExamSession.SwabBinned);

            var b2 = balls[1];
            b2.debugHeld = true; yield return 0.2f;
            b2.transform.position += (bin.Opening + Vector3.up * 0.2f) - b2.Tip();
            yield return 0.2f;
            b2.debugHeld = false; yield return 0.5f;
            Check("a clean cotton ball thrown in disappears too", !b2.gameObject.activeInHierarchy);
        }
        else Note("not enough cotton balls to test");

        // the syringe is refused
        var needle = Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(b => b.tool == "needle");
        if (needle)
        {
            needle.debugHeld = true; yield return 0.2f;
            needle.transform.position += (bin.Opening + Vector3.up * 0.12f) - needle.Tip();
            yield return 0.2f;
            needle.debugHeld = false; yield return 1.2f;
            Check("the syringe is NOT taken by the infectious-waste bin", needle.gameObject.activeInHierarchy);
            Check("…the panel says needles go into the sharps container", (c.txtBloodStatus ? c.txtBloodStatus.text : "").Contains("ถังของมีคม"));
            Check("…the syringe went back to its tray", Vector3.Distance(needle.transform.position, needle.HomePosition) < 0.02f);
        }

        // walk away: the lid closes
        rig.position = start;
        yield return 1.5f;
        Check("lid closes when the player walks away", !bin.IsOpen && LidTop(bin) < closed + 0.01f);
        Note("errors recorded: " + (ExamSession.Errors.Count == 0 ? "none" : string.Join(" | ", ExamSession.Errors)));
    }

    static void Shot(Vector3 eye, Vector3 at, string file)
    {
        var go = new GameObject("tmpcam"); var cam = go.AddComponent<Camera>();
        cam.transform.position = eye; cam.transform.LookAt(at); cam.fieldOfView = 60; cam.nearClipPlane = 0.02f;
        var rt = new RenderTexture(1280, 900, 24); cam.targetTexture = rt; cam.Render();
        RenderTexture.active = rt; var tex = new Texture2D(1280, 900, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 900), 0, 0); tex.Apply(); RenderTexture.active = null;
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllBytes(file, tex.EncodeToPNG());
        cam.targetTexture = null; Object.Destroy(rt); Object.Destroy(go); Object.Destroy(tex);
    }
}
#endif
