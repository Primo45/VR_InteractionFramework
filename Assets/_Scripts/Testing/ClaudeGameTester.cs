// Editor-only automated play test for the whole game (started from Tools > Claude > Test: ...).
// For every scene in Build Settings it loads the scene, watches errors for a few seconds,
// checks the player stands inside the room, presses every UI button once (on a fresh load)
// and records where it leads. Scene 05 is also tested by picking each ball colour.
// Results go to SceneCaptures/test_report.md and SceneCaptures/test/*.png.
#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ClaudeGameTester : MonoBehaviour
{
    const string Flag = "ClaudeGameTest.Run";
    readonly List<string> logBuffer = new List<string>();
    readonly StringBuilder report = new StringBuilder();
    string dir;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (!UnityEditor.EditorPrefs.GetBool(Flag, false)) return;
        UnityEditor.EditorPrefs.SetBool(Flag, false);
        var go = new GameObject("__ClaudeGameTester");
        DontDestroyOnLoad(go);
        go.AddComponent<ClaudeGameTester>();
    }

    void OnEnable() { Application.logMessageReceived += OnLog; }
    void OnDisable() { Application.logMessageReceived -= OnLog; }

    void OnLog(string msg, string stack, LogType type)
    {
        if (type == LogType.Log) { if (msg.Contains("out of bounds")) logBuffer.Add("FALL: " + msg); return; }
        if (type == LogType.Warning) { logBuffer.Add("WARN: " + First(msg)); return; }
        logBuffer.Add($"{type.ToString().ToUpper()}: {First(msg)} @ {First(stack)}");
        if (type == LogType.Exception && stack.Contains("ClaudeGameTester")) { report.AppendLine("\n**TESTER CRASH**: " + msg + "\n" + stack); Flush(); }
    }

    static string First(string s) => string.IsNullOrEmpty(s) ? "" : s.Split('\n')[0].Trim();

    List<string> TakeLogs()
    {
        var l = logBuffer.ToList(); logBuffer.Clear();
        return l.GroupBy(x => x).Select(g => g.Count() > 1 ? $"{g.Key}  (x{g.Count()})" : g.Key).ToList();
    }

    IEnumerator Start()
    {
        dir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "test");
        Directory.CreateDirectory(dir);
        foreach (var f in Directory.GetFiles(dir)) File.Delete(f);
        report.AppendLine("# Game test report  " + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
        var scenes = Enumerable.Range(0, SceneManager.sceneCountInBuildSettings)
            .Select(i => Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i))).ToList();
        var only = UnityEditor.EditorPrefs.GetString("ClaudeGameTest.Only", "");
        UnityEditor.EditorPrefs.SetString("ClaudeGameTest.Only", "");
        if (only.Length > 0) scenes = scenes.Where(n => only.Split(',').Any(o => n.Contains(o))).ToList();

        foreach (var sc in scenes)
        {
            report.AppendLine($"\n## {sc}");
            TakeLogs();
            yield return Load(sc);
            yield return new WaitForSeconds(1f);
            var p1 = PlayerPos();
            yield return new WaitForSeconds(5f);
            var p2 = PlayerPos();
            report.AppendLine($"- player start {Fmt(p1)} after 6 s {Fmt(p2)}  {RoomCheck()}");
            report.AppendLine($"- {Counts()}");
            report.AppendLine($"- render: {UnityEditor.UnityStats.triangles / 1000}k tris, {UnityEditor.UnityStats.batches} batches, {UnityEditor.UnityStats.setPassCalls} setpass (editor view)");
            Shot(Path.Combine(dir, sc + ".png"));
            Logs("load", TakeLogs());

            // press every button on a fresh load
            var buttons = Buttons();
            report.AppendLine($"- buttons: {buttons.Count}");
            foreach (var hb in FindObjectsOfType<UnityEngine.UI.Button>(true).Where(x => !x.isActiveAndEnabled))
                report.AppendLine($"  - (hidden) [{Label(hb)}] {PathOf(hb.transform)} calls: " + string.Join(", ", Enumerable.Range(0, hb.onClick.GetPersistentEventCount()).Select(k => (hb.onClick.GetPersistentTarget(k) ? hb.onClick.GetPersistentTarget(k).GetType().Name : "NULL") + "." + hb.onClick.GetPersistentMethodName(k) + "(" + (hb.onClick.GetPersistentTarget(k) ? hb.onClick.GetPersistentTarget(k).name : "missing") + ")")));
            foreach (var pi in FindObjectsOfType<PatientInteraction>(true)) report.AppendLine($"  - PatientInteraction on {PathOf(pi.transform)} next={pi.nextSceneName} canvas={(pi.patientInfoCanvas ? pi.patientInfoCanvas.name : "NULL")} active={pi.isActiveAndEnabled}");
            foreach (var cp in FindObjectsOfType<ClipboardPatientPopup>(true)) report.AppendLine($"  - ClipboardPatientPopup on {PathOf(cp.transform)} canvas={(cp.patientInfoCanvas ? cp.patientInfoCanvas.name : "NULL")} active={cp.isActiveAndEnabled}");
            for (int i = 0; i < buttons.Count; i++)
            {
                yield return Load(sc);
                yield return new WaitForSeconds(1.5f);
                TakeLogs();
                var b = Buttons().ElementAtOrDefault(i);
                if (b == null) { report.AppendLine($"  - button #{i}: not found after reload"); continue; }
                string label = Label(b);
                string targets = string.Join(", ", Enumerable.Range(0, b.onClick.GetPersistentEventCount())
                    .Select(k => (b.onClick.GetPersistentTarget(k) ? b.onClick.GetPersistentTarget(k).GetType().Name : "NULL") + "." + b.onClick.GetPersistentMethodName(k)));
                string bname = b.name;
                b.onClick.Invoke();
                yield return new WaitForSeconds(3f);
                var now = SceneManager.GetActiveScene().name;
                var l = TakeLogs();
                report.AppendLine($"  - [{label}] ({bname}) -> {(now == sc ? "stays" : "**" + now + "**")}  calls: {(targets.Length > 0 ? targets : "(code listeners only)")}{(l.Any(x => !x.StartsWith("WARN")) ? "  ⚠" : "")}");
                foreach (var x in l.Where(x => !x.StartsWith("WARN"))) report.AppendLine("    - " + x);
            }

            if (sc.Contains("SelectPingPong")) yield return TestPingPong(sc);
            Flush();
        }

        report.AppendLine("\n_done_");
        Flush();
        Debug.Log("[GameTest] finished: SceneCaptures/test_report.md");
        UnityEditor.EditorApplication.isPlaying = false;
    }

    IEnumerator TestPingPong(string sc)
    {
        report.AppendLine("- ping-pong flow:");
        // physical drop of one ball into the jar
        yield return Load(sc);
        yield return new WaitForSeconds(1.5f);
        TakeLogs();
        var jar = FindObjectOfType<PingPongJarController>();
        var ball = FindObjectsOfType<PingPongBallItem>().FirstOrDefault();
        if (jar && ball)
        {
            var col = jar.GetComponent<Collider>();
            var top = col ? col.bounds.center + Vector3.up * (col.bounds.extents.y + 0.15f) : jar.transform.position + Vector3.up * 0.4f;
            foreach (var c in jar.GetComponentsInChildren<Collider>(true))
                report.AppendLine($"  - jar collider {PathOf(c.transform)} {c.GetType().Name} trigger={c.isTrigger} enabled={c.enabled} layer={LayerMask.LayerToName(c.gameObject.layer)} bounds c{c.bounds.center} s{c.bounds.size}");
            foreach (var c in ball.GetComponentsInChildren<Collider>(true))
                report.AppendLine($"  - ball collider {c.GetType().Name} trigger={c.isTrigger} layer={LayerMask.LayerToName(c.gameObject.layer)} size{c.bounds.size} rb kinematic={ball.rb.isKinematic}");
            var trig = jar.GetComponentsInChildren<Collider>(true).FirstOrDefault(c => c.isTrigger);
            if (trig) top = trig.bounds.center + Vector3.up * (trig.bounds.extents.y * 0.5f);
            ball.transform.SetParent(null, true);
            ball.rb.isKinematic = false; ball.rb.useGravity = true;
            ball.rb.position = top; ball.transform.position = top; ball.rb.velocity = Vector3.zero;
            report.AppendLine($"  - ball placed at {top}");
            yield return new WaitForSeconds(2.5f);
            report.AppendLine($"  - ball now at {ball.transform.position}");
            report.AppendLine($"  - drop {ball.color} ball into jar -> jar saw: {jar.LastDroppedColor}, balls in jar {jar.BallsInJar}, active scene {SceneManager.GetActiveScene().name}");
            foreach (var x in TakeLogs().Where(x => !x.StartsWith("WARN"))) report.AppendLine("    - " + x);
        }
        else report.AppendLine($"  - jar {(jar ? "ok" : "MISSING")}, balls {(ball ? "ok" : "MISSING")}");

        // choose each colour through the selector and confirm
        foreach (var c in new[] { "White", "LightGreen", "DarkGreen", "Yellow", "Orange", "Red", "Black" })
        {
            yield return Load(sc);
            yield return new WaitForSeconds(1.5f);
            TakeLogs();
            var sel = FindObjectOfType<PingPongSelector>();
            if (sel == null) { report.AppendLine("  - PingPongSelector MISSING"); yield break; }
            sel.SelectColor(c);
            sel.ConfirmSelection();
            yield return new WaitForSeconds(3f);
            var now = SceneManager.GetActiveScene().name;
            string result = "";
            var rc = FindObjectOfType<ResultCaseController>();
            if (rc) result = ResultSummary();
            Shot(Path.Combine(dir, $"{sc}_pick_{c}.png"));
            var l = TakeLogs().Where(x => !x.StartsWith("WARN")).ToList();
            report.AppendLine($"  - pick {c} -> {now} {result}{(l.Count > 0 ? "  ⚠" : "")}");
            foreach (var x in l) report.AppendLine("    - " + x);
        }
    }

    string ResultSummary()
    {
        var texts = FindObjectsOfType<TMPro.TMP_Text>().Where(t => t.gameObject.activeInHierarchy && t.GetComponentInParent<Canvas>()).ToList();
        int empty = texts.Count(t => string.IsNullOrWhiteSpace(t.text));
        var score = texts.Select(t => t.text).FirstOrDefault(t => t.Contains("คะแนน") || t.EndsWith("%")) ?? "";
        return $"(tablet texts {texts.Count}, empty {empty}{(score.Length > 0 ? ", " + score.Replace("\n", " ") : "")})";
    }

    IEnumerator Load(string sc)
    {
        var op = SceneManager.LoadSceneAsync(sc);
        while (!op.isDone) yield return null;
        yield return null;
    }

    List<UnityEngine.UI.Button> Buttons() =>
        FindObjectsOfType<UnityEngine.UI.Button>()
            .Where(b => b.isActiveAndEnabled && b.interactable && b.gameObject.scene == SceneManager.GetActiveScene())
            .OrderBy(b => PathOf(b.transform)).ToList();

    static string Label(UnityEngine.UI.Button b)
    {
        var t = b.GetComponentInChildren<TMPro.TMP_Text>(true);
        if (t && !string.IsNullOrWhiteSpace(t.text)) return t.text.Trim().Replace("\n", " ");
        var u = b.GetComponentInChildren<UnityEngine.UI.Text>(true);
        return u && !string.IsNullOrWhiteSpace(u.text) ? u.text.Trim() : b.name;
    }

    static string PathOf(Transform t) { var s = t.name; while (t.parent) { t = t.parent; s = t.name + "/" + s; } return s; }

    Vector3? PlayerPos()
    {
        var cc = FindObjectOfType<CharacterController>();
        return cc ? cc.transform.position : (Vector3?)null;
    }

    static string Fmt(Vector3? v) => v.HasValue ? $"({v.Value.x:F2},{v.Value.y:F2},{v.Value.z:F2})" : "(no player)";

    string RoomCheck()
    {
        var cam = Camera.main;
        if (cam == null) return "**no main camera**";
        var p = cam.transform.position;
        bool floor = Physics.Raycast(p, Vector3.down, out var fh, 3f, ~0, QueryTriggerInteraction.Ignore);
        bool roof = Physics.Raycast(p, Vector3.up, out var rh, 5f, ~0, QueryTriggerInteraction.Ignore);
        var rends = FindObjectsOfType<Renderer>();
        bool ceilingMesh = rends.Any(r => r.bounds.min.y > p.y && r.bounds.min.y < p.y + 3f && r.bounds.size.x > 2f && r.bounds.size.z > 2f);
        string eye = floor ? $"eye {fh.distance:F2} m above floor" : "**no floor under camera**";
        return $"| {eye}{(ceilingMesh || roof ? ", under a ceiling" : ", **no ceiling above (outside room?)**")}";
    }

    string Counts()
    {
        int listeners = FindObjectsOfType<AudioListener>().Count(a => a.isActiveAndEnabled);
        int es = FindObjectsOfType<UnityEngine.EventSystems.EventSystem>().Count(e => e.isActiveAndEnabled);
        int cams = FindObjectsOfType<Camera>().Count(c => c.isActiveAndEnabled && c.targetTexture == null);
        int missing = 0;
        foreach (var go in FindObjectsOfType<Transform>(true).Select(t => t.gameObject))
            missing += UnityEditor.GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
        return $"audio listeners {listeners}{(listeners > 1 ? " ⚠" : "")}, event systems {es}{(es != 1 ? " ⚠" : "")}, cameras {cams}, missing scripts {missing}{(missing > 0 ? " ⚠" : "")}";
    }

    void Logs(string what, List<string> l)
    {
        var errs = l.Where(x => !x.StartsWith("WARN")).ToList();
        var warns = l.Where(x => x.StartsWith("WARN")).ToList();
        report.AppendLine($"- {what}: {errs.Count} errors/falls, {warns.Count} distinct warnings");
        foreach (var x in errs) report.AppendLine("  - " + x);
        foreach (var x in warns.Take(8)) report.AppendLine("  - " + x);
    }

    void Shot(string file)
    {
        var src = Camera.main;
        if (src == null) return;
        var go = new GameObject("__testcam");
        var cam = go.AddComponent<Camera>();
        cam.CopyFrom(src);
        cam.stereoTargetEye = StereoTargetEyeMask.None;
        cam.fieldOfView = 80f;
        var rt = new RenderTexture(1280, 720, 24);
        cam.targetTexture = rt; cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply();
        RenderTexture.active = null;
        File.WriteAllBytes(file, tex.EncodeToPNG());
        cam.targetTexture = null; Destroy(rt); Destroy(tex); Destroy(go);
    }

    void Flush() => File.WriteAllText(System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "test_report.md"), report.ToString());
}
#endif
