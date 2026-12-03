using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Everything recorded in a 10-case round, as JSON: saved to &lt;persistentDataPath&gt;/scoring/results/ and
/// sent to the AI evaluator. Teachers can collect these files to review players.
/// </summary>
[Serializable]
public class RoundReport
{
    [Serializable]
    public class AskedQuestion { public string topic, question, answer; public bool key; }

    [Serializable]
    public class CaseEntry
    {
        public int number;
        public string code, patient, correctColor, chosenColor;
        public bool colorCorrect;
        public int colorScore, historyScore, healthScore, total;
        public int historyQuestionsAsked, historyTopicsSaved, historyKeyGot, historyKeyTotal, historyQuickSaves;
        public List<string> historyMissedKeyQuestions = new List<string>();
        public List<string> healthGood = new List<string>(), healthBad = new List<string>(), healthMissingGroups = new List<string>();
        // physical examination (instruments): measured values, mistakes, missing required exams, step log
        public int examScore;
        public string examMeasured;
        public List<string> examErrors = new List<string>(), examMissing = new List<string>(), examSteps = new List<string>();
    }

    public string game = "PingPong 7 Colors VR";
    public string playedAt;
    public string rubricText;
    public List<string> extraCriteria = new List<string>();
    public int cases, colorCorrect, avgColor, avgHistory, avgHealth, avgTotal;
    public bool passed, passTotal, passColor, passHistory, passHealth;
    public List<CaseEntry> caseList = new List<CaseEntry>();

    public static RoundReport Build()
    {
        var rb = ScoringRubric.Current;
        var s = CaseRound.Evaluate();
        var r = new RoundReport
        {
            playedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            rubricText = rb.Describe(),
            cases = s.Cases, colorCorrect = s.ColorCorrect,
            avgColor = s.AvgColorScore, avgHistory = s.AvgHistoryScore, avgHealth = s.AvgHealthScore, avgTotal = s.AvgTotal,
            passed = s.Passed, passTotal = s.PassTotal, passColor = s.PassColor, passHistory = s.PassHistory, passHealth = s.PassHealth,
        };
        if (rb.extraCriteria != null) r.extraCriteria.AddRange(rb.extraCriteria);
        foreach (var c in CaseRound.Records)
        {
            r.caseList.Add(new CaseEntry
            {
                number = c.Index + 1, code = c.Code, patient = c.Name,
                correctColor = CaseResultData.Colors[c.CorrectColor].Name,
                chosenColor = c.HasChoice ? CaseResultData.Colors[c.ChosenColor].Name : "ไม่ได้เลือก",
                colorCorrect = c.ColorCorrect, colorScore = c.ColorScore,
                historyScore = c.HistoryScore, healthScore = c.HealthScore, total = c.Total,
                historyQuestionsAsked = c.HistoryAsked, historyTopicsSaved = c.HistoryTopicsSaved,
                historyKeyGot = c.HistoryKeyGot, historyKeyTotal = c.HistoryKeyTotal, historyQuickSaves = c.HistoryQuickSaves,
                historyMissedKeyQuestions = new List<string>(c.HistoryMissedKey),
                healthGood = new List<string>(c.HealthGoodNames), healthBad = new List<string>(c.HealthBadNames),
                healthMissingGroups = new List<string>(c.HealthMissingGroups),
                examScore = c.ExamScore, examMeasured = c.ExamMeasured,
                examErrors = new List<string>(c.ExamErrors), examMissing = new List<string>(c.ExamMissing), examSteps = new List<string>(c.ExamLog),
            });
        }
        return r;
    }

    public string ToJson() => JsonUtility.ToJson(this, true);

    /// <summary>Saves the report; returns the file path (or null).</summary>
    public string Save()
    {
        try
        {
            string dir = Path.Combine(ScoringRubric.Folder, "results");
            Directory.CreateDirectory(dir);
            string path = Path.Combine(dir, "round_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".json");
            File.WriteAllText(path, ToJson());
            return path;
        }
        catch (Exception e) { Debug.LogWarning("[RoundReport] " + e.Message); return null; }
    }
}
