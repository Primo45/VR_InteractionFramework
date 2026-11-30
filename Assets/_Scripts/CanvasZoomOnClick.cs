using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Put on a world-space Canvas (e.g. the tutorial screen on the PC monitor).
/// Pointing the VR laser at the canvas and pulling the trigger (a UI click) on any part that is not a button
/// brings the canvas up in front of the player's eyes, larger and easier to read. Click again to send it back.
/// Buttons keep working normally (their click is handled by the Button and does not reach this component).
/// </summary>
public class CanvasZoomOnClick : MonoBehaviour, IPointerClickHandler
{
    [Tooltip("Distance in front of the eyes when zoomed (m)")]
    public float zoomDistance = 0.6f;
    [Tooltip("Canvas width when zoomed (m)")]
    public float zoomWidth = 0.8f;
    [Tooltip("Height offset from eye level when zoomed (m)")]
    public float zoomHeightOffset = -0.05f;
    public float animTime = 0.3f;
    [Tooltip("Optional: leave empty to use CenterEyeAnchor / Camera.main")]
    public Transform eye;

    public bool IsZoomed { get; private set; }

    Vector3 homePos, homeScale;
    Quaternion homeRot;
    Coroutine anim;

    void Awake()
    {
        homePos = transform.position;
        homeRot = transform.rotation;
        homeScale = transform.localScale;
    }

    public void OnPointerClick(PointerEventData eventData) => Toggle();

    public void Toggle()
    {
        if (IsZoomed) ZoomOut(); else ZoomIn();
    }

    public void ZoomIn()
    {
        var e = GetEye();
        if (e == null) return;
        Vector3 fwd = e.forward; fwd.y = 0;
        if (fwd.sqrMagnitude < 0.001f) fwd = transform.forward;
        fwd.Normalize();
        Vector3 pos = e.position + fwd * zoomDistance + Vector3.up * zoomHeightOffset;
        var rt = transform as RectTransform;
        float widthUnits = rt ? rt.rect.width : 1000f;
        float s = zoomWidth / Mathf.Max(1f, widthUnits);
        IsZoomed = true;
        Animate(pos, Quaternion.LookRotation(fwd, Vector3.up), Vector3.one * s);
    }

    public void ZoomOut()
    {
        IsZoomed = false;
        Animate(homePos, homeRot, homeScale);
    }

    void Animate(Vector3 p, Quaternion r, Vector3 s)
    {
        if (anim != null) StopCoroutine(anim);
        anim = StartCoroutine(AnimRoutine(p, r, s));
    }

    IEnumerator AnimRoutine(Vector3 p, Quaternion r, Vector3 s)
    {
        Vector3 p0 = transform.position, s0 = transform.localScale;
        Quaternion r0 = transform.rotation;
        for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / Mathf.Max(0.01f, animTime))
        {
            float k = Mathf.SmoothStep(0, 1, t);
            transform.SetPositionAndRotation(Vector3.Lerp(p0, p, k), Quaternion.Slerp(r0, r, k));
            transform.localScale = Vector3.Lerp(s0, s, k);
            yield return null;
        }
        transform.SetPositionAndRotation(p, r);
        transform.localScale = s;
        anim = null;
    }

    Transform GetEye()
    {
        if (eye != null && eye.gameObject.activeInHierarchy) return eye;
        var ce = GameObject.Find("CenterEyeAnchor");
        if (ce != null && ce.activeInHierarchy) eye = ce.transform;
        else if (Camera.main != null) eye = Camera.main.transform;
        return eye;
    }
}
