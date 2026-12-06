// Play test for the 9-point clinic fix (Scene 04 playing). Case DL03 (lipid, needs blood + BP), history filled in.
//  panels: the player stands at each station → only that panel shows, it stays by its station, hides when walking away
//  scale: the big console key (laser click), buttons pressed while the patient walks are done afterwards
//  stadiometer: the real hand grabber holds the head plate and pulls it down to the head (arm parts follow)
//  blood: the real hand grabber holds the tourniquet / cotton / needle (they move with the hand, "กำลังถือ" label),
//         tourniquet to the upper arm, cotton dipped in the stainless tray
// Menu: Tools > Claude Look > Exam: clinic play test (Scene 04 playing)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BNG;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class ClaudeClinicTest
{
    static string OutDir => System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "clinic");
    static int step; static double next; static StringBuilder log;
    static Grabber hand; static Transform handMover; static Grabbable heldG; static Vector3 handTarget; static bool driveHand;
    static ExamStationsController C => ExamStationsController.Instance;

    [MenuItem("Tools/Claude Look/Exam: clinic play test (Scene 04 playing)")]
    static void Run()
    {
        if (!Application.isPlaying) { Debug.LogWarning("Enter Play mode first"); return; }
        Directory.CreateDirectory(OutDir);
        log = new StringBuilder("# Clinic play test\n\n");
        step = 0; next = EditorApplication.timeSinceStartup + 0.3;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
    }

    static Camera Cam => GazeFollowPanel.ViewCamera();
    static Transform Player => Object.FindFirstObjectByType<BNGPlayerController>()?.transform;

    // puts the player's eyes at (x, z), looking at 'look'
    static void StandAt(Vector3 at, Vector3 look)
    {
        var pc = Player; var cam = Cam; if (!pc || !cam) return;
        var cc = pc.GetComponent<CharacterController>(); if (cc) cc.enabled = false;
        var d = at - cam.transform.position; d.y = 0; pc.position += d;
        var f = look - at; f.y = 0;
        if (f.sqrMagnitude > 1e-4f) { float yaw = Vector3.SignedAngle(Flat(cam.transform.forward), f.normalized, Vector3.up); pc.RotateAround(cam.transform.position, Vector3.up, yaw); }
        if (cc) cc.enabled = true;
    }
    static Vector3 Flat(Vector3 v) { v.y = 0; return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward; }

    static string PanelShown()
    {
        var c = C; var l = new List<string>();
        foreach (var (n, p) in new[] { ("anthro", c.panelAnthro), ("bp", c.panelBP), ("blood", c.panelBlood), ("analyzer", c.panelAnalyzer) }) if (p && p.activeInHierarchy) l.Add(n);
        return l.Count == 0 ? "none" : string.Join("+", l);
    }
    static GameObject PanelOf(string k) => k == "anthro" ? C.panelAnthro : k == "bp" ? C.panelBP : k == "blood" ? C.panelBlood : C.panelAnalyzer;
    static Vector3 PanelCentre(GameObject p) { var cs = new Vector3[4]; p.GetComponent<RectTransform>().GetWorldCorners(cs); return (cs[0] + cs[2]) * 0.5f; }

    static void Shot(string n, float fov = 75f)
    {
        var cam = Cam; if (!cam) return;
        ClaudeSceneCapture.Capture(System.IO.Path.Combine(OutDir, n + ".png"), cam.transform.position, cam.transform.rotation, fov, null);
    }
    static void ShotAt(string n, Vector3 eye, Vector3 at, float fov = 60f) => ClaudeSceneCapture.Capture(System.IO.Path.Combine(OutDir, n + ".png"), eye, Quaternion.LookRotation(at - eye), fov, null);

    static BloodTool Tool(string t) => Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(b => b.tool == t && b.gameObject.activeInHierarchy && !b.Used).OrderBy(b => b.name).FirstOrDefault();

    // the real BNG grabber of the right hand holds g (toggle mode: it stays in the hand without a controller)
    static void Hold(Grabbable g, Vector3 handAt)
    {
        hand = Object.FindObjectsByType<Grabber>(FindObjectsSortMode.None).FirstOrDefault(x => x.HandSide == ControllerHand.Right && x.isActiveAndEnabled);
        handMover = hand ? hand.transform.parent : null;
        g.Grabtype = HoldType.Toggle;
        MoveHand(handAt);
        hand.GrabGrabbable(g); heldG = g; driveHand = true; handTarget = handAt;
    }
    static void MoveHand(Vector3 p) { if (handMover) handMover.position += p - hand.transform.position; }
    static void Drop() { if (heldG && heldG.BeingHeld) heldG.DropItem(hand, false, false); driveHand = false; heldG = null; }

    static float t0;
    static void Tick()
    {
        if (!Application.isPlaying) { EditorApplication.update -= Tick; return; }
        if (driveHand && hand) MoveHand(handTarget);
        if (EditorApplication.timeSinceStartup < next) return;
        var c = C;
        double wait = 0.6;
        try
        {
            switch (step)
            {
                case 0:
                {
                    var rec = PatientRecordDatabase.FindByCode("DL03");
                    PatientRecordDatabase.SelectPatient(rec); c.spawner.Show(rec);
                    ExamSession.Begin("DL03"); HistorySession.Begin("DL03");
                    for (int i = 0; i < HistorySession.TopicCount; i++) { HistorySession.Ask(i, 0); HistorySession.Save(i); }
                    typeof(HistoryTakingPanel).GetProperty("FolderClosed").SetValue(null, true);
                    var hp = Object.FindFirstObjectByType<HistoryTakingPanel>(); if (hp) hp.gameObject.SetActive(false);
                    c.RefreshAll();
                    log.AppendLine($"- case {ExamSession.PatientCode}: needs BP {ExamSession.NeedsBP}, blood {ExamSession.NeedsBlood}; station radius {c.stationRadius} m");
                    wait = 1.5; break;
                }
                // ---------------- panels at each station
                case 1: StandAt(c.anchorBP.position, c.panelBP.transform.position); wait = 1.2; break;
                case 2:
                {
                    log.AppendLine($"\n## panels\n- at the BP spot: shown {PanelShown()}, panel {Vector3.Distance(Cam.transform.position, PanelCentre(c.panelBP)):F2} m from the eyes");
                    Shot("play_bp_view"); StandAt(c.anchorAnthro.position, c.panelAnthro.transform.position); wait = 1.2; break;
                }
                case 3:
                {
                    log.AppendLine($"- at the weight/height spot: shown {PanelShown()}"); Shot("play_anthro_view");
                    StandAt(c.anchorBlood.position, c.panelBlood.transform.position); wait = 1.2; break;
                }
                case 4:
                {
                    log.AppendLine($"- at the blood spot (beside the bed): shown {PanelShown()}"); Shot("play_blood_view");
                    t0 = 0; var p0 = PanelCentre(c.panelBlood);
                    StandAt(c.anchorBlood.position + new Vector3(-1.0f, 0, -0.4f), p0); wait = 1.2;
                    log.AppendLine($"- blood panel centre {p0:F2}");
                    break;
                }
                case 5:
                {
                    log.AppendLine($"- 1.1 m away from the blood spot: shown {PanelShown()}, panel centre {PanelCentre(c.panelBlood):F2} (slides ≤ 0.2 m)");
                    StandAt(new Vector3(-1.2f, 0, 6.6f), new Vector3(0, 0, 8f)); wait = 1.2; break;
                }
                case 6:
                {
                    log.AppendLine($"- walked to the middle of the room by the desk: shown {PanelShown()} (the blood panel should be hidden)");
                    // weight/height: walk to the spot
                    StandAt(c.anchorAnthro.position, c.scaleSpot.position); wait = 1.0; break;
                }
                // ---------------- scale console + buttons while the patient walks
                case 7:
                {
                    log.AppendLine("\n## scale");
                    Shot("play_scale_console", 70f);
                    var key = Object.FindObjectsByType<UseToolButton>(FindObjectsSortMode.None).FirstOrDefault(u => u.transform.parent && u.transform.parent.name == "Scale_FaceKey");
                    if (key)
                    {
                        // a laser ray from the eye to the middle of the green key hits the key canvas
                        var ft = (RectTransform)key.transform; var cs = new Vector3[4]; ft.GetWorldCorners(cs);
                        log.AppendLine($"- console key {Vector3.Distance(cs[0], cs[3]) * 100:0}×{Vector3.Distance(cs[0], cs[1]) * 100:0} cm, normal {(-ft.forward):F2} (up = laser from above hits it)");
                        ExecuteEvents.Execute(key.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
                    }
                    log.AppendLine($"- after the laser click on the console: scale zeroed {ExamSession.ScaleZeroed}, LCD \"{c.txtScaleLcd?.text}\"");
                    c.btnStepOn.onClick.Invoke();
                    wait = 0.5; break;
                }
                case 8:
                {
                    // pressed while the patient walks to the scale: kept and done afterwards
                    log.AppendLine($"- patient walking to the scale: moving {c.spawner.Moving}; pressing 'วัดส่วนสูง' now");
                    c.btnHeight.onClick.Invoke();
                    log.AppendLine($"  status: {c.txtAnthroStatus.text}");
                    wait = 9; break;
                }
                case 9:
                {
                    log.AppendLine($"- weight measured {ExamSession.WeightMeasured}; the queued height press ran: patient at the column = {ExamSession.OnScale && c.heightSlider.active}");
                    log.AppendLine($"  status: {c.txtAnthroStatus.text}");
                    wait = 3; break;
                }
                // ---------------- stadiometer by the hand grabber
                case 10:
                {
                    log.AppendLine("\n## stadiometer");
                    var hs = c.heightSlider; var g = hs.handle;
                    var slider = hs.followers.FirstOrDefault(f => f && f.name == "Stadio_Slider");
                    log.AppendLine($"- plate y {hs.transform.position.y:F3}, slider block y {(slider ? slider.position.y.ToString("F3") : "-")}, active {hs.active}, head top {hs.minY:F3}");
                    // grab on the slider block on the rod (not the plate) — the whole arm comes along
                    var at = slider ? slider.position : g.transform.position;
                    Hold(g, at);
                    wait = 0.5; break;
                }
                case 11:
                {
                    var hs = c.heightSlider;
                    log.AppendLine($"- grabbed at the slider block: held {hs.handle.BeingHeld}");
                    handTarget += Vector3.down * 0.25f; wait = 0.8; break;
                }
                case 12:
                {
                    var hs = c.heightSlider; var slider = hs.followers.FirstOrDefault(f => f && f.name == "Stadio_Slider");
                    log.AppendLine($"- hand 25 cm down: plate y {hs.transform.position.y:F3}, slider block y {(slider ? slider.position.y.ToString("F3") : "-")}");
                    handTarget = new Vector3(handTarget.x, hs.minY - 0.15f, handTarget.z); wait = 1.0; break;
                }
                case 13:
                {
                    var hs = c.heightSlider; var slider = hs.followers.FirstOrDefault(f => f && f.name == "Stadio_Slider");
                    log.AppendLine($"- hand pushed below the head: plate stops at {hs.transform.position.y:F3} (head {hs.minY:F3}); height measured {ExamSession.HeightMeasured}; LCD {c.txtScaleLcd.text}");
                    ShotAt("play_stadiometer_on_head", hs.transform.position + new Vector3(-0.8f, 0.15f, -0.9f), hs.transform.position + Vector3.down * 0.25f, 55f);
                    Drop();
                    c.btnSaveAnthro.onClick.Invoke();
                    log.AppendLine($"- saved: {ExamSession.AnthroSaved}; status: {c.txtAnthroStatus.text}; BMI line: {c.txtBmiHint?.text}");
                    Shot("play_anthro_saved");
                    wait = 6; break;
                }
                // ---------------- blood draw by hand
                case 14:
                {
                    log.AppendLine("\n## blood draw by hand");
                    StandAt(c.anchorBlood.position, c.bedSeat.position);
                    c.btnGoBed.onClick.Invoke();
                    wait = 14; break;
                }
                case 15:
                {
                    var gl = Tool("gloves"); if (gl) gl.debugHeld = true;
                    wait = 0.6; break;
                }
                case 16:
                {
                    var gl = Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(b => b.tool == "gloves"); if (gl) gl.debugHeld = false;
                    log.AppendLine($"- at the bed {c.AtBedPublic}, gloves {ExamSession.Gloves}");
                    var tq = Tool("tourniquet");
                    Hold(tq.GetComponent<Grabbable>(), tq.Tip() + Vector3.up * 0.03f);
                    wait = 0.5; break;
                }
                case 17:
                {
                    var tq = Tool("tourniquet");
                    var off0 = tq.transform.position - hand.transform.position;
                    log.AppendLine($"- tourniquet held {tq.IsHeld}; panel: {c.txtBloodStatus.text}");
                    handTarget = Cam.transform.position + Cam.transform.forward * 0.45f + Vector3.down * 0.25f;   // lift it up in front of the eyes
                    t0 = off0.magnitude; wait = 1.0; break;
                }
                case 18:
                {
                    var tq = Tool("tourniquet");
                    var tag = tq.transform.Find("NameTag"); var tx = tag ? tag.GetComponentInChildren<TextMeshProUGUI>(true) : null;
                    log.AppendLine($"- hand lifted in front of the eyes: tourniquet {Vector3.Distance(tq.transform.position, hand.transform.position):F3} m from the hand (was {t0:F3}) → it moves with the hand; label shown {(tag && tag.gameObject.activeInHierarchy)} \"{tx?.text}\"");
                    Shot("play_tourniquet_in_hand", 70f);
                    if (tag) log.AppendLine($"  label at {tag.position:F3} (hand {hand.transform.position:F3}, eyes {Cam.transform.position:F3}), scale {tag.lossyScale.x:F5}, canvas {(tag.GetComponentInChildren<Canvas>(true) ? tag.GetComponentInChildren<Canvas>(true).enabled.ToString() : "none")}");
                    foreach (var r in tq.GetComponentsInChildren<Renderer>(true)) log.AppendLine($"    renderer {r.name} on {r.enabled && r.gameObject.activeInHierarchy} centre {r.bounds.center:F3} size {r.bounds.size:F3} dist-to-hand {(r.bounds.center - hand.transform.position).magnitude:F2}");
                    ShotAt("play_tourniquet_closeup", Cam.transform.position, tq.transform.position, 28f);
                    handTarget = c.TourniquetPoint() + (tq.transform.position - tq.Tip());     // bring the strap to the upper arm
                    handTarget = hand.transform.position + (c.TourniquetPoint() - tq.Tip());
                    wait = 1.0; break;
                }
                case 19:
                {
                    log.AppendLine($"- strap brought to the upper arm: tourniquet step {ExamSession.Tourniquet}, band on the arm {c.tourniquetVisual.activeInHierarchy}");
                    Drop();
                    var co = Tool("cotton");
                    Hold(co.GetComponent<Grabbable>(), co.Tip() + Vector3.up * 0.02f);
                    wait = 0.5; break;
                }
                case 20:
                {
                    var co = Object.FindObjectsByType<BloodTool>(FindObjectsSortMode.None).FirstOrDefault(b => b.tool == "cotton" && b.IsHeld);
                    log.AppendLine($"- cotton held {co != null}; panel: {c.txtBloodStatus.text}");
                    if (co) handTarget = hand.transform.position + (c.alcoholBottleTop.position - co.Tip());
                    wait = 1.0; break;
                }
                case 21:
                {
                    var co = Object.FindObjectsByType<BloodTool>(FindObjectsSortMode.None).FirstOrDefault(b => b.tool == "cotton" && b.IsHeld);
                    log.AppendLine($"- cotton dipped in the stainless tray: {(co ? co.cotton.ToString() : "-")}; panel: {c.txtBloodStatus.text}");
                    ShotAt("play_cotton_in_tray", c.alcoholBottleTop.position + new Vector3(-0.45f, 0.35f, -0.3f), c.alcoholBottleTop.position, 50f);
                    Drop();
                    var nd = Tool("needle");
                    Hold(nd.GetComponent<Grabbable>(), nd.Tip() + Vector3.up * 0.02f);
                    wait = 0.5; break;
                }
                case 22:
                {
                    var nd = Tool("needle");
                    handTarget = Cam.transform.position + Cam.transform.forward * 0.4f + Vector3.down * 0.2f;
                    log.AppendLine($"- needle held {nd.IsHeld}; panel: {c.txtBloodStatus.text}");
                    wait = 1.0; break;
                }
                case 23:
                {
                    var nd = Tool("needle");
                    var tag = nd.transform.Find("NameTag"); var tx = tag ? tag.GetComponentInChildren<TextMeshProUGUI>(true) : null;
                    log.AppendLine($"- needle in front of the eyes, {Vector3.Distance(nd.transform.position, hand.transform.position):F3} m from the hand; label \"{tx?.text}\"");
                    Shot("play_needle_in_hand", 70f);
                    foreach (var r in nd.GetComponentsInChildren<Renderer>(true)) log.AppendLine($"    renderer {r.name} on {r.enabled && r.gameObject.activeInHierarchy} centre {r.bounds.center:F3} size {r.bounds.size:F3}");
                    ShotAt("play_needle_closeup", Cam.transform.position, nd.transform.position, 28f);
                    Drop();
                    step = 99; break;
                }
            }
        }
        catch (System.Exception e) { log.AppendLine("EXCEPTION at step " + step + ": " + e); step = 99; }
        if (step >= 99) { EditorApplication.update -= Tick; Write(); return; }
        step++; next = EditorApplication.timeSinceStartup + wait;
        Write();
    }

    static void Write() { File.WriteAllText(System.IO.Path.Combine(OutDir, "play.md"), log.ToString()); }
}
