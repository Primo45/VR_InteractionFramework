using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

/// <summary>
/// "บันทึกข้อมูล" on a station panel: saves every measurement that is ready but not saved yet
/// (ExamStationsController.SaveRecorded) and shows what was saved under the button for a few seconds.
/// Shown only during the physical exam.
/// </summary>
public class SaveExamButton : MonoBehaviour
{
    public Button button;
    public TextMeshProUGUI feedback;
    public AudioSource clickSound;
    public float feedbackSeconds = 6f;

    float hideAt = -1f;

    void Awake()
    {
        if (!button) button = GetComponentInChildren<Button>(true);
        if (button) button.onClick.AddListener(Save);
        if (feedback) feedback.text = "";
    }

    void Update()
    {
        bool can = ExamStationsController.ExamPhase && !ExamSession.Finished;
        if (button && button.gameObject.activeSelf != can) button.gameObject.SetActive(can);
        if (feedback && hideAt > 0f && Time.unscaledTime > hideAt) { feedback.text = ""; hideAt = -1f; }
    }

    public void Save()
    {
        var c = ExamStationsController.Instance;
        if (!c) return;
        if (clickSound) clickSound.Play();
        string msg = c.SaveRecorded();
        if (feedback) { feedback.text = msg; hideAt = Time.unscaledTime + feedbackSeconds; }
    }
}
