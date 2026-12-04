using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Final screen of a 10-case round, shown on the result tablet after the last case:
/// one row per case + averages + pass / fail against the criteria below.
/// </summary>
public class RoundSummaryPanel : MonoBehaviour
{
    // pass marks come from ScoringRubric (rubric.json); these mirror it for other scripts
    public int minCorrectCases => ScoringRubric.Current.minCorrectCases;
    public int minHealthAverage => ScoringRubric.Current.minHealth;
    public int minHistoryAverage => ScoringRubric.Current.minHistory;

    [Header("UI")]
    public TextMeshProUGUI txtTitle;
    public TextMeshProUGUI txtVerdict;
    public Image imgVerdict;
    public TextMeshProUGUI txtHeader;
    public TextMeshProUGUI[] rows;
    public Image[] rowBg;
    public TextMeshProUGUI txtStats, txtCriteria, txtFeedback;
    public Image imgRing;
    public TextMeshProUGUI txtRing;
    public Button btnRestart;
    [Tooltip("Where the rubric / AI settings / results are, and what extra data the AI asked for")]
    public TextMeshProUGUI txtDataInfo;

    [Header("Flow")]
    public string restartScene = "Scene_04_PhysicalExam";
    public AudioSource clickSound;

    static readonly Color Green = new Color(0.16f, 0.66f, 0.38f), Red = new Color(0.89f, 0.36f, 0.22f), Amber = new Color(0.98f, 0.66f, 0.15f);

    readonly List<GameObject> hidden = new List<GameObject>();

    void Awake()
    {
        if (btnRestart != null) btnRestart.onClick.AddListener(Restart);
    }

    /// <summary>Hides the case tablet content and shows the round summary.</summary>
    public void Show()
    {
        hidden.Clear();
        if (transform.parent != null)
            foreach (Transform t in transform.parent)
                if (t != transform && t.gameObject.activeSelf) { hidden.Add(t.gameObject); t.gameObject.SetActive(false); }
        gameObject.SetActive(true);
        Fill();
        if (!Application.isPlaying) return;           // editor previews: no files / no network
        reportPath = RoundReport.Build().Save();
        AIKnowledge.EnsureFolder();
        RunAI();
    }

    string reportPath, localAnalysis, aiText;
    AIEvaluator ai;

    void RunAI()
    {
        if (!ai) ai = GetComponent<AIEvaluator>();
        if (!ai) ai = gameObject.AddComponent<AIEvaluator>();
        aiText = "<b>AI:</b> <color=#6B7685>กำลังวิเคราะห์ผลการเล่น…</color>";
        UpdateTexts(null);
        ai.Evaluate(RoundReport.Build(), (res, err) =>
        {
            if (res != null) { aiText = "<b>การประเมินโดย AI</b>\n" + AIEvaluator.Format(res); UpdateTexts(res.missing_data); }
            else { aiText = $"<b>AI:</b> <color=#8A93A0>{err}</color>"; UpdateTexts(null); }
        });
    }

    void UpdateTexts(string[] missing)
    {
        Set(txtFeedback, (localAnalysis ?? "") + (string.IsNullOrEmpty(aiText) ? "" : "\n\n" + aiText));
        var sb = new StringBuilder();
        sb.Append("<b>ไฟล์เกณฑ์ / ตั้งค่า AI / ผลการเล่น:</b> ").Append(ScoringRubric.Folder.Replace('\\', '/'));
        sb.Append("\n• rubric.json = น้ำหนักคะแนน เกณฑ์ผ่าน และเกณฑ์เพิ่มเติม (extraCriteria)   • ai_config.json = ใส่ apiKey ของ AI ฟรี   • results/ = ผลการเล่นแต่ละรอบ");
        sb.Append("\n• knowledge/ = คลังความรู้ของ AI (เกณฑ์ 7 สี, 3อ. 3ลด, การซักประวัติ, เวชระเบียน 30 ราย) เพิ่ม/แก้ไฟล์ .txt ได้");
        if (AIEvaluator.LastKnowledgeFiles != null && AIEvaluator.LastKnowledgeFiles.Count > 0)
            sb.Append("\n<color=#6B7685>AI ใช้ข้อมูลจาก: ").Append(string.Join(", ", AIEvaluator.LastKnowledgeFiles)).Append("</color>");
        if (missing != null && missing.Length > 0)
            sb.Append("\n<color=#E0901F><b>AI ต้องการข้อมูลเพิ่ม:</b></color> ").Append(string.Join(" · ", missing)).Append("  → เพิ่มเป็นไฟล์ .txt ในโฟลเดอร์ knowledge/ หรือใน extraCriteria ของ rubric.json");
        Set(txtDataInfo, sb.ToString());
    }

    public void Fill()
    {
        var s = CaseRound.Evaluate();
        var rb = ScoringRubric.Current;
        Set(txtTitle, $"<b>สรุปผลรวม {s.Cases} เคส</b>");
        Set(txtVerdict, s.Passed ? "ผ่านเกณฑ์" : "ไม่ผ่านเกณฑ์");
        if (imgVerdict) imgVerdict.color = s.Passed ? Green : Red;

        Set(txtHeader, Row("#", "ผู้ป่วย", "สีที่ถูกต้อง", "สีที่เลือก", "ผล", "3อ.3ส.", "ประวัติ"));
        for (int i = 0; i < (rows?.Length ?? 0); i++)
        {
            if (rows[i] == null) continue;
            var rec = i < CaseRound.Records.Count ? CaseRound.Records[i] : null;
            bool show = i < s.Cases;
            rows[i].gameObject.SetActive(show);
            if (rowBg != null && i < rowBg.Length && rowBg[i] != null) rowBg[i].gameObject.SetActive(show);
            if (!show) continue;
            if (rec == null) { rows[i].text = Row((i + 1).ToString(), "<color=#8A93A0>ยังไม่ได้ทำ</color>", "", "", "", "", ""); continue; }
            var correct = CaseResultData.Colors[rec.CorrectColor];
            string chosen = rec.HasChoice ? Ball(CaseResultData.Colors[rec.ChosenColor]) : "<color=#8A93A0>ไม่ได้เลือก</color>";
            string verdict = rec.ColorCorrect ? "<color=#28A862><b>ถูก</b></color>" : "<color=#E05A38><b>ผิด</b></color>";
            string hc = rec.HasHealth ? $"<color={ScoreHex(rec.HealthScore)}><b>{rec.HealthScore}%</b></color>" : "<color=#8A93A0>–</color>";
            string hx = rec.HasHistory ? $"<color={ScoreHex(rec.HistoryScore)}><b>{rec.HistoryScore}%</b></color>" : "<color=#8A93A0>–</color>";
            rows[i].text = Row((i + 1).ToString(), $"<b>{rec.Code}</b> <size=78%>{ShortName(rec.Name)}</size>", Ball(correct), chosen, verdict, hc, hx);
        }

        Set(txtStats,
            $"ประเมินสีปิงปองถูก  <b>{s.ColorCorrect} / {s.Cases}</b> เคส\n" +
            $"คะแนนสีปิงปองเฉลี่ย  <b><color={ScoreHex(s.AvgColorScore)}>{s.AvgColorScore}%</color></b>\n" +
            $"คะแนนจัดสิ่งของ 3อ. 3ส. เฉลี่ย  <b><color={ScoreHex(s.AvgHealthScore)}>{s.AvgHealthScore}%</color></b>\n" +
            $"ซักประวัติได้ข้อมูลสำคัญเฉลี่ย  <b><color={ScoreHex(s.AvgHistoryScore)}>{s.AvgHistoryScore}%</color></b>");
        Set(txtCriteria,
            "<b>เกณฑ์ผ่าน</b>\n" +
            $"{Mark(s.PassTotal)} คะแนนรวมเฉลี่ยไม่ต่ำกว่า {rb.passTotal}%  (ได้ {s.AvgTotal}%)\n" +
            $"{Mark(s.PassColor)} ประเมินสีถูกอย่างน้อย {minCorrectCases} ใน {s.Cases} เคส\n" +
            $"{Mark(s.PassHealth)} คะแนน 3อ. 3ส. เฉลี่ยไม่ต่ำกว่า {minHealthAverage}%\n" +
            $"{Mark(s.PassHistory)} ซักประวัติได้ข้อมูลสำคัญเฉลี่ยไม่ต่ำกว่า {minHistoryAverage}%");
        localAnalysis = Analysis(s);
        UpdateTexts(null);
        if (imgRing) { imgRing.fillAmount = s.AvgTotal / 100f; imgRing.color = s.Passed ? Green : s.AvgTotal >= 50 ? Amber : Red; }
        Set(txtRing, $"{s.AvgTotal}<size=55%>%</size>");
    }

    /// <summary>Strengths / misses / pain points from everything recorded during the round.</summary>
    string Analysis(CaseRound.Summary s)
    {
        var topics = PatientHistoryDatabase.Topics;
        var sb = new StringBuilder();
        sb.Append(s.Passed ? "<b><color=#28A862>ยอดเยี่ยม! ผ่านเกณฑ์การประเมินทั้งรอบ</color></b>\n" : "<b><color=#E05A38>ยังไม่ผ่านเกณฑ์ ลองทบทวนแล้วเริ่มรอบใหม่</color></b>\n");

        // strengths
        var strong = new List<string>();
        int withHistory = 0; foreach (var r in CaseRound.Records) if (r.HasHistory) withHistory++;
        if (withHistory > 0)
            for (int t = 0; t < topics.Length; t++) if (s.TopicMissCount[t] == 0) strong.Add(topics[t].Title);
        if (s.ColorCorrect >= minCorrectCases) strong.Add($"ประเมินสีถูก {s.ColorCorrect} เคส");
        if (s.AvgHealthScore >= 80) strong.Add("จัดสิ่งของ 3อ. 3ส. ลงลังควรทำ / ไม่ควรทำ ได้ถูกต้อง");
        sb.Append("<b><color=#28A862>จุดแข็ง:</color></b> ").Append(strong.Count > 0 ? string.Join(", ", strong) : "–").Append('\n');

        // misses: topics where key information was most often not obtained
        var miss = new List<(int t, int n)>();
        for (int t = 0; t < topics.Length; t++) if (s.TopicMissCount[t] > 0) miss.Add((t, s.TopicMissCount[t]));
        miss.Sort((x, y) => y.n.CompareTo(x.n));
        var missText = new List<string>();
        for (int i = 0; i < miss.Count && i < 3; i++) missText.Add($"{topics[miss[i].t].Title} ({miss[i].n} เคส)");
        int wrong = s.Done - s.ColorCorrect;
        if (wrong > 0) missText.Add($"ประเมินสีผิด {wrong} เคส");
        sb.Append("<b><color=#E05A38>จุดที่พลาด:</color></b> ").Append(missText.Count > 0 ? string.Join(", ", missText) : "–").Append('\n');

        // pain points: patterns in how the player worked
        var pain = new List<string>();
        if (s.QuickSaves > 0) pain.Add($"บันทึกหัวข้อหลังถามเพียงข้อเดียว ทั้งที่ยังมีข้อมูลสำคัญ {s.QuickSaves} ครั้ง");
        if (miss.Count > 0) pain.Add($"ควรถามให้ครบในหัวข้อ{topics[miss[0].t].Title}ก่อนกดบันทึก");
        if (s.AvgHealthScore < minHealthAverage) pain.Add("จัดสิ่งของลงลังควรทำ / ไม่ควรทำ ตามหลัก 3อ. 3ส. ยังไม่ถูกต้อง");
        if (!s.PassColor) pain.Add("ทบทวนเกณฑ์ค่าความดัน น้ำตาล และ BMI ของแต่ละกลุ่มสี");
        sb.Append("<b><color=#E0901F>Pain points:</color></b> ").Append(pain.Count > 0 ? string.Join(" · ", pain) : "ไม่พบ");
        return sb.ToString();
    }

    public void Restart()
    {
        CaseRound.Reset();
        HealthChoiceSession.Clear();
        HistorySession.Clear();
        AssessmentSession.Clear();
        ScoringRubric.Reload();
        StartCoroutine(Load());
    }

    IEnumerator Load()
    {
        if (clickSound != null) { clickSound.Play(); yield return new WaitForSeconds(0.2f); }
        SceneManager.LoadScene(restartScene);
    }

    static string Row(string n, string patient, string correct, string chosen, string verdict, string health, string history) =>
        $"{n}<pos=4%>{patient}<pos=40%>{correct}<pos=56%>{chosen}<pos=72%>{verdict}<pos=79%>{health}<pos=90%>{history}";

    /// <summary>Keeps long Thai names inside the patient column.</summary>
    static string ShortName(string n) => string.IsNullOrEmpty(n) || n.Length <= 22 ? n : n.Substring(0, 21) + "..";

    static string Ball(CaseResultData.ColorInfo c)
    {
        string hex = CaseResultData.Hex(c.Color);
        if (c == CaseResultData.Colors[PingPongJarTrigger.JarColor.White]) hex = "#8A93A0";
        return $"<color={hex}>●</color> {c.Name}";
    }

    static string ScoreHex(int s) => s >= 80 ? "#28A862" : s >= 50 ? "#E0901F" : "#E05A38";
    static string Mark(bool ok) => ok ? "<color=#28A862><b>ผ่าน</b></color>" : "<color=#E05A38><b>ไม่ผ่าน</b></color>";
    static void Set(TextMeshProUGUI t, string s) { if (t != null) t.text = s; }
}
