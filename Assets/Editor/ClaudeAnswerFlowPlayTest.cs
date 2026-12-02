using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

/// Play-mode smoke test for the answer flow (run while Scene 05 is playing).
public static class ClaudeAnswerFlowPlayTest
{
    static int step; static double next; static StringBuilder log;
    const BindingFlags NP = BindingFlags.NonPublic | BindingFlags.Instance;

    [MenuItem("Tools/Claude Look/Answer flow play test")]
    static void Start()
    {
        if (!Application.isPlaying) { Debug.LogWarning("Enter Play mode first"); return; }
        log = new StringBuilder("# Answer flow play test\n\n");
        step = 0; next = EditorApplication.timeSinceStartup + 0.5;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (!Application.isPlaying) { EditorApplication.update -= Tick; return; }
        if (EditorApplication.timeSinceStartup < next) return;
        try { Do(); } catch (System.Exception e) { log.AppendLine("EXCEPTION " + e); step = 99; }
        if (step >= 99) { EditorApplication.update -= Tick; Directory.CreateDirectory("SceneCaptures"); File.WriteAllText("SceneCaptures/af_playtest.md", log.ToString()); Debug.Log(log.ToString()); }
    }

    static void Do()
    {
        switch (step)
        {
            case 0:
            {
                var f = Object.FindFirstObjectByType<PingPongAnswerFlow>();
                log.AppendLine($"- UITriggers (fingertips): {Object.FindObjectsByType<BNG.UITrigger>(FindObjectsSortMode.None).Length}, poke buttons: {Object.FindObjectsByType<VRPokeButton>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length}, glow comps: {Object.FindObjectsByType<GrabGlow>(FindObjectsSortMode.None).Length}");
                log.AppendLine($"- door open at start: {(f.door ? f.door.IsOpen.ToString() : "no door")}");
                f.OnConfirmPressed();
                log.AppendLine($"- empty jar → dialog open={f.dialog.IsOpen} title='{f.dialog.titleText.text}'");
                {
                    var dl = f.dialog.transform; var eye0 = dl.position - dl.forward * 0.75f;
                    ClaudeSceneCapture.Capture("SceneCaptures/af_play_info_dialog.png", eye0, Quaternion.LookRotation(dl.position - eye0), 60, GameObject.Find("XR Rig Advanced"));
                    f.dialog.Show(PingPongAnswerFlow.WarnTitle, PingPongAnswerFlow.WarnBody, "ยืนยันคำตอบ", "หยิบใหม่อีกครั้ง", null, null);
                    ClaudeSceneCapture.Capture("SceneCaptures/af_play_warn_dialog.png", eye0, Quaternion.LookRotation(dl.position - eye0), 60, GameObject.Find("XR Rig Advanced"));
                }
                f.dialog.Hide();
                // pretend a yellow ball was dropped
                AssessmentSession.SetSelected(PingPongSelector.PingPongColor.Yellow);
                typeof(PingPongAnswerFlow).GetMethod("LockAnswer", NP).Invoke(f, null);
                int en = Object.FindObjectsByType<PingPongBallItem>(FindObjectsInactive.Include, FindObjectsSortMode.None).Count(b => b.grabbable && b.grabbable.enabled);
                log.AppendLine($"- after lock: Locked={PingPongAnswerFlow.Locked} guide={f.guideRoot.activeSelf} ballsStillGrabbable={en} jarEnabled={f.jar.enabled} pickAgainVisible={f.hideWhenLocked[1].activeSelf}");
                var crate = Object.FindFirstObjectByType<HealthChoiceCrate>();
                var c = crate.transform.position + Vector3.up * 0.15f;
                var keys = new[] { "brown_rice", "water", "steamed_fish", "fried_chicken", "soda", "postit_bike", "postit_late_eating", "yoga_mat", "scale", "dumbbell", "broccoli" };
                int i = 0;
                foreach (var it in Object.FindObjectsByType<HealthChoiceItem>(FindObjectsSortMode.None).Where(x => keys.Contains(x.name)))
                {
                    it.rb.isKinematic = false;
                    var np = c + new Vector3((i % 3 - 1) * 0.14f, 0.05f + 0.08f * (i / 3), (i % 2) * 0.1f - 0.05f);
                    it.rb.interpolation = RigidbodyInterpolation.None;
                    it.transform.SetParent(null, true);
                    it.rb.position = np; it.transform.position = np; it.rb.linearVelocity = Vector3.zero;
                    i++;
                }
                Physics.SyncTransforms();
                foreach (var it in Object.FindObjectsByType<HealthChoiceItem>(FindObjectsSortMode.None).Where(x => keys.Contains(x.name))) crate.TryAccept(it);
                log.AppendLine($"- door open after lock: {(f.door ? f.door.IsOpen.ToString() : "-")}");
                log.AppendLine($"- dropped {i} items into the crate; items total {Object.FindObjectsByType<HealthChoiceItem>(FindObjectsSortMode.None).Length}");
                step = 1; next = EditorApplication.timeSinceStartup + 3; break;
            }
            case 1:
            {
                var hc = Object.FindFirstObjectByType<HealthChoiceAnswerFlow>();
                var cr = hc.crate.transform;
                foreach (var it in hc.crate.Items)
                {
                    var bb = it.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((a, b2) => { a.Encapsulate(b2); return a; });
                    var lo = cr.InverseTransformPoint(bb.min); var hi = cr.InverseTransformPoint(bb.max);
                    log.AppendLine($"  - {it.key}: local x {Mathf.Min(lo.x, hi.x):F2}..{Mathf.Max(lo.x, hi.x):F2} y {Mathf.Min(lo.y, hi.y):F2}..{Mathf.Max(lo.y, hi.y):F2} z {Mathf.Min(lo.z, hi.z):F2}..{Mathf.Max(lo.z, hi.z):F2} scale {it.transform.lossyScale.x:F2}");
                }
                log.AppendLine($"  crate inner w {hc.crate.width:F2} d {hc.crate.depth:F2} h {hc.crate.height:F2}");
                var eye = cr.position - cr.forward * 0.55f + Vector3.up * 0.55f;
                ClaudeSceneCapture.Capture("SceneCaptures/af_play_crate.png", eye, Quaternion.LookRotation(cr.position + Vector3.up * 0.08f - eye), 60, GameObject.Find("XR Rig Advanced"));
                var dh = Object.FindFirstObjectByType<HealthRoomDoor>();
                if (dh) { var e2 = dh.transform.position + new Vector3(1.2f, 1.5f, 2.2f); ClaudeSceneCapture.Capture("SceneCaptures/af_play_door_open.png", e2, Quaternion.LookRotation(dh.transform.position + new Vector3(0.4f, 1f, -0.5f) - e2), 70, GameObject.Find("XR Rig Advanced")); }
                log.AppendLine($"- crate items: {string.Join(", ", hc.crate.Items.Select(x => x.key))}");
                hc.OnConfirmPressed();
                log.AppendLine($"- crate confirm → dialog '{hc.dialog.titleText.text}' body starts '{hc.dialog.bodyText.text.Substring(0, 30)}…'");
                step = 2; next = EditorApplication.timeSinceStartup + 1; break;
            }
            case 2:
            {
                var hc = Object.FindFirstObjectByType<HealthChoiceAnswerFlow>();
                typeof(ConfirmDialog).GetMethod("Close", NP).Invoke(hc.dialog, new object[] { true });
                var grab = Object.FindObjectsByType<HealthChoiceItem>(FindObjectsSortMode.None).Count(x => x.grabbable.enabled);
                log.AppendLine($"- confirmed: session={HealthChoiceSession.HasResult} [{string.Join(",", HealthChoiceSession.Picked)}], items still grabbable={grab}");
                step = 3; next = EditorApplication.timeSinceStartup + 5; break;
            }
            case 3:
            {
                log.AppendLine($"- active scene now: {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}");
                var r = Object.FindFirstObjectByType<ResultCaseController>();
                if (r) log.AppendLine("- tablet txtExtra:\n```\n" + (r.txtExtra ? r.txtExtra.text : "(none)") + "\n```");
                step = 99; break;
            }
        }
    }
}
