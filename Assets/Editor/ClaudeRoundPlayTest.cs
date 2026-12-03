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

    [MenuItem("Tools/Claude Look/Round: play test (10 cases)")]
    public static void Run()
    {
        if (EditorApplication.isPlaying) return;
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

    /// <summary>Uses the instruments like a player (hand actions are simulated: buttons touched, plate pulled, swab wiped,
    /// tools brought to their targets). <paramref name="mistakes"/>: no ZERO first, wrong cuff, no rest, one BP reading,
    /// needle before the preparation, wrong blood test.</summary>
    static void QueueRealExam(ExamStationsController c, bool mistakes)
    {
        var v = ExamSession.Vitals;
        var sp = c.spawner;
        void Q(string w, Action a, float t) => examQueue.Enqueue((w, a, t));
        void Shot(string file, Vector3 eye, Vector3 at) => ClaudeSceneCapture.Capture(Path.Combine(OutDir, file), eye, Quaternion.LookRotation(at - eye), 60f, null);
        string tag = mistakes ? "b" : "a";
        Q("panels before", () => log.AppendLine($"  panels at start of exam: {OpenPanels(c)}; folder visible {(Object.FindFirstObjectByType<HistoryTakingPanel>() != null)}"), 0.1f);
        Q("open anthro", () => c.DebugOpenStation("anthro"), 0.3f);
        Q("panels anthro", () => log.AppendLine($"  at the scale: {OpenPanels(c)}"), 0.1f);
        if (mistakes) Q("step on before zero", () => { Click(c.btnStepOn); log.AppendLine($"  step on before ZERO → on scale {ExamSession.OnScale} (expected False)"); }, 0.5f);
        Q("zero", () => c.UseTool("scale_zero"), 0.3f);
        Q("step on scale", () => Click(c.btnStepOn), 8.5f);
        Q("shot scale", () => { var at = c.scaleSpot.position + Vector3.up * 1.0f; Shot($"exam_play_{tag}1_scale.png", at + new Vector3(-1.6f, 0.4f, -1.4f), at); }, 0.2f);
        Q("to stadiometer", () => Click(c.btnHeight), 7f);
        Q("pull plate", () => c.StartCoroutine(SimPull(c)), 3.5f);
        Q("plate check", () => log.AppendLine($"  head plate: y {c.heightSlider.PlateY:F3}, limit (head) {c.heightSlider.minY:F3}, measured {ExamSession.HeightMeasured}"), 0.1f);
        Q("shot height", () => { var at = c.stadiometerSpot.position + Vector3.up * 1.0f; Shot($"exam_play_{tag}2_height.png", at + new Vector3(-1.4f, 0.5f, -1.5f), at); }, 0.2f);
        Q("save anthro", () => Click(c.btnSaveAnthro), 0.5f);
        Q("shot bmi", () => { if (c.bmiPointer) { var t = c.bmiPointer.transform; Shot($"exam_play_{tag}2b_bmi.png", t.position - t.forward * 0.9f + Vector3.up * 0.15f, t.position - t.right * 0.2f); } }, 0.2f);
        Q("back to chair (auto)", () => { }, 7.5f);
        if (v.HasBP)
        {
            string cuff = mistakes ? (v.CorrectCuff == "M" ? "L" : "M") : v.CorrectCuff;
            Q("open bp", () => c.DebugOpenStation("bp"), 0.3f);
            Q("panels bp", () => log.AppendLine($"  at the BP monitor: {OpenPanels(c)}"), 0.1f);
            if (!mistakes) Q("rest", () => Click(c.btnRest), c.restSeconds + 1f);
            Q("position", () => Click(c.btnPosition), 1.2f);
            Q("cuff " + cuff + " to the arm", () => c.UseTool("cuff_" + cuff), 0.5f);
            Q("shot cuff", () => { var at = sp.seatPoint.position + Vector3.up * 0.35f; Shot($"exam_play_{tag}3_cuff.png", at + sp.seatPoint.forward * 1.0f + Vector3.up * 0.3f + sp.seatPoint.right * -0.5f, at); }, 0.2f);
            Q("START 1", () => c.UseTool("bp_start"), 7f);
            if (!mistakes) Q("START 2", () => c.UseTool("bp_start"), 7f);
            Q("save bp", () => Click(c.btnSaveBP), 0.5f);
        }
        if (v.NeedsBlood)
        {
            Q("open blood", () => c.DebugOpenStation("blood"), 0.2f);
            Q("go bed", () => Click(c.btnGoBed), 10f);
            Q("shot bed", () => { var at = c.bedSeat.position + Vector3.up * 0.3f; Shot($"exam_play_{tag}4_bed.png", at + new Vector3(-1.5f, 0.5f, 0.3f), at); }, 0.2f);
            Q("gloves", () => { c.UseTool("gloves"); log.AppendLine($"  gloves on → hand tint {HandTouch.GlovesOn}"); }, 0.3f);
            if (mistakes) Q("needle too early", () => { c.UseTool("draw"); log.AppendLine($"  needle before tourniquet/alcohol → drawn {ExamSession.Drawn} (expected False)"); }, 0.5f);
            Q("tourniquet", () => c.UseTool("tourniquet"), 0.3f);
            Q("wipe", () => c.StartCoroutine(SimWipe(c, tag)), 3.2f);
            Q("wipe check", () => log.AppendLine($"  wipe progress {ExamSession.WipeProgress:F2}, alcohol done {ExamSession.Alcohol}"), 0.1f);
            Q("draw", () => c.UseTool("draw"), 3f);
            Q("release (cotton)", () => c.UseTool("release"), 0.3f);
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
            Q("shot analyzer", () => { if (c.panelAnalyzer) c.panelAnalyzer.SetActive(true); var t = c.panelAnalyzer ? c.panelAnalyzer.transform : c.txtAnalyzerLcd.transform; Shot($"exam_play_{tag}5_analyzer.png", t.position - t.forward * 1.1f, t.position); }, 0.2f);
            Q("needle → sharps", () => c.UseTool("dispose"), 0.3f);
            Q("swab → bin", () => c.UseTool("waste_alcohol"), 0.3f);
            Q("cotton → bin", () => c.UseTool("waste_cotton"), 0.3f);
            Q("gloves off", () => { c.UseTool("gloves_off"); log.AppendLine($"  gloves off → hand tint {HandTouch.GlovesOn}, clean-up done {ExamSession.BloodCleanUp}"); }, 0.3f);
        }
        Q("wait for the analysis tablet", () => { }, 9f);
        Q("analysis", () =>
        {
            var ap = c.analysisPanel;
            log.AppendLine($"  analysis tablet open {(ap ? ap.gameObject.activeSelf : false)}, station panels now: {OpenPanels(c)}");
            if (ap && ap.gameObject.activeSelf)
            {
                var t = ap.transform; Shot($"exam_play_{tag}6_analysis_intro.png", t.position - t.forward * 1.25f, t.position);
                ap.StartAnalysis(); Canvas.ForceUpdateCanvases();
            }
        }, 0.5f);
        Q("analysis data", () => { var ap = c.analysisPanel; if (ap && ap.Analysing) { var t = ap.transform; Shot($"exam_play_{tag}7_analysis_data.png", t.position - t.forward * 1.25f, t.position); } }, 0.2f);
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

    static System.Collections.IEnumerator SimWipe(ExamStationsController c, string tag)
    {
        float t = 0; bool shot = false;
        while (t < 3f && !ExamSession.Alcohol)
        {
            t += Time.deltaTime;
            c.NoteToolHeld("alcohol");
            var site = c.ArmPoint();
            float a = t * Mathf.PI * 2f / 0.8f, r = 0.012f + 0.02f * Mathf.Clamp01(t / 2f);
            c.WipeSample(site + new Vector3(Mathf.Cos(a) * r, 0.02f, Mathf.Sin(a) * r));
            if (!shot && t > 0.9f) { shot = true; Shot2($"exam_play_{tag}4b_wipe.png", site + new Vector3(-0.55f, 0.45f, 0.25f), site); }
            yield return null;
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
