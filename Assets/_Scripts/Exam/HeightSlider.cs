using BNG;
using UnityEngine;

/// <summary>
/// Stadiometer head plate: the player grabs the handle and pulls the plate down along the column.
/// The plate follows the hand only vertically, between the top of the column and the patient's head
/// (it can never go through the head). The reading comes from where the plate actually is.
/// </summary>
public class HeightSlider : MonoBehaviour
{
    [Tooltip("The grabbable handle (an invisible proxy the hand moves); the plate follows its height")]
    public Grabbable handle;
    public float topY;
    [System.NonSerialized] public float minY = -999f;     // patient's head (set when the patient stands at the column)
    [System.NonSerialized] public bool active;

    Vector3 handleHome; Quaternion handleRot; Rigidbody hrb;
    public float PlateY => transform.position.y;

    void Start()
    {
        if (handle) { handleHome = handle.transform.localPosition; handleRot = handle.transform.localRotation; hrb = handle.GetComponent<Rigidbody>(); }
    }

    void LateUpdate()
    {
        if (!handle) return;
        if (handle.BeingHeld && active)
        {
            float y = Mathf.Clamp(handle.transform.position.y, minY, topY);
            SetY(y);
        }
        else if (!handle.BeingHeld)
        {
            // the handle goes back onto the plate when let go
            if (hrb && !hrb.isKinematic) { hrb.linearVelocity = Vector3.zero; hrb.isKinematic = true; }
            handle.transform.SetPositionAndRotation(transform.position + Vector3.up * 0.02f, transform.rotation);
        }
    }

    public void SetY(float y)
    {
        var p = transform.position; p.y = Mathf.Clamp(y, minY, topY);
        transform.position = p;
        var c = ExamStationsController.Instance;
        if (c) c.OnHeadPlateMoved(p.y);
    }

    public void ResetTop() { active = false; SetYRaw(topY); }
    void SetYRaw(float y) { var p = transform.position; p.y = y; transform.position = p; }
}
