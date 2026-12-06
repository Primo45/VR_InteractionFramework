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
        if (maxSlide > 0f || maxDistance > 0f || pullIn > 0f) transform.position = Vector3.Lerp(transform.position, Place(eye), k);
        transform.rotation = Quaternion.Slerp(transform.rotation, Look(eye), k);
        snap = false;
    }

    /// <summary>The rotation that shows the readable side to an eye at <paramref name="eye"/>.</summary>
    public Quaternion Look(Vector3 eye)
    {
        var d = transform.position - eye;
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
        if (maxSlide > 0f || maxDistance > 0f || pullIn > 0f) transform.position = Place(eye);
        transform.rotation = Look(eye);
    }
}
