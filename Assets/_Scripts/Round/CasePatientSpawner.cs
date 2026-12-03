using System.Collections;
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
    [Tooltip("Play mode: show the label only briefly, in the middle of the player's view, then fade it out (not above the patient's head)")]
    public bool labelAsIntro = true;
    const float introDelay = 1.5f, introSeconds = 5f, introFade = 1.2f, introDistance = 1.1f, introScale = 2f;
    Camera introCam;

    CanvasGroup introGroup;
    float introStart = -1f;
    bool introPlaced;

    public GameObject Current { get; private set; }
    public string CurrentCode { get; private set; }

    Animator anim;
    Transform hips;
    Transform seatOverride;

    /// <summary>The patient is walking between places (exam stations).</summary>
    public bool Moving { get; private set; }
    public bool Seated => sit && Current != null;
    public Transform CurrentSeat => seatOverride != null ? seatOverride : seatPoint;
    public Animator Anim => anim;
    public bool OnMainChair => Seated && seatOverride == null;

    void Start()
    {
        if (!spawnOnStart) return;
        if (driveRound) CaseRound.EnsureStarted();
        Show(PatientRecordDatabase.GetOrSelectCurrentPatient());
        if (labelAsIntro && Application.isPlaying) BeginIntro();
    }

    /// <summary>"เคสที่ n" in front of the player for a few seconds, then it fades away.</summary>
    void BeginIntro()
    {
        if (labelRoot == null) return;
        if (caseLabel != null && CaseRound.Active) caseLabel.text = $"เคสที่ {CaseRound.Number}";
        introGroup = labelRoot.GetComponent<CanvasGroup>();
        if (introGroup == null) introGroup = labelRoot.gameObject.AddComponent<CanvasGroup>();
        introGroup.alpha = 0f; introGroup.interactable = false; introGroup.blocksRaycasts = false;
        labelRoot.localScale *= introScale;
        labelRoot.gameObject.SetActive(true);
        introStart = Time.time; introPlaced = false;
    }

    /// <summary>The camera the player actually sees through (VRIF: CenterEyeAnchor), else Camera.main.</summary>
    static Camera ViewCamera()
    {
        foreach (var c in Camera.allCameras)
            if (c.name == "CenterEyeAnchor" && c.isActiveAndEnabled) return c;
        Camera best = null;
        foreach (var c in Camera.allCameras)
            if (c.isActiveAndEnabled && c.targetTexture == null && (best == null || c.depth > best.depth)) best = c;
        return best != null ? best : Camera.main;
    }

    void UpdateIntro()
    {
        if (introStart < 0f || labelRoot == null) return;
        if (introCam == null || !introCam.isActiveAndEnabled) introCam = ViewCamera();
        var cam = introCam;
        if (cam != null)
        {
            var c = cam.transform;
            Vector3 target = c.position + Flat(c.forward) * introDistance + Vector3.down * 0.05f;
            labelRoot.position = introPlaced ? Vector3.Lerp(labelRoot.position, target, 1f - Mathf.Exp(-6f * Time.deltaTime)) : target;
            introPlaced = true;
            var d = labelRoot.position - c.position; d.y = 0;
            if (d.sqrMagnitude > 1e-4f) labelRoot.rotation = Quaternion.LookRotation(d.normalized, Vector3.up);
        }
        float t = Time.time - introStart - introDelay;   // wait for the scene fade-in first
        float a = t < 0f ? 0f : t < 0.3f ? t / 0.3f : t < introSeconds ? 1f : 1f - (t - introSeconds) / Mathf.Max(0.01f, introFade);
        introGroup.alpha = Mathf.Clamp01(a);
        if (t >= introSeconds + introFade) { introStart = -1f; labelRoot.gameObject.SetActive(false); }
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
        seatOverride = null; Moving = false;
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
        if (labelAsIntro && Application.isPlaying) { UpdateIntro(); return; }
        if (labelRoot != null && Camera.main != null)
        {
            var d = labelRoot.position - Camera.main.transform.position; d.y = 0;
            if (d.sqrMagnitude > 1e-4f) labelRoot.rotation = Quaternion.LookRotation(d.normalized, Vector3.up);
        }
    }

    /// <summary>Keeps the hips on the seat (the sit clip is authored around the hips).</summary>
    public void Pin()
    {
        var seat = CurrentSeat;
        if (Current == null || !sit || seat == null || hips == null) return;
        Current.transform.position += seat.position - hips.position;
    }

    void PlayState(string state)
    {
        if (anim != null && anim.runtimeAnimatorController != null && HasState(state)) anim.CrossFade(state, 0.2f, 0);
    }

    /// <summary>Stands up, walks to <paramref name="feet"/> (world, the y is used as the ground there) and either stands
    /// facing <paramref name="face"/> or sits on <paramref name="sitOn"/> (a hips target like seatPoint).</summary>
    public IEnumerator WalkTo(Vector3 feet, Vector3 face, Transform sitOn = null, float speed = 0.8f)
    {
        if (Current == null || Moving) yield break;
        Moving = true;
        float floorY = transform.position.y;
        Vector3 start = hips != null ? new Vector3(hips.position.x, floorY, hips.position.z) : Current.transform.position;
        sit = false; seatOverride = null;
        Current.transform.position = start;
        PlayState("Idle");
        yield return new WaitForSeconds(0.35f);                     // stand up
        Vector3 dir = feet - start; dir.y = 0;
        if (dir.sqrMagnitude > 1e-4f)
        {
            PlayState("Walk");
            Quaternion look = Quaternion.LookRotation(dir.normalized, Vector3.up);
            float dur = Mathf.Max(0.5f, dir.magnitude / Mathf.Max(0.1f, speed)), t = 0;
            Vector3 from = Current.transform.position;
            while (t < dur && Current != null)
            {
                t += Time.deltaTime;
                float k = Mathf.Clamp01(t / dur);
                var p = Vector3.Lerp(from, new Vector3(feet.x, floorY, feet.z), k);
                p.y = Mathf.Lerp(floorY, feet.y, Mathf.Clamp01((k - 0.85f) / 0.15f));   // step up onto the scale at the end
                Current.transform.position = p;
                Current.transform.rotation = Quaternion.Slerp(Current.transform.rotation, look, 1f - Mathf.Exp(-10f * Time.deltaTime));
                yield return null;
            }
        }
        if (Current == null) { Moving = false; yield break; }
        Current.transform.position = feet;
        if (sitOn != null)
        {
            Current.transform.rotation = Quaternion.LookRotation(Flat(sitOn.forward), Vector3.up);
            seatOverride = sitOn == seatPoint ? null : sitOn;
            sit = true;
            PlayState(sitState);
            yield return null;
            Pin();
        }
        else
        {
            face.y = 0; if (face.sqrMagnitude > 1e-4f) Current.transform.rotation = Quaternion.LookRotation(face.normalized, Vector3.up);
            PlayState("Idle");
        }
        Moving = false;
    }

    /// <summary>Walks back to the patient chair and sits down.</summary>
    public IEnumerator ReturnToChair()
    {
        if (seatPoint == null) yield break;
        Vector3 front = seatPoint.position + Flat(seatPoint.forward) * 0.12f;   // the desk is in front of the chair
        front.y = transform.position.y;
        yield return WalkTo(front, seatPoint.forward, seatPoint);
    }

    void UpdateLabel(PatientRecordDatabase.PatientRecord p)
    {
        if (caseLabel != null)
            caseLabel.text = CaseRound.Active ? $"ผู้ป่วยเคสที่ {CaseRound.Number} / {CaseRound.Total}" : "ผู้ป่วย";
        if (labelRoot != null && !(labelAsIntro && Application.isPlaying))
        {
            Transform at = seatPoint != null ? seatPoint : transform;
            labelRoot.position = at.position + Vector3.up * labelHeight;
        }
    }

    static Vector3 Flat(Vector3 v) { v.y = 0; return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward; }
}
