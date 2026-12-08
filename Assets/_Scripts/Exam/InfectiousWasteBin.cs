using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Scene 04: the yellow infectious-waste bin (Medical_Waste_Bin).
///  - its lid swings open by itself while the player stands in front of it (or brings something to it) and closes again
///    when they walk away, like a step-on bin
///  - whatever is let go above its opening goes into it and disappears: used cotton is counted as binned by the exam
///    (the same as touching it to the opening), a needle is refused (it belongs in the sharps container), instruments
///    that are still needed go back to their place
///  - the exam's waste point always sits at this bin's opening, so moving the bin never leaves it behind
/// Added at start by ExamStationsController.
/// </summary>
public class InfectiousWasteBin : MonoBehaviour
{
    public static InfectiousWasteBin Instance { get; private set; }

    [Tooltip("The lid opens when the player's head is this close (horizontal, m) to the front of the bin")]
    public float openDistance = 0.95f;
    public float openAngle = 75f;
    public float speed = 4f;

    Transform lid, hinge, rim, body;
    Vector3 lidRestPos; Quaternion lidRestRot;
    float angle;
    Bounds bodyB;
    readonly List<GameObject> gulped = new List<GameObject>();

    public Vector3 Opening => (rim ? rim.position : transform.position + Vector3.up * 0.44f) + Vector3.up * 0.03f;
    public bool IsOpen => angle > openAngle * 0.5f;

    void Awake()
    {
        Instance = this;
        lid = transform.Find("WasteBin_Lid"); hinge = transform.Find("WasteBin_LidHinge");
        rim = transform.Find("WasteBin_BagRim"); body = transform.Find("WasteBin_Body");
        if (lid) { lidRestPos = lid.localPosition; lidRestRot = lid.localRotation; }
        var r = body ? body.GetComponent<Renderer>() : null;
        bodyB = r ? r.bounds : new Bounds(transform.position + Vector3.up * 0.22f, new Vector3(0.3f, 0.44f, 0.3f));
    }

    void OnDestroy() { if (Instance == this) Instance = null; }

    void Start()
    {
        var c = ExamStationsController.Instance;
        if (c && c.wastePoint) c.wastePoint.position = Opening;     // the exam's waste point = this bin's opening
    }

    /// <summary>The front of the bin (where the pedal is).</summary>
    Vector3 Front()
    {
        var f = (lid && hinge) ? lid.position - hinge.position : transform.forward; f.y = 0;
        return f.sqrMagnitude > 1e-6f ? f.normalized : transform.forward;
    }

    void Update()
    {
        var c = ExamStationsController.Instance;
        if (c && c.wastePoint && (c.wastePoint.position - Opening).sqrMagnitude > 1e-6f) c.wastePoint.position = Opening;

        bool want = false;
        var cam = Camera.main ? Camera.main : GazeFollowPanel.ViewCamera();      // the same eyes the station panels use
        if (cam)
        {
            var d = cam.transform.position - (bodyB.center + Front() * 0.25f); d.y = 0;
            want = d.magnitude < openDistance;
        }
        float target = want ? openAngle : 0f;
        angle = Mathf.MoveTowards(angle, target, openAngle * speed * Time.deltaTime);
        if (lid && hinge)
        {
            lid.localPosition = lidRestPos; lid.localRotation = lidRestRot;
            // the front edge goes up, around the hinge at the back
            Vector3 axis = Vector3.Cross(Vector3.up, Front());
            lid.RotateAround(hinge.position, axis, -angle);
        }

        // loose things (not held, not instruments) that fell into the opening disappear
        if (IsOpen)
            foreach (var rb in FindObjectsByType<Rigidbody>(FindObjectsSortMode.None))
            {
                if (rb.isKinematic || !rb.gameObject.activeInHierarchy || rb.GetComponentInParent<BloodTool>() || rb.GetComponentInParent<CharacterController>()) continue;
                var g = rb.GetComponent<BNG.Grabbable>(); if (!g || g.BeingHeld) continue;
                if (Inside(rb.worldCenterOfMass)) Gulp(rb.gameObject);
            }
    }

    /// <summary>Inside the bin or just above its opening.</summary>
    public bool Inside(Vector3 p)
    {
        return p.x > bodyB.min.x + 0.01f && p.x < bodyB.max.x - 0.01f && p.z > bodyB.min.z + 0.01f && p.z < bodyB.max.z - 0.01f
            && p.y > bodyB.min.y && p.y < Opening.y + 0.30f;
    }

    /// <summary>An instrument was let go above the bin. True = it went in (and is gone).</summary>
    public bool Accept(BloodTool t)
    {
        var c = ExamStationsController.Instance;
        if (!t) return false;
        switch (t.tool)
        {
            case "cotton":
                if (c)
                {
                    if (t.cotton == BloodTool.Cotton.UsedWipe && !ExamSession.SwabBinned) c.UseTool("waste_alcohol");
                    else if (t.cotton == BloodTool.Cotton.UsedPress && !ExamSession.CottonBinned) c.UseTool("waste_cotton");
                }
                t.Gone(); Gulp(null);
                return true;
            case "needle":
                if (c) c.BloodHint("<color=#E05A38><b>ห้ามทิ้งเข็มลงถังขยะติดเชื้อ</b></color> — เข็มต้องทิ้งลง<b>ถังของมีคม</b> (สีเหลืองฝาแดง บนโต๊ะ)");
                ExamSession.Error("พยายามทิ้งเข็มลงถังขยะติดเชื้อ (ต้องทิ้งลงถังของมีคม)");
                return false;
        }
        return false;     // instruments still needed (tourniquet, cuff, tube) go back to their place
    }

    void Gulp(GameObject go)
    {
        if (go) { go.SetActive(false); gulped.Add(go); }
        ExamSession.Event("something went into the infectious-waste bin" + (go ? ": " + go.name : ""));
    }
}
