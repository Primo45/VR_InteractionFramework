// Play-mode smoke test of the 10-case round: Scene 04 → (answer) → Scene 06 → next … → final summary.
// Menu: Tools > Claude Look > Round: play test (10 cases)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

public static class ClaudeRoundPlayTest
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    static readonly StringBuilder log = new StringBuilder();
    static int step; static double next; static int loops; static string lastCode;
    static readonly Queue<(string what, Action act, float wait)> examQueue = new Queue<(string, Action, float)>();
    static string OutDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    /// <summary>Short run: only the first two cases (case 1: the whole exam done right, case 2: a real blood draw with
    /// some mistakes), then the log is written.</summary>
    [MenuItem("Tools/Claude Props/Round play test - 2 cases")]
    public static void Run2() { Run(2); }

    [MenuItem("Tools/Claude Look/Round: play test (10 cases)")]
    public static void Run() { Run(0); }

    static void Run(int maxCases)
    {
        if (EditorApplication.isPlaying) return;
        SessionState.SetInt("ClaudeRoundPTMax", maxCases);
        EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
        EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);
        log.Clear(); log.AppendLine("# Round play test\n");
        step = 0; loops = 0; lastCode = null;
        SessionState.SetBool("ClaudeRoundPT", true);
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        next = EditorApplication.timeSinceStartup + 4;
        EditorApplication.EnterPlaymode();
    }

    [InitializeOnLoadMethod]
    static void Resume()
    {
        if (SessionState.GetBool("ClaudeRoundPT", false)) { EditorApplication.update -= Tick; EditorApplication.update += Tick; next = EditorApplication.timeSinceStartup + 4; }
    }

    static void Tick()
    {
        if (!EditorApplication.isPlaying || EditorApplication.timeSinceStartup < next) return;
        try { Step(); }
        catch (System.Exception e) { log.AppendLine("EXCEPTION: " + e); Finish(); }
    }

    static void Step()
    {
        string scene = SceneManager.GetActiveScene().name;
        if (step == 0)   // exam scene
        {
            if (scene != "Scene_04_PhysicalExam") { Wait(1); return; }
            var sp = Object.FindFirstObjectByType<CasePatientSpawner>();
            var p = PatientRecordDatabase.CurrentPatient;
            var an = sp && sp.Current ? sp.Current.GetComponent<Animator>() : null;
            var hips = an ? an.GetBoneTransform(HumanBodyBones.Hips) : null;
            var foot = an ? an.GetBoneTransform(HumanBodyBones.LeftFoot) : null;
            bool sit = an && an.GetCurrentAnimatorStateInfo(0).IsName("Sit");
            log.AppendLine($"- case {CaseRound.Number}/{CaseRound.Total} S04: patient {p?.Code}, model {(sp && sp.Current ? sp.Current.name : "NONE")}, sitting {sit}, hips→seat {(hips && sp.seatPoint ? Vector3.Distance(hips.position, sp.seatPoint.position).ToString("0.000") : "-")} m, foot y {(foot ? (foot.position.y - sp.transform.position.y).ToString("0.00") : "-")}, label '{(sp && sp.caseLabel ? sp.caseLabel.text : "")}'");
            if (lastCode != null && p != null && p.Code == lastCode) log.AppendLine("  !! same patient as previous case");
            lastCode = p?.Code;
            if (CaseRound.Number == 1 || CaseRound.Number == 2)
            {
                var doc = GameObject.Find("Chair_Doctor");
                if (doc && sp) { var eye = doc.transform.position + Vector3.up * 1.25f; ClaudeSceneCapture.Capture(Path.Combine(OutDir, $"round_play_s04_case{CaseRound.Number}.png"), eye, Quaternion.LookRotation(sp.seatPoint.position + Vector3.up * 0.5f - eye), 55f, null); }
            }
            // history taking through the folder UI: odd cases ask everything, even cases only question 1
            var hp = Object.FindFirstObjectByType<HistoryTakingPanel>();
            bool nextHidden = hp && hp.nextPanel && !hp.nextPanel.activeInHierarchy;
            if (hp)
            {
                for (int t = 0; t < HistorySession.TopicCount; t++)
                {
                    hp.Select(t);
                    hp.Ask(0);
                    if (CaseRound.Number % 2 == 1) hp.Ask(1);
                    hp.Ask(0);                              // asking twice must not double count
                    hp.SaveTopic();
                    hp.Select(t); hp.Ask(1);                // locked topic must ignore new questions
                }
            }
            var hs = HistorySession.Evaluate();
            log.AppendLine($"  history: panel {(hp ? "ok" : "MISSING")}, next panel hidden before {nextHidden}, saved {hs.TopicsSaved}/6, asked {hs.QuestionsAsked}/12, key {hs.KeyGot}/{hs.KeyTotal} = {hs.Score}%, banner {(hp && hp.readyBanner ? hp.readyBanner.activeSelf : false)}");
            step = 5; Wait(7f);
        }
        else if (step == 5)   // 6-second banner done → arrows; next panel must wait for the physical exam
        {
            var hp = Object.FindFirstObjectByType<HistoryTakingPanel>();
            var ex = ExamStationsController.Instance;
            if (hp) log.AppendLine($"  after 7 s: banner {hp.readyBanner.activeSelf}, arrows {hp.instrumentArrows.activeSelf}, next panel before exam {(hp.nextPanel ? hp.nextPanel.activeSelf : false)} (expected False)");
            if (ex == null) { log.AppendLine("  !! ExamStationsController missing"); step = 7; Wait(0.2f); return; }
            examQueue.Clear();
            if (CaseRound.Number == 1 || CaseRound.Number == 2) QueueRealExam(ex, CaseRound.Number == 2);
            else if (CaseRound.Number == 3 && ex.toolbar) QueueEndEarly(ex);
            else examQueue.Enqueue(("debug complete", () => ex.DebugCompleteAll(), 1.5f));
            step = 6; Wait(0.5f);
        }
        else if (step == 6)   // drive the instruments
        {
            if (examQueue.Count > 0) { var e = examQueue.Dequeue(); try { e.act(); } catch (Exception x) { log.AppendLine($"  !! {e.what}: {x.Message}"); } Wait(e.wait); return; }
            var es = ExamSession.Evaluate();
            var hp = Object.FindFirstObjectByType<HistoryTakingPanel>();
            log.AppendLine($"  exam: score {es.Score}% ({es.Done}/{es.Required}), measured [{es.Measured}], errors [{string.Join(" | ", es.Errors)}], missing [{string.Join(", ", es.Missing)}], analysis tablet {(ExamStationsController.Instance && ExamStationsController.Instance.analysisPanel ? ExamStationsController.Instance.analysisPanel.gameObject.activeSelf : false)}");
            step = 7; Wait(0.2f);
        }
        else if (step == 7)
        {
            var p = PatientRecordDatabase.CurrentPatient;
            // answer: case 3 and 7 wrong, others right; 3อ3ส: mostly healthy
            bool right = CaseRound.Number != 3 && CaseRound.Number != 7;
            var chosen = right ? p.CorrectColor : (p.CorrectColor == PingPongJarTrigger.JarColor.Yellow ? PingPongJarTrigger.JarColor.Orange : PingPongJarTrigger.JarColor.Yellow);
            AssessmentSession.SetSelected(chosen);
            if (CaseRound.Number == 1) HealthChoiceSession.Set(new[] { "brown_rice", "yoga_mat", "meditation_cushion", "hotline_1600", "hotline_1413" });   // perfect 3อ3ส
            else HealthChoiceSession.Set(new[] { "brown_rice", "steamed_fish", "water", "running_shoes", CaseRound.Number % 2 == 0 ? "soda" : "postit_sleep" });
            SceneManager.LoadScene("Scene_06_Result");
            step = 1; Wait(3);
        }
        else if (step == 1)   // result scene
        {
            if (scene != "Scene_06_Result") { Wait(1); return; }
            var ctrl = Object.FindFirstObjectByType<ResultCaseController>();
            var spawner = Object.FindFirstObjectByType<CasePatientSpawner>();
            string label = ctrl.btnNext.GetComponentInChildren<TextMeshProUGUI>(true).text;
            var rec = CaseRound.Records.LastOrDefault();
            if (CaseRound.Records.Count > 0) { var lr = CaseRound.Records[CaseRound.Records.Count - 1]; log.AppendLine($"  scores: history {lr.HistoryScore} colour {lr.ColorScore} 3อ3ส {lr.HealthScore} (missing groups {string.Join(",", lr.HealthMissingGroups)}) total {lr.Total}; extra text has history {ctrl.txtExtra.text.Contains("ผลการซักประวัติ")}"); }
            log.AppendLine($"  S06: records {CaseRound.Records.Count}, last {rec?.Code} colour {(rec != null && rec.ColorCorrect ? "correct" : "wrong")} {rec?.ColorScore}% / 3อ3ส {rec?.HealthScore}%, model {(spawner && spawner.Current ? spawner.Current.name : "NONE")}, title '{ctrl.txtTitle?.text}', button '{label}'");
            if (CaseRound.Number == 1 || CaseRound.IsLastCase)
            {
                var cam = Camera.main;
                if (cam) ClaudeSceneCapture.Capture(Path.Combine(OutDir, $"round_play_s06_case{CaseRound.Number}.png"), cam.transform.position, cam.transform.rotation, 70f, null);
            }
            int max = SessionState.GetInt("ClaudeRoundPTMax", 0);
            if (max > 0 && CaseRound.Number >= max) { log.AppendLine($"\n- stopped after {max} cases (short run)"); Finish(); return; }
            if (CaseRound.IsLastCase)
            {
                ctrl.NextPatient();
                step = 2; Wait(1.5f);
            }
            else
            {
                ctrl.NextPatient();
                loops++;
                step = 0; Wait(3);
            }
        }
        else if (step == 2)
        {
            var ctrl = Object.FindFirstObjectByType<ResultCaseController>();
            var panel = ctrl.roundSummary;
            var s = CaseRound.Evaluate(panel.minCorrectCases, panel.minHealthAverage);
            log.AppendLine($"\n- summary shown: {panel.gameObject.activeInHierarchy}, next button hidden: {!ctrl.btnNext.gameObject.activeInHierarchy}");
            log.AppendLine($"- result: colour correct {s.ColorCorrect}/{s.Cases}, avg colour {s.AvgColorScore}%, avg history {s.AvgHistoryScore}%, avg 3อ3ส {s.AvgHealthScore}%, total {s.AvgTotal}%, verdict '{panel.txtVerdict.text}' (passed {s.Passed})");
            log.AppendLine($"- rubric file: {ScoringRubric.FilePath} exists {System.IO.File.Exists(ScoringRubric.FilePath)}; ai config exists {System.IO.File.Exists(AIEvaluator.ConfigPath)}");
            log.AppendLine($"- data info: {panel.txtDataInfo?.text}");
            log.AppendLine($"- analysis: {panel.txtFeedback.text.Replace("\n", " | ")}");
            log.AppendLine($"- codes: {string.Join(", ", CaseRound.Records.Select(r => r.Code))} (distinct {CaseRound.Records.Select(r => r.Code).Distinct().Count()})");
            var screen = panel.transform.parent;
            var eye = screen.position - screen.forward * 0.55f;
            ClaudeSceneCapture.Capture(Path.Combine(OutDir, "round_play_summary.png"), eye, Quaternion.LookRotation(screen.forward, screen.up), 40f, null);
            panel.Restart();
            step = 3; Wait(3);
        }
        else if (step == 3)
        {
            var sp = Object.FindFirstObjectByType<CasePatientSpawner>();
            log.AppendLine($"- after restart: scene {scene}, round {CaseRound.Number}/{CaseRound.Total}, records {CaseRound.Records.Count}, patient {PatientRecordDatabase.CurrentPatient?.Code}, model {(sp && sp.Current ? sp.Current.name : "NONE")}");
            Finish();
        }
    }

    static void Wait(float s) => next = EditorApplication.timeSinceStartup + s;

    static void Click(UnityEngine.UI.Button b) { if (b) b.onClick.Invoke(); else throw new Exception("button missing"); }

    /// <summary>Uses the instruments like a player: the hand-held instruments are really moved (debugHeld + positions),
    /// so the skin target, the alcohol wipe on the skin, the laser aim, the cuff on/off and the bins run their real code.
    /// <paramref name="mistakes"/>: no ZERO first, wrong cuff, no rest, one BP reading, needle before the preparation,
    /// dry cotton wipe, wrong blood test.</summary>
    static void QueueRealExam(ExamStationsController c, bool mistakes)
    {
        var v = ExamSession.Vitals;
        var sp = c.spawner;
        void Q(string w, Action a, float t) => examQueue.Enqueue((w, a, t));
        void Shot(string file, Vector3 eye, Vector3 at) => ClaudeSceneCapture.Capture(Path.Combine(OutDir, file), eye, Quaternion.LookRotation(at - eye), 60f, null);
        BloodTool Tool(string name, Func<BloodTool, bool> ok = null) => Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(b => b.tool == name && (ok == null || ok(b)));
        string tag = mistakes ? "b" : "a";
        Q("panels before", () => log.AppendLine($"  panels at start of exam: {OpenPanels(c)}; toolbar {(c.toolbar ? c.toolbar.Showing : false)}"), 0.1f);
        Q("zoom", () =>
        {
            var z = Object.FindFirstObjectByType<ViewZoom>();
            if (!z) { log.AppendLine("  !! no ViewZoom on the rig"); return; }
            z.Raise(); z.StepCloser();
        }, 1.2f);
        Q("zoom check", () =>
        {
            var z = Object.FindFirstObjectByType<ViewZoom>();
            if (z) { log.AppendLine($"  zoom: lifted {z.Lifted:F2} m, moved {z.Moved.magnitude:F2} m (expected ~0.10 / ~0.12)"); z.ResetView(); }
        }, 1.5f);
        Q("zoom reset", () => { var z = Object.FindFirstObjectByType<ViewZoom>(); if (z) log.AppendLine($"  zoom after reset: lifted {z.Lifted:F2}, moved {z.Moved.magnitude:F2} (expected 0 / 0)"); }, 0.1f);
        Q("open anthro", () => c.DebugOpenStation("anthro"), 0.3f);
        if (mistakes) Q("step on before zero", () => { Click(c.btnStepOn); log.AppendLine($"  step on before ZERO → on scale {ExamSession.OnScale} (expected False)"); }, 0.5f);
        Q("zero", () => c.UseTool("scale_zero"), 0.3f);
        Q("step on scale", () => Click(c.btnStepOn), 5.4f);
        Q("weight rolling 1", () => log.AppendLine($"  scale while rolling: '{Plain(c.txtScaleLcd)}' measured {ExamSession.WeightMeasured} (expected False)"), 1.2f);
        Q("weight rolling 2", () => log.AppendLine($"  scale while rolling: '{Plain(c.txtScaleLcd)}' measured {ExamSession.WeightMeasured}"), 3.6f);
        Q("weight done", () => log.AppendLine($"  scale settled: '{Plain(c.txtScaleLcd)}' measured {ExamSession.WeightMeasured} (record {v.WeightKg})"), 0.1f);
        Q("shot scale", () => { var at = c.scaleSpot.position + Vector3.up * 1.0f; Shot($"exam_play_{tag}1_scale.png", at + new Vector3(-1.6f, 0.4f, -1.4f), at); }, 0.2f);
        Q("to stadiometer", () => Click(c.btnHeight), 7f);
        Q("pull plate", () => c.StartCoroutine(SimPull(c)), 3.5f);
        Q("plate check", () =>
        {
            var head = sp.Anim.GetBoneTransform(HumanBodyBones.Head);
            var body = sp.Current.GetComponent<PatientBodyInfo>();
            log.AppendLine($"  head plate: y {c.heightSlider.PlateY:F3}, limit {c.heightSlider.minY:F3}, head bone {head.position.y:F3} + top {(body ? body.headTopAboveHeadBone : -1):F3}, measured {ExamSession.HeightMeasured}, lcd '{Plain(c.txtScaleLcd)}'");
        }, 0.1f);
        Q("shot height", () => { var at = c.heightSlider.transform.position; Shot($"exam_play_{tag}2_height.png", at + new Vector3(-0.9f, 0.1f, -0.7f), at + Vector3.down * 0.15f); }, 0.2f);
        Q("save anthro", () => Click(c.btnSaveAnthro), 0.5f);
        Q("back to chair (auto)", () => { }, 7.5f);
        if (v.HasBP)
        {
            string cuff = mistakes ? (v.CorrectCuff == "M" ? "L" : "M") : v.CorrectCuff;
            BloodTool ct = null;
            Q("open bp", () => c.DebugOpenStation("bp"), 0.3f);
            Q("shot bp table", () => { var m = GameObject.Find("BP_Body"); if (m) { var at = m.transform.position; Shot($"exam_play_{tag}3a_bp_table.png", at + new Vector3(0.1f, 0.55f, 0.75f), at + new Vector3(0, -0.05f, 0.1f)); } }, 0.2f);
            if (!mistakes) Q("rest", () => Click(c.btnRest), c.restSeconds + 1f);
            Q("position", () => Click(c.btnPosition), 1.2f);
            Q("grab cuff " + cuff, () => { ct = Tool("cuff_" + cuff); ct.debugHeld = true; }, 0.2f);
            Q("cuff to the arm", () => { ct.transform.position += c.LeftUpperArmPoint() - ct.Tip(); }, 0.4f);
            Q("cuff check", () => log.AppendLine($"  cuff {cuff} on the arm {ExamSession.CuffOn}"), 0.1f);
            Q("shot cuff", () => { var at = c.LeftUpperArmPoint(); Shot($"exam_play_{tag}3_cuff.png", at + sp.seatPoint.forward * 0.9f + Vector3.up * 0.35f - sp.seatPoint.right * 0.4f, at); }, 0.2f);
            Q("START 1 (touch key)", () => { var tb = Object.FindObjectsByType<TouchButton3D>(FindObjectsSortMode.None).FirstOrDefault(b => b.action == "bp_start"); if (tb) tb.Press(); else c.UseTool("bp_start"); }, 7f);
            if (!mistakes) Q("START 2 (screen key)", () => c.UseTool("bp_start"), 7f);
            Q("save bp", () => Click(c.btnSaveBP), 0.6f);
            Q("bp saved", () => log.AppendLine($"  BP saved {ExamSession.BPSaved}, cuff still on arm {ExamSession.CuffOn} (expected True), BP done {ExamSession.BPDone} (expected False), status '{Plain(c.txtBPStatus)}'"), 0.1f);
            Q("take cuff off", () => { ct = Tool("cuff_" + cuff); ct.debugHeld = true; }, 0.4f);
            Q("cuff off check", () => log.AppendLine($"  cuff off the arm: on arm {ExamSession.CuffOn} (expected False), band visible {(c.cuffVisual ? c.cuffVisual.activeSelf : false)}"), 0.1f);
            Q("cuff back home", () => { ct.transform.position += ct.HomePosition - ct.Tip(); }, 0.5f);
            Q("cuff home check", () => { ct.debugHeld = false; log.AppendLine($"  cuff back on the monitor table: returned {ExamSession.CuffReturned}, BP done {ExamSession.BPDone}"); }, 0.3f);
        }
        if (v.NeedsBlood)
        {
            BloodTool wet = null, dry = null, needle = null;
            Q("open blood", () => c.DebugOpenStation("blood"), 0.2f);
            Q("shot tray", () => { var s = GameObject.Find("Blood_Collection_Set"); if (s) { var at = s.transform.position; Shot($"exam_play_{tag}4a_table.png", at + new Vector3(-0.8f, 0.55f, -0.25f), at + new Vector3(0, 0, -0.2f)); } }, 0.2f);
            Q("go bed", () => Click(c.btnGoBed), 12f);
            Q("sleeve", () =>
            {
                var body = sp.Current.GetComponent<PatientBodyInfo>();
                Vector3 site = c.Site(out var n, out var u);
                log.AppendLine($"  at the bed: long sleeve {(body ? body.hasLongSleeve : false)}, rolled {(body ? body.Roll : -1):F2}, site on skin {site:F3} (forearm r {(body ? body.forearmRadius : 0):F3}), target circle {(c.aimReticle ? c.aimReticle.activeSelf : false)}");
                Shot($"exam_play_{tag}4_bed.png", site + n * 0.55f + u * -0.25f + Vector3.Cross(n, u) * 0.2f, site);
            }, 0.2f);
            Q("gloves", () => { var g = Tool("gloves"); if (g) g.debugHeld = true; }, 0.6f);
            Q("gloves check", () => log.AppendLine($"  gloves on → {HandTouch.GlovesOn}, gloved hand meshes {HandTouch.GlovedRenderers} (left {Gloved("LeftHandAnchor")}, right {Gloved("RightHandAnchor")})"), 0.1f);
            if (mistakes) Q("needle too early", () => { c.UseTool("draw"); log.AppendLine($"  needle before tourniquet/alcohol → drawn {ExamSession.Drawn} (expected False)"); }, 0.5f);
            Q("tourniquet", () => { var t = Tool("tourniquet"); t.debugHeld = true; t.transform.position += c.TourniquetPoint() - t.Tip(); }, 0.5f);
            Q("tourniquet check", () => log.AppendLine($"  tourniquet {ExamSession.Tourniquet}"), 0.1f);
            Q("pick cotton", () =>
            {
                wet = Tool("cotton", b => b.gameObject.activeInHierarchy && b.cotton == BloodTool.Cotton.Dry);
                wet.debugHeld = true;
                if (mistakes) wet.transform.position += c.SitePoint() - wet.Tip();      // dry wipe first
            }, 0.4f);
            Q("cotton to alcohol", () => { wet.transform.position += c.alcoholBottleTop.position - wet.Tip(); }, 0.3f);
            Q("wet check", () => log.AppendLine($"  cotton wet {wet.cotton} (expected Wet), guide shown {(c.wipeGuide ? c.wipeGuide.activeSelf : false)}"), 0.1f);
            Q("wipe on the skin", () => c.StartCoroutine(SimWipe(c, wet, tag)), 4.2f);
            Q("wipe check", () => log.AppendLine($"  wipe progress {ExamSession.WipeProgress:F2}, alcohol done {ExamSession.Alcohol}, cotton {wet.cotton}, max depth into the arm {maxDepth * 100f:F1} cm (expected 0)"), 0.1f);
            Q("used swab → bin", () => { wet.transform.position += c.wastePoint.position - wet.Tip(); }, 0.3f);
            Q("swab bin check", () => { log.AppendLine($"  swab in the bin {ExamSession.SwabBinned}"); }, 0.1f);
            Q("needle", () =>
            {
                needle = Tool("needle"); needle.debugHeld = true;
                Vector3 site = c.Site(out var n, out var u);
                needle.transform.position += (site + n * 0.15f) - needle.Tip();
                needle.transform.rotation = Quaternion.LookRotation(-n, u);
            }, 0.3f);
            Q("aim check", () => { log.AppendLine($"  laser on the target {c.NeedleAimed}, laser shown {(c.needleLaser ? c.needleLaser.enabled : false)}"); var s = c.SitePoint(); Shot($"exam_play_{tag}4c_aim.png", s + new Vector3(-0.45f, 0.35f, -0.25f), s); }, 0.1f);
            Q("let go of the needle", () => { if (!c.NeedleAimed) needle.debugAimed = true; needle.debugHeld = false; }, 3.2f);
            Q("draw check", () => { log.AppendLine($"  drawn {ExamSession.Drawn}"); var s = c.SitePoint(); Shot($"exam_play_{tag}4d_needle_in.png", s + new Vector3(-0.4f, 0.3f, -0.2f), s); }, 0.1f);
            Q("needle out", () => { needle.debugHeld = true; }, 0.3f);
            Q("needle → sharps", () => { needle.transform.position += c.sharpsPoint.position - needle.Tip(); }, 0.3f);
            Q("sharps check", () => log.AppendLine($"  needle out {ExamSession.NeedleOut}, in sharps {ExamSession.Disposed}"), 0.1f);
            Q("dry cotton", () => { dry = Tool("cotton", b => b.gameObject.activeInHierarchy && b.cotton == BloodTool.Cotton.Dry && b != wet); dry.debugHeld = true; dry.transform.position += c.SitePoint() - dry.Tip(); }, 0.4f);
            Q("press check", () => log.AppendLine($"  cotton pressed {ExamSession.Released}, cotton {dry.cotton}"), 0.1f);
            Q("cotton → bin", () => { dry.transform.position += c.wastePoint.position - dry.Tip(); }, 1.8f);   // the blood goes into the tube (1.6 s) after the press
            Q("label", () =>
            {
                int k = 0;
                for (int i = 0; i < c.txtLabels.Length; i++) if (c.txtLabels[i].text.Contains(ExamSession.PatientCode)) k = i;
                Click(c.btnLabels[k]);
            }, 0.3f);
            Q("open analyzer", () => c.DebugOpenStation("analyzer"), 0.2f);
            Q("tube into analyzer", () => c.UseTool("tube"), 0.3f);
            if (mistakes) { Q("wrong test", () => Click(v.BloodTest == "lipid" ? c.btnTestGlucose : c.btnTestLipid), 0.3f); Q("run wrong", () => Click(c.btnRunTest), 5f); }
            Q("test", () => Click(v.BloodTest == "lipid" ? c.btnTestLipid : c.btnTestGlucose), 0.3f);
            Q("run", () => Click(c.btnRunTest), 5f);
            Q("save blood", () => Click(c.btnSaveBlood), 0.3f);
            Q("gloves off", () => { c.UseTool("gloves_off"); log.AppendLine($"  gloves off → {HandTouch.GlovesOn}, gloved meshes {HandTouch.GlovedRenderers}, clean-up done {ExamSession.BloodCleanUp}"); }, 0.3f);
        }
        Q("wait for the analysis tablet", () => { }, 11f);
        Q("analysis", () =>
        {
            var ap = c.analysisPanel;
            log.AppendLine($"  analysis tablet open {(ap ? ap.gameObject.activeSelf : false)}, station panels now: {OpenPanels(c)}, toolbar {(c.toolbar ? c.toolbar.Showing : false)}");
            if (ap && ap.gameObject.activeSelf) { ap.StartAnalysis(); Canvas.ForceUpdateCanvases(); }
        }, 0.5f);
        Q("analysis data", () => { var ap = c.analysisPanel; if (ap && ap.Analysing) { var t = ap.transform; Shot($"exam_play_{tag}7_analysis_data.png", t.position - t.forward * 1.25f, t.position); } }, 0.2f);
    }

    /// <summary>Case 3: weight only, then "สิ้นสุดการตรวจร่างกาย" on the toolbar (confirm) — the analysis must show only that.</summary>
    static void QueueEndEarly(ExamStationsController c)
    {
        void Q(string w, Action a, float t) => examQueue.Enqueue((w, a, t));
        Q("zero", () => c.UseTool("scale_zero"), 0.3f);
        Q("step on", () => Click(c.btnStepOn), 6f);
        Q("toolbar", () => log.AppendLine($"  toolbar shown {(c.toolbar ? c.toolbar.Showing : false)}"), 0.1f);
        Q("end?", () => c.toolbar.AskEnd(), 0.8f);
        Q("confirm text", () => { log.AppendLine($"  confirm: '{Plain(c.toolbar.txtConfirm)}'"); var t = c.toolbar.transform; ClaudeSceneCapture.Capture(Path.Combine(OutDir, "exam_play_c_toolbar_confirm.png"), t.position - t.forward * 0.6f, Quaternion.LookRotation(t.forward), 55f, null); }, 0.1f);
        Q("confirm", () => c.toolbar.ConfirmEnd(), 9f);
        Q("analysis", () =>
        {
            var ap = c.analysisPanel;
            log.AppendLine($"  ended early {ExamSession.EndedEarly}, analysis open {(ap ? ap.gameObject.activeSelf : false)}");
            if (ap && ap.gameObject.activeSelf) { ap.StartAnalysis(); Canvas.ForceUpdateCanvases(); log.AppendLine($"  analysis exam text: '{Plain(ap.txtExam)}'"); var t = ap.transform; ClaudeSceneCapture.Capture(Path.Combine(OutDir, "exam_play_c_analysis_partial.png"), t.position - t.forward * 1.25f, Quaternion.LookRotation(t.forward), 60f, null); }
        }, 0.5f);
    }

    static string Plain(TextMeshProUGUI t) => t ? System.Text.RegularExpressions.Regex.Replace(t.text, "<[^>]+>", "").Replace("\n", " / ") : "-";

    static int Gloved(string anchor)
    {
        int n = 0;
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == anchor)
                foreach (var r in t.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                    if (r.sharedMaterials.Length > 0 && r.sharedMaterials[0] && r.sharedMaterials[0].name.StartsWith("NitrileGlove")) n++;
        return n;
    }

    static string OpenPanels(ExamStationsController c)
    {
        var l = new List<string>();
        foreach (var (n, g) in new[] { ("anthro", c.panelAnthro), ("bp", c.panelBP), ("blood", c.panelBlood), ("analyzer", c.panelAnalyzer), ("emr", c.panelEMR) })
            if (g && g.activeSelf) l.Add(n);
        return l.Count == 0 ? "none" : string.Join(",", l);
    }

    static System.Collections.IEnumerator SimPull(ExamStationsController c)
    {
        var hs = c.heightSlider; if (!hs) yield break;
        float y = hs.topY;
        while (y > hs.minY - 0.08f) { y -= 0.7f * Time.deltaTime; hs.SetY(y); yield return null; }   // tries to go 8 cm into the head: clamped
    }

    static float maxDepth;

    /// <summary>Moves the wet cotton in circles around the site, pressing 1.5 cm "into" the arm: the instrument must stay on the skin.</summary>
    static System.Collections.IEnumerator SimWipe(ExamStationsController c, BloodTool cotton, string tag)
    {
        float t = 0; bool shot = false; maxDepth = 0f;
        var low = c.spawner.Anim.GetBoneTransform(HumanBodyBones.RightLowerArm); var hand = c.spawner.Anim.GetBoneTransform(HumanBodyBones.RightHand);
        var body = c.spawner.Current.GetComponent<PatientBodyInfo>();
        float R = body ? body.forearmRadius : 0.042f;
        while (t < 4f && !ExamSession.Alcohol)
        {
            t += Time.deltaTime;
            Vector3 site = c.Site(out var n, out var u);
            Vector3 w = Vector3.Cross(n, u);
            float a = t * Mathf.PI * 2f / 0.9f, r = 0.008f + 0.022f * Mathf.Clamp01(t / 2.5f);
            Vector3 want = site + (u * Mathf.Cos(a) + w * Mathf.Sin(a)) * r - n * 0.015f;
            cotton.transform.position += want - cotton.Tip();
            yield return null;
            // depth check after the tool's own update
            Vector3 p = cotton.Tip(), ab = hand.position - low.position;
            float k = Mathf.Clamp01(Vector3.Dot(p - low.position, ab) / ab.sqrMagnitude);
            float d = (p - (low.position + ab * k)).magnitude;
            maxDepth = Mathf.Max(maxDepth, R - d);
            if (!shot && t > 1.2f) { shot = true; Shot2($"exam_play_{tag}4b_wipe.png", site + n * 0.4f - u * 0.2f + w * 0.15f, site); }
        }
    }

    static void Shot2(string file, Vector3 eye, Vector3 at) => ClaudeSceneCapture.Capture(Path.Combine(OutDir, file), eye, Quaternion.LookRotation(at - eye), 55f, null);

    static void Finish()
    {
        EditorApplication.update -= Tick;
        SessionState.SetBool("ClaudeRoundPT", false);
        File.WriteAllText(Path.Combine(OutDir, "round_playtest.md"), log.ToString());
        Debug.Log("[RoundPT]\n" + log);
        EditorApplication.ExitPlaymode();
    }
}
