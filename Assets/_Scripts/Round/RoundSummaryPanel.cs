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
    [Header("Pass criteria")]
    [Tooltip("Minimum number of cases with the correct ping-pong colour")]
    public int minCorrectCases = 8;
    [Tooltip("Minimum average score (%) of the 3อ. 3ส. item choices")]
    public int minHealthAverage = 70;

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
    }

    public void Fill()
    {
        var s = CaseRound.Evaluate(minCorrectCases, minHealthAverage);
        Set(txtTitle, $"<b>สรุปผลรวม {s.Cases} เคส</b>");
        Set(txtVerdict, s.Passed ? "ผ่านเกณฑ์" : "ไม่ผ่านเกณฑ์");
        if (imgVerdict) imgVerdict.color = s.Passed ? Green : Red;

        Set(txtHeader, Row("#", "ผู้ป่วย", "สีที่ถูกต้อง", "สีที่เลือก", "ผล", "3อ. 3ส."));
        for (int i = 0; i < (rows?.Length ?? 0); i++)
        {
            if (rows[i] == null) continue;
            var rec = i < CaseRound.Records.Count ? CaseRound.Records[i] : null;
            bool show = i < s.Cases;
            rows[i].gameObject.SetActive(show);
            if (rowBg != null && i < rowBg.Length && rowBg[i] != null) rowBg[i].gameObject.SetActive(show);
            if (!show) continue;
            if (rec == null) { rows[i].text = Row((i + 1).ToString(), "<color=#8A93A0>ยังไม่ได้ทำ</color>", "", "", "", ""); continue; }
            var correct = CaseResultData.Colors[rec.CorrectColor];
            string chosen = rec.HasChoice ? Ball(CaseResultData.Colors[rec.ChosenColor]) : "<color=#8A93A0>ไม่ได้เลือก</color>";
            string verdict = rec.ColorCorrect ? "<color=#28A862><b>ถูก</b></color>" : "<color=#E05A38><b>ผิด</b></color>";
            string hc = rec.HasHealth ? $"<color={ScoreHex(rec.HealthScore)}><b>{rec.HealthScore}%</b></color>" : "<color=#8A93A0>–</color>";
            rows[i].text = Row((i + 1).ToString(), $"<b>{rec.Code}</b>  {rec.Name}", Ball(correct), chosen, verdict, hc);
        }

        Set(txtStats,
            $"ประเมินสีปิงปองถูก  <b>{s.ColorCorrect} / {s.Cases}</b> เคส\n" +
            $"คะแนนสีปิงปองเฉลี่ย  <b><color={ScoreHex(s.AvgColorScore)}>{s.AvgColorScore}%</color></b>\n" +
            $"คะแนนเลือกสิ่งของ 3อ. 3ส. เฉลี่ย  <b><color={ScoreHex(s.AvgHealthScore)}>{s.AvgHealthScore}%</color></b>");
        Set(txtCriteria,
            "<b>เกณฑ์ผ่าน</b>\n" +
            $"{Mark(s.PassColor)} ประเมินสีถูกอย่างน้อย {minCorrectCases} ใน {s.Cases} เคส\n" +
            $"{Mark(s.PassHealth)} คะแนน 3อ. 3ส. เฉลี่ยไม่ต่ำกว่า {minHealthAverage}%");
        string fb;
        if (s.Passed) fb = "ยอดเยี่ยม! คุณผ่านเกณฑ์การประเมินทั้ง 10 เคส สามารถคัดกรองกลุ่มสีและแนะนำพฤติกรรมสุขภาพได้เหมาะสม";
        else
        {
            var sb = new StringBuilder("ยังไม่ผ่านเกณฑ์ ลองทบทวนแล้วเริ่มรอบใหม่\n");
            if (!s.PassColor) sb.Append("• ทบทวนเกณฑ์ค่าความดัน น้ำตาล และ BMI ของแต่ละกลุ่มสี\n");
            if (!s.PassHealth) sb.Append("• เลือกอาหารและกิจกรรมตามหลัก 3อ. 3ส. ให้มากขึ้น และหลีกเลี่ยงของที่เสี่ยง");
            fb = sb.ToString().TrimEnd();
        }
        Set(txtFeedback, fb);
        if (imgRing) { imgRing.fillAmount = s.AvgTotal / 100f; imgRing.color = s.Passed ? Green : s.AvgTotal >= 50 ? Amber : Red; }
        Set(txtRing, $"{s.AvgTotal}<size=55%>%</size>");
    }

    public void Restart()
    {
        CaseRound.Reset();
        HealthChoiceSession.Clear();
        AssessmentSession.Clear();
        StartCoroutine(Load());
    }

    IEnumerator Load()
    {
        if (clickSound != null) { clickSound.Play(); yield return new WaitForSeconds(0.2f); }
        SceneManager.LoadScene(restartScene);
    }

    static string Row(string n, string patient, string correct, string chosen, string verdict, string health) =>
        $"{n}<pos=5%>{patient}<pos=47%>{correct}<pos=65%>{chosen}<pos=82%>{verdict}<pos=91%>{health}";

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
