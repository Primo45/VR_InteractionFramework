using System.Collections.Generic;
using BNG;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

/// <summary>
/// Makes a world-space UI button easy to press in VR:
/// - glows (halo behind the button + slight grow) when a fingertip is close or the laser points at it,
/// - presses when the fingertip touches it (no physics trigger / rigidbody needed),
/// - laser + trigger click keeps working through the normal UI Button.
/// </summary>
[RequireComponent(typeof(Button))]
public class VRPokeButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image glow;                         // halo drawn behind the button
    public Color glowColor = new Color(1f, 0.86f, 0.25f, 0.95f);
    public float hoverDistance = 0.12f;        // m in front of the button that counts as "about to press"
    public float pressDepth = 0.012f;          // fingertip closer than this (or behind the face) = press
    public float rectMargin = 0.15f;           // extra hit area around the button (fraction)

    Button btn; RectTransform rt; Vector3 baseScale, baseGlowScale = Vector3.one;
    Image body; Color bodyColor;
    bool laser, finger, armed, pressedFlash;
    float lastPress = -10f;

    static readonly List<Transform> tips = new List<Transform>();
    static float tipsRefreshed = -10f;

    void Awake()
    {
        btn = GetComponent<Button>(); rt = (RectTransform)transform; baseScale = rt.localScale;
        body = btn.image; if (body) bodyColor = body.color;
        if (glow) baseGlowScale = glow.rectTransform.localScale;
    }

    void Start()
    {
        // fingertips found → this component does the poking; the old trigger-based press would fire twice
        if (HasFingertips) foreach (var u in GetComponentsInChildren<UIButtonCollider>(true)) u.enabled = false;
    }

    void OnEnable() { if (glow) glow.gameObject.SetActive(true); }
    void OnDisable() { laser = finger = armed = false; if (rt) rt.localScale = baseScale; if (body) body.color = bodyColor; if (glow) glow.gameObject.SetActive(false); }

    /// <summary>Changes the button's normal colour (the hover tint is applied on top of it).</summary>
    public void SetBaseColor(Color c)
    {
        if (!btn) Awake();
        bodyColor = c;
        if (body && !(finger || laser)) body.color = c;
    }

    public void OnPointerEnter(PointerEventData e) { laser = true; }
    public void OnPointerExit(PointerEventData e) { laser = false; }

    /// <summary>True when the scene has fingertip UI triggers (then UIButtonCollider is not needed).</summary>
    public static bool HasFingertips { get { Refresh(); return tips.Count > 0; } }

    static void Refresh()
    {
        if (Time.unscaledTime - tipsRefreshed < 1f && tips.Count > 0) return;
        tipsRefreshed = Time.unscaledTime;
        tips.Clear();
        foreach (var t in FindObjectsByType<UITrigger>(FindObjectsSortMode.None))
            if (t.isActiveAndEnabled) tips.Add(t.transform);
    }

    void Update()
    {
        Refresh();
        float sx = rt.lossyScale.x, sz = Mathf.Abs(rt.lossyScale.z) > 1e-6f ? rt.lossyScale.z : rt.lossyScale.x;
        var r = rt.rect;
        float hw = r.width * 0.5f * (1 + rectMargin), hh = r.height * 0.5f * (1 + rectMargin);
        bool near = false, touching = false, infront = false;
        foreach (var t in tips)
        {
            if (!t) continue;
            var lp = rt.InverseTransformPoint(t.position);
            if (Mathf.Abs(lp.x - r.center.x) > hw || Mathf.Abs(lp.y - r.center.y) > hh) continue;
            float d = lp.z * sz;                    // < 0 : in front of the face (player side)
            if (d > -hoverDistance && d < 0.05f) near = true;
            if (d < -0.025f && d > -hoverDistance) infront = true;
            if (d >= -pressDepth && d < 0.05f) touching = true;
        }
        finger = near;
        if (infront) armed = true;
        if (!near) armed = false;
        if (touching && armed && btn.interactable && Time.unscaledTime - lastPress > 0.5f)
        {
            armed = false; lastPress = Time.unscaledTime;
            btn.onClick.Invoke();
        }

        bool hot = (finger || laser) && btn.interactable;
        float flash = Time.unscaledTime - lastPress < 0.25f ? 1f : 0f;
        float now = Time.unscaledTime;
        if (glow)
        {
            glow.gameObject.SetActive(true);
            var c = glowColor;
            if (!btn.interactable) c.a *= 0.12f;
            else if (flash > 0) c.a = 1f;
            else if (hot) c.a *= 0.8f + 0.2f * Mathf.Sin(now * 9f);          // detected: bright, fast pulse
            else c.a *= 0.38f + 0.08f * Mathf.Sin(now * 2.2f);               // idle: soft neon breathing
            glow.color = c;
            var g = glow.rectTransform; g.localScale = Vector3.Lerp(g.localScale, baseGlowScale * (hot || flash > 0 ? 1.06f : 1f), Time.unscaledDeltaTime * 12f);
        }
        if (body)
        {
            var target = hot || flash > 0 ? Color.Lerp(bodyColor, Color.white, 0.22f) : bodyColor;
            body.color = Color.Lerp(body.color, target, Time.unscaledDeltaTime * 14f);
        }
        float s = flash > 0 ? 0.94f : hot ? 1.08f : 1f;
        rt.localScale = Vector3.Lerp(rt.localScale, baseScale * s, Time.unscaledDeltaTime * 14f);
    }
}
