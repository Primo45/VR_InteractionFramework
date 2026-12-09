using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Scene 04, blood draw: a small red arrow that points at what to do next, following the game's own blood-draw logic
/// (ExamSession state + the real instruments): first over the instrument to pick up, then — while it is in the hand —
/// over the place it has to go (the arm, the alcohol tray, the sharps container, the analyzer slot, ...).
/// For a panel step (invite the patient to the bed, label the tube, save the result) it points at that button.
/// It never gives away a clinical choice (which blood test to run). Shown while the player is at the blood station /
/// analyzer or has a blood-draw instrument in the hand. Added by ExamStationsController at start.
/// </summary>
public class BloodStepGuide : MonoBehaviour
{
    public Color color = new Color(0.92f, 0.12f, 0.12f);
    [Tooltip("Arrow length (m)")]
    public float size = 0.07f;
    public float bob = 0.015f, bobSpeed = 3.2f;

    ExamStationsController c;
    BloodTool[] tools = new BloodTool[0];
    float nextScan;
    Transform arrow;
    /// <summary>What the arrow points at now (play tests / debugging).</summary>
    public string Step { get; private set; } = "";
    public Vector3 Target { get; private set; }
    public bool Showing => arrow && arrow.gameObject.activeSelf;

    void Awake() { c = GetComponent<ExamStationsController>(); Build(); }

    void Build()
    {
        arrow = new GameObject("NextStepArrow").transform;
        var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Standard"));
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        // shaft
        var shaft = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(shaft.GetComponent<Collider>());
        shaft.transform.SetParent(arrow, false);
        shaft.transform.localScale = new Vector3(size * 0.22f, size * 0.30f, size * 0.22f);
        shaft.transform.localPosition = new Vector3(0, size * 0.70f, 0);
        shaft.GetComponent<MeshRenderer>().sharedMaterial = mat;
        // head: a cone with its tip at the arrow's origin, pointing down
        var head = new GameObject("Head", typeof(MeshFilter), typeof(MeshRenderer));
        head.transform.SetParent(arrow, false);
        head.GetComponent<MeshFilter>().sharedMesh = Cone(size * 0.32f, size * 0.42f, 18);
        head.GetComponent<MeshRenderer>().sharedMaterial = mat;
        foreach (var r in arrow.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        arrow.gameObject.SetActive(false);
    }

    static Mesh Cone(float radius, float height, int n)
    {
        var v = new Vector3[n + 2]; var t = new int[n * 6];
        v[0] = Vector3.zero;                       // tip
        v[n + 1] = new Vector3(0, height, 0);      // centre of the base
        for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2f / n; v[i + 1] = new Vector3(Mathf.Cos(a) * radius, height, Mathf.Sin(a) * radius); }
        for (int i = 0; i < n; i++)
        {
            int a = i + 1, b = (i + 1) % n + 1;
            t[i * 6] = 0; t[i * 6 + 1] = a; t[i * 6 + 2] = b;
            t[i * 6 + 3] = n + 1; t[i * 6 + 4] = b; t[i * 6 + 5] = a;
        }
        var m = new Mesh { vertices = v, triangles = t }; m.RecalculateNormals(); m.RecalculateBounds();
        return m;
    }

    void Update()
    {
        if (!c) return;
        if (Time.time >= nextScan) { nextScan = Time.time + 1f; tools = FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None); }
        bool on = Next(out Vector3 p, out string step) && Relevant();
        Step = on ? step : "";
        if (arrow.gameObject.activeSelf != on) arrow.gameObject.SetActive(on);
        if (!on) return;
        Target = p;
        arrow.position = p + Vector3.up * (0.015f + bob * (0.5f + 0.5f * Mathf.Sin(Time.time * bobSpeed)));
        var cam = GazeFollowPanel.ViewCamera();
        if (cam) { var d = cam.transform.position - arrow.position; d.y = 0; if (d.sqrMagnitude > 1e-4f) arrow.rotation = Quaternion.LookRotation(d); }
    }

    /// <summary>Shown at the blood station / analyzer, or while a blood-draw instrument is in the hand.</summary>
    bool Relevant()
    {
        if (!ExamStationsController.ExamPhase || ExamSession.Finished || !ExamSession.NeedsBlood) return false;
        if (c.ActiveStation == "blood" || c.ActiveStation == "analyzer") return true;
        return tools.Any(t => t && t.IsHeld && (t.tool == "gloves" || t.tool == "tourniquet" || t.tool == "cotton" || t.tool == "needle" || t.tool == "tube"));
    }

    BloodTool Tool(string kind) => tools.FirstOrDefault(t => t && t.tool == kind && t.gameObject.activeInHierarchy);
    BloodTool Held(string kind) => tools.FirstOrDefault(t => t && t.tool == kind && t.gameObject.activeInHierarchy && t.IsHeld);
    BloodTool DryCotton() => tools.Where(t => t && t.tool == "cotton" && t.gameObject.activeInHierarchy && !t.Used && t.cotton == BloodTool.Cotton.Dry && !t.IsHeld).OrderBy(t => t.name).FirstOrDefault();
    BloodTool UsedCotton() => tools.FirstOrDefault(t => t && t.tool == "cotton" && t.gameObject.activeInHierarchy &&
        ((t.cotton == BloodTool.Cotton.UsedWipe && !ExamSession.SwabBinned) || (t.cotton == BloodTool.Cotton.UsedPress && !ExamSession.CottonBinned)));

    /// <summary>The next thing to do, in the order the game checks it.</summary>
    bool Next(out Vector3 p, out string step)
    {
        p = Vector3.zero; step = null;
        if (!ExamSession.Gloves) return Over(Tool("gloves"), "pick up the gloves", out p, out step);
        if (!ExamSession.Drawn && !c.AtBedPublic) return AtButton(c.btnGoBed, "invite the patient to the bed", out p, out step);
        if (!ExamSession.Tourniquet)
        {
            var held = Held("tourniquet");
            if (held) return At(c.TourniquetPoint(), "tourniquet → upper arm", out p, out step);
            return Over(Tool("tourniquet"), "pick up the tourniquet", out p, out step);
        }
        if (!ExamSession.Alcohol)
        {
            var held = Held("cotton");
            if (held && held.cotton == BloodTool.Cotton.Dry && c.alcoholBottleTop) return At(c.alcoholBottleTop.position, "cotton → alcohol tray", out p, out step);
            if (held && held.cotton == BloodTool.Cotton.Wet) return At(c.SitePoint(), "wipe the site in circles", out p, out step);
            return Over(DryCotton(), "pick up a cotton ball", out p, out step);
        }
        var used = UsedCotton();
        if (used && !(ExamSession.Drawn && !ExamSession.NeedleOut))
        {
            if (used.IsHeld && c.wastePoint) return At(c.wastePoint.position, "used cotton → infectious-waste bin", out p, out step);
            if (!Held("needle") && !Held("cotton")) return Over(used, "pick up the used cotton", out p, out step);
        }
        if (!ExamSession.Drawn)
        {
            var held = Held("needle");
            if (held) return At(c.SitePoint(), "needle → target on the arm", out p, out step);
            return Over(Tool("needle"), "pick up the syringe", out p, out step);
        }
        if (!ExamSession.NeedleOut) return Over(Tool("needle"), "take the needle out of the arm", out p, out step);
        if (!ExamSession.Disposed && Held("needle") && c.sharpsPoint) return At(c.sharpsPoint.position, "syringe → sharps container", out p, out step);
        if (!ExamSession.Released)
        {
            var held = Held("cotton");
            if (held && held.cotton != BloodTool.Cotton.UsedWipe) return At(c.SitePoint(), "press dry cotton on the site", out p, out step);
            return Over(DryCotton(), "pick up a dry cotton ball", out p, out step);
        }
        if (!ExamSession.Disposed)
        {
            if (Held("needle") && c.sharpsPoint) return At(c.sharpsPoint.position, "syringe → sharps container", out p, out step);
            return Over(Tool("needle"), "pick up the used syringe", out p, out step);
        }
        if (used)
        {
            if (used.IsHeld && c.wastePoint) return At(c.wastePoint.position, "used cotton → infectious-waste bin", out p, out step);
            return Over(used, "pick up the used cotton", out p, out step);
        }
        if (!ExamSession.Labeled && c.btnLabels != null && c.btnLabels.Length > 1) return AtButton(c.btnLabels[1], "label the blood tube (choose the right patient)", out p, out step);
        if (!ExamSession.TubeLoaded)
        {
            if (!c.TubeFilled) return false;     // the blood is still going into the tube
            var held = Held("tube");
            if (held && c.tubeAtAnalyzer) return At(c.tubeAtAnalyzer.position, "tube → analyzer slot", out p, out step);
            return Over(Tool("tube"), "pick up the blood tube", out p, out step);
        }
        // which test to run is the player's own decision: no arrow until one is chosen
        if (!ExamSession.ResultReady) return !string.IsNullOrEmpty(c.PendingTest) && AtButton(c.btnRunTest, "run the analyzer", out p, out step);
        if (!ExamSession.BloodSaved) return AtButton(c.btnSaveBlood, "save the blood result", out p, out step);
        if (!ExamSession.GlovesOff && c.wastePoint) return At(c.wastePoint.position, "gloves off into the infectious-waste bin", out p, out step);
        return false;
    }

    static bool At(Vector3 at, string s, out Vector3 p, out string step) { p = at; step = s; return true; }

    static bool Over(BloodTool t, string s, out Vector3 p, out string step)
    {
        p = Vector3.zero; step = s;
        if (!t) return false;
        bool any = false; Bounds b = default;
        foreach (var r in t.GetComponentsInChildren<Renderer>())
        {
            if (!r.enabled || r.GetComponentInParent<Canvas>() || r is LineRenderer || r is ParticleSystemRenderer) continue;
            if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds);
        }
        p = any ? new Vector3(b.center.x, b.max.y, b.center.z) : t.Tip();
        return true;
    }

    static bool AtButton(Button btn, string s, out Vector3 p, out string step)
    {
        p = Vector3.zero; step = s;
        if (!btn || !btn.gameObject.activeInHierarchy) return false;
        var rt = (RectTransform)btn.transform; var cs = new Vector3[4]; rt.GetWorldCorners(cs);
        // just above the button's top edge, a little out of the panel toward the room
        p = (cs[1] + cs[2]) * 0.5f - btn.transform.forward * 0.03f;
        return true;
    }
}
