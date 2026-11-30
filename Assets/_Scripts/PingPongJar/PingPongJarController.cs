using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Clear jar on the ping-pong table (Scene_06).
/// - While a hand holds any ball: shows a bouncing arrow pointing down at the jar + "ปิงปองลงโหลนี้".
/// - When a ball is released inside the jar: reports its colour (and tells PingPongSelector, if present).
/// - ResetJar() (button "หยิบใหม่"): puts every ball that left its pile back, ready to pick again.
/// Needs a trigger collider on this GameObject covering the inside of the jar.
/// </summary>
public class PingPongJarController : MonoBehaviour
{
    [Header("Hint shown while a ball is held")]
    public GameObject indicatorRoot;
    public Transform arrow;
    public Transform hintLabel;
    public float bobAmount = 0.035f;
    public float bobSpeed = 4f;

    [Header("Link to the existing colour description UI (optional)")]
    public PingPongSelector selector;
    public bool notifySelector = true;

    [Header("Events")]
    public UnityEvent onBallDropped;
    public UnityEvent onReset;

    public PingPongSelector.PingPongColor LastDroppedColor { get; private set; } = PingPongSelector.PingPongColor.None;
    public int BallsInJar => settled.Count;

    PingPongBallItem[] balls;
    readonly HashSet<PingPongBallItem> inside = new HashSet<PingPongBallItem>();
    readonly HashSet<PingPongBallItem> settled = new HashSet<PingPongBallItem>();
    Vector3 arrowStart;
    Camera cam;

    void Start()
    {
        balls = FindObjectsOfType<PingPongBallItem>(true);
        if (selector == null) selector = FindObjectOfType<PingPongSelector>(true);
        if (arrow != null) arrowStart = arrow.localPosition;
        if (indicatorRoot != null) indicatorRoot.SetActive(false);
    }

    void Update()
    {
        bool anyHeld = false;
        for (int i = 0; i < balls.Length; i++)
            if (balls[i] != null && balls[i].IsHeld) { anyHeld = true; break; }

        if (indicatorRoot != null && indicatorRoot.activeSelf != anyHeld) indicatorRoot.SetActive(anyHeld);

        if (anyHeld)
        {
            if (arrow != null)
                arrow.localPosition = arrowStart + Vector3.up * (Mathf.Abs(Mathf.Sin(Time.time * bobSpeed)) * bobAmount);
            if (hintLabel != null)
            {
                if (cam == null) cam = Camera.main;
                if (cam != null)
                {
                    Vector3 d = hintLabel.position - cam.transform.position; d.y = 0f;
                    if (d.sqrMagnitude > 0.0001f) hintLabel.rotation = Quaternion.LookRotation(d, Vector3.up);
                }
            }
        }

        // a ball counts once it has been let go inside the jar
        foreach (var b in inside)
        {
            if (b == null || b.IsHeld || settled.Contains(b)) continue;
            settled.Add(b);
            LastDroppedColor = b.color;
            AssessmentSession.SetSelected(b.color);
            if (notifySelector && selector != null) selector.SelectColor(b.color);
            onBallDropped?.Invoke();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        var b = other.GetComponentInParent<PingPongBallItem>();
        if (b != null) inside.Add(b);
    }

    void OnTriggerExit(Collider other)
    {
        var b = other.GetComponentInParent<PingPongBallItem>();
        if (b != null) { inside.Remove(b); settled.Remove(b); }
    }

    /// <summary>Button "หยิบใหม่": empty the jar and put every loose ball back on its pile.</summary>
    public void ResetJar()
    {
        if (balls == null) balls = FindObjectsOfType<PingPongBallItem>(true);
        foreach (var b in balls)
            if (b != null && !b.IsHeld && !b.IsHome) b.ReturnHome();

        inside.Clear();
        settled.Clear();
        LastDroppedColor = PingPongSelector.PingPongColor.None;

        if (notifySelector && selector != null)
        {
            selector.selectedColor = PingPongSelector.PingPongColor.None;
            selector.ShowDefaultPrompt();
        }
        onReset?.Invoke();
    }
}
