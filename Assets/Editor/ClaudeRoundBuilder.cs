// 10-case round:
//  1) Resources/Patients/<CODE>.prefab = variants of the CharCreator patients (sit controller, no physics)
//  2) Scene 04: CasePatient spawner on the patient chair (opposite the doctor) + "ผู้ป่วยเคสที่ n / 10" label
//  3) Scene 06: spawner on PatientSpot + round summary panel on the result tablet
//  4) previews in SceneCaptures/round_*.png + round_build.md
// Menu: Tools > Claude Look > Round: build 10-case flow (+ shots)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BNG;
using PhEngine.ThaiTextCare;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using JarColor = PingPongJarTrigger.JarColor;
using Button = UnityEngine.UI.Button;

public static class ClaudeRoundBuilder
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    const string Scene06 = "Assets/_Scenes/Scene_06_Result.unity";
    const string PrefabRoot = "Assets/CharacterCustomizer/CustomPrefabs";
    const string ResDir = "Assets/Resources/Patients";
    const string CtrlPath = "Assets/LobbyCrowd/LobbyNPC.controller";
    const string SitClip = "Assets/LobbyCrowd/Anim/Sit.anim";
    const string FontPath = "Packages/com.phengine.thaitextcare/Examples/Fonts/Mitr-Regular SDF.asset";
    const string RoundSprite = "Assets/ResultTablet/Textures/UI_RoundRect.png";
    const string RingSprite = "Assets/ResultTablet/Textures/UI_Ring.png";

    static readonly StringBuilder log = new StringBuilder();
    static string OutDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    [MenuItem("Tools/Claude Look/Round: build 10-case flow (+ shots)")]
    public static void Run()
    {
        log.Clear(); log.AppendLine("# 10-case round build\n");
        Directory.CreateDirectory(OutDir);
        MakeVariants();
        BuildScene04();
        BuildScene06();
        File.WriteAllText(Path.Combine(OutDir, "round_build.md"), log.ToString());
        Debug.Log("[Round] done\n" + log);
    }

    // ====================================================================== 1) Resources variants
    static void MakeVariants()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder(ResDir)) AssetDatabase.CreateFolder("Assets/Resources", "Patients");
        var ctrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(CtrlPath);
        log.AppendLine($"- sit controller: {(ctrl ? CtrlPath : "MISSING")}");
        var codes = new HashSet<string>(PatientRecordDatabase.AllPatients.Select(p => CasePatientSpawner.Key(p.Code)));
        int made = 0; var missing = new List<string>(codes);
        foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { PrefabRoot }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string key = CasePatientSpawner.Key(Path.GetFileNameWithoutExtension(path).Replace("_Prefab", ""));
            if (!codes.Contains(key)) continue;
            var src = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(src);
            inst.name = key;
            StripPhysics(inst);
            var an = inst.GetComponent<Animator>() ?? inst.GetComponentInChildren<Animator>();
            if (an != null) { an.runtimeAnimatorController = ctrl; an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate; }
            PrefabUtility.SaveAsPrefabAsset(inst, $"{ResDir}/{key}.prefab");
            Object.DestroyImmediate(inst);
            made++; missing.Remove(key);
        }
        AssetDatabase.SaveAssets();
        log.AppendLine($"- patient variants in {ResDir}: {made}" + (missing.Count > 0 ? "  MISSING: " + string.Join(", ", missing) : ""));
    }

    static void StripPhysics(GameObject go)
    {
        foreach (var c in go.GetComponentsInChildren<Joint>(true)) Object.DestroyImmediate(c);
        foreach (var c in go.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(c);
        foreach (var c in go.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
        foreach (var c in go.GetComponentsInChildren<CC.PhysicsManager>(true)) Object.DestroyImmediate(c);
    }

    // ====================================================================== 2) Scene 04
    static void BuildScene04()
    {
        var scene = EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);
        var patientChair = Find("Chair_Patient_1");
        var doctorChair = Find("Chair_Doctor");
        if (patientChair == null) { log.AppendLine("- Scene 04: Chair_Patient_1 not found"); return; }
        var old = Find("CasePatient"); if (old) Object.DestroyImmediate(old.gameObject);

        var root = new GameObject("CasePatient").transform;
        var seat = SeatOf(new[] { patientChair }, doctorChair != null ? doctorChair.position : (Vector3?)null, out float floorY);
        root.position = new Vector3(seat.pos.x, floorY, seat.pos.z);
        root.rotation = Quaternion.LookRotation(seat.fwd, Vector3.up);
        var sp = new GameObject("SeatPoint").transform; sp.SetParent(root, false);
        sp.SetPositionAndRotation(seat.pos, root.rotation);
        var spawner = root.gameObject.AddComponent<CasePatientSpawner>();
        spawner.seatPoint = sp; spawner.sit = true; spawner.spawnOnStart = true; spawner.driveRound = true;
        BuildCaseLabel(root, spawner);
        log.AppendLine($"- Scene 04: patient seat {seat.pos} facing {seat.fwd} (doctor chair {(doctorChair ? doctorChair.position.ToString() : "-")})");
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // previews: a seated patient for three cases
        var rig = Find("XR Rig Advanced");
        var eyeT = rig ? rig.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "CenterEyeAnchor") : null;
        Vector3 docEye = doctorChair ? doctorChair.position + Vector3.up * 1.25f : seat.pos + seat.fwd * 1.6f + Vector3.up * 0.7f;
        CaseRound.StartNew(10, "HT05");
        foreach (var code in new[] { "HT05", "DL10", "P01" })
        {
            var p = PatientRecordDatabase.FindByCode(code);
            PreviewSeated(spawner, p);
            Vector3 head = seat.pos + Vector3.up * 0.6f;
            ClaudeSceneCapture.Capture(Path.Combine(OutDir, $"round_s04_{code}_doctor.png"), docEye, Quaternion.LookRotation(head - docEye), 60f, rig ? rig.gameObject : null);
            Vector3 side = seat.pos - seat.fwd * 0.2f + Vector3.Cross(Vector3.up, seat.fwd) * 1.9f + Vector3.up * 0.9f;
            ClaudeSceneCapture.Capture(Path.Combine(OutDir, $"round_s04_{code}_side.png"), side, Quaternion.LookRotation(seat.pos + Vector3.up * 0.1f - side), 60f, rig ? rig.gameObject : null);
            if (eyeT != null)
            {
                var pe = eyeT.position; if (pe.y < rig.position.y + 1.0f) pe.y = rig.position.y + 1.6f;
                ClaudeSceneCapture.Capture(Path.Combine(OutDir, $"round_s04_{code}_player.png"), pe, Quaternion.LookRotation(head - pe), 70f, rig.gameObject);
            }
            spawner.Clear();
        }
        CaseRound.Reset();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void BuildCaseLabel(Transform root, CasePatientSpawner spawner)
    {
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(RoundSprite);
        var cgo = new GameObject("CaseLabel", typeof(RectTransform));
        cgo.layer = LayerMask.NameToLayer("UI");
        cgo.transform.SetParent(root, false);
        var canvas = cgo.AddComponent<Canvas>(); canvas.renderMode = RenderMode.WorldSpace;
        cgo.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 2;
        var crt = (RectTransform)cgo.transform; crt.sizeDelta = new Vector2(560, 96); crt.localScale = Vector3.one * 0.00085f;
        var bg = new GameObject("Bg", typeof(RectTransform)).AddComponent<Image>();
        bg.transform.SetParent(cgo.transform, false); Stretch(bg.rectTransform);
        bg.sprite = sprite; bg.type = Image.Type.Sliced; bg.color = new Color(0.18f, 0.49f, 0.88f, 0.92f); bg.raycastTarget = false;
        var t = new GameObject("Text", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        t.transform.SetParent(cgo.transform, false); Stretch(t.rectTransform);
        t.font = font; t.fontSize = 46; t.fontStyle = FontStyles.Bold; t.color = Color.white; t.alignment = TextAlignmentOptions.Center;
        t.text = "ผู้ป่วยเคสที่ 1 / 10"; t.raycastTarget = false; t.enableWordWrapping = false;
        t.gameObject.AddComponent<ThaiTextNurse>();
        spawner.caseLabel = t; spawner.labelRoot = cgo.transform; spawner.labelHeight = 1.02f;
        cgo.transform.position = spawner.seatPoint.position + Vector3.up * spawner.labelHeight;
        cgo.transform.rotation = Quaternion.LookRotation(-spawner.seatPoint.forward, Vector3.up);
    }

    static void Stretch(RectTransform rt) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; }

    /// Seat surface of a chair (union of the given objects' meshes): hips point (9 cm above the seat) and the facing.
    static (Vector3 pos, Vector3 fwd) SeatOf(IEnumerable<Transform> parts, Vector3? faceTowards, out float floorY)
    {
        var pts = new List<Vector3>();
        foreach (var part in parts)
            foreach (var mf in part.GetComponentsInChildren<MeshFilter>())
                if (mf.sharedMesh != null && mf.sharedMesh.isReadable) { var M = mf.transform.localToWorldMatrix; pts.AddRange(mf.sharedMesh.vertices.Select(v => M.MultiplyPoint3x4(v))); }
                else if (mf.sharedMesh != null) { var b0 = mf.GetComponent<Renderer>().bounds; pts.Add(b0.min); pts.Add(b0.max); }
        var b = new Bounds(pts[0], Vector3.zero); foreach (var p in pts) b.Encapsulate(p);
        floorY = b.min.y;
        float h = b.size.y;
        var c = new Vector3(b.center.x, 0, b.center.z);
        var high = pts.Where(p => p.y > b.min.y + 0.72f * h).ToList();
        var backMean = high.Count > 0 ? new Vector3(high.Average(p => p.x), 0, high.Average(p => p.z)) : c;
        Vector3 fwd = c - backMean;
        if (faceTowards.HasValue && (fwd.sqrMagnitude < 0.0004f || Vector3.Dot(fwd, faceTowards.Value - c) < 0))
            fwd = faceTowards.Value - c;
        if (faceTowards.HasValue) { var tw = faceTowards.Value - c; tw.y = 0; if (tw.sqrMagnitude > 0.01f) fwd = Vector3.Slerp(fwd.normalized, tw.normalized, 0.5f); }
        fwd.y = 0; fwd = fwd.sqrMagnitude > 1e-6f ? fwd.normalized : Vector3.forward;
        float fy = floorY;
        var right = Vector3.Cross(Vector3.up, fwd);
        float halfW = pts.Max(p => Mathf.Abs(Vector3.Dot(new Vector3(p.x, 0, p.z) - c, right)));
        // seat surface: highest point in the middle strip (no armrests), front half (no backrest), 0.30–0.58 m above the floor
        var seatPts = pts.Where(p => p.y > fy + 0.30f && p.y < fy + 0.58f
                                  && Mathf.Abs(Vector3.Dot(new Vector3(p.x, 0, p.z) - c, right)) < halfW * 0.45f
                                  && Vector3.Dot(new Vector3(p.x, 0, p.z) - c, fwd) > 0f).ToList();
        float seatTop = seatPts.Count > 0 ? seatPts.Max(p => p.y) : floorY + 0.46f;
        seatTop = Mathf.Clamp(seatTop, floorY + 0.40f, floorY + 0.55f);
        var pos = c - fwd * 0.02f; pos.y = seatTop + 0.09f;
        log.AppendLine($"  - chair bounds {b.center} size {b.size}, seat top {seatTop - floorY:0.00} m above floor ({seatPts.Count} pts)");
        return (pos, fwd);
    }

    /// Edit-mode preview: spawns the case's model and poses it with the Sit clip.
    static void PreviewSeated(CasePatientSpawner spawner, PatientRecordDatabase.PatientRecord p)
    {
        PatientRecordDatabase.SelectPatient(p);
        var go = spawner.Show(p);
        if (go == null) { log.AppendLine($"  - preview {p.Code}: no model"); return; }
        go.hideFlags = HideFlags.DontSave;
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(SitClip);
        var an = go.GetComponent<Animator>() ?? go.GetComponentInChildren<Animator>();
        if (clip != null && an != null && spawner.sit) SamplePose(an, clip, 0f);
        var hips = an != null ? an.GetBoneTransform(HumanBodyBones.Hips) : null;
        if (hips != null && spawner.sit) go.transform.position += spawner.seatPoint.position - hips.position;
        if (spawner.caseLabel != null) { spawner.caseLabel.text = $"ผู้ป่วยเคสที่ {CaseRound.Number} / {CaseRound.Total}"; spawner.caseLabel.ForceMeshUpdate(); }
        var rs = go.GetComponentsInChildren<Renderer>().Where(r => r.enabled).ToList();
        if (rs.Count > 0)
        {
            var bb = rs.Select(r => r.bounds).Aggregate((a, x) => { a.Encapsulate(x); return a; });
            log.AppendLine($"  - preview {p.Code}: model bounds min {bb.min} max {bb.max}, hips {hips?.position}");
        }
    }

    static void SamplePose(Animator an, AnimationClip clip, float t)
    {
        using (var h = new HumanPoseHandler(an.avatar, an.transform))
        {
            var pose = new HumanPose();
            h.GetHumanPose(ref pose);
            var m = new float[HumanTrait.MuscleCount];
            for (int i = 0; i < m.Length; i++) m[i] = Eval(clip, PropName(i), t, 0);
            pose.muscles = m;
            pose.bodyPosition = new Vector3(Eval(clip, "RootT.x", t, 0), Eval(clip, "RootT.y", t, 1), Eval(clip, "RootT.z", t, 0));
            var q = new Quaternion(Eval(clip, "RootQ.x", t, 0), Eval(clip, "RootQ.y", t, 0), Eval(clip, "RootQ.z", t, 0), Eval(clip, "RootQ.w", t, 1));
            pose.bodyRotation = q.w == 0 && q.x == 0 && q.y == 0 && q.z == 0 ? Quaternion.identity : q.normalized;
            h.SetHumanPose(ref pose);
        }
    }

    static string PropName(int i)
    {
        string n = HumanTrait.MuscleName[i];
        foreach (var side in new[] { "Left", "Right" })
            foreach (var f in new[] { "Thumb", "Index", "Middle", "Ring", "Little" })
            {
                string pre = side + " " + f + " ";
                if (n.StartsWith(pre)) return side + "Hand." + f + "." + n.Substring(pre.Length);
            }
        return n;
    }

    static float Eval(AnimationClip c, string prop, float t, float def)
    {
        var cv = AnimationUtility.GetEditorCurve(c, EditorCurveBinding.FloatCurve("", typeof(Animator), prop));
        return cv != null ? cv.Evaluate(t) : def;
    }

    [MenuItem("Tools/Claude Look/Round: rebuild summary panel (Scene 06)")]
    public static void RebuildSummaryOnly()
    {
        log.Clear(); log.AppendLine("# summary rebuild\n");
        Directory.CreateDirectory(OutDir);
        BuildScene06();
        File.WriteAllText(Path.Combine(OutDir, "round_build.md"), log.ToString());
    }

    // ====================================================================== 3) Scene 06
    static void BuildScene06()
    {
        var scene = EditorSceneManager.OpenScene(Scene06, OpenSceneMode.Single);
        var ctrl = Object.FindFirstObjectByType<ResultCaseController>();
        var spot = Find("PatientSpot");
        if (ctrl == null || spot == null) { log.AppendLine("- Scene 06: controller or PatientSpot missing"); return; }
        var rig = Find("XR Rig Advanced");
        var eyeT = rig ? rig.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "CenterEyeAnchor") : null;

        // --- spawner on the patient chair
        var switcher = spot.GetComponent<CasePatientSwitcher>();
        var spawner = spot.GetComponent<CasePatientSpawner>() ?? spot.gameObject.AddComponent<CasePatientSpawner>();
        spawner.spawnOnStart = false; spawner.driveRound = false; spawner.sit = true;
        var sp = spot.Find("SeatPoint"); if (sp == null) { sp = new GameObject("SeatPoint").transform; sp.SetParent(spot, false); }
        var chairParts = ChairPartsAt(spot);
        Vector3? player = eyeT ? eyeT.position : (Vector3?)null;
        if (chairParts.Count > 0)
        {
            var seat = SeatOf(chairParts, player, out _);
            sp.SetPositionAndRotation(seat.pos, Quaternion.LookRotation(seat.fwd, Vector3.up));
            log.AppendLine($"- Scene 06: seat {seat.pos} from {string.Join(", ", chairParts.Select(c => c.name))}");
        }
        else
        {
            sp.SetPositionAndRotation(spot.position + Vector3.up * 0.54f, spot.rotation);
            log.AppendLine("- Scene 06: no chair mesh under PatientSpot, seat at +0.54 m");
        }
        spawner.seatPoint = sp;
        if (switcher != null) switcher.spawner = spawner;

        // --- round summary panel on the tablet screen
        var screen = ctrl.txtName != null ? ctrl.txtName.canvas.transform : null;
        if (screen == null) { log.AppendLine("- Scene 06: tablet screen not found"); return; }
        var title = screen.GetComponentsInChildren<TextMeshProUGUI>(true).FirstOrDefault(t => t.name == "Title" && t.transform.parent == screen);
        ctrl.txtTitle = title;
        var oldPanel = screen.Find("RoundSummary"); if (oldPanel) Object.DestroyImmediate(oldPanel.gameObject);
        var panel = BuildSummary(screen, ctrl);
        ctrl.roundSummary = panel;
        panel.gameObject.SetActive(false);
        EditorUtility.SetDirty(ctrl);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // --- previews
        var tablet = screen.root;
        Vector3 eye = eyeT ? eyeT.position : tablet.position - tablet.forward * 0.8f;
        if (rig != null && eye.y < rig.position.y + 1.0f) eye = new Vector3(eye.x, rig.position.y + 1.6f, eye.z);
        // case 3 of 10 (seated patient + tablet)
        CaseRound.StartNew(10, "HT05");
        CaseRound.Advance(); CaseRound.Advance();
        var p3 = PatientRecordDatabase.FindByCode(CaseRound.CurrentCode);
        ctrl.Show(p3, true, p3.CorrectColor);
        ctrl.UpdateRoundUi();
        log.AppendLine($"- Scene 06 preview case {CaseRound.Number}: {p3.Code}, spawned {(spawner.Current ? spawner.Current.name : "none")}");
        if (spawner.Current) { spawner.Current.hideFlags = HideFlags.DontSave; PoseSeated(spawner); }
        {
            Vector3 sideEye = sp.position + Vector3.Cross(Vector3.up, sp.forward) * 1.8f + sp.forward * 0.3f + Vector3.up * 0.5f;
            ClaudeSceneCapture.Capture(Path.Combine(OutDir, "round_s06_patient_side.png"), sideEye, Quaternion.LookRotation(sp.position + Vector3.up * 0.1f - sideEye), 60f, rig ? rig.gameObject : null);
        }
        Refresh(screen);
        Vector3 mid = Vector3.Lerp(sp.position + Vector3.up * 0.4f, screen.position, 0.5f);
        ClaudeSceneCapture.Capture(Path.Combine(OutDir, "round_s06_case_view.png"), eye, Quaternion.LookRotation(mid - eye), 95f, rig ? rig.gameObject : null);
        ClaudeSceneCapture.Capture(Path.Combine(OutDir, "round_s06_case_tablet.png"), eye, Quaternion.LookRotation(screen.position - eye), 36f, rig ? rig.gameObject : null);
        // last case → button text
        while (CaseRound.Advance()) { }
        ctrl.UpdateRoundUi(); Refresh(screen);
        ClaudeSceneCapture.Capture(Path.Combine(OutDir, "round_s06_lastcase_tablet.png"), eye, Quaternion.LookRotation(screen.position - eye), 36f, rig ? rig.gameObject : null);

        // summaries (pass / fail)
        var hiddenNow = new List<GameObject>();
        foreach (Transform t in screen) if (t != panel.transform && t.gameObject.activeSelf) hiddenNow.Add(t.gameObject);
        CaseRound.DebugFill(10, 9, i => 70 + (i * 7) % 30);
        panel.Show(); Refresh(screen);
        ClaudeSceneCapture.Capture(Path.Combine(OutDir, "round_summary_pass.png"), eye, Quaternion.LookRotation(screen.position - eye), 36f, rig ? rig.gameObject : null);
        Vector3 front = screen.position - screen.forward * 0.55f;
        ClaudeSceneCapture.Capture(Path.Combine(OutDir, "round_summary_front.png"), front, Quaternion.LookRotation(screen.forward, screen.up), 40f, rig ? rig.gameObject : null);
        CaseRound.DebugFill(10, 6, i => 40 + (i * 11) % 45);
        panel.Fill(); Refresh(screen);
        ClaudeSceneCapture.Capture(Path.Combine(OutDir, "round_summary_fail.png"), eye, Quaternion.LookRotation(screen.position - eye), 36f, rig ? rig.gameObject : null);
        log.AppendLine($"- summary pass check: {CaseRound.Evaluate().Passed} (expected False for 6/10)");

        // restore the scene state
        panel.gameObject.SetActive(false);
        foreach (var g in hiddenNow) g.SetActive(true);
        spawner.Clear();
        CaseRound.Reset();
        var hp = PatientRecordDatabase.FindByCode("HT05");
        ctrl.Show(hp, true, JarColor.Yellow);
        spawner.Clear();
        if (switcher != null && switcher.placeholder != null) switcher.placeholder.SetActive(true);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void PoseSeated(CasePatientSpawner spawner)
    {
        var go = spawner.Current;
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(SitClip);
        var an = go.GetComponent<Animator>() ?? go.GetComponentInChildren<Animator>();
        if (clip != null && an != null) SamplePose(an, clip, 0f);
        var hips = an != null ? an.GetBoneTransform(HumanBodyBones.Hips) : null;
        if (hips != null) go.transform.position += spawner.seatPoint.position - hips.position;
        var foot = an != null ? an.GetBoneTransform(HumanBodyBones.LeftFoot) : null;
        log.AppendLine($"  - posed: clip {(clip ? clip.name : "none")}, avatar {(an && an.avatar ? an.avatar.name + (an.avatar.isHuman ? " (human)" : "") : "none")}, hips {hips?.position}, foot {foot?.position}, seat {spawner.seatPoint.position}");
    }

    static List<Transform> ChairPartsAt(Transform spotT)
    {
        Vector3 spot = spotT.position;
        var res = new List<Transform>();
        foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
        {
            var b = r.bounds;
            if (b.size.y > 1.3f || b.size.x > 1.2f || b.size.z > 1.2f) continue;
            if (b.min.y > spot.y + 0.5f) continue;
            if (spot.x < b.min.x - 0.05f || spot.x > b.max.x + 0.05f || spot.z < b.min.z - 0.05f || spot.z > b.max.z + 0.05f) continue;
            if (r.transform.IsChildOf(spotT) || r.GetComponentInParent<Canvas>() != null || r.GetComponentInParent<Animator>() != null) continue;
            res.Add(r.transform);
        }
        return res;
    }

    static RoundSummaryPanel BuildSummary(Transform screen, ResultCaseController ctrl)
    {
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        var sRound = AssetDatabase.LoadAssetAtPath<Sprite>(RoundSprite);
        var sRing = AssetDatabase.LoadAssetAtPath<Sprite>(RingSprite);
        var size = ((RectTransform)screen).sizeDelta;   // 2000 x 1470
        float CW = size.x, CH = size.y;
        Color Ink = Hex("1F2733"), Sub = Hex("6B7685"), Blue = Hex("2F7DE1");

        var root = Rect(screen, "RoundSummary", 0, 0, CW, CH);
        var panel = root.gameObject.AddComponent<RoundSummaryPanel>();
        var bg = Img(root, "Background", 0, 0, CW, CH, Hex("EEF2F7"), sRound); bg.raycastTarget = true;

        panel.txtTitle = Txt(root, "Title", 40, 50, 1200, 90, "<b>สรุปผลรวม 10 เคส</b>", 56, Ink, TextAlignmentOptions.Left, font);
        panel.imgVerdict = Img(root, "Verdict", 1500, 52, 460, 86, Hex("28A862"), sRound);
        panel.txtVerdict = Txt(panel.imgVerdict.transform, "VerdictText", 0, 0, 460, 86, "ผ่านเกณฑ์", 44, Color.white, TextAlignmentOptions.Center, font);
        panel.txtVerdict.fontStyle = FontStyles.Bold;
        Img(root, "Accent", 40, 150, CW - 80, 8, Blue, sRound);

        // table
        const float top = 176, tableW = 1300;
        var card = Img(root, "Card_Table", 30, top, tableW, 1120, Color.white, sRound).transform;
        panel.txtHeader = Txt(card, "Header", 30, 18, tableW - 60, 60, "", 28, Sub, TextAlignmentOptions.Left, font);
        panel.txtHeader.fontStyle = FontStyles.Bold;
        panel.rows = new TextMeshProUGUI[10]; panel.rowBg = new Image[10];
        const float rowH = 100f;
        for (int i = 0; i < 10; i++)
        {
            float y = 88 + i * rowH;
            panel.rowBg[i] = Img(card, "RowBg_" + (i + 1), 16, y, tableW - 32, rowH - 8, i % 2 == 0 ? Hex("F4F7FB") : Color.white, sRound);
            var t = Txt(card, "Row_" + (i + 1), 30, y, tableW - 60, rowH - 8, "", 30, Ink, TextAlignmentOptions.Left, font);
            t.enableAutoSizing = true; t.fontSizeMax = 30; t.fontSizeMin = 20; t.enableWordWrapping = false; t.overflowMode = TextOverflowModes.Ellipsis;
            panel.rows[i] = t;
        }

        // right column
        var side = Img(root, "Card_Stats", 1350, top, 620, 1120, Color.white, sRound).transform;
        Txt(side, "RingTitle", 200, 22, 400, 50, "คะแนนเฉลี่ยรวม", 30, Sub, TextAlignmentOptions.Left, font).fontStyle = FontStyles.Bold;
        Img(side, "RingBg", 24, 20, 160, 160, Hex("E6EAF0"), sRing).type = Image.Type.Simple;
        panel.imgRing = Img(side, "Ring", 24, 20, 160, 160, Hex("28A862"), sRing);
        panel.imgRing.type = Image.Type.Filled; panel.imgRing.fillMethod = Image.FillMethod.Radial360; panel.imgRing.fillOrigin = (int)Image.Origin360.Top; panel.imgRing.fillClockwise = true;
        panel.txtRing = Txt(side, "RingText", 24, 66, 160, 70, "85%", 46, Ink, TextAlignmentOptions.Center, font);
        panel.txtRing.fontStyle = FontStyles.Bold;
        panel.txtStats = Txt(side, "Stats", 200, 70, 400, 130, "", 22, Ink, TextAlignmentOptions.TopLeft, font);
        panel.txtStats.enableAutoSizing = true; panel.txtStats.fontSizeMax = 22; panel.txtStats.fontSizeMin = 14; panel.txtStats.lineSpacing = 4f;
        var crit = Img(side, "CriteriaBox", 20, 200, 580, 200, Hex("EEF4FF"), sRound).transform;
        panel.txtCriteria = Txt(crit, "Criteria", 20, 14, 540, 176, "", 25, Ink, TextAlignmentOptions.TopLeft, font);
        panel.txtCriteria.enableAutoSizing = true; panel.txtCriteria.fontSizeMax = 25; panel.txtCriteria.fontSizeMin = 16;
        var ana = Img(side, "AnalysisBox", 20, 418, 580, 684, Hex("FFF8EC"), sRound).transform;
        Txt(ana, "AnalysisTitle", 20, 12, 540, 46, "วิเคราะห์ผลการเล่น", 28, Ink, TextAlignmentOptions.Left, font).fontStyle = FontStyles.Bold;
        panel.txtFeedback = Txt(ana, "Analysis", 20, 64, 540, 606, "", 26, Ink, TextAlignmentOptions.TopLeft, font);
        panel.txtFeedback.enableAutoSizing = true; panel.txtFeedback.fontSizeMax = 26; panel.txtFeedback.fontSizeMin = 16; panel.txtFeedback.lineSpacing = 8f;

        // restart button = copy of the existing "next patient" button (keeps the laser / finger press set-up)
        if (ctrl.btnNext != null)
        {
            var copy = Object.Instantiate(ctrl.btnNext.gameObject, root);
            copy.name = "Btn_Restart";
            var crt = (RectTransform)copy.transform; var ort = (RectTransform)ctrl.btnNext.transform;
            crt.anchorMin = ort.anchorMin; crt.anchorMax = ort.anchorMax; crt.pivot = ort.pivot; crt.anchoredPosition = ort.anchoredPosition; crt.sizeDelta = ort.sizeDelta;
            var b = copy.GetComponent<Button>(); b.onClick = new Button.ButtonClickedEvent();
            var lbl = copy.GetComponentInChildren<TextMeshProUGUI>(true); if (lbl) lbl.text = "<b>เริ่มรอบใหม่ (สุ่ม 10 เคส)</b>";
            panel.btnRestart = b;
            panel.txtDataInfo = Txt(root, "DataInfo", 36, 1306, 1270, 150, "", 21, Sub, TextAlignmentOptions.TopLeft, font);
            panel.txtDataInfo.enableAutoSizing = true; panel.txtDataInfo.fontSizeMax = 21; panel.txtDataInfo.fontSizeMin = 13;
        }
        panel.clickSound = ctrl.clickSound;
        root.SetAsLastSibling();
        return panel;
    }

    // ---------- UI helpers (top-left based px)
    static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
    {
        var g = new GameObject(name, typeof(RectTransform)); g.layer = LayerMask.NameToLayer("UI");
        g.transform.SetParent(parent, false);
        var rt = (RectTransform)g.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y); rt.sizeDelta = new Vector2(w, h);
        rt.localScale = Vector3.one; rt.localRotation = Quaternion.identity;
        return rt;
    }

    static Image Img(Transform parent, string name, float x, float y, float w, float h, Color col, Sprite sp)
    {
        var img = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
        img.sprite = sp; img.color = col; img.raycastTarget = false;
        if (sp != null) img.type = Image.Type.Sliced;
        return img;
    }

    static TextMeshProUGUI Txt(Transform parent, string name, float x, float y, float w, float h, string text, float sizePx, Color col, TextAlignmentOptions align, TMP_FontAsset font)
    {
        var t = Rect(parent, name, x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font; t.text = text; t.fontSize = sizePx; t.color = col; t.alignment = align; t.raycastTarget = false;
        t.enableWordWrapping = true; t.richText = true; t.lineSpacing = 6f; t.overflowMode = TextOverflowModes.Overflow;
        t.gameObject.AddComponent<ThaiTextNurse>();
        return t;
    }

    static void Refresh(Transform screen)
    {
        Canvas.ForceUpdateCanvases();
        foreach (var t in screen.GetComponentsInChildren<TMP_Text>(false)) t.ForceMeshUpdate();
    }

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

    static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }
}
