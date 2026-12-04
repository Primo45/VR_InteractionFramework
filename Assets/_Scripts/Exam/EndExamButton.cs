using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

/// <summary>
/// "สิ้นสุดการตรวจร่างกาย" on a station panel: opens a confirmation over the panel (what is recorded / not yet),
/// and on confirm ends the exam with whatever was recorded (the analysis shows the rest as "ไม่ได้ตรวจ").
/// </summary>
public class EndExamButton : MonoBehaviour
{
    public Button btnEnd, btnConfirm, btnCancel;
    public GameObject confirmPage;
    public TextMeshProUGUI txtConfirm;
    public AudioSource clickSound;

    float openedAt = -10f;

    void Awake()
    {
        if (btnEnd) btnEnd.onClick.AddListener(Ask);
        if (btnConfirm) btnConfirm.onClick.AddListener(Confirm);
        if (btnCancel) btnCancel.onClick.AddListener(Cancel);
        if (confirmPage) confirmPage.SetActive(false);
    }

    void OnDisable() { if (confirmPage) confirmPage.SetActive(false); }

    void Update()
    {
        bool can = ExamStationsController.ExamPhase && !ExamSession.Finished;
        if (btnEnd && btnEnd.gameObject.activeSelf != can) btnEnd.gameObject.SetActive(can);
        if (!can && confirmPage && confirmPage.activeSelf) confirmPage.SetActive(false);
    }

    public void Ask()
    {
        if (clickSound) clickSound.Play();
        if (txtConfirm) txtConfirm.text = ExamToolbar.ConfirmText();
        if (confirmPage) confirmPage.SetActive(true);
        openedAt = Time.unscaledTime;
    }

    public void Confirm()
    {
        if (Time.unscaledTime - openedAt < 0.6f) return;     // the finger that opened it must not confirm at once
        if (clickSound) clickSound.Play();
        if (confirmPage) confirmPage.SetActive(false);
        var c = ExamStationsController.Instance;
        if (c) c.EndExamEarly();
    }

    public void Cancel()
    {
        if (Time.unscaledTime - openedAt < 0.6f) return;
        if (clickSound) clickSound.Play();
        if (confirmPage) confirmPage.SetActive(false);
    }
}
