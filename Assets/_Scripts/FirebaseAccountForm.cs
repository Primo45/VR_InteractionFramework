using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class FirebaseAccountForm : MonoBehaviour
{
    [SerializeField] private bool register;
    [SerializeField] private TMP_InputField emailInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private Button submitButton;
    [SerializeField] private Button backButton;
    [SerializeField] private TMP_Text submitLabel;

    // Used to associate future round reports with the signed-in player.
    public static string CurrentUserId { get; private set; }

    private TMP_Text status;
    private string apiKey;
    private bool submitting;

    [Serializable]
    private sealed class Settings { public string webApiKey = ""; }

    [Serializable]
    private sealed class Credentials
    {
        public string email;
        public string password;
        public bool returnSecureToken = true;
    }

    [Serializable]
    private sealed class AuthResponse { public string localId = ""; }

    [Serializable]
    private sealed class ErrorResponse { public FirebaseError error; }

    [Serializable]
    private sealed class FirebaseError { public string message; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ClearSession() => CurrentUserId = null;

    private void Awake()
    {
        ClearSession();
        CreateStatusLabel();

        var config = Resources.Load<TextAsset>("FirebaseAuth");
        if (config != null)
        {
            try
            {
                apiKey = JsonUtility.FromJson<Settings>(config.text)?.webApiKey?.Trim();
            }
            catch (ArgumentException)
            {
                Debug.LogWarning("FirebaseAuth.json could not be read.");
            }
        }

        if (string.IsNullOrEmpty(apiKey))
        {
            status.text = "ระบบบัญชียังไม่ได้ตั้งค่า";
            submitButton.interactable = false;
        }
    }

    public void Submit()
    {
        if (submitting || string.IsNullOrEmpty(apiKey))
            return;

        string email = emailInput.text.Trim();
        int at = email.IndexOf('@');
        if (at <= 0 || at == email.Length - 1 || email.IndexOf('@', at + 1) >= 0 || email.Contains(" "))
        {
            status.text = "กรุณากรอกอีเมลให้ถูกต้อง";
            return;
        }

        if (passwordInput.text.Length == 0 || (register && passwordInput.text.Length < 6))
        {
            status.text = register ? "ตั้งรหัสผ่านอย่างน้อย 6 ตัวอักษร" : "กรุณากรอกรหัสผ่าน";
            return;
        }

        StartCoroutine(Authenticate(email, passwordInput.text));
    }

    private IEnumerator Authenticate(string email, string password)
    {
        SetSubmitting(true);
        status.text = register ? "กำลังสมัครสมาชิก..." : "กำลังเข้าสู่ระบบ...";

        string action = register ? "signUp" : "signInWithPassword";
        string url = $"https://identitytoolkit.googleapis.com/v1/accounts:{action}?key={UnityWebRequest.EscapeURL(apiKey)}";
        string body = JsonUtility.ToJson(new Credentials { email = email, password = password });

        using (var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
        {
            request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = 15;
            request.redirectLimit = 0;
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                var response = ParseResponse<AuthResponse>(request.downloadHandler.text);
                if (!string.IsNullOrEmpty(response?.localId))
                {
                    CurrentUserId = response.localId;
                    passwordInput.SetTextWithoutNotify("");
                    SceneManager.LoadScene("Scene_03_Tutorial");
                    yield break;
                }
            }

            status.text = GetErrorMessage(request);
        }

        SetSubmitting(false);
    }

    private static T ParseResponse<T>(string json) where T : class
    {
        if (string.IsNullOrEmpty(json))
            return null;

        try { return JsonUtility.FromJson<T>(json); }
        catch (ArgumentException) { return null; }
    }

    private string GetErrorMessage(UnityWebRequest request)
    {
        if (request.result == UnityWebRequest.Result.ConnectionError)
        {
            return register
                ? "เชื่อมต่อไม่สำเร็จ ตรวจสอบอินเทอร์เน็ตแล้วลองเข้าสู่ระบบหรือลองสมัครใหม่"
                : "เชื่อมต่อไม่สำเร็จ ตรวจสอบอินเทอร์เน็ตแล้วลองอีกครั้ง";
        }

        string message = ParseResponse<ErrorResponse>(request.downloadHandler.text)?.error?.message ?? "";
        string code = message.Split(':')[0].Trim();
        switch (code)
        {
            case "EMAIL_EXISTS": return "อีเมลนี้มีบัญชีแล้ว กรุณาเข้าสู่ระบบ";
            case "INVALID_EMAIL": return "กรุณากรอกอีเมลให้ถูกต้อง";
            case "WEAK_PASSWORD":
            case "PASSWORD_DOES_NOT_MEET_REQUIREMENTS": return "รหัสผ่านไม่ตรงตามข้อกำหนด กรุณาตั้งรหัสผ่านใหม่";
            case "EMAIL_NOT_FOUND":
            case "INVALID_PASSWORD":
            case "INVALID_LOGIN_CREDENTIALS": return "อีเมลหรือรหัสผ่านไม่ถูกต้อง";
            case "USER_DISABLED": return "บัญชีนี้ถูกระงับการใช้งาน";
            case "TOO_MANY_ATTEMPTS_TRY_LATER":
            case "QUOTA_EXCEEDED": return "มีการส่งคำขอมากเกินไป กรุณาลองใหม่ภายหลัง";
            case "OPERATION_NOT_ALLOWED":
            case "CONFIGURATION_NOT_FOUND": return "ระบบบัญชียังตั้งค่าไม่เสร็จ กรุณาติดต่อผู้ดูแล";
            default: return "ระบบบัญชีตอบกลับผิดพลาด กรุณาลองอีกครั้ง";
        }
    }

    private void SetSubmitting(bool value)
    {
        submitting = value;
        submitButton.interactable = !value;
        backButton.interactable = !value;
        emailInput.interactable = !value;
        passwordInput.interactable = !value;
    }

    private void CreateStatusLabel()
    {
        var label = new GameObject("Account Status", typeof(RectTransform), typeof(TextMeshProUGUI));
        var rect = (RectTransform)label.transform;
        rect.SetParent(transform.parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0, -615);
        rect.sizeDelta = new Vector2(2350, 155);

        status = label.GetComponent<TextMeshProUGUI>();
        status.font = submitLabel.font;
        status.fontSharedMaterial = submitLabel.fontSharedMaterial;
        status.color = submitLabel.color;
        status.alignment = TextAlignmentOptions.Center;
        status.enableAutoSizing = true;
        status.fontSizeMin = 65;
        status.fontSizeMax = 115;
        status.raycastTarget = false;
    }
}
