using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using JarColor = PingPongJarTrigger.JarColor;

/// <summary>
/// Scene 06 (result): reads the current patient + the colour the player chose, builds the patient avatar
/// and fills the diegetic tablet ("สรุปผลการประเมิน"). Everything follows the case automatically.
/// </summary>
public class ResultCaseController : MonoBehaviour
{
    [Header("Patient (the project's own patient models, switched by case code)")]
    public CasePatientSwitcher patients;

    [Header("Tablet texts")]
    public TextMeshProUGUI txtClock;
    public TextMeshProUGUI txtName, txtCode, txtInfo;
    public TextMeshProUGUI txtValues, txtAnalysis;
    public TextMeshProUGUI txtBallName, txtBallGroup, txtBallReason;
    public TextMeshProUGUI txtChosen, txtVerdict, txtScore;
    public TextMeshProUGUI txtAdvice, txtExtra;
    public TextMeshProUGUI txtImprove, txtImproveTitle;

    [Header("Tablet graphics")]
    public Image imgBallBig, imgBallChosen, imgVerdict, imgScoreRing, imgImprovePanel, imgHeaderAccent;
    public Button btnNext;
    [Tooltip("Header text 'สรุปผลการประเมิน' (gets the case number of the round)")]
    public TextMeshProUGUI txtTitle;

    [Header("10-case round")]
    public RoundSummaryPanel roundSummary;

    [Header("Flow")]
    public string nextCaseScene = "Scene_04_PhysicalExam";
    public AudioSource clickSound;
    public float soundDelay = 0.2f;

    [Header("Editor test (used only in the Editor when no colour was chosen)")]
    public string editorPreviewCode = "HT05";
    public bool editorPreviewHasChoice = true;
    public JarColor editorPreviewChoice = JarColor.Yellow;
    [Tooltip("Editor only: items 'put in the crate' when Scene 06 is played directly (comma separated keys)")]
    public string editorPreviewHealthItems = "brown_rice,steamed_fish,water,running_shoes,fried_chicken,soda";

    public CaseResultData.Result Current { get; private set; }
    bool leaving;

    void Start()
    {
        if (btnNext != null) btnNext.onClick.AddListener(NextPatient);

        var p = PatientRecordDatabase.GetOrSelectCurrentPatient();
        bool has = AssessmentSession.TryGetSelectionFor(p, out var chosen);
#if UNITY_EDITOR
        if (!has && !string.IsNullOrEmpty(editorPreviewCode))
        {
            var pp = PatientRecordDatabase.FindByCode(editorPreviewCode);
            if (pp != null) { PatientRecordDatabase.SelectPatient(pp); p = pp; }
            has = editorPreviewHasChoice; chosen = editorPreviewChoice;
        }
        if (!HealthChoiceSession.HasResult && !string.IsNullOrEmpty(editorPreviewHealthItems))
            HealthChoiceSession.Set(editorPreviewHealthItems.Split(','));
#endif
        if (!CaseRound.Active && p != null) CaseRound.StartNew(-1, p.Code);   // scene played on its own
        Show(p, has, chosen);
        RecordRound(p);
        UpdateRoundUi();
        if (roundSummary != null) roundSummary.gameObject.SetActive(false);
    }

    /// <summary>Stores this case in the round (colour + 3อ. 3ส. score).</summary>
    void RecordRound(PatientRecordDatabase.PatientRecord p)
    {
        if (Current == null || p == null || !CaseRound.Active || CaseRound.CurrentCode != p.Code) return;
        bool hasHealth = HealthChoiceSession.HasResult;
        CaseRound.RecordCurrent(p, Current, hasHealth, hasHealth ? HealthChoiceSession.Evaluate() : default);
    }

    public void UpdateRoundUi()
    {
        if (!CaseRound.Active) return;
        Set(txtTitle, $"<b>สรุปผลการประเมิน</b>  <size=70%><color=#6B7685>เคสที่ {CaseRound.Number} / {CaseRound.Total}</color></size>");
        var label = btnNext != null ? btnNext.GetComponentInChildren<TextMeshProUGUI>(true) : null;
        if (label != null)
            label.text = CaseRound.IsLastCase ? "<b>ดูสรุปผลรวม 10 เคส  →</b>"
                                              : $"<b>เคสถัดไป ({CaseRound.Number + 1}/{CaseRound.Total})  →</b>";
    }

    void Update()
    {
        if (txtClock != null && Time.frameCount % 30 == 0) txtClock.text = System.DateTime.Now.ToString("HH:mm");
    }

    /// <summary>Fill the tablet and rebuild the patient for this case (also used by the editor preview).</summary>
    public void Show(PatientRecordDatabase.PatientRecord p, bool hasChoice, JarColor chosen)
    {
        if (p == null) return;
        var r = CaseResultData.Evaluate(p, hasChoice, chosen);
        Current = r;
        string correctHex = CaseResultData.Hex(r.Correct.Color);

        Set(txtClock, System.DateTime.Now.ToString("HH:mm"));
        Set(txtName, p.FullName);
        Set(txtCode, p.Code);
        Set(txtInfo, $"เพศ{p.Gender}  ·  อายุ {p.AgeText}");

        var sb = new StringBuilder();
        foreach (var m in r.Measurements) sb.Append("<color=#5B8DEF>•</color> ").Append(m).Append('\n');
        Set(txtValues, sb.ToString().TrimEnd());
        Set(txtAnalysis, r.Analysis);

        // the big ball = the assessed colour of this patient
        if (imgBallBig) imgBallBig.color = r.Correct.Color;
        string nameCol = p.CorrectColor == JarColor.White ? "#8A93A0" : p.CorrectColor == JarColor.Black ? "#22252B" : correctHex;
        if (txtBallGroup != null)
        {
            Set(txtBallName, $"<color={nameCol}>{r.Correct.Name}</color>");
            Set(txtBallGroup, r.Correct.Group);
        }
        else Set(txtBallName, $"<color={nameCol}>{r.Correct.Name}</color>\n<size=62%>{r.Correct.Group}</size>");
        Set(txtBallReason, r.ColorReason);
        if (imgHeaderAccent) imgHeaderAccent.color = p.CorrectColor == JarColor.White ? new Color(0.75f, 0.78f, 0.82f) : r.Correct.Color;

        // what the player chose
        if (r.HasChoice)
        {
            if (imgBallChosen) { imgBallChosen.enabled = true; imgBallChosen.color = r.Chosen.Color; }
            Set(txtChosen, $"สีที่คุณเลือก\n<size=120%><b>{r.Chosen.Name}</b></size>");
            Set(txtVerdict, r.IsCorrect ? "ถูกต้อง" : "ยังไม่ถูกต้อง");
            if (imgVerdict) imgVerdict.color = r.IsCorrect ? new Color(0.16f, 0.66f, 0.38f) : new Color(0.89f, 0.36f, 0.22f);
            Set(txtScore, $"{r.Score}<size=55%>%</size>");
        }
        else
        {
            if (imgBallChosen) imgBallChosen.enabled = false;
            Set(txtChosen, "สีที่คุณเลือก\n<size=120%><b>ยังไม่ได้เลือก</b></size>");
            Set(txtVerdict, "ไม่มีคำตอบ");
            if (imgVerdict) imgVerdict.color = new Color(0.55f, 0.58f, 0.63f);
            Set(txtScore, "–");
        }
        if (imgScoreRing)
        {
            imgScoreRing.fillAmount = Mathf.Max(0, r.Score) / 100f;
            imgScoreRing.color = r.Score >= 100 ? new Color(0.16f, 0.66f, 0.38f) : r.Score >= 50 ? new Color(0.98f, 0.66f, 0.15f) : new Color(0.89f, 0.36f, 0.22f);
        }

        // 3อ. 3ลด
        sb.Clear();
        for (int i = 0; i < r.Advice.Count; i++)
        {
            string badge = i < 3 ? "#2F7DE1" : "#E07A1F";
            sb.Append($"<color={badge}><b>{r.Advice[i].head}</b></color>  {r.Advice[i].body}");
            if (i < r.Advice.Count - 1) sb.Append('\n');
        }
        Set(txtAdvice, sb.ToString());
        string extra = r.ExtraAdvice.Count > 0 ? "<b>เพิ่มเติมสำหรับผู้ป่วยรายนี้</b>\n" + string.Join("\n", r.ExtraAdvice.ConvertAll(x => "• " + x)) : "";
        string hist = HistorySession.PatientCode == p.Code ? HistorySession.ResultText() : "";
        if (hist.Length > 0) extra = extra.Length > 0 ? extra + "\n\n" + hist : hist;
        string hc = HealthChoiceText();
        if (hc.Length > 0) extra = extra.Length > 0 ? extra + "\n\n" + hc : hc;
        Set(txtExtra, extra);

        // improvement (or praise) box
        if (r.HasChoice && r.IsCorrect)
        {
            Set(txtImproveTitle, "ยอดเยี่ยม! ประเมินได้ถูกต้อง 100%");
            Set(txtImprove, "คุณจัดกลุ่มสีได้ตรงกับข้อมูลของผู้ป่วย\n\n<b>สิ่งที่ทำได้ดี</b>\n• ใช้ข้อมูลที่ถูกต้องในการตัดสิน: " + r.Analysis +
                "\n• ขั้นต่อไป: ให้คำแนะนำ 3อ. 3ลด กับผู้ป่วย และนัดติดตามตามกลุ่ม" + r.Correct.Name);
            if (imgImprovePanel) imgImprovePanel.color = new Color(0.90f, 0.97f, 0.92f);
        }
        else
        {
            Set(txtImproveTitle, r.HasChoice ? $"ควรปรับปรุง  (ได้ {r.Score}%)" : "ยังไม่มีผลการประเมิน");
            Set(txtImprove, string.Join("\n", r.Improvements.ConvertAll(x => "• " + x)));
            if (imgImprovePanel) imgImprovePanel.color = new Color(1f, 0.95f, 0.88f);
        }

        if (patients != null) patients.Show(p);
    }

    /// <summary>Summary of how the player sorted the items into the ควรทำ / ไม่ควรทำ crates (empty if that step was skipped).</summary>
    static string HealthChoiceText()
    {
        if (!HealthChoiceSession.HasResult) return "";
        var h = HealthChoiceSession.Evaluate();
        string col = h.Score >= 80 ? "#28A862" : h.Score >= 50 ? "#E0901F" : "#E05A38";
        var t = new StringBuilder();
        t.Append($"<b>ผลการจัดสิ่งของ 3อ. 3ส.</b>  <color={col}><b>{h.Score}%</b></color>  (จัดถูก {h.Good} / จัดผิด {h.Bad})");
        if (h.DoRightNames.Count > 0) t.Append("\n<color=#28A862><b>จัดลงลังควรทำถูก:</b></color> ").Append(string.Join(", ", h.DoRightNames));
        if (h.NotDoRightNames.Count > 0) t.Append("\n<color=#28A862><b>จัดลงลังไม่ควรทำถูก:</b></color> ").Append(string.Join(", ", h.NotDoRightNames));
        if (h.DoWrongNames.Count > 0) t.Append("\n<color=#E05A38><b>ใส่ลังควรทำ แต่ควรหลีกเลี่ยง:</b></color> ").Append(string.Join(", ", h.DoWrongNames));
        if (h.NotDoWrongNames.Count > 0) t.Append("\n<color=#E05A38><b>ใส่ลังไม่ควรทำ แต่เป็นสิ่งที่ควรทำ:</b></color> ").Append(string.Join(", ", h.NotDoWrongNames));
        if (h.MissingGroups != null && h.MissingGroups.Count > 0) t.Append("\n<color=#E0901F><b>หมวดที่ยังไม่ได้จัด:</b></color> ").Append(string.Join(", ", h.MissingGroups));
        return t.ToString();
    }

    public void NextPatient()
    {
        if (CaseRound.Active && CaseRound.IsLastCase)
        {
            if (clickSound != null) clickSound.Play();
            if (roundSummary != null) roundSummary.Show();
            return;
        }
        if (leaving) return;
        leaving = true;
        HealthChoiceSession.Clear();
        if (CaseRound.Active) CaseRound.Advance();
        else
        {
            var cur = PatientRecordDatabase.CurrentPatient;
            PatientRecordDatabase.SelectRandomPatientExcept(cur != null ? cur.Code : null);
        }
        AssessmentSession.Clear();
        AssessmentSession.KeepPatientForNextExam();
        StartCoroutine(Load(nextCaseScene));
    }

    IEnumerator Load(string scene)
    {
        if (clickSound != null) { clickSound.Play(); yield return new WaitForSeconds(soundDelay); }
        SceneManager.LoadScene(scene);
    }

    static void Set(TextMeshProUGUI t, string s) { if (t != null) t.text = s; }
}
