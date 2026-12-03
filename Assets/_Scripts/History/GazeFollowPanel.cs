using UnityEngine;

/// <summary>
/// Keeps a world-space panel in front of the player, upright and facing them (no tilt).
/// "Lazy follow": it stays put while it is inside the player's view cone and glides to where they are
/// looking once they turn away. The player can make it bigger / smaller with <see cref="ZoomIn"/> / <see cref="ZoomOut"/>
/// (the size is kept for the next cases).
/// </summary>
public class GazeFollowPanel : MonoBehaviour
{
    [Tooltip("Distance from the eyes (m)")]
    public float distance = 1.3f;
    [Tooltip("Panel centre relative to eye height (m)")]
    public float heightOffset = -0.12f;
    [Tooltip("Re-centre when the panel is more than this many degrees (yaw) from where the player looks")]
    public float followAngle = 40f;
    [Tooltip("After re-centring, the panel sits this many degrees to the side it came from (so it does not cover what they look at)")]
    public float sideOffset = 12f;
    [Tooltip("Keep the panel at least clearAngle degrees (yaw) away from this point (the patient), so it never covers them. Found automatically if empty.")]
    public Transform keepClear;
    public float clearAngle = 36f;
    public float smooth = 4f;
    public bool follow = true;
    [Tooltip("Never inside a wall: if a wall is closer than the panel, the panel comes in front of it")]
    public bool avoidWalls = true;
    public float minDistance = 0.45f;

    public float minZoom = 0.7f, maxZoom = 1.7f, zoomStep = 0.15f;
    static float savedZoom = 1f;

    Vector3 baseScale;
    float yaw;              // where the panel sits (world yaw, degrees)
    bool placed;
    Camera cam;
    float startTime;

    void Awake() { baseScale = transform.localScale; startTime = Time.time; ApplyZoom(); }

    void Start()
    {
        if (keepClear == null)
        {
            var sp = FindFirstObjectByType<CasePatientSpawner>();
            if (sp != null) keepClear = sp.seatPoint != null ? sp.seatPoint : sp.transform;
        }
    }

    /// <summary>Moves a wanted yaw out of the patient's direction (to the side it is already on).</summary>
    float AvoidPatient(float want, Vector3 eye, float preferSide)
    {
        if (keepClear == null) return want;
        var d = keepClear.position - eye; d.y = 0;
        if (d.sqrMagnitude < 1e-4f) return want;
        float py = Yaw(d);
        float delta = Mathf.DeltaAngle(py, want);
        if (Mathf.Abs(delta) >= clearAngle) return want;
        float side = Mathf.Abs(delta) > 1f ? Mathf.Sign(delta) : preferSide;
        return py + side * clearAngle;
    }

    public float Zoom => savedZoom;
    public void ZoomIn() { savedZoom = Mathf.Min(maxZoom, savedZoom + zoomStep); ApplyZoom(); }
    public void ZoomOut() { savedZoom = Mathf.Max(minZoom, savedZoom - zoomStep); ApplyZoom(); }
    void ApplyZoom() { if (baseScale != Vector3.zero) transform.localScale = baseScale * savedZoom; }

    void LateUpdate()
    {
        if (cam == null || !cam.isActiveAndEnabled) cam = ViewCamera();
        if (cam == null || Time.time - startTime < 0.3f) return;   // let the rig settle first
        var head = cam.transform;
        float headYaw = Yaw(head.forward);

        if (!placed)
        {
            // start where the scene put the panel (direction from the eyes), but at the follow distance
            var d = transform.position - head.position; d.y = 0;
            yaw = d.sqrMagnitude > 1e-4f ? Yaw(d) : headYaw;
            float side = 1f;
            if (keepClear != null) { var pd = keepClear.position - head.position; pd.y = 0; side = Mathf.Sign(Mathf.DeltaAngle(Yaw(pd), yaw)); if (side == 0) side = 1f; }
            yaw = AvoidPatient(yaw, head.position, side);
        }
        else if (follow)
        {
            float delta = Mathf.DeltaAngle(headYaw, yaw);
            if (Mathf.Abs(delta) > followAngle) yaw = AvoidPatient(headYaw + Mathf.Sign(delta) * sideOffset, head.position, Mathf.Sign(delta));
        }

        Vector3 dir = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
        float dist = distance;
        if (avoidWalls)
        {
            Vector3 to = dir * distance + Vector3.up * heightOffset;
            foreach (var h in Physics.RaycastAll(head.position, to.normalized, to.magnitude + 0.12f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (!h.collider || h.collider.transform.IsChildOf(transform) || h.collider.transform.IsChildOf(head.root)) continue;
                if (h.collider.attachedRigidbody && !h.collider.attachedRigidbody.isKinematic) continue;
                dist = Mathf.Min(dist, Mathf.Max(minDistance, (h.distance - 0.12f) * distance / Mathf.Max(0.01f, to.magnitude)));
            }
        }
        Vector3 target = head.position + dir * dist;
        target.y = head.position.y + heightOffset;
        float k = placed ? 1f - Mathf.Exp(-smooth * Time.deltaTime) : 1f;
        if (follow || !placed)
        {
            transform.position = Vector3.Lerp(transform.position, target, k);
            var face = transform.position - head.position; face.y = 0;
            if (face.sqrMagnitude > 1e-4f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(face.normalized, Vector3.up), k);
        }
        placed = true;
    }

    static float Yaw(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;

    /// <summary>The camera the player sees through (VRIF: CenterEyeAnchor), else Camera.main.</summary>
    public static Camera ViewCamera()
    {
        foreach (var c in Camera.allCameras)
            if (c.name == "CenterEyeAnchor" && c.isActiveAndEnabled) return c;
        Camera best = null;
        foreach (var c in Camera.allCameras)
            if (c.isActiveAndEnabled && c.targetTexture == null && (best == null || c.depth > best.depth)) best = c;
        return best != null ? best : Camera.main;
    }
}
