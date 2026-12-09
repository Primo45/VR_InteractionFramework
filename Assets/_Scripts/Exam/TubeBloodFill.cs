using UnityEngine;

/// <summary>
/// Scene 04: the blood sample tube (BloodTube) shows how much blood is in it. The tube body is drawn see-through
/// (the same glass material as the syringe barrel) with a red blood column inside that rises from the bottom.
/// Empty when it comes out after the draw; filled when the blood goes from the syringe into the tube
/// (after the puncture site was pressed with dry cotton). Added at runtime by ExamStationsController.
/// If no see-through material can be found, the tube keeps its old solid look (the fill value still counts).
/// </summary>
public class TubeBloodFill : MonoBehaviour
{
    [Tooltip("Highest point of the blood when full, as a part of the tube's inner height")]
    public float fullLevel = 0.8f;

    Transform blood;
    bool ready;
    float fill = 1f;

    /// <summary>0 = empty, 1 = full.</summary>
    public float Fill => fill;

    void Awake() => Init();

    public void Init()
    {
        if (ready) return;
        ready = true;
        var body = GetComponent<MeshRenderer>();
        var glass = FindGlass(out var bloodMat);
        if (!body || !glass) return;
        if (!bloodMat) bloodMat = body.sharedMaterial;   // the tube's own dark red
        body.sharedMaterial = glass;
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = "TubeBlood";
        var col = go.GetComponent<Collider>(); if (col) Destroy(col);
        go.transform.SetParent(transform, false);
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = bloodMat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        blood = go.transform;
        SetFill(fill);
    }

    /// <summary>The syringe's see-through barrel material and its blood material (both already in the build).</summary>
    static Material FindGlass(out Material bloodMat)
    {
        bloodMat = null; Material glass = null, anyClear = null;
        foreach (var bt in FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!bt || bt.tool != "needle") continue;
            foreach (var r in bt.GetComponentsInChildren<Renderer>(true))
            {
                if (!r || r.GetComponentInParent<Canvas>(true) || !r.sharedMaterial) continue;
                if (r.name == "Syringe_Blood") { bloodMat = r.sharedMaterial; continue; }
                if (r.name == "Syringe_Barrel" && r.sharedMaterial.renderQueue >= 2900) glass = r.sharedMaterial;
                else if (!anyClear && r.sharedMaterial.renderQueue >= 2900) anyClear = r.sharedMaterial;
            }
        }
        return glass ? glass : anyClear;
    }

    /// <summary>0 = empty, 1 = full (the blood column rises from the bottom of the tube).</summary>
    public void SetFill(float f)
    {
        fill = Mathf.Clamp01(f);
        if (!blood) return;
        bool show = fill > 0.01f;
        if (blood.gameObject.activeSelf != show) blood.gameObject.SetActive(show);
        // Unity cylinder: from -1 to +1 in local Y; the inside starts just above the bottom
        float half = Mathf.Max(0.001f, 0.5f * (fullLevel + 0.95f) * fill);
        blood.localScale = new Vector3(0.8f, half, 0.8f);
        blood.localPosition = new Vector3(0f, -0.95f + half, 0f);
    }
}
