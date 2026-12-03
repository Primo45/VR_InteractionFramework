using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Body measurements of one patient model, measured on its meshes in the editor (Tools > Claude Look > Patients: body info + sleeves):
/// arm radii (so instruments and targets sit on the skin, not inside the arm or floating above it) and the top of the head
/// (so the stadiometer plate stops on the head). Also rolls the right sleeve up / down for the blood draw
/// (blend shape "SleeveRollR" that the same editor tool adds to long-sleeved shirts).
/// </summary>
[DisallowMultipleComponent]
public class PatientBodyInfo : MonoBehaviour
{
    [Tooltip("Skin radius of the right forearm just below the elbow (m)")]
    public float forearmRadius = 0.042f;
    [Tooltip("Skin radius of the left / right upper arm at mid height (m)")]
    public float upperArmRadius = 0.05f;
    [Tooltip("Top of head (incl. hair) above the Head bone, standing upright (m)")]
    public float headTopAboveHeadBone = 0.2f;
    [Tooltip("This model has a long sleeve on the right arm that can be rolled up")]
    public bool hasLongSleeve;
    public float rollSeconds = 1.2f;

    public const string RollShape = "SleeveRollR";
    readonly List<(SkinnedMeshRenderer r, int i)> shapes = new List<(SkinnedMeshRenderer, int)>();
    float roll, rollTarget;
    bool scanned;

    public static PatientBodyInfo On(GameObject patient)
    {
        if (!patient) return null;
        var b = patient.GetComponent<PatientBodyInfo>();
        return b ? b : patient.AddComponent<PatientBodyInfo>();
    }

    /// <summary>Sleeve fully rolled up (1) or down (0).</summary>
    public float Roll => roll;
    public bool SleeveUp => !hasLongSleeve || roll >= 0.99f;

    public void SetSleeveUp(bool up) { rollTarget = up ? 1f : 0f; }

    void Scan()
    {
        scanned = true; shapes.Clear();
        foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            var m = r.sharedMesh; if (!m) continue;
            int i = m.GetBlendShapeIndex(RollShape);
            if (i >= 0) shapes.Add((r, i));
        }
        if (shapes.Count > 0) hasLongSleeve = true;
    }

    void LateUpdate()
    {
        if (!scanned) Scan();
        if (Mathf.Approximately(roll, rollTarget)) return;
        roll = Mathf.MoveTowards(roll, rollTarget, Time.deltaTime / Mathf.Max(0.05f, rollSeconds));
        float w = roll * roll * (3f - 2f * roll) * 100f;
        foreach (var (r, i) in shapes) if (r) r.SetBlendShapeWeight(i, w);
    }
}
