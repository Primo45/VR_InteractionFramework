// Play-mode smoke test of the 10-case round: Scene 04 → (answer) → Scene 06 → next … → final summary.
// Menu: Tools > Claude Look > Round: play test (10 cases)
using System.IO;
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ClaudeRoundPlayTest
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    static readonly StringBuilder log = new StringBuilder();
    static int step; static double next; static int loops; static string lastCode;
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
        else if (step == 5)   // 6-second banner done → arrows + next panel
        {
            var hp = Object.FindFirstObjectByType<HistoryTakingPanel>();
            var p = PatientRecordDatabase.CurrentPatient;
            if (hp) log.AppendLine($"  after 7 s: banner {hp.readyBanner.activeSelf}, arrows {hp.instrumentArrows.activeSelf}, next panel {(hp.nextPanel ? hp.nextPanel.activeSelf : false)}");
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

    static void Finish()
    {
        EditorApplication.update -= Tick;
        SessionState.SetBool("ClaudeRoundPT", false);
        File.WriteAllText(Path.Combine(OutDir, "round_playtest.md"), log.ToString());
        Debug.Log("[RoundPT]\n" + log);
        EditorApplication.ExitPlaymode();
    }
}
