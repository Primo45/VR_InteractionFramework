using System.Collections.Generic;
using UnityEngine;

/// <summary>Carries the items the player put in the crate (3อ. 3ส. room) to the result scene.</summary>
public static class HealthChoiceSession
{
    public static bool HasResult { get; private set; }
    public static readonly List<string> Picked = new List<string>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { HasResult = false; Picked.Clear(); }

    public static void Set(IEnumerable<string> keys)
    {
        Picked.Clear(); Picked.AddRange(keys); HasResult = true;
    }

    public static void Clear() { HasResult = false; Picked.Clear(); }

    public struct Summary
    {
        public int Good, Bad, Score;
        public List<string> GoodNames, BadNames;
    }

    /// <summary>Score = share of healthy items among what was put in the crate (0–100).</summary>
    public static Summary Evaluate()
    {
        var s = new Summary { GoodNames = new List<string>(), BadNames = new List<string>() };
        foreach (var k in Picked)
        {
            if (!HealthChoiceCatalog.TryGet(k, out var e)) continue;
            if (e.Good) { s.Good++; s.GoodNames.Add(e.Thai); } else { s.Bad++; s.BadNames.Add(e.Thai); }
        }
        int n = s.Good + s.Bad;
        s.Score = n == 0 ? 0 : Mathf.RoundToInt(100f * s.Good / n);
        return s;
    }
}
