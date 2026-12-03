// Scene 06 result: the result tablet (case result AND the 10-case summary, same screen) becomes a large panel
// floating at eye level on the left of the seated patient; the player starts close in front of the patient,
// so patient + result are the two things in view. The tablet keeps its hover (TabletFloat).
// Menu: Tools > Claude Look > Result: big eye-level tablet + close-up (Scene 06)
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeResultCloseUp
{
    const string Scene06 = "Assets/_Scenes/Scene_06_Result.unity";
    const float PlayerDist = 1.15f;     // eye to the patient's seat (horizontal)
    const float TabletDepth = 0.66f;    // eye to the tablet along the view
    const float TabletLeft = 0.6f;      // tablet centre to the left of the view line
    const float TabletWidth = 0.92f;    // m
    const float EyeH = 1.6f;            // standing eye height above the floor
    const float TabletH = 1.45f;        // tablet centre height above the floor (just below the eyes)

    static readonly StringBuilder log = new StringBuilder();
    static string OutDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    [MenuItem("Tools/Claude Look/Result: big eye-level tablet + close-up (Scene 06)")]
    public static void Run()
    {
        log.Clear(); log.AppendLine("# Result close-up\n");
        Directory.CreateDirectory(OutDir);
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(Scene06, OpenSceneMode.Single);
        var ctrl = Object.FindFirstObjectByType<ResultCaseController>();
        var spot = Find("PatientSpot"); var seat = spot ? spot.Find("SeatPoint") : null;
        var rig = Find("XR Rig Advanced");
        var eyeT = rig ? rig.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "CenterEyeAnchor") : null;
        if (!ctrl || !ctrl.txtName || !seat || !rig) { log.AppendLine("- controller / seat / rig missing"); Write(); return; }

        var screen = (RectTransform)ctrl.txtName.canvas.rootCanvas.transform;
        Transform tablet = screen.root;
        var tb = Bounds(tablet);
        if (tablet.GetComponentInChildren<ResultCaseController>(true) && tablet.GetComponentsInChildren<Renderer>(true).Length > 40 || tb.size.magnitude > 2.5f) tablet = screen;
        log.AppendLine($"- screen '{screen.name}', moved object '{tablet.name}' (bounds {Bounds(tablet).size})");

        float floorY = seat.position.y - 0.47f;
        if (Mathf.Abs(rig.position.y - floorY) < 0.3f) floorY = rig.position.y;
        Vector3 f = seat.forward; f.y = 0; f.Normalize();           // the patient looks this way
        Vector3 view = -f;                                          // the player looks at the patient
        Vector3 right = Vector3.Cross(Vector3.up, view), left = -right;
        Vector3 eye = seat.position + f * PlayerDist; eye.y = floorY + EyeH;
        Vector3 target = eye + view * TabletDepth + left * TabletLeft; target.y = floorY + TabletH;
        log.AppendLine($"- floor {floorY:F2}, seat {seat.position}, eye {eye}, tablet centre {target}");

        // scale: screen width -> TabletWidth
        float w = screen.rect.width * screen.lossyScale.x;
        float k = TabletWidth / Mathf.Max(0.01f, w);
        tablet.localScale *= k;
        // turn the screen to face the eye (the viewer stands on the screen's -forward side)
        Vector3 fwd = (target - eye).normalized;
        var want = Quaternion.LookRotation(fwd, Vector3.ProjectOnPlane(Vector3.up, fwd).normalized);
        tablet.rotation = want * Quaternion.Inverse(screen.rotation) * tablet.rotation;
        Vector3 sc = screen.TransformPoint(screen.rect.center);
        tablet.position += target - sc;
        log.AppendLine($"- tablet screen {w:F2} m -> {TabletWidth:F2} m (x{k:F2}), {Vector3.Distance(eye, target):F2} m from the eye, {Vector3.Angle(view, Flat(target - eye)):F0}° left of the patient");

        // player rig: eye at 'eye', looking at the patient
        if (eyeT)
        {
            Vector3 ef = eyeT.forward; ef.y = 0;
            if (ef.sqrMagnitude > 1e-4f) rig.RotateAround(eyeT.position, Vector3.up, Vector3.SignedAngle(ef.normalized, view, Vector3.up));
            Vector3 d = eye - eyeT.position; d.y = 0;
            rig.position += d;
        }
        else { rig.position = new Vector3(eye.x, rig.position.y, eye.z); rig.rotation = Quaternion.LookRotation(view); }
        log.AppendLine($"- player rig at {rig.position}, facing the patient");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // ---------- previews: case result + 10-case summary from the player's eye
        var spawner = spot.GetComponent<CasePatientSpawner>();
        CaseRound.StartNew(10, "HT05");
        var p = PatientRecordDatabase.FindByCode(CaseRound.CurrentCode);
        ctrl.Show(p, true, p.CorrectColor); ctrl.UpdateRoundUi();
        if (spawner && spawner.Current)
        {
            spawner.Current.hideFlags = HideFlags.DontSave;
            var pose = typeof(ClaudeRoundBuilder).GetMethod("PoseSeated", BindingFlags.NonPublic | BindingFlags.Static);
            if (pose != null) pose.Invoke(null, new object[] { spawner });
        }
        Refresh(screen);
        Vector3 mid = Vector3.Lerp(seat.position + Vector3.up * 0.35f, target, 0.5f);
        Cap("result_closeup_case.png", eye, mid, 90f, rig);
        Cap("result_closeup_tablet.png", eye, target, 50f, rig);
        Cap("result_closeup_side.png", eye + right * 1.6f + view * -0.2f + Vector3.up * 0.3f, mid, 70f, rig);
        if (ctrl.roundSummary)
        {
            var hidden = screen.Cast<Transform>().Where(t => t != ctrl.roundSummary.transform && t.gameObject.activeSelf).Select(t => t.gameObject).ToList();
            CaseRound.DebugFill(10, 8, i => 60 + (i * 7) % 40);
            ctrl.roundSummary.Show(); Refresh(screen);
            Cap("result_closeup_summary.png", eye, mid, 90f, rig);
            Cap("result_closeup_summary_tablet.png", eye, target, 50f, rig);
            ctrl.roundSummary.gameObject.SetActive(false);
            foreach (var g in hidden) g.SetActive(true);
        }
        if (spawner) spawner.Clear();
        CaseRound.Reset();
        Write();
    }

    static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

    static Bounds Bounds(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>(true);
        if (rs.Length == 0) return new Bounds(t.position, Vector3.zero);
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }

    static void Refresh(Transform t)
    {
        Canvas.ForceUpdateCanvases();
        foreach (var x in t.GetComponentsInChildren<TMP_Text>(false)) x.ForceMeshUpdate();
    }

    static void Cap(string file, Vector3 eye, Vector3 at, float fov, Transform rig)
        => ClaudeSceneCapture.Capture(Path.Combine(OutDir, file), eye, Quaternion.LookRotation(at - eye), fov, rig ? rig.gameObject : null);

    static void Write() { File.WriteAllText(Path.Combine(OutDir, "result_closeup.md"), log.ToString()); Debug.Log("[ResultCloseUp]\n" + log); }

    static Transform Find(string name)
    {
        foreach (var r in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (r.name == name) return r.transform;
            var t = r.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == name);
            if (t != null) return t;
        }
        return null;
    }
}
