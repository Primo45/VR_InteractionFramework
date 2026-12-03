using BNG;
using UnityEngine;

/// <summary>
/// A real blood-draw instrument on the tray (gloves, tourniquet, alcohol swab, needle, dry cotton).
/// The player picks it up by hand and brings it to the patient's arm (needle: then to the sharps container);
/// that performs the step in ExamStationsController. Put down, it goes back to the tray.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class BloodTool : MonoBehaviour
{
    [Tooltip("gloves | tourniquet | alcohol | needle | cotton")]
    public string tool = "gloves";
    [Tooltip("How close (m) the tool must come to the elbow / sharps opening")]
    public float reach = 0.17f;

    Grabbable grab; Rigidbody rb;
    Vector3 homePos; Quaternion homeRot; Transform homeParent;
    bool wasHeld, wasNear, used; float backIn;

    public bool IsHeld => grab != null && grab.BeingHeld;

    void Awake()
    {
        grab = GetComponent<Grabbable>(); rb = GetComponent<Rigidbody>();
        homeParent = transform.parent; homePos = transform.position; homeRot = transform.rotation;
    }

    void Update()
    {
        var c = ExamStationsController.Instance;
        bool held = IsHeld;
        if (held && c != null)
        {
            if (tool == "gloves")
            {
                if (!wasHeld) { c.UseTool("gloves"); if (ExamSession.Gloves) Worn(); }
            }
            else
            {
                bool near;
                string step;
                if (tool == "needle" && ExamSession.Drawn)
                {
                    near = c.sharpsPoint && Vector3.Distance(transform.position, c.sharpsPoint.position) < reach;
                    step = "dispose";
                }
                else
                {
                    near = c.HasPatientArm && Vector3.Distance(Tip(), c.ArmPoint()) < reach;
                    step = tool == "needle" ? "draw" : tool == "cotton" ? "release" : tool;
                }
                if (near && !wasNear)
                {
                    c.UseTool(step);
                    if (step == "dispose" && ExamSession.Disposed) Worn();
                }
                wasNear = near;
            }
        }
        else wasNear = false;
        if (!held && wasHeld) backIn = 0.7f;
        if (backIn > 0f) { backIn -= Time.deltaTime; if (backIn <= 0f) Home(); }
        wasHeld = held;
    }

    Vector3 Tip()
    {
        // the far end of the tool from the hand: the renderer bounds point farthest from the grab point
        var r = GetComponentInChildren<Renderer>();
        return r ? r.bounds.center : transform.position;
    }

    /// <summary>Gloves on the hands / needle in the sharps box: the tool leaves the tray.</summary>
    void Worn()
    {
        used = true;
        if (grab && grab.BeingHeld) grab.DropItem(false, true);
        gameObject.SetActive(false);
    }

    public void Home()
    {
        if (IsHeld || used) return;
        if (rb && !rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
        if (rb) rb.isKinematic = true;
        transform.SetParent(homeParent, true);
        transform.SetPositionAndRotation(homePos, homeRot);
    }
}
