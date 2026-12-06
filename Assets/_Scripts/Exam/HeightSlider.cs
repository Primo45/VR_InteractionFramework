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
    [Tooltip("Parts of the stadiometer model that belong to the measuring arm (slider block, head board, pointer, read window): they slide up and down with the plate")]
    public Transform[] followers = new Transform[0];
    float[] followerDy; bool followersReady; float lastHint;

    Vector3 handleHome; Quaternion handleRot; Rigidbody hrb;
    public float PlateY => transform.position.y;

    void Start()
    {
        if (handle) { handleHome = handle.transform.localPosition; handleRot = handle.transform.localRotation; hrb = handle.GetComponent<Rigidbody>(); }
        InitFollowers();
    }

    void InitFollowers()
    {
        if (followersReady || followers == null) return;
        followerDy = new float[followers.Length];
        // the arm parts keep their height relative to each other; the lowest of them (the head board) sits on the plate
        float low = float.MaxValue;
        foreach (var f in followers) if (f) low = Mathf.Min(low, f.position.y);
        for (int i = 0; i < followers.Length; i++) if (followers[i]) followerDy[i] = followers[i].position.y - low;
        followersReady = true;
        MoveFollowers();
    }

    void MoveFollowers()
    {
        if (!followersReady) return;
        float y = transform.position.y;
        for (int i = 0; i < followers.Length; i++)
            if (followers[i]) { var p = followers[i].position; p.y = y + followerDy[i]; followers[i].position = p; }
    }

    void LateUpdate()
    {
        if (!handle) return;
        if (handle.BeingHeld && active)
        {
            float y = Mathf.Clamp(handle.transform.position.y, minY, topY);
            SetY(y);
        }
        else if (handle.BeingHeld && !active && Time.time > lastHint)
        {
            lastHint = Time.time + 4f;
            var c = ExamStationsController.Instance;
            if (c) c.HeightNotReadyHint();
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
        MoveFollowers();
        var c = ExamStationsController.Instance;
        if (c) c.OnHeadPlateMoved(p.y);
    }

    public void ResetTop() { active = false; SetYRaw(topY); }
    void SetYRaw(float y) { var p = transform.position; p.y = y; transform.position = p; MoveFollowers(); }
}
