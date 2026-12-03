using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

/// <summary>
/// Small floating toolbar during the physical exam (low in the view, never over the patient, the instruments or the
/// station panel): view zoom buttons (for hand tracking; controllers use A/X and B/Y) and
/// "สิ้นสุดการตรวจร่างกาย" — after a confirmation the exam ends with whatever was recorded and the analysis tablet opens.
/// </summary>
public class ExamToolbar : MonoBehaviour
{
    public GameObject content, mainPage, confirmPage;
    public Button btnEnd, btnConfirm, btnCancel, btnCloser, btnBack, btnUp, btnDown, btnReset;
    public TextMeshProUGUI txtConfirm;
    public ViewZoom zoom;
    public AudioSource clickSound;

    float confirmOpenedAt = -10f;

    void Awake()
    {
        if (btnEnd) btnEnd.onClick.AddListener(AskEnd);
        if (btnConfirm) btnConfirm.onClick.AddListener(ConfirmEnd);
        if (btnCancel) btnCancel.onClick.AddListener(CancelEnd);
        if (btnCloser) btnCloser.onClick.AddListener(() => Z(z => z.StepCloser()));
        if (btnBack) btnBack.onClick.AddListener(() => Z(z => z.StepBack()));
        if (btnUp) btnUp.onClick.AddListener(() => Z(z => z.Raise()));
        if (btnDown) btnDown.onClick.AddListener(() => Z(z => z.Lower()));
        if (btnReset) btnReset.onClick.AddListener(() => Z(z => z.ResetView()));
        if (confirmPage) confirmPage.SetActive(false);
        if (mainPage) mainPage.SetActive(true);
    }

    void Z(System.Action<ViewZoom> a)
    {
        if (!zoom) zoom = FindFirstObjectByType<ViewZoom>();
        if (zoom) { a(zoom); if (clickSound) clickSound.Play(); }
    }

    public bool Showing => content && content.activeSelf;

    void Update()
    {
        var c = ExamStationsController.Instance;
        bool show = ExamStationsController.ExamPhase && !ExamSession.Finished && c != null
                    && !(c.analysisPanel && c.analysisPanel.gameObject.activeSelf);
        if (content && content.activeSelf != show)
        {
            content.SetActive(show);
            if (!show) { if (confirmPage) confirmPage.SetActive(false); if (mainPage) mainPage.SetActive(true); }
        }
    }

    public void AskEnd()
    {
        if (clickSound) clickSound.Play();
        if (txtConfirm) txtConfirm.text = ConfirmText();
        if (mainPage) mainPage.SetActive(false);
        if (confirmPage) confirmPage.SetActive(true);
        confirmOpenedAt = Time.unscaledTime;
    }

    public void ConfirmEnd()
    {
        if (Time.unscaledTime - confirmOpenedAt < 0.6f) return;        // the finger that opened it must not confirm at once
        if (clickSound) clickSound.Play();
        if (confirmPage) confirmPage.SetActive(false);
        if (mainPage) mainPage.SetActive(true);
        var c = ExamStationsController.Instance;
        if (c) c.EndExamEarly();
    }

    public void CancelEnd()
    {
        if (Time.unscaledTime - confirmOpenedAt < 0.6f) return;
        if (clickSound) clickSound.Play();
        if (confirmPage) confirmPage.SetActive(false);
        if (mainPage) mainPage.SetActive(true);
    }

    static string ConfirmText()
    {
        var done = new List<string>(); var notDone = new List<string>();
        void Add(bool need, bool ok, string name) { if (!need) return; (ok ? done : notDone).Add(name); }
        Add(true, ExamSession.AnthroSaved, "น้ำหนัก/ส่วนสูง");
        Add(ExamSession.NeedsBP, ExamSession.BPSaved, "ความดันโลหิต");
        Add(ExamSession.NeedsBlood, ExamSession.BloodSaved, "ผลตรวจเลือด");
        return "<b>สิ้นสุดการตรวจร่างกาย?</b>\n" +
               (done.Count > 0 ? "<color=#28A862>บันทึกแล้ว:</color> " + string.Join(", ", done) + "\n" : "") +
               (notDone.Count > 0 ? "<color=#E05A38>ยังไม่ได้ตรวจ:</color> " + string.Join(", ", notDone) + "\n" : "") +
               "<size=85%>ระบบจะนำไปวิเคราะห์เฉพาะข้อมูลที่บันทึกไว้จริง รายการที่ยังไม่ได้ตรวจจะแสดงว่า \"ไม่ได้ตรวจ\"</size>";
    }
}
