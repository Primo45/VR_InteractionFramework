using BNG;
using UnityEngine;

/// <summary>
/// "Zoom" for VR: brings the player's view (and hands) closer to what they look at, or higher / lower, so instruments
/// that sit high (stadiometer head plate) or low (scale, bins) are easy to see and reach.
/// Controllers (Meta Quest 3): hold A or X = move in towards where you look (also up / down with the gaze),
/// hold B or Y = move back out to where you started. The floating toolbar has the same as buttons (hand tracking).
/// The whole rig moves (head and hands together), so grabbing still lines up with the hands. Limits: at most
/// <see cref="maxForward"/> m in, <see cref="maxUp"/> m up, <see cref="maxDown"/> m down; never through walls or objects.
/// </summary>
public class ViewZoom : MonoBehaviour
{
    public float speed = 0.55f;
    public float maxForward = 0.8f, maxUp = 0.45f, maxDown = 0.7f;
    [Tooltip("Keep the eyes this far from any surface (m)")]
    public float headRadius = 0.14f;
    public bool useControllerButtons = true;
    public float buttonStep = 0.12f;

    BNGPlayerController pc; CharacterController cc; Transform eye;
    float baseOffset, lifted; Vector3 moved; bool init;
    float pendingIn, pendingUp; bool pendingReset;

    public float Lifted => lifted;
    public Vector3 Moved => moved;

    void Init()
    {
        init = true;
        pc = GetComponentInChildren<BNGPlayerController>(true);
        cc = pc ? pc.GetComponent<CharacterController>() : GetComponentInChildren<CharacterController>(true);
        foreach (var t in GetComponentsInChildren<Transform>(true)) if (t.name == "CenterEyeAnchor") { eye = t; break; }
        if (!eye && Camera.main) eye = Camera.main.transform;
        if (pc) baseOffset = pc.CharacterControllerYOffset;
    }

    void Update()
    {
        if (!init) Init();
        if (!eye) return;
        float d = speed * Time.deltaTime;
        var ib = InputBridge.Instance;
        bool zin = useControllerButtons && ib && (ib.AButton || ib.XButton);
        bool zout = useControllerButtons && ib && (ib.BButton || ib.YButton);
        if (zin) Approach(eye.forward, d);
        else if (zout) Retreat(d);
        // toolbar steps (animated)
        if (pendingReset) { Retreat(d * 1.5f); if (moved.sqrMagnitude < 1e-6f && Mathf.Abs(lifted) < 1e-4f) pendingReset = false; }
        if (Mathf.Abs(pendingIn) > 1e-4f)
        {
            float s = Mathf.Sign(pendingIn) * Mathf.Min(Mathf.Abs(pendingIn), d);
            pendingIn -= s;
            if (s > 0) Approach(Flat(eye.forward), s); else Retreat(-s, false);
        }
        if (Mathf.Abs(pendingUp) > 1e-4f)
        {
            float s = Mathf.Sign(pendingUp) * Mathf.Min(Mathf.Abs(pendingUp), d);
            pendingUp -= s;
            Lift(s);
        }
        if (pc) pc.CharacterControllerYOffset = baseOffset + lifted;
    }

    // ------------------------------------------------------------------ toolbar
    public void StepCloser() { pendingIn += buttonStep; pendingReset = false; }
    public void StepBack() { pendingIn -= buttonStep; pendingReset = false; }
    public void Raise() { pendingUp += buttonStep * 0.8f; pendingReset = false; }
    public void Lower() { pendingUp -= buttonStep * 0.8f; pendingReset = false; }
    public void ResetView() { pendingIn = pendingUp = 0f; pendingReset = true; }

    // ------------------------------------------------------------------ moves
    void Approach(Vector3 dir, float dist)
    {
        Vector3 h = new Vector3(dir.x, 0f, dir.z) * dist;
        float v = dir.y * dist;
        Vector3 next = moved + h;
        if (next.magnitude > maxForward) h = next.normalized * maxForward - moved;
        if (h.sqrMagnitude > 1e-8f && !Blocked(h.normalized, h.magnitude)) Move(h);
        Lift(v);
    }

    void Retreat(float dist, bool alsoHeight = true)
    {
        if (moved.sqrMagnitude > 1e-8f)
        {
            Vector3 h = -moved.normalized * Mathf.Min(dist, moved.magnitude);
            if (!Blocked(h.normalized, h.magnitude)) Move(h); else moved += h;   // never stuck away from home
        }
        if (alsoHeight) lifted = Mathf.MoveTowards(lifted, 0f, dist);
    }

    void Lift(float v)
    {
        if (Mathf.Abs(v) < 1e-6f) return;
        float next = Mathf.Clamp(lifted + v, -maxDown, maxUp);
        float dv = next - lifted;
        if (dv > 0 && Blocked(Vector3.up, dv)) return;
        if (dv < 0 && Blocked(Vector3.down, -dv)) return;
        lifted = next;
    }

    void Move(Vector3 h)
    {
        var before = (cc ? cc.transform : transform).position;
        if (cc && cc.enabled) cc.Move(h);
        else (pc ? pc.transform : transform).position += h;
        var after = (cc ? cc.transform : transform).position;
        Vector3 real = after - before; real.y = 0f;
        moved += real;
    }

    bool Blocked(Vector3 dir, float dist)
    {
        var hits = Physics.SphereCastAll(eye.position, headRadius, dir, dist + 0.02f, ~0, QueryTriggerInteraction.Ignore);
        foreach (var h in hits)
        {
            if (!h.collider || h.collider.transform.IsChildOf(transform)) continue;
            if (h.collider.attachedRigidbody && h.collider.attachedRigidbody.GetComponent<Grabbable>()) continue;
            return true;
        }
        return false;
    }

    static Vector3 Flat(Vector3 v) { v.y = 0; return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward; }
}
