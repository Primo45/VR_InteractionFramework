using System.Globalization;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

/// <summary>
/// After every required exam is saved: one large tablet in front of the player with the patient's folder and all
/// results, so the player can analyse the case standing still before the ping-pong assessment.
/// Page 1: short instruction + "เริ่มวิเคราะห์". Page 2: patient info · the 6 history topics with the answers the
/// patient actually gave · physical exam (weight, height, BMI, BP, blood) · "ไปประเมินด้วยปิงปอง 7 สี".
/// </summary>
public class CaseAnalysisPanel : MonoBehaviour
{
    public GameObject pageIntro, pageData;
    public Button btnStart, btnGoAssess;
    public TextMeshProUGUI txtPatient, txtHistory, txtExam, txtIntroName;
    [Tooltip("The existing 'go to ping-pong' panel: its button is pressed when the player continues")]
    public GameObject nextPanel;
    public AudioSource clickSound;

    public bool Done { get; private set; }
    public bool Analysing => pageData && pageData.activeSelf;

    void Awake()
    {
        if (btnStart) btnStart.onClick.AddListener(StartAnalysis);
        if (btnGoAssess) btnGoAssess.onClick.AddListener(GoAssess);
    }

    public void Open()
    {
        gameObject.SetActive(true);
        if (pageIntro) pageIntro.SetActive(true);
        if (pageData) pageData.SetActive(false);
        var p = PatientRecordDatabase.CurrentPatient;
        if (txtIntroName && p != null) txtIntroName.text = $"{p.FullName}  ·  เพศ{p.Gender}  ·  อายุ {p.AgeText}";
        Fill();
    }

    public void StartAnalysis()
    {
        if (clickSound) clickSound.Play();
        Fill();
        if (pageIntro) pageIntro.SetActive(false);
        if (pageData) pageData.SetActive(true);
        ExamSession.Event("analysis page opened");
    }

    public void GoAssess()
    {
        if (Done) return;
        Done = true;
        if (clickSound) clickSound.Play();
        var b = nextPanel ? nextPanel.GetComponentInChildren<Button>(true) : null;
        if (b != null) { nextPanel.SetActive(true); b.onClick.Invoke(); }
        else if (nextPanel) nextPanel.SetActive(true);
        gameObject.SetActive(false);
    }

    public void Fill()
    {
        var p = PatientRecordDatabase.CurrentPatient;
        if (p == null) return;
        if (txtPatient)
            txtPatient.text = $"<b>{p.FullName}</b>   <color=#6B7685>รหัส {p.Code} · เพศ{p.Gender} · อายุ {p.AgeText}</color>";

        // history: what the patient actually said, topic by topic
        var h = new StringBuilder();
        var topics = PatientHistoryDatabase.Topics;
        for (int t = 0; t < HistorySession.TopicCount && t < topics.Length; t++)
        {
            h.Append($"<b><color=#2F7DE1>{t + 1}. {topics[t].Title}</color></b>\n");
            var got = HistorySession.Received(t);
            if (got.Count == 0) h.Append("<color=#8A93A0>   ไม่ได้ถามในหัวข้อนี้</color>\n");
            foreach (var a in got) h.Append("   • ").Append(a.Text).Append('\n');
        }
        if (txtHistory) txtHistory.text = h.ToString().TrimEnd();

        // physical exam: grouped values the player measured and saved
        var v = ExamSession.Vitals;
        var e = new StringBuilder();
        const string NotDone = "   <color=#C0392B>ไม่ได้ตรวจ — ไม่มีข้อมูล</color>\n";
        if (ExamSession.EndedEarly)
            e.Append("<color=#E0901F><b>สิ้นสุดการตรวจก่อนครบ</b> — แสดงเฉพาะผลที่บันทึกไว้จริง</color>\n\n");
        if (v != null)
        {
            e.Append("<b><color=#2F7DE1>สัดส่วนร่างกาย</color></b>\n");
            if (ExamSession.AnthroSaved)
                e.Append($"   น้ำหนัก <b>{v.WeightKg.ToString("0.0", CultureInfo.InvariantCulture)}</b> kg   ส่วนสูง <b>{v.HeightCm:0}</b> cm\n   BMI <b>{v.BMI.ToString("0.0", CultureInfo.InvariantCulture)}</b> kg/m²  ({v.BmiText(v.BMI)})\n");
            else e.Append(NotDone);
            e.Append("\n<b><color=#2F7DE1>ความดันโลหิต</color></b>\n");
            if (ExamSession.BPSaved)
            {
                for (int i = 0; i < ExamSession.Readings.Count; i++) e.Append($"   ครั้งที่ {i + 1}: {ExamSession.Readings[i].x}/{ExamSession.Readings[i].y} mmHg\n");
                var a = ExamSession.BPAverage;
                e.Append($"   ค่าเฉลี่ย <b>{a.x}/{a.y}</b> mmHg  (ผ้าพันแขน {ExamSession.Cuff})\n");
            }
            else e.Append(ExamSession.NeedsBP ? NotDone : "   <color=#8A93A0>ไม่ต้องตรวจในเคสนี้</color>\n");
            e.Append("\n<b><color=#2F7DE1>ผลตรวจเลือด</color></b>\n");
            if (ExamSession.BloodSaved) e.Append("   ").Append(v.BloodResultText().Replace("\n", "\n   ")).Append('\n');
            else e.Append(ExamSession.NeedsBlood ? NotDone : "   <color=#8A93A0>ไม่ต้องตรวจในเคสนี้</color>\n");
        }
        if (txtExam) txtExam.text = e.ToString().TrimEnd();
    }
}
