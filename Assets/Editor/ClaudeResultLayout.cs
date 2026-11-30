// Scene_06_Result layout from the teacher's sketch:
//   patient large on the LEFT (across the desk, upper body clearly visible),
//   result tablet on the RIGHT at a similar size, nothing in between (PC monitor/keyboard/mouse hidden).
// The patient models themselves go under PatientSpot (CasePatientSwitcher); an EditorOnly silhouette marks the seat.
// Menu: Tools > Claude > Result Scene 06: Layout like sketch
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeResultLayout
{
    // player-local layout (x = right, z = forward, metres)
    public static readonly Vector2 PatientSeat = new Vector2(-0.32f, 1.00f);     // face to face, no desk in between
    public static readonly Vector2 CompanionSeat = new Vector2(-1.00f, 1.15f);
    public static readonly Vector3 Tablet = new Vector3(0.40f, 1.10f, 0.55f);   // x, height above floor, z (right half of the view, still)
    public const float TabletScale = 1.7f;                                      // ~80 cm wide: easy to read
    public const float SeatedEye = 1.20f;                                       // doctor sitting: eye level with the patient

    [MenuItem("Tools/Claude/Result Scene 06: Layout like sketch")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_06_Result.unity", OpenSceneMode.Single);
        Apply(scene);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Preview(scene, "HT05", true, PingPongJarTrigger.JarColor.Yellow);
        Debug.Log("[ResultLayout] done");
    }

    public static void Apply(UnityEngine.SceneManagement.Scene scene)
    {
        GameObject R(string n) => scene.GetRootGameObjects().FirstOrDefault(g => g.name == n);
        var rig = R("XR Rig Advanced"); var room = R("exam_room");
        var pc = rig.transform.Find("PlayerController");
        Vector3 stand = pc ? pc.position : rig.transform.position;
        var floorCol = R("ExamRoom_FloorCollider");
        float floorY = floorCol ? floorCol.GetComponent<Collider>().bounds.max.y : stand.y;
        stand.y = floorY;
        Vector3 fwd = rig.transform.forward; fwd.y = 0; fwd.Normalize();
        Vector3 right = Vector3.Cross(Vector3.up, fwd);
        Vector3 W(float x, float z, float y = 0) => stand + right * x + fwd * z + Vector3.up * y;
        Vector3 L(Vector3 w) { var d = w - stand; return new Vector3(Vector3.Dot(d, right), d.y, Vector3.Dot(d, fwd)); }

        // nothing between the player and the patient
        foreach (Transform t in room.transform)
        {
            string n = t.name;
            if (n.StartsWith("Monitor_") || n == "Keyboard" || n == "Mouse" || n.StartsWith("Desk_") || n.StartsWith("Pedestal_Line"))
            { Undo.RecordObject(t.gameObject, "hide"); t.gameObject.SetActive(false); }
        }
        var equip = R("Medical_Equipment");
        var deskSet = equip ? equip.transform.Find("Station_2_BP_EMR_Desk") : null;
        if (deskSet) deskSet.gameObject.SetActive(false);

        // desktop test (no headset): seated doctor eye height
        if (pc)
        {
            foreach (var mb in pc.GetComponents<MonoBehaviour>())
            {
                var so = new SerializedObject(mb);
                var hp = so.FindProperty("ElevateCameraHeight");
                if (hp != null) { hp.floatValue = SeatedEye; so.ApplyModifiedProperties(); }
            }
        }

        // patient chairs across the desk, patient chair on the left
        Bounds seat1 = default; bool haveSeat = false;
        foreach (var (k, target) in new[] { ("1", PatientSeat), ("2", CompanionSeat) })
        {
            var parts = room.GetComponentsInChildren<Transform>(true).Where(t => t != room.transform &&
                (t.name.StartsWith("Patient Chair " + k + "_") || t.name.StartsWith("PatientChair" + k + "_"))).ToList();
            var seat = room.transform.Find("Patient Chair " + k + "_Seat");
            if (!seat || parts.Count == 0) continue;
            var sb = seat.GetComponent<Renderer>().bounds;
            Vector3 lc = L(sb.center);
            Vector3 delta = right * (target.x - lc.x) + fwd * (target.y - lc.z);
            foreach (var t in parts) { Undo.RecordObject(t, "move chair"); t.position += delta; }
            // turn the chair to face the player (front = from backrest toward seat)
            Vector3 seatC = sb.center + delta;
            var back = room.transform.Find("Patient Chair " + k + "_Back");
            if (back)
            {
                Vector3 chairFwd = seatC - back.GetComponent<Renderer>().bounds.center; chairFwd.y = 0;
                Vector3 want = stand - seatC; want.y = 0;
                if (chairFwd.sqrMagnitude > 1e-4f && want.sqrMagnitude > 1e-4f)
                {
                    float ang = Vector3.SignedAngle(chairFwd, want, Vector3.up);
                    if (Mathf.Abs(ang) > 1f) foreach (var t in parts) t.RotateAround(seatC, Vector3.up, ang);
                }
            }
            if (k == "1") { seat1 = sb; seat1.center = seatC; haveSeat = true; }
        }
        float seatH = haveSeat ? seat1.max.y - floorY : 0.46f;

        // PatientSpot on the patient chair, facing the player
        var spot = R("PatientSpot") ?? new GameObject("PatientSpot");
        Vector3 sp = W(PatientSeat.x, PatientSeat.y);
        Vector3 toPlayer = stand - sp; toPlayer.y = 0;
        spot.transform.SetPositionAndRotation(sp, Quaternion.LookRotation(toPlayer.normalized, Vector3.up));
        var sw = spot.GetComponent<CasePatientSwitcher>(); if (sw == null) sw = spot.AddComponent<CasePatientSwitcher>();
        var ph = spot.transform.Find("PatientPlaceholder");
        if (ph) Object.DestroyImmediate(ph.gameObject);
        sw.placeholder = Placeholder(spot.transform, seatH);
        bool hasModel = sw.patients.Any(e => e != null && e.patient != null);
        sw.placeholder.SetActive(!hasModel);
        EditorUtility.SetDirty(sw);

        // tablet on the right, same visual size as the patient, facing the eyes
        var tablet = R("ResultTablet");
        if (tablet)
        {
            Vector3 eye = stand + Vector3.up * SeatedEye;
            Vector3 tp = W(Tablet.x, Tablet.z, Tablet.y);
            // upright and square to the player (same facing as the player, no tilt)
            tablet.transform.SetPositionAndRotation(tp, Quaternion.LookRotation(fwd, Vector3.up));
            tablet.transform.localScale = Vector3.one * TabletScale;
            var fl = tablet.GetComponent<TabletFloat>(); if (fl) Object.DestroyImmediate(fl);   // stays still
        }
    }

    // translucent seated silhouette (EditorOnly: never in a build)
    static GameObject Placeholder(Transform parent, float seatH)
    {
        var root = new GameObject("PatientPlaceholder");
        root.tag = "EditorOnly";
        root.transform.SetParent(parent, false);
        var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/ResultTablet/Materials/Placeholder_Ghost.mat");
        if (mat == null)
        {
            mat = new Material(Shader.Find("Standard"));
            mat.SetFloat("_Mode", 3); mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_ALPHAPREMULTIPLY_ON"); mat.renderQueue = 3000;
            mat.color = new Color(0.45f, 0.65f, 0.95f, 0.35f);
            AssetDatabase.CreateAsset(mat, "Assets/ResultTablet/Materials/Placeholder_Ghost.mat");
        }
        void P(PrimitiveType t, Vector3 pos, Vector3 scale, Quaternion rot)
        {
            var g = GameObject.CreatePrimitive(t); Object.DestroyImmediate(g.GetComponent<Collider>());
            g.transform.SetParent(root.transform, false); g.transform.localPosition = pos; g.transform.localScale = scale; g.transform.localRotation = rot;
            var r = g.GetComponent<Renderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            g.tag = "EditorOnly";
        }
        P(PrimitiveType.Capsule, new Vector3(0, seatH + 0.33f, -0.05f), new Vector3(0.38f, 0.30f, 0.26f), Quaternion.identity); // torso
        P(PrimitiveType.Sphere, new Vector3(0, seatH + 0.75f, -0.03f), new Vector3(0.21f, 0.24f, 0.22f), Quaternion.identity);  // head
        P(PrimitiveType.Capsule, new Vector3(-0.1f, seatH + 0.06f, 0.17f), new Vector3(0.14f, 0.22f, 0.14f), Quaternion.Euler(90, 0, 0)); // thighs
        P(PrimitiveType.Capsule, new Vector3(0.1f, seatH + 0.06f, 0.17f), new Vector3(0.14f, 0.22f, 0.14f), Quaternion.Euler(90, 0, 0));
        var label = new GameObject("Label"); label.tag = "EditorOnly";
        label.transform.SetParent(root.transform, false);
        label.transform.localPosition = new Vector3(0, seatH + 0.98f, 0);
        label.transform.localRotation = Quaternion.Euler(0, 180, 0);
        var tmp = label.AddComponent<TextMeshPro>();
        tmp.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Packages/com.phengine.thaitextcare/Examples/Fonts/Mitr-Regular SDF.asset");
        tmp.text = "วางโมเดลผู้ป่วยไว้ใต้ PatientSpot"; tmp.fontSize = 0.32f; tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(0.2f, 0.45f, 0.9f); tmp.rectTransform.sizeDelta = new Vector2(1.4f, 0.3f);
        return root;
    }

    public static void Preview(UnityEngine.SceneManagement.Scene scene, string code, bool has, PingPongJarTrigger.JarColor ch)
    {
        GameObject R(string n) => scene.GetRootGameObjects().FirstOrDefault(g => g.name == n);
        var rig = R("XR Rig Advanced"); var spot = R("PatientSpot"); var tablet = R("ResultTablet");
        var ctrl = R("ResultController")?.GetComponent<ResultCaseController>();
        if (ctrl != null) ctrl.Show(PatientRecordDatabase.FindByCode(code), has, ch);
        Canvas.ForceUpdateCanvases();
        if (tablet) foreach (var t in tablet.GetComponentsInChildren<TMP_Text>(true)) t.ForceMeshUpdate();
        var pc = rig.transform.Find("PlayerController");
        var floorCol = R("ExamRoom_FloorCollider");
        Vector3 stand = pc ? pc.position : rig.transform.position;
        stand.y = floorCol ? floorCol.GetComponent<Collider>().bounds.max.y : stand.y;
        Vector3 eye = stand + Vector3.up * SeatedEye;
        Vector3 head = spot.transform.position + Vector3.up * 1.12f;
        Vector3 fwd = rig.transform.forward; fwd.y = 0; fwd.Normalize();
        Vector3 mid = eye + fwd * 2f + Vector3.down * 0.15f;   // look straight ahead like the player
        string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        ClaudeSceneCapture.Capture(Path.Combine(outDir, "Result_layout_sketch.png"), eye, Quaternion.LookRotation(mid - eye), 80f, rig);
    }
}
