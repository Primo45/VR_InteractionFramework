// Builds Scene_06_Result as the "result review" in the exam room:
//  - same room / player spot as Scene_03 (behind the doctor's desk, locked), 4th wall closed
//  - LEFT: the current case's patient (PatientAvatar) sitting on the patient chair, facing the player
//  - RIGHT: a large floating tablet (real 3D body, glass, camera, buttons, drop shadow) whose screen is a
//           world-space UI "สรุปผลการประเมิน", filled at runtime by ResultCaseController
//  - previews for P02 / HT05 / DL01 in SceneCaptures/
// Menu: Tools > Claude > Result Scene 06: Build (patient + tablet)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BNG;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using PhEngine.ThaiTextCare;
using JarColor = PingPongJarTrigger.JarColor;

public static class ClaudeResultSceneBuilder
{
    const string ScenePath = "Assets/_Scenes/Scene_06_Result.unity";
    const string Dir = "Assets/ResultTablet";
    const string FontPath = "Packages/com.phengine.thaitextcare/Examples/Fonts/Mitr-Regular SDF.asset";
    const float CW = 2000f, CH = 1470f;              // tablet canvas (px)
    const float TW = 0.47f, TH = 0.355f, TD = 0.012f; // tablet body (m)
    const float Bezel = 0.018f;

    static TMP_FontAsset font;
    static Sprite sRound, sCircle, sBall, sBallHi, sRing;
    static readonly Color Ink = Hex("1F2733"), Sub = Hex("6B7685"), CardBg = Color.white, ScreenBg = Hex("EEF2F7"), Blue = Hex("2F7DE1");

    [MenuItem("Tools/Claude/Result Scene 06: Build (patient + tablet)")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!AssetDatabase.IsValidFolder("Assets/_Scenes/_Backups")) AssetDatabase.CreateFolder("Assets/_Scenes", "_Backups");
        AssetDatabase.CopyAsset(ScenePath, "Assets/_Scenes/_Backups/Scene_06_Result_beforeTablet_" + System.DateTime.Now.ToString("yyyyMMdd_HHmm") + ".unity");
        MakeAssets();

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        GameObject R(string rn) => scene.GetRootGameObjects().FirstOrDefault(g => g.name == rn);
        foreach (var rootName in new[] { "ResultTablet", "ResultPatient", "ResultController" }) { var old = R(rootName); if (old) Object.DestroyImmediate(old); }

        var room = R("exam_room");
        var rig = R("XR Rig Advanced");
        if (!room || !rig) { Debug.LogError("[ResultScene] exam_room or XR Rig not found in Scene 06"); return; }

        // ---------- room: 4th wall + floor collider
        var floorR = room.transform.Find("Floor").GetComponent<Renderer>().bounds;
        var wallBack = room.transform.Find("Wall_Back");
        if (wallBack && !room.transform.Find("Wall_Front"))
        {
            var wb = wallBack.GetComponent<Renderer>().bounds;
            var front = Object.Instantiate(wallBack.gameObject, room.transform); front.name = "Wall_Front";
            Vector3 p = wallBack.position;
            if (wb.size.z < wb.size.x) p.z = 2f * floorR.center.z - p.z; else p.x = 2f * floorR.center.x - p.x;
            front.transform.SetPositionAndRotation(p, wallBack.rotation);
        }
        var floorCol = R("ExamRoom_FloorCollider");
        if (!floorCol)
        {
            floorCol = new GameObject("ExamRoom_FloorCollider");
            var bc = floorCol.AddComponent<BoxCollider>();
            floorCol.transform.position = new Vector3(floorR.center.x, floorR.max.y - 0.05f, floorR.center.z);
            bc.size = new Vector3(floorR.size.x, 0.1f, floorR.size.z);
        }
        float floorY = floorCol.GetComponent<Collider>().bounds.max.y;

        // ---------- player: behind the desk facing the patient side (as Scene 03), locked
        var screenB = room.transform.Find("Monitor_Screen").GetComponent<Renderer>().bounds;
        var deskB = room.transform.Find("Desk_Top").GetComponent<Renderer>().bounds;
        var chairB = room.transform.Find("DocChair_Seat").GetComponent<Renderer>().bounds;
        bool thinZ = screenB.size.z <= screenB.size.x;
        Vector3 n = thinZ ? Vector3.forward : Vector3.right;
        if (Vector3.Dot(n, chairB.center - screenB.center) < 0) n = -n;          // toward the doctor
        float deskEdge = Vector3.Dot(deskB.center - screenB.center, n) + Vector3.Dot(deskB.extents, new Vector3(Mathf.Abs(n.x), Mathf.Abs(n.y), Mathf.Abs(n.z)));
        Vector3 stand = screenB.center + n * (deskEdge + 0.35f); stand.y = floorY;
        Vector3 fwd = -n, right = Vector3.Cross(Vector3.up, fwd);
        rig.transform.rotation = Quaternion.LookRotation(fwd, Vector3.up);
        var pc = rig.transform.Find("PlayerController");
        Vector3 off = pc ? pc.position - rig.transform.position : Vector3.zero; off.y = 0;
        rig.transform.position = stand - off;
        if (pc)
            foreach (var mb in pc.GetComponents<MonoBehaviour>())
                if (new[] { "SmoothLocomotion", "PlayerTeleport", "PlayerRotation", "LocomotionManager" }.Contains(mb.GetType().Name)) { mb.enabled = false; EditorUtility.SetDirty(mb); }
        Vector3 eye = stand + Vector3.up * 1.6f;

        // old floating result canvas is replaced by the tablet
        var oldCanvas = R("Canvas"); if (oldCanvas) oldCanvas.SetActive(false);

        // ---------- patient chairs: patient chair to the LEFT of the PC so the patient is fully visible
        var groups = new List<(string key, List<Transform> parts, Bounds seat)>();
        foreach (var k in new[] { "1", "2" })
        {
            var list = room.GetComponentsInChildren<Transform>(true).Where(t => t != room.transform &&
                (t.name.StartsWith("Patient Chair " + k + "_") || t.name.StartsWith("PatientChair" + k + "_"))).ToList();
            var seat = room.transform.Find("Patient Chair " + k + "_Seat");
            if (list.Count > 0 && seat) groups.Add((k, list, seat.GetComponent<Renderer>().bounds));
        }
        Vector3 Local(Vector3 w) { var d = w - stand; return new Vector3(Vector3.Dot(d, right), d.y, Vector3.Dot(d, fwd)); }
        groups = groups.OrderByDescending(g => Local(g.seat.center).x).ToList();    // right-most first
        Bounds patientSeat = default;
        if (groups.Count > 0)
        {
            float spacing = groups.Count > 1 ? Mathf.Abs(Local(groups[0].seat.center).x - Local(groups[1].seat.center).x) : 0.6f;
            for (int i = 0; i < groups.Count; i++)
            {
                var g = groups[i];
                Vector3 lc = Local(g.seat.center);
                float targetX = -1.0f - i * Mathf.Max(0.6f, spacing);
                Vector3 delta = right * (targetX - lc.x) + fwd * (1.45f - lc.z);
                foreach (var t in g.parts) { Undo.RecordObject(t, "move chair"); t.position += delta; }
                if (i == 0) { patientSeat = g.seat; patientSeat.center += delta; }
            }
        }
        else patientSeat = new Bounds(stand + fwd * 1.45f - right * 1.0f + Vector3.up * 0.45f, new Vector3(0.5f, 0.05f, 0.5f));

        // ---------- patient avatar
        var patientGo = new GameObject("ResultPatient");
        Vector3 pp = new Vector3(patientSeat.center.x, floorY, patientSeat.center.z);
        Vector3 toPlayer = stand - pp; toPlayer.y = 0;
        patientGo.transform.SetPositionAndRotation(pp, Quaternion.LookRotation(toPlayer.normalized, Vector3.up));
        var avatar = patientGo.AddComponent<PatientAvatar>();
        avatar.baseMaterial = AssetDatabase.LoadAssetAtPath<Material>(Dir + "/Materials/Patient_Base.mat");
        avatar.seatHeight = patientSeat.max.y - floorY;

        // ---------- tablet (diegetic): floating to the player's right, facing the eyes
        var tablet = new GameObject("ResultTablet");
        Vector3 tpos = stand + fwd * 0.56f + right * 0.36f + Vector3.up * 1.40f;
        tablet.transform.SetPositionAndRotation(tpos, Quaternion.LookRotation(tpos - eye, Vector3.up));
        tablet.AddComponent<TabletFloat>();
        BuildTabletBody(tablet.transform);
        var ctrlGo = new GameObject("ResultController");
        var ctrl = ctrlGo.AddComponent<ResultCaseController>();
        ctrl.avatar = avatar;
        var snd = R("SoundManager"); if (snd) ctrl.clickSound = snd.GetComponent<AudioSource>();
        BuildTabletScreen(tablet.transform, ctrl);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // ---------- previews (patient looks at the camera)
        var look = new GameObject("__look").transform; look.position = eye; avatar.lookTarget = look;
        string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        var cases = new (string code, bool has, JarColor ch)[] { ("P02", true, JarColor.DarkGreen), ("HT05", true, JarColor.Yellow), ("DL01", true, JarColor.White) };
        foreach (var c in cases)
        {
            var p = PatientRecordDatabase.FindByCode(c.code);
            ctrl.Show(p, c.has, c.ch);
            Canvas.ForceUpdateCanvases();
            foreach (var t in tablet.GetComponentsInChildren<TMP_Text>(true)) t.ForceMeshUpdate();
            Vector3 mid = Vector3.Lerp(patientGo.transform.position + Vector3.up * 1.0f, tpos, 0.5f);
            ClaudeSceneCapture.Capture(Path.Combine(outDir, $"Result_{c.code}_view.png"), eye, Quaternion.LookRotation(mid - eye), 95f, rig);
            Vector3 headPt = patientGo.transform.position + Vector3.up * (avatar.seatHeight + 0.55f);
            ClaudeSceneCapture.Capture(Path.Combine(outDir, $"Result_{c.code}_patient.png"), eye, Quaternion.LookRotation(headPt + Vector3.down * 0.15f - eye), 30f, rig);
            ClaudeSceneCapture.Capture(Path.Combine(outDir, $"Result_{c.code}_tablet.png"), eye, Quaternion.LookRotation(tpos - eye), 36f, rig);
        }
        avatar.lookTarget = null; Object.DestroyImmediate(look.gameObject);
        ctrl.Show(PatientRecordDatabase.FindByCode("HT05"), true, JarColor.Yellow); // scene default (runtime replaces it)
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"[ResultScene] built. player {stand}, patient {pp}, tablet {tpos}");
    }

    // ======================================================================= tablet body
    static void BuildTabletBody(Transform root)
    {
        var mBody = Mat("Tablet_Body", Hex("3A3D42"), 0.75f, 0.62f);
        var mGlass = Mat("Tablet_Glass", Hex("060708"), 0f, 0.92f);
        var mCam = Mat("Tablet_Camera", Hex("15181C"), 0.2f, 0.95f);
        var body = Node(root, "Body", RoundedSlab("Tablet_BodyMesh", TW, TH, TD, 0.028f), mBody, Vector3.zero);
        var glass = Node(root, "Glass", RoundedSlab("Tablet_GlassMesh", TW - 0.003f, TH - 0.003f, 0.0012f, 0.026f), mGlass, new Vector3(0, 0, -TD * 0.5f - 0.0004f));
        var cam = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Object.DestroyImmediate(cam.GetComponent<Collider>());
        cam.name = "FrontCamera"; cam.transform.SetParent(root, false);
        cam.transform.localPosition = new Vector3(0, TH * 0.5f - Bezel * 0.5f, -TD * 0.5f - 0.0012f);
        cam.transform.localRotation = Quaternion.Euler(90, 0, 0); cam.transform.localScale = new Vector3(0.0045f, 0.0004f, 0.0045f);
        cam.GetComponent<Renderer>().sharedMaterial = mCam;
        void Btn(string name, Vector3 p, Vector3 s)
        {
            var b = GameObject.CreatePrimitive(PrimitiveType.Cube); Object.DestroyImmediate(b.GetComponent<Collider>());
            b.name = name; b.transform.SetParent(root, false); b.transform.localPosition = p; b.transform.localScale = s;
            b.GetComponent<Renderer>().sharedMaterial = mBody;
        }
        Btn("PowerButton", new Vector3(TW * 0.36f, TH * 0.5f + 0.0012f, 0), new Vector3(0.032f, 0.003f, 0.005f));
        Btn("VolumeUp", new Vector3(TW * 0.5f + 0.0012f, TH * 0.30f, 0), new Vector3(0.003f, 0.026f, 0.005f));
        Btn("VolumeDown", new Vector3(TW * 0.5f + 0.0012f, TH * 0.20f, 0), new Vector3(0.003f, 0.026f, 0.005f));
        // soft drop shadow behind the device
        var sh = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.DestroyImmediate(sh.GetComponent<Collider>());
        sh.name = "DropShadow"; sh.transform.SetParent(root, false);
        sh.transform.localPosition = new Vector3(0.006f, -0.012f, 0.035f); sh.transform.localScale = new Vector3(TW * 1.22f, TH * 1.28f, 1);
        var shr = sh.GetComponent<Renderer>(); shr.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Dir + "/Materials/Tablet_Shadow.mat");
        shr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; shr.receiveShadows = false;
        body.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
    }

    static GameObject Node(Transform parent, string name, Mesh mesh, Material mat, Vector3 lp)
    {
        var g = new GameObject(name); g.transform.SetParent(parent, false); g.transform.localPosition = lp;
        g.AddComponent<MeshFilter>().sharedMesh = mesh; g.AddComponent<MeshRenderer>().sharedMaterial = mat;
        return g;
    }

    // rounded-rectangle slab, front face toward -Z (the viewer), saved as an asset
    static Mesh RoundedSlab(string assetName, float w, float h, float d, float r, int seg = 10)
    {
        var outline = new List<Vector2>();
        Vector2[] centers = { new Vector2(w / 2 - r, h / 2 - r), new Vector2(-w / 2 + r, h / 2 - r), new Vector2(-w / 2 + r, -h / 2 + r), new Vector2(w / 2 - r, -h / 2 + r) };
        for (int c = 0; c < 4; c++)
            for (int i = 0; i <= seg; i++)
            {
                float a = (c * 90f + 90f * i / seg) * Mathf.Deg2Rad;
                outline.Add(centers[c] + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r);
            }
        var v = new List<Vector3>(); var nrm = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
        void Face(float z, Vector3 normal)
        {
            int c0 = v.Count; v.Add(new Vector3(0, 0, z)); nrm.Add(normal); uv.Add(new Vector2(0.5f, 0.5f));
            foreach (var p in outline) { v.Add(new Vector3(p.x, p.y, z)); nrm.Add(normal); uv.Add(new Vector2(p.x / w + 0.5f, p.y / h + 0.5f)); }
            for (int i = 0; i < outline.Count; i++) Tri(c0, c0 + 1 + i, c0 + 1 + (i + 1) % outline.Count, normal);
        }
        void Tri(int a, int b, int c, Vector3 want)
        {
            Vector3 cr = Vector3.Cross(v[b] - v[a], v[c] - v[a]);
            if (Vector3.Dot(cr, want) >= 0) { tri.Add(a); tri.Add(b); tri.Add(c); } else { tri.Add(a); tri.Add(c); tri.Add(b); }
        }
        Face(-d / 2, Vector3.back);
        Face(d / 2, Vector3.forward);
        int s0 = v.Count;
        for (int i = 0; i < outline.Count; i++)
        {
            var p = outline[i]; Vector3 on;
            Vector2 prev = outline[(i - 1 + outline.Count) % outline.Count], next = outline[(i + 1) % outline.Count];
            Vector2 tng = (next - prev).normalized; on = new Vector3(tng.y, -tng.x, 0);
            if (Vector2.Dot(new Vector2(on.x, on.y), p) < 0) on = -on;
            v.Add(new Vector3(p.x, p.y, -d / 2)); nrm.Add(on); uv.Add(new Vector2(i / (float)outline.Count, 0));
            v.Add(new Vector3(p.x, p.y, d / 2)); nrm.Add(on); uv.Add(new Vector2(i / (float)outline.Count, 1));
        }
        for (int i = 0; i < outline.Count; i++)
        {
            int a = s0 + i * 2, b = s0 + ((i + 1) % outline.Count) * 2;
            Vector3 on = nrm[a];
            Tri(a, b, a + 1, on); Tri(b, b + 1, a + 1, on);
        }
        var mesh = new Mesh { name = assetName };
        mesh.SetVertices(v); mesh.SetNormals(nrm); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.RecalculateBounds(); mesh.RecalculateTangents();
        string path = Dir + "/Meshes/" + assetName + ".asset";
        var old = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (old) { EditorUtility.CopySerialized(mesh, old); return old; }
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    // ======================================================================= tablet screen UI
    static void BuildTabletScreen(Transform root, ResultCaseController ctrl)
    {
        var cgo = new GameObject("Screen", typeof(RectTransform));
        cgo.layer = LayerMask.NameToLayer("UI");
        cgo.transform.SetParent(root, false);
        var canvas = cgo.AddComponent<Canvas>(); canvas.renderMode = RenderMode.WorldSpace;
        var cs = cgo.AddComponent<CanvasScaler>(); cs.dynamicPixelsPerUnit = 2;
        cgo.AddComponent<GraphicRaycaster>();
        cgo.AddComponent<VRCanvas>();
        var crt = (RectTransform)cgo.transform;
        crt.sizeDelta = new Vector2(CW, CH);
        float sw = TW - Bezel * 2f;
        crt.localScale = Vector3.one * (sw / CW);
        crt.localPosition = new Vector3(0, 0, -TD * 0.5f - 0.0018f);
        crt.localRotation = Quaternion.identity;
        Transform c = cgo.transform;

        var bg = Img(c, "Background", 0, 0, CW, CH, ScreenBg, sRound, true); bg.raycastTarget = true;

        // status bar
        ctrl.txtClock = Txt(c, "Clock", 36, 10, 200, 44, "14:07", 30, Ink, TextAlignmentOptions.Left, true);
        Txt(c, "AppName", 600, 10, 800, 44, "แฟ้มผลประเมินผู้ป่วย", 26, Sub, TextAlignmentOptions.Center, false);
        Txt(c, "Battery%", 1790, 10, 100, 44, "100%", 26, Ink, TextAlignmentOptions.Right, false);
        Img(c, "BatteryBody", 1900, 20, 56, 26, Hex("1F2733"), sRound, true);
        Img(c, "BatteryFill", 1904, 24, 48, 18, Hex("34C759"), sRound, true);

        // header
        Txt(c, "Title", 40, 62, 900, 80, "<b>สรุปผลการประเมิน</b>", 54, Ink, TextAlignmentOptions.Left, false);
        ctrl.txtCode = Pill(c, "CodeChip", 1680, 70, 280, 66, Blue, "HT05", 34);
        ctrl.imgHeaderAccent = Img(c, "HeaderAccent", 40, 150, CW - 80, 8, Hex("FF8C1A"), sRound, true);

        const float top = 176, colH = 1120;
        // ---- LEFT column: patient, values, analysis
        var cardP = Card(c, "Card_Patient", 30, top, 600, 210, "ผู้ป่วย");
        ctrl.txtName = Txt(cardP, "Name", 28, 62, 544, 70, "นายนรินทร์ ตั้งมั่น", 44, Ink, TextAlignmentOptions.Left, true, 28);
        ctrl.txtInfo = Txt(cardP, "Info", 28, 136, 544, 50, "เพศชาย · อายุ 55 ปี", 30, Sub, TextAlignmentOptions.Left, false);
        var cardV = Card(c, "Card_Values", 30, top + 228, 600, 380, "ค่าที่ตรวจ");
        ctrl.txtValues = Txt(cardV, "Values", 28, 62, 544, 300, "", 29, Ink, TextAlignmentOptions.TopLeft, false, 20);
        var cardA = Card(c, "Card_Analysis", 30, top + 626, 600, colH - 626, "ผลการวิเคราะห์");
        ctrl.txtAnalysis = Txt(cardA, "Analysis", 28, 62, 544, colH - 626 - 80, "", 30, Ink, TextAlignmentOptions.TopLeft, false, 18);

        // ---- CENTER column: big ball + reason, then what to improve
        var cardB = Card(c, "Card_Color", 650, top, 700, 560, "สีปิงปองที่สรุปผล");
        var bsh = Img(cardB, "BallShadow", 60, 292, 190, 30, new Color(0, 0, 0, 0.18f), sCircle, false); bsh.preserveAspect = false;
        ctrl.imgBallBig = Img(cardB, "BallBig", 40, 70, 230, 230, Hex("FF8C1A"), sBall, false);
        Img(cardB, "BallHighlight", 40, 70, 230, 230, new Color(1, 1, 1, 0.95f), sBallHi, false);
        ctrl.txtBallName = Txt(cardB, "ColorName", 295, 78, 380, 90, "", 66, Ink, TextAlignmentOptions.Left, true, 36);
        ctrl.txtBallGroup = Txt(cardB, "ColorGroup", 295, 172, 380, 110, "", 34, Ink, TextAlignmentOptions.TopLeft, true, 22);
        ctrl.txtBallReason = Txt(cardB, "ColorReason", 40, 336, 625, 205, "", 28, Ink, TextAlignmentOptions.TopLeft, false, 18);
        ctrl.imgImprovePanel = Img(c, "Card_Improve", 650, top + 578, 700, colH - 578, Hex("FFF2E0"), sRound, true);
        ctrl.txtImproveTitle = Txt(ctrl.imgImprovePanel.transform, "ImproveTitle", 32, 24, 636, 56, "ควรปรับปรุง", 36, Ink, TextAlignmentOptions.Left, true, 24);
        ctrl.txtImprove = Txt(ctrl.imgImprovePanel.transform, "Improve", 32, 90, 636, colH - 578 - 110, "", 28, Ink, TextAlignmentOptions.TopLeft, false, 16);

        // ---- RIGHT column: your answer + score, 3อ. 3ลด
        var cardY = Card(c, "Card_Answer", 1370, top, 600, 300, "การประเมินของคุณ");
        ctrl.imgBallChosen = Img(cardY, "BallChosen", 30, 80, 120, 120, Hex("FFD21A"), sBall, false);
        Img(cardY, "BallChosenHi", 30, 80, 120, 120, new Color(1, 1, 1, 0.95f), sBallHi, false);
        ctrl.txtChosen = Txt(cardY, "Chosen", 170, 78, 230, 120, "", 28, Ink, TextAlignmentOptions.Left, false, 18);
        var verdictImg = Img(cardY, "Verdict", 30, 222, 370, 56, Hex("E35B38"), sRound, true);
        ctrl.imgVerdict = verdictImg;
        ctrl.txtVerdict = Txt(verdictImg.transform, "VerdictText", 0, 0, 370, 56, "ยังไม่ถูกต้อง", 30, Color.white, TextAlignmentOptions.Center, true);
        Img(cardY, "ScoreRingBg", 420, 80, 160, 160, Hex("E6EAF0"), sRing, false);
        var ring = Img(cardY, "ScoreRing", 420, 80, 160, 160, Hex("F5A524"), sRing, false);
        ring.type = Image.Type.Filled; ring.fillMethod = Image.FillMethod.Radial360; ring.fillOrigin = (int)Image.Origin360.Top; ring.fillClockwise = true; ring.fillAmount = 0.75f;
        ctrl.imgScoreRing = ring;
        ctrl.txtScore = Txt(cardY, "Score", 420, 120, 160, 80, "75%", 50, Ink, TextAlignmentOptions.Center, true);
        Txt(cardY, "ScoreLabel", 420, 244, 160, 40, "คะแนน", 24, Sub, TextAlignmentOptions.Center, false);
        var cardR = Card(c, "Card_Advice", 1370, top + 318, 600, colH - 318, "คำแนะนำ 3อ. 3ลด");
        ctrl.txtAdvice = Txt(cardR, "Advice", 28, 62, 544, 450, "", 27, Ink, TextAlignmentOptions.TopLeft, false, 16);
        ctrl.txtExtra = Txt(cardR, "Extra", 28, 520, 544, colH - 318 - 540, "", 25, Hex("A3471B"), TextAlignmentOptions.TopLeft, false, 15);

        // ---- bottom bar: next patient
        Txt(c, "Hint", 40, 1330, 1000, 90, "ชี้เลเซอร์ที่ปุ่มแล้วกดไก หรือแตะปุ่มด้วยนิ้ว", 26, Sub, TextAlignmentOptions.Left, false);
        var btnImg = Img(c, "Btn_NextPatient", 1370, 1316, 600, 120, Blue, sRound, true);
        btnImg.raycastTarget = true;
        var btn = btnImg.gameObject.AddComponent<UnityEngine.UI.Button>();
        btn.navigation = new Navigation { mode = Navigation.Mode.None };
        var cb = btn.colors; cb.normalColor = Color.white; cb.highlightedColor = new Color(0.85f, 0.92f, 1f); cb.pressedColor = new Color(0.65f, 0.78f, 0.95f); btn.colors = cb;
        Txt(btnImg.transform, "Label", 0, 0, 600, 120, "<b>ผู้ป่วยรายถัดไป  →</b>", 40, Color.white, TextAlignmentOptions.Center, false);
        var poke = new GameObject("PokeCollider", typeof(RectTransform)); poke.layer = cgo.layer;
        poke.transform.SetParent(btnImg.transform, false);
        var prt = (RectTransform)poke.transform; prt.anchorMin = prt.anchorMax = new Vector2(0.5f, 0.5f); prt.sizeDelta = new Vector2(600, 120);
        var pbc = poke.AddComponent<BoxCollider>(); pbc.isTrigger = true; pbc.size = new Vector3(600, 120, 60); pbc.center = new Vector3(0, 0, -30);
        var ubc = poke.AddComponent<UIButtonCollider>(); ubc.CanBeHeldDown = false; ubc.PressedInZValue = 20f;
        ctrl.btnNext = btn;
    }

    // ---------- UI helpers (positions are top-left based, in px of the parent)
    static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
    {
        var g = new GameObject(name, typeof(RectTransform)); g.layer = LayerMask.NameToLayer("UI");
        g.transform.SetParent(parent, false);
        var rt = (RectTransform)g.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y); rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    static Image Img(Transform parent, string name, float x, float y, float w, float h, Color col, Sprite sp, bool sliced)
    {
        var img = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
        img.sprite = sp; img.color = col; img.raycastTarget = false;
        if (sp != null && sliced) { img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = 1f; }
        else img.preserveAspect = true;
        return img;
    }

    static TextMeshProUGUI Txt(Transform parent, string name, float x, float y, float w, float h, string text, float size, Color col, TextAlignmentOptions align, bool bold, float autoMin = 0)
    {
        var t = Rect(parent, name, x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font; t.text = text; t.fontSize = size; t.color = col; t.alignment = align; t.raycastTarget = false;
        t.enableWordWrapping = true; t.richText = true; t.lineSpacing = 6f;
        if (bold) t.fontStyle = FontStyles.Bold;
        if (autoMin > 0) { t.enableAutoSizing = true; t.fontSizeMax = size; t.fontSizeMin = autoMin; }
        t.overflowMode = TextOverflowModes.Overflow;
        t.gameObject.AddComponent<ThaiTextNurse>();
        return t;
    }

    static Transform Card(Transform parent, string name, float x, float y, float w, float h, string title)
    {
        Img(parent, name + "_Shadow", x + 2, y + 6, w, h, new Color(0.10f, 0.16f, 0.26f, 0.07f), sRound, true);
        var card = Img(parent, name, x, y, w, h, CardBg, sRound, true).transform;
        Txt(card, "Title", 28, 16, w - 56, 44, title, 28, Sub, TextAlignmentOptions.Left, true);
        return card;
    }

    static TextMeshProUGUI Pill(Transform parent, string name, float x, float y, float w, float h, Color col, string text, float size)
    {
        var img = Img(parent, name, x, y, w, h, col, sRound, true);
        return Txt(img.transform, "Text", 0, 0, w, h, text, size, Color.white, TextAlignmentOptions.Center, true);
    }

    // ======================================================================= generated assets
    static void MakeAssets()
    {
        foreach (var f in new[] { "", "/Textures", "/Materials", "/Meshes" })
        {
            string p = Dir + f;
            if (!AssetDatabase.IsValidFolder(p)) AssetDatabase.CreateFolder(Path.GetDirectoryName(p).Replace('\\', '/'), Path.GetFileName(p));
        }
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        sRound = SpriteTex("UI_RoundRect", 96, (x, y, s) => new Color(1, 1, 1, RoundRectAlpha(x, y, s, 30f)), new Vector4(34, 34, 34, 34), true);
        sCircle = SpriteTex("UI_Circle", 256, (x, y, s) => { float d = Vector2.Distance(new Vector2(x, y), Vector2.one * (s / 2f)); return new Color(1, 1, 1, Mathf.Clamp01(s / 2f - 1 - d)); }, Vector4.zero, false);
        sRing = SpriteTex("UI_Ring", 256, (x, y, s) => { float d = Vector2.Distance(new Vector2(x, y), Vector2.one * (s / 2f)); float a = Mathf.Clamp01(s / 2f - 1 - d) * Mathf.Clamp01(d - (s / 2f - 26)); return new Color(1, 1, 1, a); }, Vector4.zero, false);
        sBall = SpriteTex("UI_PingPongBall", 512, BallShade, Vector4.zero, false);
        sBallHi = SpriteTex("UI_PingPongBallHighlight", 512, BallHighlight, Vector4.zero, false);
        var shadowTex = SpriteTex("Tablet_ShadowSoft", 256, (x, y, s) =>
        {
            float nx = Mathf.Abs(x / (float)s - 0.5f) * 2f, ny = Mathf.Abs(y / (float)s - 0.5f) * 2f;
            float dx = Mathf.Clamp01((nx - 0.72f) / 0.28f), dy = Mathf.Clamp01((ny - 0.70f) / 0.30f);
            float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy)); return new Color(0, 0, 0, a * a * 0.55f);
        }, Vector4.zero, false).texture;
        var shMat = MatAsset("Tablet_Shadow", Shader.Find("Unlit/Transparent"));
        shMat.mainTexture = shadowTex;
        var pb = MatAsset("Patient_Base", Shader.Find("Standard")); pb.color = Color.white; pb.SetFloat("_Glossiness", 0.25f);
        AssetDatabase.SaveAssets();
    }

    static float RoundRectAlpha(int x, int y, int s, float r)
    {
        float px = x + 0.5f, py = y + 0.5f;
        float cx = Mathf.Clamp(px, r, s - r), cy = Mathf.Clamp(py, r, s - r);
        float d = Vector2.Distance(new Vector2(px, py), new Vector2(cx, cy));
        return Mathf.Clamp01(r - d + 0.5f);
    }

    static Color BallShade(int x, int y, int s)
    {
        float R = s / 2f - 2f; float nx = (x + 0.5f - s / 2f) / R, ny = (y + 0.5f - s / 2f) / R;
        float rr = nx * nx + ny * ny; if (rr > 1.02f) return new Color(1, 1, 1, 0);
        float nz = Mathf.Sqrt(Mathf.Max(0, 1 - rr));
        Vector3 n = new Vector3(nx, ny, nz), L = new Vector3(-0.45f, 0.55f, 0.70f).normalized;
        float diff = Mathf.Clamp01(Vector3.Dot(n, L));
        float v = 0.42f + 0.58f * diff;
        v *= Mathf.Lerp(1f, 0.82f, Mathf.Pow(Mathf.Clamp01(rr), 3f));                   // rim falloff
        v += 0.06f * Mathf.Clamp01(Vector3.Dot(n, new Vector3(0.5f, -0.6f, 0.4f).normalized)); // bounce light
        float a = Mathf.Clamp01((1f - Mathf.Sqrt(rr)) * R + 0.5f);
        return new Color(v, v, v, a);
    }

    static Color BallHighlight(int x, int y, int s)
    {
        float R = s / 2f - 2f; float nx = (x + 0.5f - s / 2f) / R, ny = (y + 0.5f - s / 2f) / R;
        float rr = nx * nx + ny * ny; if (rr > 1f) return new Color(1, 1, 1, 0);
        float nz = Mathf.Sqrt(1 - rr);
        Vector3 n = new Vector3(nx, ny, nz), H = (new Vector3(-0.45f, 0.55f, 0.70f).normalized + Vector3.forward).normalized;
        float spec = Mathf.Pow(Mathf.Clamp01(Vector3.Dot(n, H)), 60f) * 0.95f;
        float soft = Mathf.Pow(Mathf.Clamp01(Vector3.Dot(n, H)), 8f) * 0.18f;
        float edge = Mathf.Clamp01((1f - Mathf.Sqrt(rr)) * R);
        return new Color(1, 1, 1, Mathf.Clamp01(spec + soft) * edge);
    }

    static Sprite SpriteTex(string name, int size, System.Func<int, int, int, Color> f, Vector4 border, bool rr)
    {
        string path = Dir + "/Textures/" + name + ".png";
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var px = new Color[size * size];
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                px[y * size + x] = rr ? new Color(1, 1, 1, RoundRectAlpha(x, y, size, 30f)) : f(x, y, size);
        tex.SetPixels(px); tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
        ti.alphaIsTransparency = true; ti.mipmapEnabled = true; ti.wrapMode = TextureWrapMode.Clamp;
        ti.spriteBorder = border; ti.spritePixelsPerUnit = 100;
        ti.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static Material MatAsset(string name, Shader sh)
    {
        string path = Dir + "/Materials/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, path); }
        else m.shader = sh;
        EditorUtility.SetDirty(m);
        return m;
    }

    static Material Mat(string name, Color c, float metallic, float smooth)
    {
        var m = MatAsset(name, Shader.Find("Standard"));
        m.color = c; m.SetFloat("_Metallic", metallic); m.SetFloat("_Glossiness", smooth);
        return m;
    }

    static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }
}
