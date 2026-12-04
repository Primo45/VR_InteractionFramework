using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// The scoring rubric (เกณฑ์การให้คะแนน). Deterministic: the same play always gets the same score, and a
/// perfect play reaches 100 %. Loaded from &lt;persistentDataPath&gt;/scoring/rubric.json — the file is created
/// with the defaults below on first run, so teachers can edit weights / pass marks / extra criteria there
/// (the result screen shows the exact folder). The AI evaluator reads the same file.
/// </summary>
[Serializable]
public class ScoringRubric
{
    public int version = 1;

    [Header("Weights of one case (sum = 100)")]
    public float weightHistory = 30f;     // ซักประวัติ: ได้ข้อมูลสำคัญกี่ %
    public float weightColor = 40f;       // ประเมินสีปิงปอง
    public float weightHealth = 30f;      // เลือกสิ่งของ 3อ. 3ส.

    [Header("Pass marks for the 10-case round")]
    public int passTotal = 80;            // คะแนนรวมเฉลี่ยขั้นต่ำ (%)
    public int minCorrectCases = 8;       // ประเมินสีถูกอย่างน้อยกี่เคส
    public int minHistory = 70;           // ซักประวัติได้ข้อมูลสำคัญเฉลี่ยขั้นต่ำ (%)
    public int minHealth = 70;            // 3อ. 3ส. เฉลี่ยขั้นต่ำ (%)
    public int caseCount = 10;

    [Header("3อ. 3ส. item score")]
    // score = (healthy items / all items in the crate) x (groups covered / groups required)
    public string[] healthRequiredGroups = { "อาหาร", "ออกกำลังกาย", "อารมณ์", "บุหรี่", "สุรา" };

    [Header("Extra criteria for the AI (free text, one per line)")]
    public string[] extraCriteria =
    {
        "ผู้เล่นควรถามข้อมูลสำคัญให้ครบก่อนกดบันทึกแต่ละหัวข้อ",
        "การเลือกสีปิงปองต้องสอดคล้องกับค่าความดันโลหิต น้ำตาลในเลือด และภาวะแทรกซ้อนของผู้ป่วย",
    };

    // ------------------------------------------------------------------ loading
    static ScoringRubric current;
    public static ScoringRubric Current { get { if (current == null) current = Load(); return current; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => current = null;

    public static string Folder => Path.Combine(Application.persistentDataPath, "scoring");
    public static string FilePath => Path.Combine(Folder, "rubric.json");

    public static ScoringRubric Load()
    {
        var r = new ScoringRubric();
        try
        {
            Directory.CreateDirectory(Folder);
            if (File.Exists(FilePath)) JsonUtility.FromJsonOverwrite(File.ReadAllText(FilePath), r);
            else File.WriteAllText(FilePath, JsonUtility.ToJson(r, true));
        }
        catch (Exception e) { Debug.LogWarning("[Rubric] " + e.Message); }
        r.Normalise();
        return r;
    }

    public static void Reload() => current = Load();

    void Normalise()
    {
        float sum = weightHistory + weightColor + weightHealth;
        if (sum <= 0) { weightHistory = 30; weightColor = 40; weightHealth = 30; sum = 100; }
        weightHistory *= 100f / sum; weightColor *= 100f / sum; weightHealth *= 100f / sum;
        if (healthRequiredGroups == null || healthRequiredGroups.Length == 0) healthRequiredGroups = new[] { "อาหาร" };
        caseCount = Mathf.Clamp(caseCount, 1, 30);
    }

    /// <summary>Weighted score of one case (0-100).</summary>
    public int CaseTotal(int history, int color, int health) =>
        Mathf.RoundToInt((weightHistory * history + weightColor * color + weightHealth * health) / 100f);

    /// <summary>Human-readable rubric (shown in game and sent to the AI).</summary>
    public string Describe()
    {
        return
            $"คะแนนต่อเคส = ซักประวัติ {weightHistory:0}% + ประเมินสีปิงปอง {weightColor:0}% + เลือกสิ่งของ 3อ. 3ส. {weightHealth:0}%\n" +
            "• ซักประวัติ = ข้อมูลสำคัญที่ถามได้ ÷ ข้อมูลสำคัญทั้งหมดของผู้ป่วย (ซักครบ 6 หัวข้อแต่ไม่ถามข้อสำคัญ ก็ไม่ได้คะแนนส่วนนั้น)\n" +
            "• สีปิงปอง = 100% ถ้าถูก, ผิดหักตามระดับความรุนแรงที่ห่างจากสีที่ถูก 25% ต่อระดับ, ไม่เลือก = 0\n" +
            $"• 3อ. 3ส. = (ของที่จัดลงลังควรทำ/ไม่ควรทำถูก ÷ ของทั้งหมดที่จัด) × (หมวดที่ครอบคลุม ÷ {healthRequiredGroups.Length} หมวด: {string.Join(", ", healthRequiredGroups)})\n" +
            $"ผ่านเกณฑ์ทั้งรอบเมื่อ: คะแนนรวมเฉลี่ย ≥ {passTotal}%, ประเมินสีถูก ≥ {minCorrectCases}/{caseCount} เคส, ซักประวัติเฉลี่ย ≥ {minHistory}%, 3อ. 3ส. เฉลี่ย ≥ {minHealth}%\n" +
            "ได้ 100% เมื่อ: ถามข้อมูลสำคัญครบทุกข้อ + เลือกสีถูก + จัดของลงลังควรทำ/ไม่ควรทำถูกทุกชิ้นและครบทุกหมวด ทั้ง 10 เคส";
    }
}
