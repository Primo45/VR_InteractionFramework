using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

/// <summary>
/// Patient folder in the exam room (Scene 04): name / age / sex first, then 6 history topics.
/// The player picks the questions to ask, then presses "บันทึกข้อมูล": the topic is saved with whatever was
/// obtained and locked for good. Checklist: green ✓ = saved, grey ○ = not done. No in-game hints about
/// missing information. When all 6 topics are saved: a 6-second message, then arrows on the instruments
/// and the "go to ping-pong" panel.
/// </summary>
public class HistoryTakingPanel : MonoBehaviour
{
    [Header("Patient info")]
    public TextMeshProUGUI txtName, txtAge, txtGender, txtCase;

    [Header("Checklist (6)")]
    public Button[] topicButtons;
    public Image[] topicBodies;
    public Image[] topicIcons;
    public TextMeshProUGUI[] topicLabels;
    public Sprite iconDone, iconTodo;

    [Header("Topic page")]
    public TextMeshProUGUI txtTopicTitle;
    public Button[] questionButtons;
    public TextMeshProUGUI[] questionLabels;
    public TextMeshProUGUI txtAnswers;
    public Button btnSave;
    public GameObject savedBadge;
    public TextMeshProUGUI txtProgress;

    [Header("Patient speech bubble (optional)")]
    public GameObject speechRoot;
    public TextMeshProUGUI speechText;
    [Tooltip("Seconds the bubble stays after the answer has been typed out")]
    public float speechSeconds = 5f;
    [Tooltip("Typing speed of the patient's answer (characters per second)")]
    public float typeCharsPerSecond = 16f;

    [Header("Folder size (player can change it)")]
    public Button btnZoomIn, btnZoomOut;

    [Header("After all 6 topics")]
    public GameObject readyBanner;
    public float bannerSeconds = 6f;
    public GameObject instrumentArrows;
    public GameObject nextPanel;
    public AudioSource clickSound;

    /// <summary>The 6 topics are saved and the folder has been put away (the physical exam can start).</summary>
    public static bool FolderClosed { get; private set; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => FolderClosed = false;
    void OnDestroy() { if (!HistorySession.AllSaved) FolderClosed = false; }

    static readonly Color TopicIdle = Color.white, TopicSelected = new Color(0.86f, 0.92f, 1f), TopicDone = new Color(0.89f, 0.97f, 0.91f);
    static readonly Color Green = new Color(0.16f, 0.66f, 0.38f), Grey = new Color(0.62f, 0.66f, 0.72f);
    static readonly Color QBlue = new Color(0.18f, 0.49f, 0.88f), QAsked = new Color(0.80f, 0.83f, 0.87f);

    int current;
    bool finished;
    Coroutine speechCo;

    void Start()
    {
        CaseRound.EnsureStarted();
        var p = PatientRecordDatabase.GetOrSelectCurrentPatient();
        HistorySession.Begin(p != null ? p.Code : null);
        if (p != null)
        {
            Set(txtName, $"<b>ชื่อ-นามสกุล</b>  {p.FullName}");
            Set(txtAge, $"<b>อายุ</b>  {p.AgeText}");
            Set(txtGender, $"<b>เพศ</b>  {p.Gender}");
        }
        Set(txtCase, CaseRound.Active ? $"เคสที่ {CaseRound.Number} / {CaseRound.Total}" : "");

        for (int i = 0; i < topicButtons.Length; i++) { int k = i; topicButtons[i].onClick.AddListener(() => Select(k)); }
        for (int q = 0; q < questionButtons.Length; q++) { int k = q; questionButtons[q].onClick.AddListener(() => Ask(k)); }
        btnSave.onClick.AddListener(SaveTopic);
        var follow = GetComponent<GazeFollowPanel>();
        if (btnZoomIn && follow) btnZoomIn.onClick.AddListener(() => { follow.ZoomIn(); Click(); });
        if (btnZoomOut && follow) btnZoomOut.onClick.AddListener(() => { follow.ZoomOut(); Click(); });

        if (speechRoot) speechRoot.SetActive(false);
        if (readyBanner) readyBanner.SetActive(false);
        finished = HistorySession.AllSaved;
        if (instrumentArrows) instrumentArrows.SetActive(finished);
        // with the instrument stations, the exam controller shows NextPanel once the exams are done as well
        if (nextPanel) nextPanel.SetActive(finished && (ExamStationsController.Instance == null || ExamSession.RequiredDone));

        current = FirstOpenTopic();
        Refresh();
        FolderClosed = finished;
        if (finished) gameObject.SetActive(false);        // history already done for this case: the folder stays away
    }

    int FirstOpenTopic()
    {
        for (int t = 0; t < HistorySession.TopicCount; t++) if (!HistorySession.IsSaved(t)) return t;
        return 0;
    }

    public void Select(int t) { current = t; Click(); Refresh(); }

    public void Ask(int q)
    {
        if (HistorySession.IsSaved(current) || HistorySession.IsAsked(current, q)) return;
        string a = HistorySession.Ask(current, q);
        Click();
        if (a != null) Say(a);
        Refresh();
    }

    public void SaveTopic()
    {
        if (HistorySession.IsSaved(current)) return;
        HistorySession.Save(current);
        Click();
        if (!HistorySession.AllSaved) current = FirstOpenTopic();
        Refresh();
        if (HistorySession.AllSaved && !finished) { finished = true; StartCoroutine(Finish()); }
    }

    IEnumerator Finish()
    {
        if (readyBanner) readyBanner.SetActive(true);
        var follow = GetComponent<GazeFollowPanel>();
        if (follow) follow.follow = false;          // history done: the folder stays put during the exam
        yield return new WaitForSeconds(bannerSeconds);
        if (readyBanner) readyBanner.SetActive(false);
        if (instrumentArrows) instrumentArrows.SetActive(true);
        if (nextPanel && ExamStationsController.Instance == null) nextPanel.SetActive(true);
        // the patient's last answer does not stay over the head once the history is done
        HideSpeech();
        // the folder is put away during the physical exam (it comes back in the analysis tablet)
        FolderClosed = true;
        if (ExamStationsController.Instance != null) gameObject.SetActive(false);
    }

    void HideSpeech()
    {
        if (speechCo != null) { StopCoroutine(speechCo); speechCo = null; }
        if (speechRoot) speechRoot.SetActive(false);
    }

    // the bubble lives outside this panel: when the panel is put away, its timer stops with it, so hide the bubble too
    void OnDisable() { if (speechRoot) speechRoot.SetActive(false); speechCo = null; }

    void Say(string text)
    {
        if (!speechRoot || !speechText) return;
        if (speechCo != null) StopCoroutine(speechCo);
        speechRoot.SetActive(true);
        speechCo = StartCoroutine(TypeSpeech(text));
    }

    /// <summary>The patient's answer appears letter by letter, like someone talking, then the bubble hides.</summary>
    IEnumerator TypeSpeech(string text)
    {
        speechText.text = text;
        speechText.maxVisibleCharacters = 0;
        speechText.ForceMeshUpdate();
        var info = speechText.textInfo;
        int total = info.characterCount;
        float step = 1f / Mathf.Max(1f, typeCharsPerSecond);
        int shown = 0;
        while (shown < total)
        {
            shown++;
            // Thai vowels / tone marks above or below appear together with their base letter
            while (shown < total && IsThaiMark(info.characterInfo[shown].character)) shown++;
            speechText.maxVisibleCharacters = shown;
            char c = info.characterInfo[shown - 1].character;
            yield return new WaitForSeconds(c == ' ' ? step * 2f : step);
        }
        speechText.maxVisibleCharacters = 99999;
        yield return new WaitForSeconds(speechSeconds);
        if (speechRoot) speechRoot.SetActive(false);
    }

    static bool IsThaiMark(char c) => c == '\u0E31' || (c >= '\u0E34' && c <= '\u0E3A') || (c >= '\u0E47' && c <= '\u0E4E') || (c >= '\uF700' && c <= '\uF71A');

    public void Refresh()
    {
        var topics = PatientHistoryDatabase.Topics;
        for (int t = 0; t < topicButtons.Length && t < topics.Length; t++)
        {
            bool done = HistorySession.IsSaved(t);
            if (topicIcons != null && t < topicIcons.Length && topicIcons[t])
            {
                topicIcons[t].sprite = done ? iconDone : iconTodo;
                topicIcons[t].color = done ? Green : Grey;
            }
            if (topicBodies != null && t < topicBodies.Length && topicBodies[t])
                Tint(topicBodies[t], t == current ? TopicSelected : done ? TopicDone : TopicIdle);
            if (topicLabels != null && t < topicLabels.Length)
                Set(topicLabels[t], $"{t + 1}. {topics[t].Title}");
        }

        var topic = topics[current];
        bool locked = HistorySession.IsSaved(current);
        Set(txtTopicTitle, $"<b>{current + 1}. {topic.Title}</b>  <size=70%><color=#6B7685>({topic.English})</color></size>");
        for (int q = 0; q < questionButtons.Length; q++)
        {
            bool asked = HistorySession.IsAsked(current, q);
            questionButtons[q].gameObject.SetActive(!locked);
            questionButtons[q].interactable = !locked && !asked;
            if (questionButtons[q].image) Tint(questionButtons[q].image, asked ? QAsked : QBlue);
            Set(questionLabels[q], asked ? $"<color=#3A4350>ถามแล้ว: {topic.Questions[q]}</color>" : $"ถาม: {topic.Questions[q]}");
        }

        var got = HistorySession.Received(current);
        var sb = new StringBuilder(locked ? "<b>ข้อมูลที่บันทึก</b>\n" : "<b>คำตอบที่ได้รับ</b>\n");
        if (got.Count == 0) sb.Append(locked ? "<color=#8A93A0>ไม่มีข้อมูลที่บันทึกในหัวข้อนี้</color>" : "<color=#8A93A0>เลือกคำถามที่ต้องการถามผู้ป่วย</color>");
        foreach (var a in got)
            sb.Append("• <color=#6B7685>").Append(topic.Questions[a.Question]).Append("</color>\n   ").Append(a.Text).Append('\n');
        Set(txtAnswers, sb.ToString().TrimEnd());

        btnSave.gameObject.SetActive(!locked);
        if (savedBadge) savedBadge.SetActive(locked);
        Set(txtProgress, $"บันทึกแล้ว {HistorySession.SavedCount} / {HistorySession.TopicCount} หัวข้อ");
    }

    static void Tint(Image img, Color c)
    {
        var vp = img.GetComponent<VRPokeButton>();
        if (vp) vp.SetBaseColor(c); else img.color = c;
    }

    void Click() { if (clickSound) clickSound.Play(); }
    static void Set(TextMeshProUGUI t, string s) { if (t != null) t.text = s; }
}
