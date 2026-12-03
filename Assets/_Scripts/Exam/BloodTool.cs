using BNG;
using UnityEngine;

/// <summary>
/// A real instrument the player picks up by hand (Scene 04). What it does depends on <see cref="tool"/>:
///  gloves      grab = put the gloves on (hands turn blue)
///  tourniquet  bring to the patient's arm
///  alcohol     wipe the puncture site in circles (the motion is checked), then into the waste bin
///  needle      bring to the cleaned site = draw blood, then into the sharps container
///  cotton      press on the site after the draw, then into the waste bin
///  tube        the blood tube: into the analyzer slot
///  cuff_S / cuff_M / cuff_L / cuff_XL  blood-pressure cuff: wrap it on the patient's left upper arm
/// Put down anywhere else, the instrument goes back to its place on the tray.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class BloodTool : MonoBehaviour
{
    public string tool = "gloves";
    [Tooltip("How close (m) the instrument must come to its target")]
    public float reach = 0.17f;
    [Tooltip("Play test: behave as if held")]
    public bool debugHeld;

    Grabbable grab; Rigidbody rb;
    Vector3 homePos; Quaternion homeRot; Transform homeParent;
    bool wasHeld, wasNear, used; float backIn;
    bool homeSet;

    public bool IsHeld => debugHeld || (grab != null && grab.BeingHeld);

    void Awake()
    {
        grab = GetComponent<Grabbable>(); rb = GetComponent<Rigidbody>();
        SaveHome();
    }

    public void SaveHome()
    {
        homeParent = transform.parent; homePos = transform.position; homeRot = transform.rotation; homeSet = true;
    }

    void Update()
    {
        var c = ExamStationsController.Instance;
        bool held = IsHeld;
        if (held && c != null)
        {
            c.NoteToolHeld(tool);
            if (tool == "gloves") { if (!wasHeld) { c.UseTool("gloves"); if (ExamSession.Gloves) Gone(); } }
            else
            {
                Vector3 tip = Tip();
                if (tool == "alcohol" && !ExamSession.Alcohol && c.HasPatientArm) c.WipeSample(tip);
                if (Target(c, out Vector3 target, out string step))
                {
                    bool near = Vector3.Distance(tip, target) < reach;
                    if (near && !wasNear)
                    {
                        c.UseTool(step);
                        if (Finished(step)) Gone();
                    }
                    wasNear = near;
                }
                else wasNear = false;
            }
        }
        else wasNear = false;
        if (!held && wasHeld) backIn = 0.7f;
        if (backIn > 0f) { backIn -= Time.deltaTime; if (backIn <= 0f) Home(); }
        wasHeld = held;
    }

    /// <summary>Where this instrument has to go next, and the step that happens there.</summary>
    bool Target(ExamStationsController c, out Vector3 p, out string step)
    {
        p = Vector3.zero; step = null;
        switch (tool)
        {
            case "tourniquet": if (ExamSession.Tourniquet || !c.HasPatientArm) return false; p = c.ArmPoint(0.55f); step = "tourniquet"; return true;
            case "alcohol": if (!ExamSession.Alcohol || ExamSession.SwabBinned || !c.wastePoint) return false; p = c.wastePoint.position; step = "waste_alcohol"; return true;
            case "needle":
                if (!ExamSession.Drawn) { if (!c.HasPatientArm) return false; p = c.ArmPoint(); step = "draw"; return true; }
                if (ExamSession.Disposed || !c.sharpsPoint) return false;
                p = c.sharpsPoint.position; step = "dispose"; return true;
            case "cotton":
                if (!ExamSession.Drawn) return false;
                if (!ExamSession.Released) { p = c.ArmPoint(); step = "release"; return true; }
                if (ExamSession.CottonBinned || !c.wastePoint) return false;
                p = c.wastePoint.position; step = "waste_cotton"; return true;
            case "tube": if (ExamSession.TubeLoaded || !c.tubeAtAnalyzer) return false; p = c.tubeAtAnalyzer.position; step = "tube"; return true;
        }
        if (tool.StartsWith("cuff_"))
        {
            if (ExamSession.CuffOn || !c.HasPatientArm) return false;
            p = c.LeftUpperArmPoint(); step = tool; return true;
        }
        return false;
    }

    static bool Finished(string step)
    {
        switch (step)
        {
            case "tourniquet": return ExamSession.Tourniquet;
            case "waste_alcohol": return ExamSession.SwabBinned;
            case "dispose": return ExamSession.Disposed;
            case "waste_cotton": return ExamSession.CottonBinned;
            case "tube": return false;          // the controller places the tube in the analyzer
        }
        return step.StartsWith("cuff_") && ExamSession.CuffOn;
    }

    Vector3 Tip()
    {
        var col = GetComponent<Collider>();
        return col ? col.bounds.center : transform.position;
    }

    /// <summary>The instrument leaves the scene (worn, on the patient or in a bin).</summary>
    void Gone()
    {
        used = true;
        debugHeld = false;
        if (grab && grab.BeingHeld) grab.DropItem(false, true);
        gameObject.SetActive(false);
    }

    /// <summary>Back on the tray / table (e.g. the cuff after the measurement).</summary>
    public void Restore()
    {
        used = false;
        gameObject.SetActive(true);
        Home();
    }

    /// <summary>Released by the player and fixed at a place (tube in the analyzer).</summary>
    public void PlaceAt(Transform at)
    {
        used = true; debugHeld = false;
        if (grab && grab.BeingHeld) grab.DropItem(false, true);
        if (rb) { if (!rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; } rb.isKinematic = true; }
        transform.SetPositionAndRotation(at.position, at.rotation);
        if (grab) grab.enabled = false;
    }

    public void Home()
    {
        if (IsHeld || used || !homeSet) return;
        if (rb && !rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
        if (rb) rb.isKinematic = true;
        transform.SetParent(homeParent, true);
        transform.SetPositionAndRotation(homePos, homeRot);
    }
}
