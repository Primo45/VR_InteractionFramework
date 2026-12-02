using TMPro;
using UnityEngine;

/// <summary>
/// Puts the current case's patient model on a seat. Models are loaded one at a time from
/// Resources/Patients/&lt;CODE&gt; (prefab variants of the CharCreator patients), so only the patient on screen
/// is in memory on Quest. The hips are pinned to <see cref="seatPoint"/> every frame while the "Sit" state plays.
/// </summary>
public class CasePatientSpawner : MonoBehaviour
{
    public const string ResourceFolder = "Patients/";

    [Tooltip("Hips target (≈ 9 cm above the seat surface). Its forward = the way the patient faces.")]
    public Transform seatPoint;
    public bool sit = true;
    public string sitState = "Sit";
    [Tooltip("Exam scene: start / continue the 10-case round and show its current patient on Start")]
    public bool spawnOnStart = true;
    public bool driveRound = true;

    [Header("Case label above the patient (optional)")]
    public TextMeshProUGUI caseLabel;
    public Transform labelRoot;
    public float labelHeight = 0.78f;

    public GameObject Current { get; private set; }
    public string CurrentCode { get; private set; }

    Animator anim;
    Transform hips;

    void Start()
    {
        if (!spawnOnStart) return;
        if (driveRound) CaseRound.EnsureStarted();
        Show(PatientRecordDatabase.GetOrSelectCurrentPatient());
    }

    public static string Key(string code) => (code ?? "").Replace(" ", "").ToUpperInvariant();

    public GameObject Show(PatientRecordDatabase.PatientRecord p)
    {
        if (p == null) return null;
        if (Current != null && CurrentCode == p.Code) { UpdateLabel(p); return Current; }
        Clear();
        var prefab = Resources.Load<GameObject>(ResourceFolder + Key(p.Code));
        if (prefab == null) { Debug.LogWarning("[CasePatientSpawner] no model for " + p.Code); UpdateLabel(p); return null; }

        Transform at = seatPoint != null ? seatPoint : transform;
        Current = Instantiate(prefab, at.position, Quaternion.LookRotation(Flat(at.forward), Vector3.up), transform);
        Current.name = "Patient_" + p.Code;
        CurrentCode = p.Code;
        anim = Current.GetComponent<Animator>();
        if (anim == null) anim = Current.GetComponentInChildren<Animator>();
        hips = anim != null ? anim.GetBoneTransform(HumanBodyBones.Hips) : null;
        if (anim != null)
        {
            anim.applyRootMotion = false;
            anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            if (sit && anim.runtimeAnimatorController != null && HasState(sitState))
            {
                anim.Play(sitState, 0, Random.value);
                anim.Update(0f);
            }
        }
        Pin();
        UpdateLabel(p);
        return Current;
    }

    public void Clear()
    {
        if (Current != null) { if (Application.isPlaying) Destroy(Current); else DestroyImmediate(Current); }
        Current = null; CurrentCode = null; anim = null; hips = null;
    }

    bool HasState(string state) => anim.HasState(0, Animator.StringToHash(state));

    void LateUpdate()
    {
        Pin();
        if (labelRoot != null && Camera.main != null)
        {
            var d = labelRoot.position - Camera.main.transform.position; d.y = 0;
            if (d.sqrMagnitude > 1e-4f) labelRoot.rotation = Quaternion.LookRotation(d.normalized, Vector3.up);
        }
    }

    /// <summary>Keeps the hips on the seat (the sit clip is authored around the hips).</summary>
    public void Pin()
    {
        if (Current == null || !sit || seatPoint == null || hips == null) return;
        Current.transform.position += seatPoint.position - hips.position;
    }

    void UpdateLabel(PatientRecordDatabase.PatientRecord p)
    {
        if (caseLabel != null)
            caseLabel.text = CaseRound.Active ? $"ผู้ป่วยเคสที่ {CaseRound.Number} / {CaseRound.Total}" : "ผู้ป่วย";
        if (labelRoot != null)
        {
            Transform at = seatPoint != null ? seatPoint : transform;
            labelRoot.position = at.position + Vector3.up * labelHeight;
        }
    }

    static Vector3 Flat(Vector3 v) { v.y = 0; return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward; }
}
