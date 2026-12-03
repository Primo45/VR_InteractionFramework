// Scene 04 history taking: patient folder (name/age/sex + 6 topics), patient speech bubble,
// "ready" banner, arrows on the instruments; NextPanel only after all 6 topics are saved.
// Menu: Tools > Claude Look > History: build Scene 04 (+ shots)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BNG;
using PhEngine.ThaiTextCare;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

public static class ClaudeHistoryBuilder
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    const string UiDir = "Assets/_Scenes/Scene05_Look/AnswerFlowUI";
    const string MyDir = "Assets/_Scenes/Scene_04_PhysicalExam/HistoryUI";
    const string FontPath = "Packages/com.phengine.thaitextcare/Examples/Fonts/Mitr-Regular SDF.asset";
    const float S = 0.0009f;           // m per canvas px
    const float W = 1500, H = 1010;

    static TMP_FontAsset font;
    static Sprite sRound, sHalo, sArrow, sCheck, sTodo;
    static readonly StringBuilder log = new StringBuilder();
    static string OutDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    static readonly Color Ink = Hex("1F2733"), Sub = Hex("6B7685"), Blue = Hex("2F7DE1"), Green = Hex("28A862");
    static readonly Color Paper = Hex("FBF6EA"), Card = Color.white;

    [MenuItem("Tools/Claude Look/History: build Scene 04 (+ shots)")]
    public static void Run()
    {
        log.Clear(); log.AppendLine("# History taking build\n");
        Directory.CreateDirectory(OutDir);
        var scene = EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        sRound = AssetDatabase.LoadAssetAtPath<Sprite>(UiDir + "/af_round.png");
        sHalo = AssetDatabase.LoadAssetAtPath<Sprite>(UiDir + "/af_neon_halo.png");
        sArrow = AssetDatabase.LoadAssetAtPath<Sprite>(UiDir + "/af_arrow.png");
        MakeIcons();
        log.AppendLine($"- sprites: round {(bool)sRound}, halo {(bool)sHalo}, arrow {(bool)sArrow}, check {(bool)sCheck}, todo {(bool)sTodo}");

        foreach (var n in new[] { "HistoryFolder", "HistoryReadyBanner", "InstrumentArrows", "PatientSpeech" })
        { var o = Find(n); if (o) Object.DestroyImmediate(o.gameObject); }

        var spawner = Object.FindFirstObjectByType<CasePatientSpawner>();
        var doctorChair = Find("Chair_Doctor");
        var rig = Find("XR Rig Advanced");
        var next = Find("NextPanel");
        if (spawner == null || spawner.seatPoint == null) { log.AppendLine("- CasePatient missing: run the round builder first"); Save(); return; }
        Vector3 seat = spawner.seatPoint.position;
        float floorY = spawner.transform.position.y;
        Vector3 viewer = doctorChair ? doctorChair.position : seat + spawner.seatPoint.forward * 1.8f;
        viewer.y = floorY + 1.55f;
        log.AppendLine($"- seat {seat}, floor {floorY:0.00}, doctor view {viewer}, rig {(rig ? rig.position.ToString() : "-")}, NextPanel {(next ? "found" : "missing")}");

        // ---------- folder: beside the patient, facing the doctor's side
        Vector3 toPatient = seat - viewer; toPatient.y = 0; toPatient.Normalize();
        Vector3 right = Vector3.Cross(Vector3.up, toPatient);
        Vector3 pos = seat - toPatient * 0.25f + right * 1.05f; pos.y = floorY + 1.35f;
        var look = pos - viewer; look.y = 0;
        var cv = WorldCanvas("HistoryFolder", null, pos, Quaternion.LookRotation(look.normalized, Vector3.up), W, H);
        var panel = cv.gameObject.AddComponent<HistoryTakingPanel>();
        BuildFolder(cv.transform, panel);
        var follow = cv.gameObject.AddComponent<GazeFollowPanel>();     // follows the player's gaze, upright, zoomable
        follow.distance = 1.3f; follow.heightOffset = -0.12f; follow.keepClear = spawner.seatPoint;

        // ---------- speech bubble just above the patient's head (big text, typed out at runtime)
        var sp = WorldCanvas("PatientSpeech", spawner.transform, seat + Vector3.up * 0.98f, Quaternion.LookRotation(-spawner.seatPoint.forward), 1100, 250);
        sp.transform.localScale = Vector3.one * 0.0009f;
        var bub = Img(sp.transform, "Bubble", 0, 0, 1100, 250, Color.white);
        var tail = Img(sp.transform, "Tail", 515, 232, 70, 46, Color.white); tail.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
        tail.rectTransform.SetAsFirstSibling();
        panel.speechText = Txt(bub.transform, "Text", 34, 16, 1032, 218, "", 62, Ink, TextAlignmentOptions.Center);
        panel.speechText.enableAutoSizing = true; panel.speechText.fontSizeMax = 62; panel.speechText.fontSizeMin = 40;
        panel.speechRoot = sp.gameObject;
        var ga = sp.gameObject.AddComponent<GuideArrow>(); ga.faceCamera = true; ga.bob = 0f;

        // ---------- ready banner (6 s)
        var banPos = Vector3.Lerp(pos, seat, 0.45f); banPos.y = floorY + 1.75f;
        var ban = WorldCanvas("HistoryReadyBanner", null, banPos + (viewer - banPos).normalized * 0.4f, Quaternion.LookRotation((banPos - viewer).normalized), 1300, 300);
        ban.transform.localScale = Vector3.one * 0.0011f;
        var bb = Img(ban.transform, "Bg", 0, 0, 1300, 300, Green);
        Txt(bb.transform, "Title", 30, 30, 1240, 110, "<b>ซักประวัติครบทั้ง 6 หัวข้อแล้ว</b>", 70, Color.white, TextAlignmentOptions.Center);
        Txt(bb.transform, "Body", 30, 150, 1240, 110, "เริ่มตรวจร่างกายได้ — ดูลูกศรที่เครื่องมือที่ต้องใช้", 46, Hex("EFFFF5"), TextAlignmentOptions.Center);
        var bga = ban.gameObject.AddComponent<GuideArrow>(); bga.faceCamera = true; bga.bob = 0.02f; bga.speed = 2f;
        panel.readyBanner = ban.gameObject;

        // ---------- arrows on the instruments
        var arrows = new GameObject("InstrumentArrows").transform;
        int made = 0;
        made += Arrow(arrows, "Station_1_Weight_Height", "ชั่งน้ำหนัก / วัดส่วนสูง", floorY, 0f);
        made += Arrow(arrows, "BP_Monitor_Cuffs", "วัดความดันโลหิต", floorY, 0.8f);
        made += Arrow(arrows, "Blood_Collection_Set", "เจาะเลือด", floorY, 1.6f);
        made += Arrow(arrows, "Blood_Analyzer", "ตรวจน้ำตาล / ไขมันในเลือด", floorY, 2.4f);
        made += Arrow(arrows, "07_EMR_Tablet_BMI", "บันทึกผล / คำนวณ BMI", floorY, 3.2f);
        log.AppendLine($"- instrument arrows: {made}");
        panel.instrumentArrows = arrows.gameObject;
        panel.nextPanel = next ? next.gameObject : null;

        EditorSceneManager.MarkSceneDirty(scene);
        Save();

        Shots(panel, spawner, viewer, pos, rig ? rig.gameObject : null, next ? next.gameObject : null);
        File.WriteAllText(Path.Combine(OutDir, "history_build.md"), log.ToString());
        Debug.Log("[History] done\n" + log);
    }

    static void Save() => EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene());

    // ======================================================================= folder layout (px, top-left based)
    static void BuildFolder(Transform root, HistoryTakingPanel p)
    {
        var bg = Img(root, "Folder", 0, 0, W, H, Paper);
        Img(root, "Tab", 40, -8, 420, 60, Hex("E9DCB8"));
        bg.transform.SetAsLastSibling();
        var head = Img(bg.transform, "Header", 0, 0, W, 104, Blue);
        Txt(head.transform, "Title", 36, 14, 900, 76, "<b>แฟ้มประวัติผู้ป่วย</b>", 52, Color.white, TextAlignmentOptions.Left);
        p.txtCase = Txt(head.transform, "Case", W - 676, 20, 380, 64, "เคสที่ 1 / 10", 40, Color.white, TextAlignmentOptions.Right);
        // size buttons (player can make the folder bigger / smaller)
        p.btnZoomOut = MakeButton(head.transform, "Btn_ZoomOut", W - 262, 14, 110, 76, Hex("1B5FB8"), Hex("9CCBFF"), out _);
        Txt(p.btnZoomOut.transform, "Label", 0, 0, 110, 76, "<b>A−</b>", 40, Color.white, TextAlignmentOptions.Center);
        p.btnZoomIn = MakeButton(head.transform, "Btn_ZoomIn", W - 136, 14, 110, 76, Hex("1B5FB8"), Hex("9CCBFF"), out _);
        Txt(p.btnZoomIn.transform, "Label", 0, 0, 110, 76, "<b>A+</b>", 46, Color.white, TextAlignmentOptions.Center);

        // basic info: 3 items only
        var info = Img(bg.transform, "Info", 24, 120, W - 48, 110, Card);
        p.txtName = Txt(info.transform, "Name", 28, 16, 820, 78, "<b>ชื่อ-นามสกุล</b>  นายนรินทร์ ตั้งมั่น", 44, Ink, TextAlignmentOptions.Left);
        p.txtName.enableAutoSizing = true; p.txtName.fontSizeMax = 44; p.txtName.fontSizeMin = 26;
        p.txtAge = Txt(info.transform, "Age", 880, 16, 270, 78, "<b>อายุ</b>  55 ปี", 44, Ink, TextAlignmentOptions.Left);
        p.txtGender = Txt(info.transform, "Gender", 1170, 16, 270, 78, "<b>เพศ</b>  ชาย", 44, Ink, TextAlignmentOptions.Left);

        // checklist
        var list = Img(bg.transform, "Checklist", 24, 246, 520, 744, Card);
        Txt(list.transform, "Title", 22, 12, 480, 56, "<b>หัวข้อการซักประวัติ</b>", 34, Sub, TextAlignmentOptions.Left);
        int n = PatientHistoryDatabase.Topics.Length;
        p.topicButtons = new Button[n]; p.topicBodies = new Image[n]; p.topicIcons = new Image[n]; p.topicLabels = new TextMeshProUGUI[n];
        for (int i = 0; i < n; i++)
        {
            var b = MakeButton(list.transform, "Topic_" + (i + 1), 14, 76 + i * 110, 492, 100, Color.white, Blue, out var body);
            p.topicButtons[i] = b; p.topicBodies[i] = body;
            var ic = Img(b.transform, "Icon", 16, 20, 60, 60, Hex("9EA8B5")); ic.sprite = sTodo; ic.type = Image.Type.Simple; ic.preserveAspect = true;
            p.topicIcons[i] = ic;
            var t = Txt(b.transform, "Label", 92, 6, 390, 88, $"{i + 1}. {PatientHistoryDatabase.Topics[i].Title}", 31, Ink, TextAlignmentOptions.Left);
            t.enableAutoSizing = true; t.fontSizeMax = 31; t.fontSizeMin = 20;
            p.topicLabels[i] = t;
        }
        p.iconDone = sCheck; p.iconTodo = sTodo;

        // topic page
        var page = Img(bg.transform, "Page", 560, 246, 916, 744, Card);
        p.txtTopicTitle = Txt(page.transform, "TopicTitle", 28, 14, 860, 66, "<b>1. อาการสำคัญ</b>", 42, Ink, TextAlignmentOptions.Left);
        p.txtTopicTitle.enableAutoSizing = true; p.txtTopicTitle.fontSizeMax = 42; p.txtTopicTitle.fontSizeMin = 26;
        p.questionButtons = new Button[2]; p.questionLabels = new TextMeshProUGUI[2];
        for (int q = 0; q < 2; q++)
        {
            var b = MakeButton(page.transform, "Question_" + (q + 1), 24, 92 + q * 112, 868, 100, Blue, Hex("7FB6FF"), out _);
            var t = Txt(b.transform, "Label", 26, 6, 816, 88, "ถาม: ...", 34, Color.white, TextAlignmentOptions.Left);
            t.enableAutoSizing = true; t.fontSizeMax = 34; t.fontSizeMin = 20;
            p.questionButtons[q] = b; p.questionLabels[q] = t;
        }
        var ansBox = Img(page.transform, "AnswerBox", 24, 322, 868, 290, Hex("F3F6FA"));
        p.txtAnswers = Txt(ansBox.transform, "Answers", 22, 14, 824, 262, "", 32, Ink, TextAlignmentOptions.TopLeft);
        p.txtAnswers.enableAutoSizing = true; p.txtAnswers.fontSizeMax = 32; p.txtAnswers.fontSizeMin = 18; p.txtAnswers.lineSpacing = 4f;
        p.btnSave = MakeButton(page.transform, "Btn_Save", 488, 628, 404, 100, Green, Hex("7DFFB6"), out _);
        Txt(p.btnSave.transform, "Label", 0, 0, 404, 100, "<b>บันทึกข้อมูล</b>", 42, Color.white, TextAlignmentOptions.Center);
        var badge = Img(page.transform, "SavedBadge", 24, 628, 868, 100, Hex("E3F6EA"));
        var bi = Img(badge.transform, "Icon", 22, 20, 60, 60, Green); bi.sprite = sCheck; bi.type = Image.Type.Simple;
        Txt(badge.transform, "Text", 100, 10, 750, 80, "<b>เสร็จสิ้นการซักประวัติในหัวข้อนี้</b>", 36, Green, TextAlignmentOptions.Left);
        p.savedBadge = badge.gameObject;
        p.txtProgress = Txt(page.transform, "Progress", 24, 640, 450, 76, "บันทึกแล้ว 0 / 6 หัวข้อ", 32, Sub, TextAlignmentOptions.Left);
        badge.transform.SetAsLastSibling();
    }

    /// Solid rounded button with neon halo (VRPokeButton) + finger/laser collider.
    static Button MakeButton(Transform parent, string name, float x, float y, float w, float h, Color body, Color glow, out Image img)
    {
        var halo = Img(parent, "Glow_" + name, x - 14, y - 14, w + 28, h + 28, glow); halo.sprite = sHalo; halo.type = Image.Type.Sliced;
        halo.pixelsPerUnitMultiplier = 1.4f;
        img = Img(parent, name, x, y, w, h, body);
        img.raycastTarget = true;
        var b = img.gameObject.AddComponent<Button>();
        b.colors = new ColorBlock { normalColor = Color.white, highlightedColor = Color.white, pressedColor = new Color(0.85f, 0.85f, 0.85f), selectedColor = Color.white, disabledColor = Color.white, colorMultiplier = 1, fadeDuration = 0.08f };
        var poke = new GameObject("PokeCollider", typeof(RectTransform)).transform as RectTransform;
        poke.SetParent(img.transform, false); poke.anchorMin = poke.anchorMax = new Vector2(0.5f, 0.5f); poke.sizeDelta = new Vector2(w, h);
        var bc = poke.gameObject.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(w, h, 40); bc.center = new Vector3(0, 0, -10);
        var u = poke.gameObject.AddComponent<UIButtonCollider>(); u.CanBeHeldDown = false;
        var vp = img.gameObject.AddComponent<VRPokeButton>(); vp.glow = halo; vp.glowColor = new Color(glow.r, glow.g, glow.b, 1f);
        return b;
    }

    static int Arrow(Transform parent, string target, string label, float floorY, float phase)
    {
        var t = Find(target);
        if (t == null) { log.AppendLine($"  - arrow target missing: {target}"); return 0; }
        var rs = t.GetComponentsInChildren<Renderer>().Where(r => r.enabled).ToList();
        if (rs.Count == 0) return 0;
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        float y = Mathf.Min(b.max.y + 0.32f, floorY + 2.05f);
        var holder = new GameObject("Arrow_" + target).transform; holder.SetParent(parent, false);
        holder.position = new Vector3(b.center.x, y, b.center.z);
        var cv = WorldCanvas("Sign", holder, holder.position, Quaternion.identity, 560, 300);
        cv.transform.localScale = Vector3.one * 0.0009f;
        var bg = Img(cv.transform, "Label", 0, 0, 560, 110, Hex("0E8C85"));
        Txt(bg.transform, "Text", 10, 8, 540, 94, $"<b>{label}</b>", 40, Color.white, TextAlignmentOptions.Center).enableAutoSizing = true;
        var ar = Img(cv.transform, "Arrow", 200, 120, 160, 170, Hex("FFD23F")); ar.sprite = sArrow; ar.type = Image.Type.Simple;
        ar.rectTransform.localRotation = Quaternion.Euler(0, 0, 180);
        var ga = holder.gameObject.AddComponent<GuideArrow>(); ga.bob = 0.06f; ga.speed = 3f; ga.phase = phase;
        cv.gameObject.AddComponent<GuideArrow>().faceCamera = true;
        cv.GetComponent<GuideArrow>().bob = 0f;
        log.AppendLine($"  - arrow {target} at {holder.position}");
        return 1;
    }

    // ======================================================================= previews
    static void Shots(HistoryTakingPanel p, CasePatientSpawner spawner, Vector3 viewer, Vector3 folderPos, GameObject rig, GameObject next)
    {
        var rec = PatientRecordDatabase.FindByCode("HT05");
        PatientRecordDatabase.SelectPatient(rec);
        var model = spawner.Show(rec); if (model) model.hideFlags = HideFlags.DontSave;
        PoseSit(spawner);
        HistorySession.Begin("HT05");
        p.txtName.text = $"<b>ชื่อ-นามสกุล</b>  {rec.FullName}"; p.txtAge.text = $"<b>อายุ</b>  {rec.AgeText}"; p.txtGender.text = $"<b>เพศ</b>  {rec.Gender}";
        p.txtCase.text = "เคสที่ 1 / 10";
        if (next) next.SetActive(false);
        Refresh(p);
        Vector3 front = folderPos - p.transform.forward * 1.15f;
        Cap("history_1_folder_start.png", front, p.transform.position, 62f, rig);
        Cap("history_0_overview.png", viewer, Vector3.Lerp(folderPos, spawner.seatPoint.position, 0.5f) + Vector3.down * 0.15f, 78f, rig);

        // ask topic 1 q1 → answer + speech
        HistorySession.Ask(0, 0);
        p.speechText.text = PatientHistoryDatabase.Get("HT05", 0, 0).Text; p.speechRoot.SetActive(true);
        Refresh(p);
        Cap("history_2_asked.png", front, p.transform.position, 62f, rig);
        Cap("history_2b_speech.png", viewer, spawner.seatPoint.position + Vector3.up * 0.9f, 60f, rig);
        p.speechRoot.SetActive(false);

        // save topic 1 (one question only) → locked, show next topic; then fill to 4 saved and look at topic 1
        HistorySession.Save(0);
        SetCurrent(p, 1);
        HistorySession.Ask(1, 0); HistorySession.Ask(1, 1); HistorySession.Save(1);
        HistorySession.Ask(2, 0); HistorySession.Save(2);
        SetCurrent(p, 3); Refresh(p);
        Cap("history_3_progress.png", front, p.transform.position, 62f, rig);
        SetCurrent(p, 0); Refresh(p);
        Cap("history_4_locked_topic.png", front, p.transform.position, 62f, rig);

        // all saved → banner, then arrows
        for (int t = 3; t < 6; t++) { HistorySession.Ask(t, 0); HistorySession.Save(t); }
        SetCurrent(p, 5); Refresh(p);
        p.readyBanner.SetActive(true); Canvas.ForceUpdateCanvases();
        Cap("history_5_banner.png", viewer, p.readyBanner.transform.position, 70f, rig);
        p.readyBanner.SetActive(false);
        p.instrumentArrows.SetActive(true); Canvas.ForceUpdateCanvases();
        var center = p.instrumentArrows.GetComponentsInChildren<Transform>().Skip(1).Select(t => t.position).Aggregate(Vector3.zero, (a, b) => a + b) / Mathf.Max(1, p.instrumentArrows.transform.childCount);
        var room = Find("NewDoc_Room");
        Vector3 high = center + new Vector3(0, 0.6f, 0) - (center - viewer).normalized * 2.2f;
        Cap("history_6_arrows.png", high, center + Vector3.down * 0.5f, 95f, rig);
        var s = HistorySession.Evaluate();
        log.AppendLine($"- preview evaluate: saved {s.TopicsSaved}, asked {s.QuestionsAsked}/{s.QuestionsTotal}, key {s.KeyGot}/{s.KeyTotal} = {s.Score}%, quick saves {s.QuickSaves}");
        log.AppendLine("- result text: " + HistorySession.ResultText().Replace("\n", " | "));

        // restore scene state
        p.instrumentArrows.SetActive(false); p.readyBanner.SetActive(false); p.speechRoot.SetActive(false);
        if (next) next.SetActive(true);
        HistorySession.Clear();
        spawner.Clear();
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Save();
    }

    static void SetCurrent(HistoryTakingPanel p, int t)
    {
        typeof(HistoryTakingPanel).GetField("current", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(p, t);
    }

    static void Refresh(HistoryTakingPanel p)
    {
        p.Refresh();
        foreach (var vp in p.GetComponentsInChildren<VRPokeButton>(true))
            if (vp.glow) { vp.glow.color = new Color(vp.glowColor.r, vp.glowColor.g, vp.glowColor.b, 0.38f); vp.glow.gameObject.SetActive(vp.gameObject.activeSelf); }
        Canvas.ForceUpdateCanvases();
        foreach (var t in Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None)) t.ForceMeshUpdate();
    }

    static void Cap(string file, Vector3 eye, Vector3 target, float fov, GameObject rig)
    {
        ClaudeSceneCapture.Capture(Path.Combine(OutDir, file), eye, Quaternion.LookRotation(target - eye), fov, rig);
    }

    static void PoseSit(CasePatientSpawner spawner)
    {
        var go = spawner.Current; if (!go) return;
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/LobbyCrowd/Anim/Sit.anim");
        var an = go.GetComponent<Animator>();
        if (clip && an)
        {
            var m = typeof(ClaudeRoundBuilder).GetMethod("SamplePose", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            m?.Invoke(null, new object[] { an, clip, 0f });
            var hips = an.GetBoneTransform(HumanBodyBones.Hips);
            if (hips) go.transform.position += spawner.seatPoint.position - hips.position;
        }
    }

    // ======================================================================= helpers
    static void MakeIcons()
    {
        if (!AssetDatabase.IsValidFolder("Assets/_Scenes/Scene_04_PhysicalExam")) AssetDatabase.CreateFolder("Assets/_Scenes", "Scene_04_PhysicalExam");
        if (!AssetDatabase.IsValidFolder(MyDir)) AssetDatabase.CreateFolder("Assets/_Scenes/Scene_04_PhysicalExam", "HistoryUI");
        sCheck = SpritePng("hist_check.png", 128, (x, y) =>
        {
            var p = new Vector2(x + 0.5f, y + 0.5f); float d = Vector2.Distance(p, new Vector2(64, 64));
            if (d > 62) return Color.clear;
            float a = Mathf.Clamp01(62 - d);
            float tick = Mathf.Min(SegDist(p, new Vector2(34, 66), new Vector2(55, 44)), SegDist(p, new Vector2(55, 44), new Vector2(96, 88)));
            float k = Mathf.Clamp01(9.5f - tick);              // 1 on the tick
            return Color.Lerp(new Color(1, 1, 1, a), new Color(0.15f, 0.15f, 0.15f, 0f), k);   // tick = transparent hole
        });
        sTodo = SpritePng("hist_todo.png", 128, (x, y) =>
        {
            float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(64, 64));
            float ring = Mathf.Abs(d - 52f);
            return new Color(1, 1, 1, Mathf.Clamp01(8f - ring));
        });
    }

    static float SegDist(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a; float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t);
    }

    static Sprite SpritePng(string file, int size, System.Func<int, int, Color> px)
    {
        string path = MyDir + "/" + file;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) tex.SetPixel(x, y, px(x, y));
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.textureType = TextureImporterType.Sprite; imp.spriteImportMode = SpriteImportMode.Single;
        imp.alphaIsTransparency = true; imp.mipmapEnabled = false; imp.wrapMode = TextureWrapMode.Clamp; imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static Canvas WorldCanvas(string name, Transform parent, Vector3 pos, Quaternion rot, float w, float h)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        if (parent) go.transform.SetParent(parent, false);
        var cv = go.AddComponent<Canvas>(); cv.renderMode = RenderMode.WorldSpace;
        go.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 10;
        go.AddComponent<GraphicRaycaster>();
        go.AddComponent<VRCanvas>();
        var rt = (RectTransform)go.transform; rt.sizeDelta = new Vector2(w, h);
        rt.SetPositionAndRotation(pos, rot); rt.localScale = Vector3.one * S;
        return cv;
    }

    static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
    {
        var g = new GameObject(name, typeof(RectTransform)); g.layer = LayerMask.NameToLayer("UI");
        g.transform.SetParent(parent, false);
        var rt = (RectTransform)g.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 1);
        rt.anchoredPosition = new Vector2(x, -y); rt.sizeDelta = new Vector2(w, h);
        return rt;
    }

    static Image Img(Transform parent, string name, float x, float y, float w, float h, Color col)
    {
        var img = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
        img.sprite = sRound; img.type = Image.Type.Sliced; img.color = col; img.raycastTarget = false;
        if (parent.GetComponent<Canvas>() && parent.parent == null) { }
        return img;
    }

    static TextMeshProUGUI Txt(Transform parent, string name, float x, float y, float w, float h, string text, float size, Color col, TextAlignmentOptions align)
    {
        var t = Rect(parent, name, x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
        t.font = font; t.text = text; t.fontSize = size; t.color = col; t.alignment = align; t.raycastTarget = false;
        t.textWrappingMode = TextWrappingModes.Normal; t.richText = true; t.overflowMode = TextOverflowModes.Overflow;
        t.gameObject.AddComponent<ThaiTextNurse>();
        return t;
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
