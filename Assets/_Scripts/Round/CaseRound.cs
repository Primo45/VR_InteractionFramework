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
    }

    public struct Summary
    {
        public int Cases, Done, ColorCorrect;
        public int AvgColorScore, AvgHealthScore, AvgTotal;
        public bool Passed, PassColor, PassHealth;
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
    public static void StartNew(int count = DefaultCaseCount, string firstCode = null)
    {
        codes.Clear(); Records.Clear(); Index = 0;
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
    public static Summary Evaluate(int minCorrect, int minHealthAvg)
    {
        var s = new Summary { Cases = Mathf.Max(Total, Records.Count), Done = Records.Count };
        int colorSum = 0, healthSum = 0;
        foreach (var r in Records)
        {
            if (r.ColorCorrect) s.ColorCorrect++;
            colorSum += r.ColorScore;
            healthSum += r.HealthScore;
        }
        int n = Mathf.Max(1, s.Cases);
        s.AvgColorScore = Mathf.RoundToInt((float)colorSum / n);
        s.AvgHealthScore = Mathf.RoundToInt((float)healthSum / n);
        s.AvgTotal = Mathf.RoundToInt((s.AvgColorScore + s.AvgHealthScore) / 2f);
        s.PassColor = s.ColorCorrect >= minCorrect;
        s.PassHealth = s.AvgHealthScore >= minHealthAvg;
        s.Passed = s.Done >= s.Cases && s.PassColor && s.PassHealth;
        return s;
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
            RecordCurrent(p, r, true, new HealthChoiceSession.Summary { Score = hs, Good = hs / 20, Bad = (100 - hs) / 20 });
        }
        Index = count - 1;
    }
#endif
}
