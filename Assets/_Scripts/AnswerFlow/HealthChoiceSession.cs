using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Carries what the player sorted in the 3อ. 3ส. room to the result scene: the items put in the "ควรทำ" crate
/// (Picked) and in the "ไม่ควรทำ" crate (Rejected).
/// </summary>
public static class HealthChoiceSession
{
    public static bool HasResult { get; private set; }
    public static readonly List<string> Picked = new List<string>();     // ลัง "ควรทำ"
    public static readonly List<string> Rejected = new List<string>();   // ลัง "ไม่ควรทำ"

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { HasResult = false; Picked.Clear(); Rejected.Clear(); }

    /// <summary>Only the "ควรทำ" crate (kept for older callers and editor previews).</summary>
    public static void Set(IEnumerable<string> keys) => Set(keys, null);

    public static void Set(IEnumerable<string> shouldDo, IEnumerable<string> shouldNotDo)
    {
        Picked.Clear(); Rejected.Clear();
        if (shouldDo != null) Picked.AddRange(shouldDo);
        if (shouldNotDo != null) Rejected.AddRange(shouldNotDo);
        HasResult = true;
    }

    public static void Clear() { HasResult = false; Picked.Clear(); Rejected.Clear(); }

    public struct Summary
    {
        public int Good, Bad, Score;               // Good = sorted correctly, Bad = sorted wrongly (both crates)
        public int Precision;                      // share sorted correctly (0-100)
        public int GroupsCovered, GroupsRequired;
        public int DoRight, DoWrong;               // ลัง "ควรทำ": healthy items / items that should be avoided
        public int NotDoRight, NotDoWrong;         // ลัง "ไม่ควรทำ": items that should be avoided / healthy items
        public List<string> GoodNames, BadNames, MissingGroups;
        public List<string> DoRightNames, DoWrongNames, NotDoRightNames, NotDoWrongNames;
    }

    // post-its count toward the 3อ. 3ส. group they belong to
    static readonly Dictionary<string, string> PostitGroup = new Dictionary<string, string>
    {
        { "postit_bike", "ออกกำลังกาย" }, { "postit_stairs", "ออกกำลังกาย" }, { "postit_elevator", "ออกกำลังกาย" },
        { "postit_no_warmup", "ออกกำลังกาย" }, { "postit_sofa_tv", "ออกกำลังกาย" },
        { "postit_breathing", "อารมณ์" }, { "postit_guitar", "อารมณ์" }, { "postit_sleep", "อารมณ์" },
        { "postit_dark_room", "อารมณ์" }, { "postit_hotline", "อารมณ์" }, { "postit_phone_late", "อารมณ์" },
        { "postit_stress_drink", "สุรา" }, { "postit_buffet", "อาหาร" }, { "postit_late_eating", "อาหาร" },
    };

    static string GroupOf(string key, HealthChoiceCatalog.Entry e) => PostitGroup.TryGetValue(key, out var g) ? g : e.Group;

    /// <summary>
    /// Every item placed in a crate is judged: healthy → "ควรทำ", should be avoided → "ไม่ควรทำ".
    /// Score = (items sorted correctly ÷ items placed) × (3อ. 3ส. groups with at least one correctly sorted item ÷ groups required).
    /// 100 % = every placed item in the right crate and every required group covered (see ScoringRubric).
    /// </summary>
    public static Summary Evaluate()
    {
        var s = new Summary
        {
            GoodNames = new List<string>(), BadNames = new List<string>(), MissingGroups = new List<string>(),
            DoRightNames = new List<string>(), DoWrongNames = new List<string>(), NotDoRightNames = new List<string>(), NotDoWrongNames = new List<string>(),
        };
        var covered = new HashSet<string>();
        foreach (var k in Picked)
        {
            if (!HealthChoiceCatalog.TryGet(k, out var e)) continue;
            if (e.Good) { s.DoRight++; s.DoRightNames.Add(e.Thai); s.GoodNames.Add(e.Thai + " (ควรทำ)"); covered.Add(GroupOf(k, e)); }
            else { s.DoWrong++; s.DoWrongNames.Add(e.Thai); s.BadNames.Add(e.Thai + " (ใส่ลังควรทำ แต่ควรหลีกเลี่ยง)"); }
        }
        foreach (var k in Rejected)
        {
            if (!HealthChoiceCatalog.TryGet(k, out var e)) continue;
            if (!e.Good) { s.NotDoRight++; s.NotDoRightNames.Add(e.Thai); s.GoodNames.Add(e.Thai + " (ไม่ควรทำ)"); covered.Add(GroupOf(k, e)); }
            else { s.NotDoWrong++; s.NotDoWrongNames.Add(e.Thai); s.BadNames.Add(e.Thai + " (ใส่ลังไม่ควรทำ แต่เป็นสิ่งที่ควรทำ)"); }
        }
        s.Good = s.DoRight + s.NotDoRight;
        s.Bad = s.DoWrong + s.NotDoWrong;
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
