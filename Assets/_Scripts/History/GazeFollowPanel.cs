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

    [Tooltip("Never behind or inside the patient: when the panel would overlap the patient's body (seen from the eyes), it comes in front of them, between the player and the patient")]
    public bool stayInFrontOfPatient = false;
    [Tooltip("Gap kept between the panel and the front of the patient's body (m)")]
    public float patientGap = 0.12f;
    [Tooltip("The patient's body. Found automatically (the shown case patient) if empty.")]
    public Transform patientBody;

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
        float shrinkWant = 1f;
        if (stayInFrontOfPatient)
        {
            float before = dist;
            dist = InFrontOfPatient(head.position, dir, dist);
            // brought nearer to stay in front of the patient: shrink by the same ratio, so it looks exactly as big as before
            if (dist < before - 1e-3f) shrinkWant = dist / before;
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
        if (stayInFrontOfPatient && baseScale != Vector3.zero)
        {
            shrink = placed ? Mathf.Lerp(shrink, shrinkWant, k) : shrinkWant;
            transform.localScale = baseScale * savedZoom * shrink;
        }
        placed = true;
    }

    static float Yaw(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;

    // ---------- stay in front of the patient ----------
    Renderer[] patientRenderers; float nextPatientLook; float halfWidth = -1f; float shrink = 1f;

    /// <summary>Shortens the distance so the panel is always between the eyes and the patient when the two overlap in view.</summary>
    float InFrontOfPatient(Vector3 eye, Vector3 dir, float dist)
    {
        if (Time.time >= nextPatientLook || patientRenderers == null) { nextPatientLook = Time.time + 0.5f; patientRenderers = FindPatientRenderers(); halfWidth = -1f; }
        if (patientRenderers == null || patientRenderers.Length == 0) return dist;
        bool any = false; Bounds b = default;
        foreach (var r in patientRenderers)
        {
            if (!r || !r.enabled || !r.gameObject.activeInHierarchy) continue;
            if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds);
        }
        if (!any) return dist;
        if (halfWidth < 0f) halfWidth = PanelHalfWidth();

        Vector3 right = Vector3.Cross(Vector3.up, dir).normalized;
        float nearest = float.MaxValue, minA = float.MaxValue, maxA = float.MinValue;
        for (int i = 0; i < 4; i++)
        {
            var c = new Vector3(i < 2 ? b.min.x : b.max.x, eye.y, (i & 1) == 0 ? b.min.z : b.max.z) - eye;
            float f = Vector3.Dot(c, dir), sd = Vector3.Dot(c, right);
            if (f <= 0.01f) continue;
            nearest = Mathf.Min(nearest, f);
            float a = Mathf.Atan2(sd, f); minA = Mathf.Min(minA, a); maxA = Mathf.Max(maxA, a);
        }
        if (nearest == float.MaxValue) return dist;                       // patient is behind the player
        float panelA = Mathf.Atan2(halfWidth, Mathf.Max(0.05f, dist)) + 0.05f;
        if (maxA < -panelA || minA > panelA) return dist;                  // not overlapping in view
        float front = nearest - patientGap;
        return front < dist ? Mathf.Max(minDistance, front) : dist;
    }

    Renderer[] FindPatientRenderers()
    {
        Transform t = patientBody;
        if (t == null)
        {
            var sw = FindFirstObjectByType<CasePatientSwitcher>();
            if (sw != null && sw.Active != null) t = sw.Active.transform;
            else if (sw != null) t = sw.transform;
        }
        if (t == null)
        {
            var sp = FindFirstObjectByType<CasePatientSpawner>();
            if (sp != null) t = sp.transform;
        }
        if (t == null) return null;
        var list = new System.Collections.Generic.List<Renderer>();
        foreach (var r in t.GetComponentsInChildren<Renderer>())
            if (!(r is ParticleSystemRenderer) && !(r is LineRenderer) && !r.transform.IsChildOf(transform)) list.Add(r);
        return list.ToArray();
    }

    float PanelHalfWidth()
    {
        float w = 0f;
        foreach (var rt in GetComponentsInChildren<RectTransform>(true))
            if (rt.GetComponent<Canvas>() != null) w = Mathf.Max(w, rt.rect.width * Mathf.Abs(rt.lossyScale.x));
        if (w <= 0f) foreach (var r in GetComponentsInChildren<Renderer>()) w = Mathf.Max(w, Mathf.Max(r.bounds.size.x, r.bounds.size.z));
        return Mathf.Max(0.2f, w * 0.5f / Mathf.Max(0.1f, shrink));   // the full (not shrunk) size
    }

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
