using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// World-space warning dialog (red text, warning icon) with a confirm button and a second button.
/// Used before any answer is locked: nothing is locked until the player presses "ยืนยันคำตอบ" here.
/// </summary>
public class ConfirmDialog : MonoBehaviour
{
    public GameObject root;                 // the panel that is shown/hidden
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI bodyText;
    public Button confirmButton;
    public TextMeshProUGUI confirmLabel;
    public Button cancelButton;
    public TextMeshProUGUI cancelLabel;
    public AudioSource clickSound;

    Action onConfirm, onCancel;
    float confirmX, cancelX;
    float openedAt = -10f;
    const float InputGuard = 0.6f;   // a finger that pressed the opening button must not hit the dialog at once

    void Awake()
    {
        if (root == null) root = gameObject;
        if (confirmButton) confirmX = ((RectTransform)confirmButton.transform).anchoredPosition.x;
        if (cancelButton) cancelX = ((RectTransform)cancelButton.transform).anchoredPosition.x;
        if (confirmButton) confirmButton.onClick.AddListener(() => Close(true));
        if (cancelButton) cancelButton.onClick.AddListener(() => Close(false));
        if (root) root.SetActive(false);
    }

    public bool IsOpen => root && root.activeSelf;

    /// <summary>Two-button warning. onCancel may be null (then the second button just closes).</summary>
    public void Show(string title, string body, string confirmText, string cancelText, Action confirm, Action cancel)
    {
        onConfirm = confirm; onCancel = cancel;
        if (titleText) titleText.text = title;
        if (bodyText) bodyText.text = body;
        if (confirmLabel) confirmLabel.text = confirmText;
        if (cancelLabel) cancelLabel.text = cancelText;
        if (confirmButton) confirmButton.gameObject.SetActive(!string.IsNullOrEmpty(confirmText));
        if (cancelButton) cancelButton.gameObject.SetActive(!string.IsNullOrEmpty(cancelText));
        bool both = !string.IsNullOrEmpty(confirmText) && !string.IsNullOrEmpty(cancelText);
        SetX(confirmButton, both ? confirmX : 0f);
        SetX(cancelButton, both ? cancelX : 0f);
        if (root) root.SetActive(true);
        openedAt = Time.unscaledTime;
    }

    /// <summary>Single "ตกลง" message (e.g. nothing chosen yet).</summary>
    public void ShowInfo(string title, string body)
    {
        Show(title, body, "", "ตกลง", null, null);
    }

    /// <summary>Message without buttons (e.g. "กำลังไปหน้าสรุปผล…").</summary>
    public void ShowInfoNoButton(string title, string body)
    {
        Show(title, body, "", "", null, null);
    }

    static void SetX(Button b, float x)
    {
        if (!b) return;
        var rt = (RectTransform)b.transform; var p = rt.anchoredPosition; p.x = x; rt.anchoredPosition = p;
        foreach (Transform sib in rt.parent)                      // its glow halo follows
            if (sib.name == "AF_Glow_" + b.name) { var g = (RectTransform)sib; var q = g.anchoredPosition; q.x = x; g.anchoredPosition = q; }
    }

    public void Hide()
    {
        if (root) root.SetActive(false);
        onConfirm = onCancel = null;
    }

    void Close(bool confirmed)
    {
        if (Time.unscaledTime - openedAt < InputGuard) return;
        if (clickSound) clickSound.Play();
        var a = confirmed ? onConfirm : onCancel;
        Hide();
        a?.Invoke();
    }
}
