using UnityEngine;

/// <summary>
/// Keeps a world-space panel / label turned towards the player's eyes so it can always be read.
/// Big panels stay upright (maxPitch 0..15); small labels may also tilt up/down towards the eyes.
/// </summary>
public class FaceViewer : MonoBehaviour
{
    [Tooltip("How far (degrees) the panel may tilt up/down towards the eyes. 0 = always upright.")]
    public float maxPitch = 12f;
    [Tooltip("Turn speed (higher = snappier)")]
    public float smooth = 6f;
    [Tooltip("If > 0: the panel comes no further than this (m) from the eyes, sliding towards the player along the line to its home spot, so turning it never pushes it into a wall behind.")]
    public float maxDistance = 0f;
    [Tooltip("Always slide this far (m) from the home spot towards the player, so the turned edges clear the wall behind.")]
    public float pullIn = 0f;
    [Tooltip("If > 0: station mode. The panel stays at its home spot by its station and may slide at most this far (m) towards a player who stands further than slideFrom away; it never follows them around the room.")]
    public float maxSlide = 0f;
    public float slideFrom = 1.2f;
    [Tooltip("Station panels: when turning would put an edge (or the back) into a wall or other fixed object, the panel steps out just far enough to stay clear.")]
    public bool avoidWalls = false;
    [Tooltip("Gap (m) kept between the panel and a wall.")]
    public float wallGap = 0.05f;

    Camera cam;
    bool snap;
    Vector3 home; bool haveHome;

    void OnEnable() { snap = true; if (!haveHome) { home = transform.position; haveHome = true; } }

    /// <summary>Moves the spot the panel belongs to (editor tools / layout changes).</summary>
    public void SetHome(Vector3 p) { home = p; haveHome = true; }

    void LateUpdate()
    {
        if (cam == null || !cam.isActiveAndEnabled) cam = GazeFollowPanel.ViewCamera();
        if (cam == null) return;
        var eye = cam.transform.position;
        float k = snap ? 1f : 1f - Mathf.Exp(-smooth * Time.deltaTime);
        if (avoidWalls)
        {
            Vector3 p = (maxSlide > 0f || maxDistance > 0f || pullIn > 0f) ? Place(eye) : home;
            Quaternion r = LookFrom(p, eye);
            p = ClearOfWalls(p, r);
            transform.position = Vector3.Lerp(transform.position, p, k);
            transform.rotation = Quaternion.Slerp(transform.rotation, r, k);
            snap = false;
            return;
        }
        if (maxSlide > 0f || maxDistance > 0f || pullIn > 0f) transform.position = Vector3.Lerp(transform.position, Place(eye), k);
        transform.rotation = Quaternion.Slerp(transform.rotation, Look(eye), k);
        snap = false;
    }

    /// <summary>The rotation that shows the readable side to an eye at <paramref name="eye"/>.</summary>
    public Quaternion Look(Vector3 eye) => LookFrom(transform.position, eye);

    Quaternion LookFrom(Vector3 pos, Vector3 eye)
    {
        var d = pos - eye;
        var flat = new Vector3(d.x, 0f, d.z);
        if (flat.sqrMagnitude < 1e-4f) return transform.rotation;
        float yaw = Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg;
        float pitch = maxPitch > 0f ? Mathf.Clamp(-Mathf.Atan2(d.y, flat.magnitude) * Mathf.Rad2Deg, -maxPitch, maxPitch) : 0f;
        return Quaternion.Euler(pitch, yaw, 0f);
    }

    /// <summary>Home spot, pulled in to maxDistance (horizontally) from the eye.</summary>
    public Vector3 Place(Vector3 eye)
    {
        if (!haveHome) { home = transform.position; haveHome = true; }
        var d = home - eye; d.y = 0f;
        float m = d.magnitude;
        if (m < 1e-3f) return home;
        if (maxSlide > 0f)
        {
            float s = Mathf.Clamp(m - slideFrom, 0f, maxSlide);
            var q = home - d / m * s; q.y = home.y;
            return q;
        }
        float want = Mathf.Max(0.6f, m - pullIn);                 // pull in, but never closer than 0.6 m
        if (maxDistance > 0f) want = Mathf.Min(want, maxDistance);
        want = Mathf.Min(want, m);
        var p = eye + d / m * want; p.y = home.y;
        return p;
    }

    /// <summary>Editor / test helper: place and turn for an eye position at once.</summary>
    public void FaceNow(Vector3 eye)
    {
        if (!haveHome) { home = transform.position; haveHome = true; }
        Vector3 p = (maxSlide > 0f || maxDistance > 0f || pullIn > 0f) ? Place(eye) : (avoidWalls ? home : transform.position);
        Quaternion r = LookFrom(p, eye);
        if (avoidWalls) p = ClearOfWalls(p, r);
        transform.position = p;
        transform.rotation = r;
    }

    /// <summary>Half width / half height of the panel in metres (from its RectTransform).</summary>
    public Vector2 HalfSize()
    {
        var rt = transform as RectTransform;
        if (rt == null) return new Vector2(0.2f, 0.2f);
        var s = transform.lossyScale;
        return new Vector2(Mathf.Abs(rt.rect.width * s.x) * 0.5f, Mathf.Abs(rt.rect.height * s.y) * 0.5f);
    }

    static readonly RaycastHit[] hits = new RaycastHit[16];

    bool Blocks(Collider c)
    {
        if (c == null || c.isTrigger) return false;
        if (c.transform.IsChildOf(transform)) return false;               // the panel's own parts
        if (c.attachedRigidbody != null) return false;                    // things that move: instruments, the player, the patient
        if (c is CharacterController) return false;
        if (c.GetComponentInParent<Canvas>() != null) return false;       // other panels / UI hit boxes
        return true;
    }

    /// <summary>Distance along a ray from the panel centre to the first wall (or fixed object), or -1.</summary>
    float WallAlong(Vector3 from, Vector3 dir, float len, out Vector3 normal)
    {
        normal = Vector3.zero;
        int n = Physics.RaycastNonAlloc(from, dir, hits, len, ~0, QueryTriggerInteraction.Ignore);
        float best = -1f;
        for (int i = 0; i < n; i++)
            if (Blocks(hits[i].collider) && (best < 0f || hits[i].distance < best)) { best = hits[i].distance; normal = hits[i].normal; }
        return best;
    }

    /// <summary>Moves <paramref name="p"/> (turned by <paramref name="r"/>) out of any wall its edges or back would go into.</summary>
    public Vector3 ClearOfWalls(Vector3 p, Quaternion r)
    {
        var h = HalfSize();
        var right = r * Vector3.right; right.y = 0f; right.Normalize();
        var back = r * Vector3.forward; back.y = 0f; back.Normalize();    // forward points away from the eyes
        for (int pass = 0; pass < 3; pass++)
        {
            bool moved = false;
            foreach (float yOff in new[] { 0f, h.y * 0.8f, -h.y * 0.8f })
            {
                var c = p + Vector3.up * yOff;
                foreach (var dir in new[] { right, -right, back, (right + back).normalized, (-right + back).normalized })
                {
                    float need = (dir == back ? 0f : (dir == right || dir == -right ? h.x : h.x * 0.7071f)) + wallGap;
                    float hit = WallAlong(c, dir, need, out var nrm);
                    if (hit < 0f) continue;
                    nrm.y = 0f;
                    if (nrm.sqrMagnitude < 1e-4f) nrm = -dir; else nrm.Normalize();
                    float push = (need - hit) / Mathf.Max(0.3f, Vector3.Dot(-dir, nrm));
                    p += nrm * push;
                    moved = true;
                }
            }
            if (!moved) break;
        }
        return p;
    }
}
