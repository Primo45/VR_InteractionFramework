// Play-mode visual check of the blood draw on a long-sleeved patient (DL03) and of the instrument tables as the player
// sees them (the rig is moved to each viewpoint so the labels turn to that eye).
// Menu: Tools > Claude Look > Exam: visual check (sleeve, wipe, laser, tables)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

public static class ClaudeVisualTest
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    const string Code = "DL03";
    static readonly StringBuilder log = new StringBuilder();
    static readonly Queue<(string what, Action act, float wait)> q = new Queue<(string, Action, float)>();
    static double next; static bool queued;
    static string OutDir => System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    [MenuItem("Tools/Claude Look/Exam: visual check (sleeve, wipe, laser, tables)")]
    public static void Run()
    {
        if (EditorApplication.isPlaying) return;
        EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);
        log.Clear(); log.AppendLine("# Visual check\n"); q.Clear(); queued = false;
        SessionState.SetBool("ClaudeVisualTest", true);
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        next = EditorApplication.timeSinceStartup + 5;
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    static void Resume()
    {
        if (SessionState.GetBool("ClaudeVisualTest", false)) { EditorApplication.update -= Tick; EditorApplication.update += Tick; next = EditorApplication.timeSinceStartup + 5; }
    }

    static void Tick()
    {
        if (!EditorApplication.isPlaying || EditorApplication.timeSinceStartup < next) return;
        try
        {
            if (!queued) { Build(); queued = true; }
            if (q.Count == 0) { Finish(); return; }
            var e = q.Dequeue();
            try { e.act(); } catch (Exception x) { log.AppendLine($"!! {e.what}: {x.Message}"); }
            next = EditorApplication.timeSinceStartup + e.wait;
        }
        catch (Exception e) { log.AppendLine("EXCEPTION " + e); Finish(); }
    }

    static void Build()
    {
        var c = ExamStationsController.Instance;
        var sp = c.spawner;
        var rig = GameObject.Find("XR Rig Advanced").transform;
        var eyeT = rig.GetComponentsInChildren<Transform>(true).First(t => t.name == "CenterEyeAnchor");
        float floorY = sp.transform.position.y;
        void Q(string w, Action a, float t) => q.Enqueue((w, a, t));
        BloodTool Tool(string n, Func<BloodTool, bool> ok = null) => Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(b => b.tool == n && (ok == null || ok(b)));
        void EyeAt(Vector3 eye, Vector3 look)
        {
            var f = look - eye; f.y = 0;
            if (f.sqrMagnitude > 1e-4f) { var ef = eyeT.forward; ef.y = 0; rig.RotateAround(eyeT.position, Vector3.up, Vector3.SignedAngle(ef, f, Vector3.up)); }
            rig.position += eye - eyeT.position;
        }
        void Shot(string file, Vector3 eye, Vector3 at, float fov = 60f) { ClaudeSceneCapture.Capture(System.IO.Path.Combine(OutDir, file), eye, Quaternion.LookRotation(at - eye), fov, rig.gameObject); log.AppendLine($"- shot {file}"); }
        BloodTool cotton = null, needle = null;

        Q("patient", () =>
        {
            var rec = PatientRecordDatabase.FindByCode(Code);
            PatientRecordDatabase.SelectPatient(rec);
            sp.Show(rec);
            ExamSession.Begin(Code);
            HistorySession.Begin(Code);
            for (int t = 0; t < HistorySession.TopicCount; t++) { HistorySession.Ask(t, 0); HistorySession.Save(t); }
            typeof(HistoryTakingPanel).GetProperty("FolderClosed").SetValue(null, true);
            var hp = Object.FindFirstObjectByType<HistoryTakingPanel>(); if (hp) hp.gameObject.SetActive(false);
            var body = sp.Current.GetComponent<PatientBodyInfo>();
            log.AppendLine($"- patient {Code}: long sleeve {(body ? body.hasLongSleeve : false)}, forearm r {(body ? body.forearmRadius : 0):F3}, head top {(body ? body.headTopAboveHeadBone : 0):F3}");
        }, 1.0f);
        Q("chair shot", () => { var s = sp.seatPoint.position; Shot("vis_1_chair_sleeve_down.png", s + sp.seatPoint.forward * 1.2f + Vector3.up * 0.5f, s + Vector3.up * 0.25f); }, 0.2f);
        Q("to bed", () => c.btnGoBed.onClick.Invoke(), 13f);
        Q("rolled", () =>
        {
            var body = sp.Current.GetComponent<PatientBodyInfo>();
            Vector3 site = c.Site(out var n, out var u); var w = Vector3.Cross(n, u);
            log.AppendLine($"- at the bed: sleeve rolled {(body ? body.Roll : -1):F2}, target circle {(c.aimReticle ? c.aimReticle.activeSelf : false)}");
            EyeAt(site + n * 0.5f - u * 0.15f + w * 0.35f, site);
        }, 0.3f);
        Q("rolled shot", () => { Vector3 site = c.Site(out var n, out var u); var w = Vector3.Cross(n, u); Shot("vis_2_bed_sleeve_rolled.png", site + n * 0.45f - u * 0.2f + w * 0.3f, site, 55f); }, 0.2f);
        Q("gloves", () => { var g = Tool("gloves"); g.debugHeld = true; }, 0.6f);
        Q("gloves shot", () => log.AppendLine($"- gloves on {HandTouch.GlovesOn}, gloved meshes {HandTouch.GlovedRenderers}"), 0.1f);
        Q("tourniquet", () => { var t = Tool("tourniquet"); t.debugHeld = true; t.transform.position += c.TourniquetPoint() - t.Tip(); }, 0.6f);
        Q("cotton", () => { cotton = Tool("cotton", b => b.gameObject.activeInHierarchy && b.cotton == BloodTool.Cotton.Dry); cotton.debugHeld = true; cotton.transform.position += c.alcoholBottleTop.position - cotton.Tip(); }, 0.4f);
        Q("wipe", () => c.StartCoroutine(Wipe(c, cotton)), 1.3f);
        Q("wipe shot", () => { Vector3 site = c.Site(out var n, out var u); var w = Vector3.Cross(n, u); Shot("vis_3_wipe_guide.png", site + n * 0.35f - u * 0.15f + w * 0.2f, site, 50f); }, 3.5f);
        Q("wipe done", () => log.AppendLine($"- wipe {ExamSession.WipeProgress:F2} alcohol {ExamSession.Alcohol}, deepest {deepest * 100f:F1} cm into the arm"), 0.1f);
        Q("swab to bin", () => { cotton.transform.position += c.wastePoint.position - cotton.Tip(); }, 0.4f);
        Q("needle", () =>
        {
            needle = Tool("needle"); needle.debugHeld = true;
            Vector3 site = c.Site(out var n, out var u);
            needle.transform.position += (site + n * 0.25f + u * 0.05f) - needle.Tip();
            needle.transform.rotation = Quaternion.LookRotation((site - needle.Tip()).normalized, u);
        }, 0.4f);
        Q("laser shot", () =>
        {
            log.AppendLine($"- laser on the target {c.NeedleAimed}, laser shown {(c.needleLaser ? c.needleLaser.enabled : false)}");
            Vector3 site = c.Site(out var n, out var u); var w = Vector3.Cross(n, u);
            Shot("vis_4_laser.png", site + n * 0.3f - u * 0.3f + w * 0.35f, site + n * 0.1f, 55f);
        }, 0.1f);
        Q("let go", () => { needle.debugHeld = false; }, 3.0f);
        Q("needle in", () => { log.AppendLine($"- drawn {ExamSession.Drawn}"); Vector3 site = c.Site(out var n, out var u); var w = Vector3.Cross(n, u); Shot("vis_5_needle_in.png", site + n * 0.3f - u * 0.15f + w * 0.25f, site, 50f); }, 0.2f);
        // tables as the player sees them
        Q("blood table eye", () => { var tt = GameObject.Find("Table_Top"); var b = tt.GetComponent<Renderer>().bounds; EyeAt(new Vector3(b.min.x - 0.55f, floorY + 1.6f, b.center.z + 0.15f), new Vector3(b.center.x, b.max.y, b.center.z + 0.15f)); }, 0.4f);
        Q("blood table shot", () => { Shot("vis_6_blood_table_runtime.png", eyeT.position, eyeT.position + eyeT.forward * 0.5f + Vector3.down * 0.55f, 65f); }, 0.2f);
        Q("bp table eye", () => { var m = GameObject.Find("BP_Body"); var at = m.transform.position; EyeAt(new Vector3(at.x + 0.1f, floorY + 1.6f, at.z + 0.95f), at); }, 0.4f);
        Q("bp table shot", () => { var m = GameObject.Find("BP_Body"); Shot("vis_7_bp_table_runtime.png", eyeT.position, m.transform.position + Vector3.forward * 0.2f, 60f); }, 0.2f);
        Q("toolbar shot", () => { var t = c.toolbar ? c.toolbar.transform : null; log.AppendLine($"- toolbar showing {(c.toolbar ? c.toolbar.Showing : false)}"); if (t) Shot("vis_8_toolbar.png", eyeT.position, t.position, 70f); }, 0.2f);
    }

    static float deepest;

    static System.Collections.IEnumerator Wipe(ExamStationsController c, BloodTool cotton)
    {
        float t = 0; deepest = 0f;
        var an = c.spawner.Anim; var low = an.GetBoneTransform(HumanBodyBones.RightLowerArm); var hand = an.GetBoneTransform(HumanBodyBones.RightHand);
        var body = c.spawner.Current.GetComponent<PatientBodyInfo>(); float R = body ? body.forearmRadius : 0.042f;
        while (t < 5f && !ExamSession.Alcohol)
        {
            t += Time.deltaTime;
            Vector3 site = c.Site(out var n, out var u); Vector3 w = Vector3.Cross(n, u);
            float a = t * Mathf.PI * 2f / 1.1f, r = 0.006f + 0.024f * Mathf.Clamp01(t / 3f);
            cotton.transform.position += (site + (u * Mathf.Cos(a) + w * Mathf.Sin(a)) * r - n * 0.02f) - cotton.Tip();
            yield return null;
            Vector3 p = cotton.Tip(), ab = hand.position - low.position;
            float k = Mathf.Clamp01(Vector3.Dot(p - low.position, ab) / ab.sqrMagnitude);
            deepest = Mathf.Max(deepest, R - (p - (low.position + ab * k)).magnitude);
        }
    }

    static void Finish()
    {
        EditorApplication.update -= Tick;
        SessionState.SetBool("ClaudeVisualTest", false);
        File.WriteAllText(System.IO.Path.Combine(OutDir, "visual_test.md"), log.ToString());
        Debug.Log("[VisualTest]\n" + log);
        EditorApplication.ExitPlaymode();
    }
}
