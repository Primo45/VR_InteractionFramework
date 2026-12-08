using BNG;
using UnityEngine;

/// <summary>
/// A real instrument the player picks up by hand (Scene 04). What it does depends on <see cref="tool"/>:
///  gloves      grab = put the gloves on (both hands turn blue)
///  tourniquet  bring to the patient's arm, above the puncture site
///  cotton      a cotton ball from the jar: touch it to the alcohol bottle (wet) and wipe the site in circles on the skin,
///              or (dry) press it on the site after the needle is out; used balls go into the infectious-waste bin
///  needle      aim the laser at the target circle on the arm and let go (or touch the site) = draw blood;
///              then take it out of the arm and drop it into the sharps container
///  tube        the blood tube: into the analyzer slot
///  cuff_S / cuff_M / cuff_L / cuff_XL  blood-pressure cuff: wrap it on the patient's left upper arm; after the BP is
///              saved, take it off the arm and put it back where it came from on the monitor table
/// Instruments never go into the patient's arm (they are kept on the skin surface). Put down anywhere else, an
/// instrument goes back to its place.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class BloodTool : MonoBehaviour
{
    public string tool = "gloves";
    [Tooltip("How close (m) the instrument must come to its target")]
    public float reach = 0.17f;
    [Tooltip("Radius of the instrument tip, kept outside the patient's arm (m)")]
    public float tipRadius = 0.012f;
    [Tooltip("Play test: behave as if held")]
    public bool debugHeld;
    [Tooltip("Play test: the needle laser is aimed at the target")]
    public bool debugAimed;

    public enum Cotton { Dry, Wet, UsedWipe, UsedPress }
    [System.NonSerialized] public Cotton cotton = Cotton.Dry;

    Grabbable grab; Rigidbody rb; Renderer[] rends; Color[] baseColors;
    Vector3 homePos; Quaternion homeRot; Transform homeParent;
    bool wasHeld, wasNear, used, homeSet;
    float backIn, aimedAt = -10f, gloveTry;
    Vector3 usedAt; Transform usedParent;          // where a used cotton ball / the needle lies when let go elsewhere
    Transform nameTag;                             // the floating label: while the instrument waits in its place, and while it is held ("กำลังถือ …")
    TMPro.TextMeshProUGUI nameText; string nameOrig; bool nameHeldShown;
    Transform tipPoint;                            // needle: the very tip of the needle (the syringe), if the instrument has one

    public bool IsHeld => debugHeld || (grab != null && grab.BeingHeld);
    public bool Used => used;

    void Awake()
    {
        grab = GetComponent<Grabbable>(); rb = GetComponent<Rigidbody>();
        nameTag = transform.Find("NameTag");
        if (tool == "needle") tipPoint = transform.Find("NeedleTipPoint");
        if (nameTag) { nameText = nameTag.GetComponentInChildren<TMPro.TextMeshProUGUI>(true); if (nameText) nameOrig = nameText.text; }
        rends = GetComponentsInChildren<Renderer>(true);
        baseColors = new Color[rends.Length];
        for (int i = 0; i < rends.Length; i++) if (rends[i] && rends[i].sharedMaterial && rends[i].sharedMaterial.HasProperty("_Color")) baseColors[i] = rends[i].sharedMaterial.color;
        SaveHome();
    }

    public void SaveHome()
    {
        homeParent = transform.parent; homePos = transform.position; homeRot = transform.rotation; homeSet = true;
    }

    public Vector3 HomePosition => homePos;
    /// <summary>The needle has a real needle tip (the syringe): it touches the skin with the tip and goes in with it.</summary>
    public bool HasNeedleTip => tipPoint != null;

    void Update()
    {
        var c = ExamStationsController.Instance;
        bool held = IsHeld;
        if (held && c != null)
        {
            c.NoteToolHeld(tool, this);
            if (!wasHeld) Picked(c);
            if (tool == "gloves")
            {
                // tried again every 0.25 s while held (a single try at the moment of the grab was lost whenever the
                // controller was busy, e.g. the patient was still walking)
                if (!ExamSession.Gloves && Time.time >= gloveTry) { gloveTry = Time.time + 0.25f; c.UseTool("gloves"); }
                if (ExamSession.Gloves) Gone();
            }
            else Held(c);
        }
        else wasNear = false;
        if (tool == "needle" && c != null) c.NeedleAim(held && NeedleAimActive(c), this);
        if (!held && wasHeld) Released(c);
        if (backIn > 0f) { backIn -= Time.deltaTime; if (backIn <= 0f) ReturnWhenLetGo(); }
        wasHeld = held;
        if (nameTag)
        {
            bool atHome = !held && !used && (transform.position - homePos).sqrMagnitude < 0.03f * 0.03f;
            bool show = atHome || (held && !used);
            if (nameTag.gameObject.activeSelf != show) nameTag.gameObject.SetActive(show);
            if (nameText && held != nameHeldShown)
            {
                nameHeldShown = held;
                nameText.text = held ? "กำลังถือ: " + ExamStationsController.ToolName(tool) : nameOrig;
            }
            if (!held && nameTagLocalSet && tagBob && !tagBob.enabled) { nameTag.localPosition = nameTagLocal; nameTag.localRotation = Quaternion.identity; tagBob.enabled = true; }
        }
        heldNow = held;
    }

    // ------------------------------------------------------------------ picked up / held / let go
    Vector3 nameTagLocal; bool nameTagLocalSet, heldNow; GuideArrow tagBob;

    void LateUpdate()
    {
        // while held: the label floats just above the instrument in the hand, upright and turned to the eyes,
        // whatever way the hand is turned
        if (!heldNow || !nameTag || !nameTag.gameObject.activeSelf) return;
        if (!tagBob) tagBob = nameTag.GetComponent<GuideArrow>();
        if (tagBob && tagBob.enabled) tagBob.enabled = false;
        // above the hand's grip point (the transform follows the hand; the renderers' bounds can include parts that stay behind)
        var cam0 = GazeFollowPanel.ViewCamera();
        Vector3 p = transform.position + Vector3.up * 0.13f;
        if (cam0) p += (cam0.transform.position - p).normalized * 0.05f;   // a little toward the eyes so the hand never covers it
        nameTag.position = p;
        var cam = GazeFollowPanel.ViewCamera();
        if (cam) { var d = nameTag.position - cam.transform.position; d.y = 0; if (d.sqrMagnitude > 1e-4f) nameTag.rotation = Quaternion.LookRotation(d, Vector3.up); }
    }
    Vector3 BoundsCenter()
    {
        bool any = false; Bounds b = default;
        foreach (var r in rends) if (r && r.enabled && !(r is ParticleSystemRenderer) && !r.GetComponentInParent<Canvas>(true)) { if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds); }
        return any ? b.center : transform.position;
    }

    void Picked(ExamStationsController c)
    {
        backIn = 0f;
        if (nameTag && !nameTagLocalSet) { tagBob = nameTag.GetComponent<GuideArrow>(); nameTagLocal = nameTag.localPosition; nameTagLocalSet = true; }
        if (c != null) c.OnToolPicked(tool, this);
        if (transform.parent != homeParent && (tool == "needle" || tool == "cotton" || tool.StartsWith("cuff_"))) transform.SetParent(homeParent, true);
        if (c == null) return;
        if (tool == "needle" && ExamSession.Drawn && !ExamSession.NeedleOut) c.UseTool("needle_out");
        if (tool.StartsWith("cuff_") && ExamSession.CuffOn && ExamSession.BPSaved) c.UseTool("cuff_off");
    }

    void Held(ExamStationsController c)
    {
        Vector3 tip = Tip();
        // never inside the patient's arm: the instrument stays on the skin
        if (tool == "needle" || tool == "cotton" || tool == "tourniquet")
        {
            Vector3 fixedTip = c.KeepOutsideArm(tip, tipRadius);
            if ((fixedTip - tip).sqrMagnitude > 1e-8f) { transform.position += fixedTip - tip; tip = fixedTip; }
        }
        if (tool == "cotton")
        {
            if (cotton == Cotton.Dry && c.NearAlcohol(tip)) { cotton = Cotton.Wet; Tint(new Color(0.62f, 0.82f, 1f)); c.UseTool("cotton_wet"); }
            if (cotton == Cotton.Wet && !ExamSession.Alcohol) { if (c.WipeSample(tip)) { cotton = Cotton.UsedWipe; Tint(new Color(0.85f, 0.85f, 0.78f)); MarkUsedHere(c); } }
            else if (cotton == Cotton.Dry && !ExamSession.Alcohol && c.HasPatientArm && c.NearSite(tip, 0.08f)) c.UseTool("cotton_dry_wipe");
        }
        if (Target(c, out Vector3 target, out string step))
        {
            // the needle has to really touch the target on the skin (or be let go with the laser on it)
            float r = step == "draw" ? 0.035f : step == "release" || step == "release_wet" ? Mathf.Min(reach, 0.06f) : reach;
            bool near = Vector3.Distance(tip, target) < r;
            if (near && !wasNear)
            {
                c.UseTool(step);
                if (tool == "cotton" && step == "release" && ExamSession.Released) { cotton = Cotton.UsedPress; Tint(new Color(0.92f, 0.75f, 0.75f)); MarkUsedHere(c); }
                else if (tool.StartsWith("cuff_") && step == "cuff_home" && ExamSession.CuffReturned) { Home(true); }
                else if (Finished(step)) Gone();
            }
            wasNear = near;
        }
        else wasNear = false;
        if (tool == "needle" && NeedleAimActive(c) && (debugAimed || c.NeedleAimed)) aimedAt = Time.time;
    }

    void Released(ExamStationsController c)
    {
        // needle: letting go while the laser is on the target = insert the needle there
        if (tool == "needle" && c != null && !ExamSession.Drawn && (Time.time - aimedAt < 0.3f || debugAimed))
        {
            debugAimed = false;
            if (c.StartDraw()) return;
        }
        // let go above the infectious-waste bin: it goes in (used cotton etc.); a needle is refused there
        var bin = InfectiousWasteBin.Instance;
        if (bin && bin.Inside(Tip()) && bin.Accept(this)) return;
        if (backIn <= 0f) backIn = 0.7f;
    }

    bool NeedleAimActive(ExamStationsController c) => tool == "needle" && !ExamSession.Drawn && c != null && c.HasPatientArm && c.AtBedPublic;

    /// <summary>Where this instrument has to go next, and the step that happens there.</summary>
    bool Target(ExamStationsController c, out Vector3 p, out string step)
    {
        p = Vector3.zero; step = null;
        switch (tool)
        {
            case "tourniquet": if (ExamSession.Tourniquet || !c.HasPatientArm) return false; p = c.TourniquetPoint(); step = "tourniquet"; return true;
            case "needle":
                if (!ExamSession.Drawn) { if (!c.HasPatientArm) return false; p = c.SitePoint(); step = "draw"; return true; }
                if (ExamSession.Disposed || !c.sharpsPoint) return false;
                p = c.sharpsPoint.position; step = "dispose"; return true;
            case "cotton":
                if (cotton == Cotton.UsedWipe) { if (ExamSession.SwabBinned || !c.wastePoint) return false; p = c.wastePoint.position; step = "waste_alcohol"; return true; }
                if (cotton == Cotton.UsedPress) { if (ExamSession.CottonBinned || !c.wastePoint) return false; p = c.wastePoint.position; step = "waste_cotton"; return true; }
                if (ExamSession.Drawn && ExamSession.NeedleOut && !ExamSession.Released) { p = c.SitePoint(); step = cotton == Cotton.Wet ? "release_wet" : "release"; return true; }
                return false;
            case "tube": if (ExamSession.TubeLoaded || !c.tubeAtAnalyzer) return false; p = c.tubeAtAnalyzer.position; step = "tube"; return true;
        }
        if (tool.StartsWith("cuff_"))
        {
            if (ExamSession.BPSaved)
            {
                if (ExamSession.CuffReturned || ExamSession.Cuff != tool.Substring(5)) return false;
                p = homePos; step = "cuff_home"; return true;
            }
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
        return step.StartsWith("cuff_") && step != "cuff_home" && ExamSession.CuffOn;
    }

    /// <summary>Centre of the instrument's grab box, from the transform (collider bounds lag a physics step behind).</summary>
    public Vector3 Tip()
    {
        if (tipPoint) return tipPoint.position;
        var bc = GetComponent<BoxCollider>(); if (bc) return transform.TransformPoint(bc.center);
        var sc = GetComponent<SphereCollider>(); if (sc) return transform.TransformPoint(sc.center);
        var col = GetComponent<Collider>();
        return col ? col.bounds.center : transform.position;
    }

    void Tint(Color c)
    {
        if (rends == null) return;
        foreach (var r in rends) if (r && !(r is ParticleSystemRenderer)) { var m = r.material; if (m.HasProperty("_Color")) m.color = c; }
    }

    void MarkUsedHere(ExamStationsController c) { usedAt = transform.position; usedParent = null; }

    // ------------------------------------------------------------------ where things go
    /// <summary>The instrument leaves the scene (worn, on the patient or in a bin).</summary>
    public void Gone()
    {
        used = true;
        debugHeld = false;
        if (grab && grab.BeingHeld) grab.DropItem(false, true);
        gameObject.SetActive(false);
    }

    /// <summary>Back on the tray / table, ready to use again.</summary>
    public void Restore()
    {
        used = false; cotton = Cotton.Dry;
        var fill = GetComponent<SyringeFill>(); if (fill) fill.SetFill(0f);
        if (rends != null) for (int i = 0; i < rends.Length; i++) if (rends[i] && rends[i].sharedMaterial && rends[i].material.HasProperty("_Color")) rends[i].material.color = baseColors[i];
        if (grab) grab.enabled = true;
        gameObject.SetActive(true);
        Home(true);
    }

    /// <summary>Released by the player and fixed at a place (tube in the analyzer, needle in the arm, cuff on the arm).</summary>
    public void PlaceAt(Transform at, bool keepGrabbable = false, Transform parent = null)
    {
        used = !keepGrabbable; debugHeld = false;
        if (grab && grab.BeingHeld) grab.DropItem(false, true);
        if (rb) { if (!rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; } rb.isKinematic = true; }
        transform.SetPositionAndRotation(at.position, at.rotation);
        if (parent) transform.SetParent(parent, true);
        if (grab) grab.enabled = keepGrabbable;
        usedAt = transform.position; usedParent = parent;
        backIn = 0f;
    }

    void ReturnWhenLetGo()
    {
        if (IsHeld) return;
        // a used cotton ball / the withdrawn needle lies where it was used until it is put into the right bin
        // the used syringe, let go anywhere but the sharps container, goes back into its stainless tray (never left floating at the arm)
        if (tool == "needle" && tipPoint && ExamSession.NeedleOut && !ExamSession.Disposed) { Home(true); return; }
        if ((tool == "cotton" && (cotton == Cotton.UsedWipe || cotton == Cotton.UsedPress)) || (tool == "needle" && ExamSession.NeedleOut && !ExamSession.Disposed))
        {
            Settle(usedAt);
            return;
        }
        // the cuff after the BP: back onto the patient's arm until it is put back on the monitor table
        if (tool.StartsWith("cuff_") && ExamSession.BPSaved && !ExamSession.CuffReturned && ExamSession.Cuff == tool.Substring(5))
        {
            var c = ExamStationsController.Instance;
            if (c) { c.UseTool("cuff_back_on_arm"); return; }
        }
        Home();
    }

    /// <summary>Shows / hides the instrument's meshes (the cuff on the arm is drawn as the wrapped band instead).</summary>
    public void SetVisible(bool on)
    {
        if (rends == null) return;
        foreach (var r in rends) if (r && !r.GetComponentInParent<Canvas>(true)) r.enabled = on;
    }

    void Settle(Vector3 at)
    {
        if (rb && !rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
        if (rb) rb.isKinematic = true;
        transform.position = at;
    }

    public void Home(bool force = false)
    {
        if (IsHeld || (used && !force) || !homeSet) return;
        if (rb && !rb.isKinematic) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
        if (rb) rb.isKinematic = true;
        transform.SetParent(homeParent, true);
        transform.SetPositionAndRotation(homePos, homeRot);
    }
}
