using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 3อ. 3ส. room: "ยืนยันคำตอบ" in front of the crate → red warning → on confirm every item is locked,
/// the crate contents are stored and the result scene is loaded. Any number of items (even none) is allowed.
/// </summary>
public class HealthChoiceAnswerFlow : MonoBehaviour
{
    public HealthChoiceCrate crate;
    public Button confirmButton;
    public ConfirmDialog dialog;
    public string resultScene = "Scene_06_Result";
    public float loadDelay = 1.2f;
    public AudioSource confirmSound;

    bool locked;

    void Awake() { if (confirmButton) confirmButton.onClick.AddListener(OnConfirmPressed); }

    public void OnConfirmPressed()
    {
        if (locked || dialog == null || dialog.IsOpen) return;
        dialog.Show(PingPongAnswerFlow.WarnTitle, PingPongAnswerFlow.WarnBody, "ยืนยันคำตอบ", "ตรวจสอบอีกครั้ง", Lock, null);
    }

    void Lock()
    {
        if (locked) return;
        locked = true;
        var keys = new List<string>();
        if (crate) { crate.locked = true; foreach (var i in crate.Items) keys.Add(i.key); }
        HealthChoiceSession.Set(keys);
        foreach (var i in FindObjectsByType<HealthChoiceItem>(FindObjectsInactive.Include, FindObjectsSortMode.None)) i.Lock();
        if (confirmButton) confirmButton.interactable = false;
        if (confirmSound) confirmSound.Play();
        StartCoroutine(LoadResult());
    }

    IEnumerator LoadResult()
    {
        if (dialog) dialog.ShowInfoNoButton("บันทึกคำตอบแล้ว", "กำลังไปหน้าสรุปผลการประเมิน…");
        yield return new WaitForSeconds(loadDelay);
        SceneManager.LoadScene(resultScene);
    }
}
