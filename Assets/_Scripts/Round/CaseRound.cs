using System.Collections.Generic;
using UnityEngine;
using JarColor = PingPongJarTrigger.JarColor;

/// <summary>
/// One training round = N different patients picked at random (default 10).
/// Scene 04 (exam) → Scene 05 (ping-pong + 3อ. 3ส.) → Scene 06 (result) → next case … → final summary.
/// While a round is active, PatientRecordDatabase always hands out the round's current patient.
/// </summary>
public static class CaseRound
{
    public const int DefaultCaseCount = 10;

    public class CaseRecord
    {
        public int Index;                 // 0-based position in the round
        public string Code, Name;
        public JarColor CorrectColor;
        public bool HasChoice;
        public JarColor ChosenColor;
        public bool ColorCorrect;
        public int ColorScore;            // 0-100 (0 when nothing was chosen)
        public bool HasHealth;
        public int HealthScore;           // 0-100
        public int HealthGood, HealthBad;
        // history taking
        public bool HasHistory;
        public int HistoryScore;          // key information obtained, 0-100
        public int HistoryAsked, HistoryTopicsSaved, HistoryKeyGot, HistoryKeyTotal, HistoryQuickSaves;
        public List<int> HistoryTopicsMissed = new List<int>();
        public List<int> HistoryTopicsFull = new List<int>();
        public List<string> HistoryMissedKey = new List<string>();
        public List<string> HealthGoodNames = new List<string>(), HealthBadNames = new List<string>(), HealthMissingGroups = new List<string>();
        public int Total;                 // weighted case score (ScoringRubric)
        // physical examination with the instruments
        public bool HasExam;
        public int ExamScore;             // required exams done − 10 per mistake, 0-100
        public string ExamMeasured = "";
        public List<string> ExamErrors = new List<string>(), ExamMissing = new List<string>(), ExamLog = new List<string>();
    }

    public struct Summary
    {
        public int Cases, Done, ColorCorrect;
        public int AvgColorScore, AvgHealthScore, AvgHistoryScore, AvgTotal;
        public bool Passed, PassColor, PassHealth, PassHistory, PassTotal;
        public int[] TopicMissCount;      // per history topic: cases where key information was not obtained
        public int QuickSaves;            // topics saved after asking at most one question while key info remained
    }

    static readonly List<string> codes = new List<string>();
    public static readonly List<CaseRecord> Records = new List<CaseRecord>();
    public static int Index { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { codes.Clear(); Records.Clear(); Index = 0; }

    public static bool Active => codes.Count > 0;
    public static int Total => codes.Count;
    public static int Number => Index + 1;
    public static bool IsLastCase => Active && Index >= codes.Count - 1;
    public static string CurrentCode => Active ? codes[Mathf.Clamp(Index, 0, codes.Count - 1)] : null;
    public static IReadOnlyList<string> Codes => codes;
    /// <summary>Every case of the round has a recorded result.</summary>
    public static bool Complete => Active && Records.Count >= codes.Count && IsLastCase;

    /// <summary>Starts a new round of <paramref name="count"/> different patients in random order.
    /// <paramref name="firstCode"/> (optional) is kept as case 1.</summary>
    public static void StartNew(int count = -1, string firstCode = null)
    {
        if (count <= 0) count = ScoringRubric.Current.caseCount;
        codes.Clear(); Records.Clear(); Index = 0;
        HistorySession.Clear(); ExamSession.Clear();
        var all = new List<string>();
        foreach (var p in PatientRecordDatabase.AllPatients) all.Add(p.Code);
        for (int i = all.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (all[i], all[j]) = (all[j], all[i]); }
        if (!string.IsNullOrEmpty(firstCode) && all.Remove(firstCode)) all.Insert(0, firstCode);
        for (int i = 0; i < Mathf.Min(count, all.Count); i++) codes.Add(all[i]);
        SelectCurrent();
        Debug.Log("[CaseRound] new round: " + string.Join(", ", codes));
    }

    /// <summary>Called by the exam scene: starts a round if none is running (or the last one is finished).</summary>
    public static void EnsureStarted()
    {
        if (!Active || Complete) StartNew();
        else SelectCurrent();
    }

    public static void SelectCurrent()
    {
        var p = PatientRecordDatabase.FindByCode(CurrentCode);
        if (p != null) PatientRecordDatabase.SelectPatient(p);
    }

    /// <summary>Moves to the next case. False when the round is already on its last case.</summary>
    public static bool Advance()
    {
        if (!Active || IsLastCase) return false;
        Index++;
        HistorySession.Clear(); ExamSession.Clear();
        SelectCurrent();
        return true;
    }

    public static void Reset() { codes.Clear(); Records.Clear(); Index = 0; }

    /// <summary>Stores (or replaces) the result of the current case.</summary>
    public static CaseRecord RecordCurrent(PatientRecordDatabase.PatientRecord p, CaseResultData.Result r, bool hasHealth, HealthChoiceSession.Summary h)
    {
        if (!Active || p == null || r == null) return null;
        var rec = new CaseRecord
        {
            Index = Index, Code = p.Code, Name = p.FullName, CorrectColor = p.CorrectColor,
            HasChoice = r.HasChoice, ColorCorrect = r.HasChoice && r.IsCorrect,
            ColorScore = Mathf.Max(0, r.Score),
            HasHealth = hasHealth, HealthScore = hasHealth ? h.Score : 0,
            HealthGood = hasHealth ? h.Good : 0, HealthBad = hasHealth ? h.Bad : 0,
        };
        if (hasHealth)
        {
            if (h.GoodNames != null) rec.HealthGoodNames = h.GoodNames;
            if (h.BadNames != null) rec.HealthBadNames = h.BadNames;
            if (h.MissingGroups != null) rec.HealthMissingGroups = h.MissingGroups;
        }
        if (HistorySession.HasData && HistorySession.PatientCode == p.Code)
        {
            var hs = HistorySession.Evaluate();
            rec.HasHistory = true; rec.HistoryScore = hs.Score; rec.HistoryAsked = hs.QuestionsAsked;
            rec.HistoryTopicsSaved = hs.TopicsSaved; rec.HistoryKeyGot = hs.KeyGot; rec.HistoryKeyTotal = hs.KeyTotal;
            rec.HistoryQuickSaves = hs.QuickSaves; rec.HistoryTopicsMissed = hs.TopicsMissed; rec.HistoryTopicsFull = hs.TopicsFull;
            rec.HistoryMissedKey = hs.MissedKeyQuestions;
        }
        if (ExamSession.HasData && ExamSession.PatientCode == p.Code)
        {
            var ex = ExamSession.Evaluate();
            rec.HasExam = true; rec.ExamScore = ex.Score; rec.ExamMeasured = ex.Measured;
            rec.ExamErrors = ex.Errors; rec.ExamMissing = ex.Missing; rec.ExamLog = new List<string>(ExamSession.Log);
        }
        rec.Total = ScoringRubric.Current.CaseTotal(rec.HistoryScore, rec.ColorScore, rec.HealthScore);
        if (r.HasChoice && System.Enum.TryParse(r.Chosen != null ? FindColorKey(r.Chosen) : "", out JarColor c)) rec.ChosenColor = c;
        Records.RemoveAll(x => x.Index == Index);
        Records.Add(rec);
        Records.Sort((a, b) => a.Index.CompareTo(b.Index));
        return rec;
    }

    static string FindColorKey(CaseResultData.ColorInfo info)
    {
        foreach (var kv in CaseResultData.Colors) if (kv.Value == info) return kv.Key.ToString();
        return "";
    }

    /// <summary>Round verdict. Pass = at least <paramref name="minCorrect"/> colours correct
    /// AND an average 3อ. 3ส. score of at least <paramref name="minHealthAvg"/> %.</summary>
    public static Summary Evaluate(int minCorrect, int minHealthAvg) => Evaluate(minCorrect, minHealthAvg, 0);

    /// <summary>Round verdict. Pass = at least <paramref name="minCorrect"/> colours correct, an average
    /// 3อ. 3ส. score of at least <paramref name="minHealthAvg"/> % and an average history (key information)
    /// score of at least <paramref name="minHistoryAvg"/> %.</summary>
    public static Summary Evaluate(int minCorrect, int minHealthAvg, int minHistoryAvg)
    {
        var s = new Summary { Cases = Mathf.Max(Total, Records.Count), Done = Records.Count, TopicMissCount = new int[HistorySession.TopicCount] };
        int colorSum = 0, healthSum = 0, histSum = 0;
        foreach (var r in Records)
        {
            if (r.ColorCorrect) s.ColorCorrect++;
            colorSum += r.ColorScore;
            healthSum += r.HealthScore;
            histSum += r.HistoryScore;
            foreach (var t in r.HistoryTopicsMissed) if (t >= 0 && t < s.TopicMissCount.Length) s.TopicMissCount[t]++;
            s.QuickSaves += r.HistoryQuickSaves;
        }
        int n = Mathf.Max(1, s.Cases);
        s.AvgColorScore = Mathf.RoundToInt((float)colorSum / n);
        s.AvgHealthScore = Mathf.RoundToInt((float)healthSum / n);
        s.AvgHistoryScore = Mathf.RoundToInt((float)histSum / n);
        s.AvgTotal = ScoringRubric.Current.CaseTotal(s.AvgHistoryScore, s.AvgColorScore, s.AvgHealthScore);
        s.PassColor = s.ColorCorrect >= minCorrect;
        s.PassHealth = s.AvgHealthScore >= minHealthAvg;
        s.PassHistory = s.AvgHistoryScore >= minHistoryAvg;
        s.PassTotal = s.AvgTotal >= ScoringRubric.Current.passTotal;
        s.Passed = s.Done >= s.Cases && s.PassColor && s.PassHealth && s.PassHistory && s.PassTotal;
        return s;
    }

    /// <summary>Round verdict with the pass marks of the current rubric (rubric.json).</summary>
    public static Summary Evaluate()
    {
        var r = ScoringRubric.Current;
        return Evaluate(r.minCorrectCases, r.minHealth, r.minHistory);
    }

#if UNITY_EDITOR
    /// <summary>Editor preview only: fills a fake finished round.</summary>
    public static void DebugFill(int count, int correct, System.Func<int, int> healthScore)
    {
        StartNew(count);
        for (int i = 0; i < count; i++)
        {
            Index = i;
            var p = PatientRecordDatabase.FindByCode(codes[i]);
            bool ok = i < correct;
            JarColor chosen = ok ? p.CorrectColor : (p.CorrectColor == JarColor.Yellow ? JarColor.Orange : JarColor.Yellow);
            var r = CaseResultData.Evaluate(p, true, chosen);
            int hs = healthScore(i);
            // history: ask everything except topic (i % 6) question 1 when i is odd
            HistorySession.Begin(p.Code);
            for (int t = 0; t < HistorySession.TopicCount; t++)
            {
                for (int q = 0; q < PatientHistoryDatabase.QuestionsPerTopic; q++)
                    if (!(i % 2 == 1 && (t == i % 6 || t == 4) && q == 1)) HistorySession.Ask(t, q);
                HistorySession.Save(t);
            }
            RecordCurrent(p, r, true, new HealthChoiceSession.Summary { Score = hs, Good = hs / 20, Bad = (100 - hs) / 20 });
            HistorySession.Clear();
        }
        Index = count - 1;
    }
#endif
}
