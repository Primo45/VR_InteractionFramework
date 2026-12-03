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
        public int Precision;                      // healthy share of the crate (0-100)
        public int GroupsCovered, GroupsRequired;
        public List<string> GoodNames, BadNames, MissingGroups;
    }

    // post-its count toward the 3อ. 3ส. group they belong to
    static readonly Dictionary<string, string> PostitGroup = new Dictionary<string, string>
    {
        { "postit_bike", "ออกกำลังกาย" }, { "postit_stairs", "ออกกำลังกาย" },
        { "postit_breathing", "อารมณ์" }, { "postit_guitar", "อารมณ์" }, { "postit_sleep", "อารมณ์" },
        { "postit_dark_room", "อารมณ์" }, { "postit_hotline", "อารมณ์" },
    };

    /// <summary>
    /// Score = (healthy items ÷ all items in the crate) × (3อ. 3ส. groups covered by a healthy item ÷ groups required).
    /// 100 % = only healthy items and at least one from every required group (see ScoringRubric).
    /// </summary>
    public static Summary Evaluate()
    {
        var s = new Summary { GoodNames = new List<string>(), BadNames = new List<string>(), MissingGroups = new List<string>() };
        var covered = new HashSet<string>();
        foreach (var k in Picked)
        {
            if (!HealthChoiceCatalog.TryGet(k, out var e)) continue;
            if (e.Good)
            {
                s.Good++; s.GoodNames.Add(e.Thai);
                covered.Add(PostitGroup.TryGetValue(k, out var g) ? g : e.Group);
            }
            else { s.Bad++; s.BadNames.Add(e.Thai); }
        }
        var req = ScoringRubric.Current.healthRequiredGroups;
        s.GroupsRequired = req.Length;
        foreach (var g in req) { if (covered.Contains(g)) s.GroupsCovered++; else s.MissingGroups.Add(g); }
        int n = s.Good + s.Bad;
        float precision = n == 0 ? 0f : (float)s.Good / n;
        s.Precision = Mathf.RoundToInt(100f * precision);
        s.Score = Mathf.RoundToInt(100f * precision * s.GroupsCovered / Mathf.Max(1, s.GroupsRequired));
        return s;
    }
}
