// Fix round 5
//  Scene 05: two crates on the centre table — "ควรทำ" (left) and "ไม่ควรทำ" (right), each with a big coloured sign;
//            the room sign explains the sorting. The answer flow stores both crates (scored in HealthChoiceSession).
//  Scene 04: the tool board (zoom + สิ้นสุดการตรวจร่างกาย) no longer follows the player: a large board on the wall
//            beside the stadiometer (finger or laser). Every station panel gets its own "สิ้นสุดการตรวจร่างกาย"
//            button with a confirmation over the panel.
// Menus: Tools > Claude Look > Fix5: two crates (Scene 05) / Fix5: wall board + end buttons (Scene 04)
//        Tools > Claude Look > Fix5: play test (two crates | end button)   (in Play mode)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using BNG;
using PhEngine.ThaiTextCare;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

public static class ClaudeFix5
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    const string Scene05 = "Assets/_Scenes/Scene_05_SelectPingPong.unity";
    const string UiDir = "Assets/_Scenes/Scene05_Look/AnswerFlowUI";
    const string FontPath = "Packages/com.phengine.thaitextcare/Examples/Fonts/Mitr-Regular SDF.asset";

    static TMP_FontAsset font; static Sprite sRound, sHalo;
    static readonly StringBuilder log = new StringBuilder();
    static string OutDir => System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
    static readonly Color Ink = Hex("1F2733"), Blue = Hex("2F7DE1"), Glow = Hex("9CCBFF"), Red = Hex("D9473A"), Green = Hex("2E9E5B");

    static void LoadUi()
    {
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        sRound = AssetDatabase.LoadAssetAtPath<Sprite>(UiDir + "/af_round.png");
        sHalo = AssetDatabase.LoadAssetAtPath<Sprite>(UiDir + "/af_neon_halo.png");
    }

    // ============================================================================================ Scene 05
    [MenuItem("Tools/Claude Look/Fix5: two crates (Scene 05)")]
    public static void TwoCrates()
    {
        log.Clear(); log.AppendLine("# Fix5: two crates (Scene 05)\n");
        Directory.CreateDirectory(OutDir);
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(Scene05, OpenSceneMode.Single);
        LoadUi();
        try { BuildCrates(); } catch (System.Exception e) { log.AppendLine("- FAILED " + e); }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        try
        {
            var centre = Find("Table_00_Center_Crate");
            var walls = centre ? centre.Find("AF_CrateColliders") : null;
            var rig = Find("XR Rig Advanced");
            if (walls)
            {
                var fwd = walls.forward; var c = B(centre).center;
                float floor = B(centre).min.y;
                var eye = new Vector3(c.x, floor + 1.6f, c.z) - fwd * 1.45f;
                Cap("fix5_crates_player.png", eye, new Vector3(c.x, B(centre).max.y, c.z), 70f, rig);
                var eye2 = new Vector3(c.x, floor + 2.1f, c.z) - fwd * 0.9f;
                Cap("fix5_crates_top.png", eye2, new Vector3(c.x, B(centre).max.y - 0.1f, c.z) + fwd * 0.1f, 65f, rig);
                var sign = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(t => t.text == "จัดสิ่งของลงลัง");
                if (sign)
                {
                    var off = new List<GameObject>();
                    for (var p = sign.transform; p; p = p.parent) if (!p.gameObject.activeSelf) { off.Add(p.gameObject); p.gameObject.SetActive(true); }
                    var cvs = sign.canvas ? sign.canvas.transform : sign.transform;
                    var sp = cvs.position;
                    log.AppendLine($"- room sign '{cvs.name}' at {sp:F2} (was hidden: {off.Count > 0})");
                    Cap("fix5_room_sign_a.png", sp - cvs.forward * 2.0f + Vector3.down * 0.3f, sp, 60f, rig);
                    Cap("fix5_room_sign_b.png", sp + cvs.forward * 2.0f + Vector3.down * 0.3f, sp, 60f, rig);
                    foreach (var g in off) g.SetActive(false);
                }
            }
        }
        catch (System.Exception e) { log.AppendLine("- captures failed " + e.Message); }
        Write("fix5_crates.md");
    }

    static void BuildCrates()
    {
        var centre = Find("Table_00_Center_Crate");
        if (!centre) { log.AppendLine("- Table_00_Center_Crate missing"); return; }
        foreach (var n in new[] { "AF_Crate_NotDo", "AF_CrateColliders_NotDo", "AF_CrateSign_Do", "AF_CrateSign_NotDo", "AF_CrateTop_Do", "AF_CrateTop_NotDo" })
            foreach (var o in All().Where(t => t && t.name == n).ToList()) Object.DestroyImmediate(o.gameObject);
        var crateMesh = centre.Find("AF_Crate");
        var walls = centre.Find("AF_CrateColliders");
        var inner = walls ? walls.GetComponentInChildren<HealthChoiceCrate>(true) : null;
        var tMesh = centre.Find("Table_00_Center_Crate_Table");
        if (!crateMesh || !walls || !inner || !tMesh) { log.AppendLine($"- parts missing crate {crateMesh} walls {walls} inner {inner} table {tMesh}"); return; }
        log.AppendLine("- centre table children: " + string.Join(", ", centre.Cast<Transform>().Select(t => t.name)));

        Vector3 fwd = walls.forward, right = walls.right;
        float Proj(Vector3 size, Vector3 axis) => Mathf.Abs(size.x * axis.x) + Mathf.Abs(size.y * axis.y) + Mathf.Abs(size.z * axis.z);
        // both crates 85 % of the original size so they fit side by side with room between the open flaps
        const float crateScale = 0.85f;
        float cur = walls.localScale.x <= 0f ? 1f : walls.localScale.x;
        float k = crateScale / cur;
        if (Mathf.Abs(k - 1f) > 1e-3f)
        {
            Vector3 pivot = walls.position;
            crateMesh.position = pivot + (crateMesh.position - pivot) * k;
            crateMesh.localScale *= k;
            walls.localScale = Vector3.one * crateScale;
            log.AppendLine($"- crate scaled to {crateScale:P0} of the original (was {cur:P0})");
        }
        var bottom = walls.Find("Bottom").GetComponent<BoxCollider>();
        var left = walls.Find("Left").GetComponent<BoxCollider>();
        Physics.SyncTransforms();
        float sc = walls.lossyScale.x;
        float wB = bottom.size.x * sc, dB = bottom.size.z * sc, hB = left.size.y * sc;
        log.AppendLine($"- crate body {wB:F2} (across) x {dB:F2} (deep) x {hB:F2} (high); inner {inner.width * sc:F2} x {inner.depth * sc:F2} x {inner.height * sc:F2}");

        // 1) table wide enough for two crates side by side
        const float gap = 0.26f, margin = 0.07f;      // gap: the open inner flaps must not touch
        float need = 2 * wB + gap + 2 * margin;
        var tb = B(tMesh);
        float tw = Proj(tb.size, right);
        log.AppendLine($"- table across {tw:F2} m, along {Proj(tb.size, fwd):F2} m, top {tb.max.y:F2}; two crates need {need:F2}");
        if (tw < need - 0.005f)
        {
            Vector3 c0 = tb.center;
            var ax = tMesh.InverseTransformDirection(right);
            int i = Mathf.Abs(ax.x) >= Mathf.Abs(ax.y) && Mathf.Abs(ax.x) >= Mathf.Abs(ax.z) ? 0 : Mathf.Abs(ax.y) >= Mathf.Abs(ax.z) ? 1 : 2;
            var s = tMesh.localScale; s[i] *= need / tw; tMesh.localScale = s;
            Physics.SyncTransforms();
            var c1 = B(tMesh).center;
            tMesh.position += Vector3.ProjectOnPlane(c0 - c1, Vector3.up);
            Physics.SyncTransforms();
            tb = B(tMesh);
            log.AppendLine($"- table widened {tw:F2} → {Proj(tb.size, right):F2} m (axis {i})");
        }
        // aisles to the nearest other table on each side
        var others = All().Where(t => t.parent == centre.parent && t != centre && t.name.StartsWith("Table_")).ToList();
        foreach (float sgn in new[] { -1f, 1f })
        {
            float best = 99f; string who = "-";
            foreach (var o in others)
            {
                var ob = B(o);
                float along = Vector3.Dot(ob.center - tb.center, fwd);
                if (Mathf.Abs(along) > Proj(ob.size, fwd) / 2 + Proj(tb.size, fwd) / 2) continue;      // not beside the centre table
                float d = sgn * Vector3.Dot(ob.center - tb.center, right) - Proj(ob.size, right) / 2 - Proj(tb.size, right) / 2;
                if (d > -0.05f && d < best) { best = d; who = o.name; }
            }
            log.AppendLine($"- aisle on the {(sgn < 0 ? "left" : "right")}: {best:F2} m (to {who})");
        }

        // 2) crate A (ควรทำ, left as seen from the front) and crate B (ไม่ควรทำ, right)
        Vector3 tc = tb.center;
        float off = wB / 2 + gap / 2;
        Vector3 moveA = right * (Vector3.Dot(tc - right * off - walls.position, right));
        crateMesh.position += moveA; walls.position += moveA;
        inner.kind = HealthChoiceCrate.Kind.Good;
        var meshB = Object.Instantiate(crateMesh.gameObject, centre).transform; meshB.name = "AF_Crate_NotDo";
        var wallsB = Object.Instantiate(walls.gameObject, centre).transform; wallsB.name = "AF_CrateColliders_NotDo";
        Vector3 ab = right * (2 * off);
        meshB.SetPositionAndRotation(crateMesh.position + ab, crateMesh.rotation); meshB.localScale = crateMesh.localScale;
        wallsB.SetPositionAndRotation(walls.position + ab, walls.rotation);
        var innerB = wallsB.GetComponentInChildren<HealthChoiceCrate>(true);
        innerB.kind = HealthChoiceCrate.Kind.Bad;
        log.AppendLine($"- crate ควรทำ at {walls.position:F2}, crate ไม่ควรทำ at {wallsB.position:F2} (gap {gap:F2})");

        var flow = Object.FindFirstObjectByType<HealthChoiceAnswerFlow>(FindObjectsInactive.Include);
        if (flow) { flow.crate = inner; flow.crateBad = innerB; EditorUtility.SetDirty(flow); }
        log.AppendLine($"- answer flow wired: {(flow != null)}");

        // 3) signs: on the front face of each crate + a header above the back rim
        foreach (var (w, title, col, n) in new[] { (walls, "ควรทำ", Green, "Do"), (wallsB, "ไม่ควรทำ", Red, "NotDo") })
        {
            float scale = wB * 0.92f / 600f;
            var front = WorldCanvas("AF_CrateSign_" + n, centre, w.position - fwd * (dB / 2 + 0.012f) + Vector3.up * (hB * 0.5f), Quaternion.LookRotation(fwd), 600, 190, scale);
            var bg = Img(front.transform, "Bg", 0, 0, 600, 190, col);
            var tx = Txt(bg.transform, "Text", 10, 0, 580, 190, "<b>" + title + "</b>", 110, Color.white, TextAlignmentOptions.Center);
            tx.enableAutoSizing = true; tx.fontSizeMax = 120; tx.fontSizeMin = 40;
            float s2 = 0.44f / 600f;
            var top = WorldCanvas("AF_CrateTop_" + n, centre, w.position + fwd * (dB / 2 + 0.02f) + Vector3.up * (hB + 0.20f), Quaternion.LookRotation(fwd), 600, 150, s2);
            var bg2 = Img(top.transform, "Bg", 0, 0, 600, 150, col);
            var t2 = Txt(bg2.transform, "Text", 10, 0, 580, 150, "<b>ลัง" + title + "</b>", 84, Color.white, TextAlignmentOptions.Center);
            t2.enableAutoSizing = true; t2.fontSizeMax = 90; t2.fontSizeMin = 36;
        }
        log.AppendLine("- signs: front face (big, coloured) + header above the back rim of each crate");

        // 4) the room's instruction sign
        int changed = 0;
        foreach (var t in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (t.GetComponentInParent<HealthChoiceCrate>(true)) continue;
            string s = t.text ?? "";
            bool title = s.Contains("เลือกสิ่งของใส่ลัง") && s.Length < 22;
            bool body = !title && (s.Contains("เลือกสิ่งของใส่ลัง") || s.StartsWith("<b>จัดสิ่งของลงลัง</b>"));
            if (title || body)
            {
                log.AppendLine($"  - sign text '{t.name}' was: {s.Replace("\n", " / ")}");
                t.text = title ? "จัดสิ่งของลงลัง"
                               : "เข้าห้องนี้ แล้วจัดสิ่งของลงลัง <color=#8DF5B4>ควรทำ</color> / <color=#FFB3A8>ไม่ควรทำ</color>";
                EditorUtility.SetDirty(t); changed++;
            }
        }
        // the hanging sign inside the room: its instruction line
        var intro = Find("AF_Sign_RoomIntro");
        if (intro)
            foreach (var t in intro.GetComponentsInChildren<TMP_Text>(true))
            {
                if (t.text == "จัดสิ่งของลงลัง" || string.IsNullOrWhiteSpace(t.text) || t.text.Length < 12) continue;
                log.AppendLine($"  - room sign line '{t.name}' was: {t.text.Replace("\n", " / ")}");
                if (!t.enableAutoSizing) { t.fontSizeMax = t.fontSize; t.fontSizeMin = t.fontSize * 0.6f; t.enableAutoSizing = true; }
                t.text = "ของที่<color=#B8FFD0>ควรทำ</color> ใส่ลังสีเขียว ของที่<color=#FFC9C0>ไม่ควรทำ</color> ใส่ลังสีแดง แล้วกดยืนยันคำตอบ";
                EditorUtility.SetDirty(t); changed++;
            }
        log.AppendLine($"- room sign texts updated: {changed}");
    }

    // ============================================================================================ Scene 04
    [MenuItem("Tools/Claude Look/Fix5: wall board + end buttons (Scene 04)")]
    public static void WallBoard()
    {
        log.Clear(); log.AppendLine("# Fix5: wall board + end buttons (Scene 04)\n");
        Directory.CreateDirectory(OutDir);
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);
        LoadUi();
        var ctl = Object.FindFirstObjectByType<ExamStationsController>();
        var rig = Find("XR Rig Advanced");
        if (!ctl) { log.AppendLine("- controller missing"); Write("fix5_exam.md"); return; }
        Transform board = null;
        try { board = Board(ctl); } catch (System.Exception e) { log.AppendLine("- board FAILED " + e); }
        try { EndButtons(ctl); } catch (System.Exception e) { log.AppendLine("- end buttons FAILED " + e); }
        EditorUtility.SetDirty(ctl);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        // captures (show the hidden pages for the picture only)
        try
        {
            if (board)
            {
                var tb = board.GetComponent<ExamToolbar>();
                tb.content.SetActive(true);
                Cap("fix5_board_front.png", board.position - board.forward * 1.5f + Vector3.down * 0.05f, board.position, 60f, rig);
                Vector3 col = ctl.heightSlider ? ctl.heightSlider.transform.position : board.position;
                Vector3 mid = (board.position + new Vector3(col.x, board.position.y, col.z)) / 2f;
                Cap("fix5_board_wall.png", mid - board.forward * 2.6f + Vector3.up * 0.1f, mid + Vector3.down * 0.25f, 75f, rig);
                Cap("fix5_board_player.png", board.position - board.forward * 1.1f + Vector3.up * 0.15f, board.position, 70f, rig);
                tb.content.SetActive(false);
            }
            foreach (var p in new[] { ctl.panelAnthro, ctl.panelBP, ctl.panelBlood })
            {
                if (!p) continue;
                var eb = p.GetComponentInChildren<EndExamButton>(true);
                bool was = p.activeSelf; p.SetActive(true);
                var rt = p.transform;
                var c = WorldCenter(rt as RectTransform);
                Cap($"fix5_panel_{p.name}.png", c - rt.forward * 0.9f, c + Vector3.down * 0.05f, 60f, rig);
                if (eb && eb.confirmPage)
                {
                    eb.confirmPage.SetActive(true);
                    if (eb.txtConfirm) eb.txtConfirm.text = ExamToolbar.ConfirmText();
                    Cap($"fix5_panel_{p.name}_confirm.png", c - rt.forward * 0.9f, c, 60f, rig);
                    eb.confirmPage.SetActive(false);
                }
                p.SetActive(was);
            }
        }
        catch (System.Exception e) { log.AppendLine("- captures failed " + e); }
        Write("fix5_exam.md");
    }

    // ------------------------------------------------------------------ move the tool board to the open wall space
    [MenuItem("Tools/Claude Look/Fix5: move tool board (Scene 04)")]
    public static void MoveBoard()
    {
        log.Clear(); log.AppendLine("# Fix5: move tool board (Scene 04)\n");
        Directory.CreateDirectory(OutDir);
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);
        LoadUi();
        var ctl = Object.FindFirstObjectByType<ExamStationsController>();
        var rig = Find("XR Rig Advanced");
        var tb = ctl && ctl.toolbar ? ctl.toolbar : Object.FindFirstObjectByType<ExamToolbar>(FindObjectsInactive.Include);
        if (!ctl || !tb) { log.AppendLine("- controller / board missing"); Write("fix5_board_move.md"); return; }
        try
        {
            var cv = (RectTransform)tb.transform;
            float floorY = ctl.spawner ? ctl.spawner.transform.position.y : 0f;
            Vector3 col = ctl.heightSlider ? ctl.heightSlider.transform.position : cv.position; col.y = cv.position.y;
            Vector3 dir = cv.forward; dir.y = 0; dir.Normalize();                 // into the wall (set by the first placement)
            Vector3 along = Vector3.Cross(Vector3.up, dir);
            float cur = Vector3.Dot(cv.position - col, along);
            float sgn = Mathf.Sign(cur); if (sgn == 0) sgn = -1;
            // the open stretch of wall the user marked: about 2.6 .. 4.8 m from the stadiometer on the same side
            const float W = 1.40f, H = 0.75f, off = 3.75f, centreY = 1.62f;
            Vector3 p = cv.position + along * (sgn * off - cur);
            p.y = floorY + centreY;
            cv.position = p;
            BuildBoardUI(tb, W, H);
            // anything in front of that spot?
            var box = new Bounds(p - dir * 0.08f, new Vector3(Mathf.Abs(along.x) * W + Mathf.Abs(dir.x) * 0.14f, H, Mathf.Abs(along.z) * W + Mathf.Abs(dir.z) * 0.14f));
            var hits = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)
                .Where(r => r.enabled && !r.transform.IsChildOf(cv) && !(r is LineRenderer) && r.bounds.size.magnitude < 6f && r.bounds.Intersects(box))
                .Select(r => r.name).Distinct().ToList();
            log.AppendLine($"- board moved from {cur:+0.00;-0.00} m to {sgn * off:+0.00;-0.00} m along the wall (from the stadiometer), centre {centreY:F2} m high");
            log.AppendLine($"- size {W:F2} x {H:F2} m (canvas 900 x {900f * H / W:F0}), bottom edge {centreY - H / 2:F2} m, top {centreY + H / 2:F2} m");
            log.AppendLine($"- things touching that spot: {(hits.Count == 0 ? "none" : string.Join(", ", hits))}");
            EditorUtility.SetDirty(tb);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            // captures: like the player's view of the wall, and close up (pages shown for the picture only)
            tb.content.SetActive(true);
            Vector3 mid = (p + new Vector3(col.x, p.y, col.z)) / 2f;
            Cap("fix5_board2_wall.png", new Vector3(mid.x, floorY + 1.6f, mid.z) - dir * 3.0f, new Vector3(mid.x, floorY + 1.55f, mid.z), 80f, rig);
            Cap("fix5_board2_front.png", p - dir * 1.3f + Vector3.down * 0.05f, p, 65f, rig);
            tb.mainPage.SetActive(false); tb.confirmPage.SetActive(true);
            if (tb.txtConfirm) tb.txtConfirm.text = ExamToolbar.ConfirmText();
            Cap("fix5_board2_confirm.png", p - dir * 1.3f + Vector3.down * 0.05f, p, 65f, rig);
            tb.confirmPage.SetActive(false); tb.mainPage.SetActive(true);
            tb.content.SetActive(false);
        }
        catch (System.Exception e) { log.AppendLine("- FAILED " + e); }
        Write("fix5_board_move.md");
    }

    /// Rebuilds the board's pages for a w x h metre board (900 px wide canvas, taller buttons).
    static void BuildBoardUI(ExamToolbar tb, float w, float h)
    {
        var cv = (RectTransform)tb.transform;
        float H = 900f * h / w;
        var oldC = cv.Find("Content"); if (oldC) Object.DestroyImmediate(oldC.gameObject);
        cv.sizeDelta = new Vector2(900, H);
        cv.localScale = Vector3.one * (w / 900f);
        var content = Rect(cv, "Content", 0, 0, 900, H).gameObject;
        var fr = Img(content.transform, "WallFrame", -14, -14, 928, H + 28, Hex("8A6A45"));
        Img(content.transform, "Bg", 0, 0, 900, H, new Color(0.98f, 0.97f, 0.93f, 0.98f));
        var main = Rect(content.transform, "Main", 0, 0, 900, H).gameObject;
        Txt(main.transform, "Title", 26, 14, 848, 52, "<b>เครื่องมือ</b>   <size=74%><color=#6B7685>ซูมด้วยปุ่ม A/X (เข้า) · B/Y (ออก) หรือกดปุ่มด้านล่าง</color></size>", 34, Ink, TextAlignmentOptions.Left);
        string[] zl = { "ซูมเข้า", "ซูมออก", "สูงขึ้น", "ต่ำลง", "ปกติ" };
        float zy = 86, zh = (H - 86 - 36) * 0.46f, gap = 16, bw = (848 - 4 * gap) / 5f;
        var zb = new Button[5];
        for (int i = 0; i < 5; i++)
        {
            zb[i] = Btn(main.transform, "Btn_Zoom" + i, 26 + i * (bw + gap), zy, bw, zh, zl[i], Blue);
            var lt = zb[i].GetComponentInChildren<TextMeshProUGUI>(true);
            if (lt) { lt.textWrappingMode = TextWrappingModes.NoWrap; lt.fontSizeMax = 48; lt.fontSizeMin = 20; }
        }
        float ey = zy + zh + 26, eh = H - ey - 30;
        var end = Btn(main.transform, "Btn_EndExam", 26, ey, 848, eh, "สิ้นสุดการตรวจร่างกาย", Red);
        var conf = Rect(content.transform, "Confirm", 0, 0, 900, H).gameObject;
        var txt = Txt(conf.transform, "Text", 26, 16, 848, H * 0.55f, "", 32, Ink, TextAlignmentOptions.TopLeft);
        txt.enableAutoSizing = true; txt.fontSizeMax = 34; txt.fontSizeMin = 18;
        float cy = H * 0.62f, ch = H - cy - 28;
        var ok = Btn(conf.transform, "Btn_ConfirmEnd", 26, cy, 412, ch, "ยืนยันสิ้นสุดการตรวจ", Red);
        var cancel = Btn(conf.transform, "Btn_Cancel", 462, cy, 412, ch, "กลับไปตรวจต่อ", Blue);
        conf.SetActive(false);
        tb.content = content; tb.mainPage = main; tb.confirmPage = conf; tb.txtConfirm = txt;
        tb.btnCloser = zb[0]; tb.btnBack = zb[1]; tb.btnUp = zb[2]; tb.btnDown = zb[3]; tb.btnReset = zb[4];
        tb.btnEnd = end; tb.btnConfirm = ok; tb.btnCancel = cancel;
        // the runtime listeners are added in ExamToolbar.Awake from these fields
        content.SetActive(false);
        if (!cv.GetComponent<GraphicRaycaster>()) cv.gameObject.AddComponent<GraphicRaycaster>();
        if (!cv.GetComponent<VRCanvas>()) cv.gameObject.AddComponent<VRCanvas>();
    }

    static Vector3 WorldCenter(RectTransform rt)
    {
        if (!rt) return Vector3.zero;
        var c = new Vector3[4]; rt.GetWorldCorners(c);
        return (c[0] + c[2]) / 2f;
    }

    static Transform Board(ExamStationsController ctl)
    {
        var tb = ctl.toolbar ? ctl.toolbar : Object.FindFirstObjectByType<ExamToolbar>(FindObjectsInactive.Include);
        if (!tb) { log.AppendLine("- ExamToolbar missing (run fix round 3 first)"); return null; }
        var cv = tb.transform;
        var gf = cv.GetComponent<GazeFollowPanel>(); if (gf) Object.DestroyImmediate(gf);
        var fv = cv.GetComponent<FaceViewer>(); if (fv) Object.DestroyImmediate(fv);
        float floorY = ctl.spawner ? ctl.spawner.transform.position.y : 0f;
        Vector3 col = ctl.heightSlider ? ctl.heightSlider.transform.position : (ctl.stadiometerSpot ? ctl.stadiometerSpot.position : cv.position);
        col.y = floorY + 1.45f;
        // room centre ~ middle of the stations
        var pts = new[] { ctl.anchorBP, ctl.anchorBlood, ctl.anchorAnalyzer, ctl.scaleSpot, ctl.bedSeat }.Where(t => t).Select(t => t.position).ToList();
        Vector3 room = pts.Count > 0 ? pts.Aggregate(Vector3.zero, (a, b) => a + b) / pts.Count : col;
        log.AppendLine($"- stadiometer column at {col:F2}, room centre ~ {room:F2}");

        // nearest wall from the column (wall-like renderers: tall, thin, wide) or colliders
        var walls = Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)
            .Where(r => r.enabled && !r.GetComponentInParent<Canvas>(true))
            .Where(r => { var s = r.bounds.size; return s.y > 1.8f && Mathf.Min(s.x, s.z) < 0.45f && Mathf.Max(s.x, s.z) > 1.2f; }).ToList();
        log.AppendLine($"- wall-like renderers: {walls.Count}");
        float bestD = 99f; Vector3 dir = Vector3.zero; string wallName = "-"; Bounds wallB = default; bool haveWallB = false;
        foreach (var d in new[] { Vector3.forward, Vector3.back, Vector3.left, Vector3.right })
        {
            var ray = new Ray(col, d);
            foreach (var r in walls)
                if (r.bounds.IntersectRay(ray, out float dist) && dist > 0.01f && dist < bestD) { bestD = dist; dir = d; wallName = r.name; wallB = r.bounds; haveWallB = true; }
            if (Physics.Raycast(ray, out var hit, 3f, ~0, QueryTriggerInteraction.Ignore) && hit.distance < bestD - 0.01f
                && Vector3.Dot(hit.normal, -d) > 0.9f && hit.collider.bounds.size.y > 1.8f)
            { bestD = hit.distance; dir = d; wallName = hit.collider.name + " (collider)"; wallB = hit.collider.bounds; haveWallB = true; }
        }
        if (dir == Vector3.zero) { log.AppendLine("- no wall found near the stadiometer"); return null; }
        Vector3 wallPt = col + dir * bestD;
        Vector3 along = Vector3.Cross(Vector3.up, dir);
        float side = Mathf.Sign(Vector3.Dot(room - col, along)); if (side == 0) side = 1;
        log.AppendLine($"- wall '{wallName}' {bestD:F2} m from the column, direction {dir}");

        // board: 1.0 m x 0.37 m, flat on the wall, beside the column on the room side, nothing in the way
        float Hh = 0.367f;
        var rt = (RectTransform)cv;
        rt.SetParent(null, true);
        var rot = Quaternion.LookRotation(dir);
        var blockers = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)
            .Where(r => r.enabled && !walls.Contains(r) && !r.GetComponentInParent<Canvas>(true) && !(r is LineRenderer) && !r.transform.IsChildOf(cv)
                        && !r.GetComponentInParent<CasePatientSpawner>(true)).ToList();
        // the board must stay on this wall (inside the room): its ends within the wall's extent along the wall
        float wMin = -99f, wMax = 99f, c0 = Vector3.Dot(col, along);
        if (haveWallB)
        {
            float a0 = Vector3.Dot(wallB.min, along), a1 = Vector3.Dot(wallB.max, along);
            wMin = Mathf.Min(a0, a1) - c0; wMax = Mathf.Max(a0, a1) - c0;
            log.AppendLine($"- wall extent along it, relative to the column: {wMin:F2} .. {wMax:F2} m");
        }
        // station panels within 2 m of the wall, projected on it (incl. the end button bar below them), and the column
        var spans = new List<(string name, float a0, float a1, float y0, float y1, float margin)>();
        spans.Add(("stadiometer column", -0.10f, 0.10f, floorY, floorY + 2.4f, 0.06f));
        foreach (var pg in new[] { ctl.panelAnthro, ctl.panelBP, ctl.panelBlood, ctl.panelAnalyzer, ctl.panelEMR })
        {
            var prt = pg ? pg.transform as RectTransform : null; if (!prt) continue;
            var cs = new Vector3[4]; prt.GetWorldCorners(cs);
            float dWall = Vector3.Dot(wallPt - (cs[0] + cs[2]) / 2f, dir);
            if (dWall < -0.1f || dWall > 1.2f) continue;
            float a0 = cs.Min(q => Vector3.Dot(q, along)) - c0, a1 = cs.Max(q => Vector3.Dot(q, along)) - c0;
            float y0 = cs.Min(q => q.y) - 0.12f, y1 = cs.Max(q => q.y);
            spans.Add((pg.name, a0, a1, y0, y1, 0.06f));
            log.AppendLine($"- panel {pg.name} in front of the wall ({dWall:F2} m): along {a0:F2}..{a1:F2}, height {y0 - floorY:F2}..{y1 - floorY:F2}");
        }
        Vector3 chosen = Vector3.zero; bool found = false; float W = 1.0f;
        bool Try(float w, float maxOff)
        {
            float hh = w * 330f / 900f;
            var offs = new List<float>();
            for (float o = 0.2f; o <= maxOff; o += 0.02f) { offs.Add(o * side); offs.Add(-o * side); }
            foreach (float off in offs)
                foreach (float y in new[] { 1.45f, 1.55f, 1.35f })
                {
                    if (off - w / 2 < wMin + 0.06f || off + w / 2 > wMax - 0.06f) continue;
                    Vector3 p = wallPt - dir * 0.025f + along * off; p.y = floorY + y;
                    var box = new Bounds(p - dir * 0.06f, new Vector3(Mathf.Abs(along.x) * w + Mathf.Abs(dir.x) * 0.1f, hh + 0.04f, Mathf.Abs(along.z) * w + Mathf.Abs(dir.z) * 0.1f));
                    if (blockers.Any(r => r.bounds.Intersects(box) && r.bounds.size.magnitude < 6f)) continue;
                    bool overSpan = spans.Any(sp => off + w / 2 > sp.a0 - sp.margin && off - w / 2 < sp.a1 + sp.margin && p.y + hh / 2 > sp.y0 - 0.05f && p.y - hh / 2 < sp.y1 + 0.05f);
                    if (overSpan) continue;
                    chosen = p; W = w;
                    log.AppendLine($"- board {w:F2} m wide, {off:+0.00;-0.00} m along the wall from the column, centre {y:F2} m high");
                    return true;
                }
            return false;
        }
        found = Try(1.0f, 1.6f) || Try(0.9f, 1.6f) || Try(0.85f, 1.6f) || Try(0.8f, 1.6f) || Try(0.72f, 1.6f) || Try(1.0f, 3.4f);
        if (!found)
        {
            float off = Mathf.Clamp(0.9f * side, wMin + 0.56f, wMax - 0.56f);
            chosen = wallPt - dir * 0.025f + along * off; chosen.y = floorY + 1.75f;
            log.AppendLine($"- no free spot; using {off:F2} m along the wall at 1.75 m");
        }
        float scale = W / 900f;
        Hh = W * 330f / 900f;
        rt.SetPositionAndRotation(chosen, rot);
        rt.localScale = Vector3.one * scale;
        rt.sizeDelta = new Vector2(900, 330);
        // a bit more readable title for a board seen from a distance
        var title = cv.GetComponentsInChildren<TextMeshProUGUI>(true).FirstOrDefault(t => t.name == "Title");
        if (title) title.text = "<b>เครื่องมือ</b>   <size=78%><color=#6B7685>ซูม: ปุ่ม A/X (เข้า) · B/Y (ออก) บนคอนโทรลเลอร์ หรือกดปุ่มด้านล่าง</color></size>";
        // a thin frame so it reads as a board fixed on the wall
        var old = cv.Find("Content/WallFrame"); if (old) Object.DestroyImmediate(old.gameObject);
        var content = cv.Find("Content");
        if (content)
        {
            var fr = Img(content, "WallFrame", -14, -14, 928, 358, Hex("8A6A45"));
            fr.transform.SetAsFirstSibling();
        }
        log.AppendLine($"- board {W:F2} x {Hh:F2} m at {chosen:F2}, facing {(-dir)} (finger poke + laser: VRCanvas {(cv.GetComponent<VRCanvas>() != null)})");
        return cv;
    }

    static void EndButtons(ExamStationsController ctl)
    {
        var panels = new[] { ctl.panelAnthro, ctl.panelBP, ctl.panelBlood, ctl.panelAnalyzer, ctl.panelEMR }.Where(p => p).Distinct().ToList();
        foreach (var p in panels)
        {
            foreach (var o in p.GetComponentsInChildren<Transform>(true).Where(t => t.name == "EndExamBar" || t.name == "EndExamConfirm").ToList())
                if (o) Object.DestroyImmediate(o.gameObject);
            var oldC = p.GetComponent<EndExamButton>(); if (oldC) Object.DestroyImmediate(oldC);
            var rt = p.transform as RectTransform;
            if (!rt) { var cvc = p.GetComponentInChildren<Canvas>(true); rt = cvc ? cvc.transform as RectTransform : null; }
            if (!rt) { log.AppendLine($"- {p.name}: no rect"); continue; }
            Vector2 size = rt.rect.size;
            float px = rt.lossyScale.x;                     // metres per canvas unit
            float wPx = Mathf.Min(size.x * 0.86f, 0.40f / px), hPx = 0.072f / px;
            var bar = Rect(rt, "EndExamBar", (size.x - wPx) / 2f, size.y + 0.014f / px, wPx, hPx);
            var end = Btn(bar, "Btn_EndExam", 0, 0, wPx, hPx, "สิ้นสุดการตรวจร่างกาย", Red);
            var conf = Rect(rt, "EndExamConfirm", 0, 0, size.x, size.y + 0.014f / px + hPx).gameObject;
            var bg = Img(conf.transform, "Bg", 0, 0, size.x, size.y + 0.014f / px + hPx, new Color(0.99f, 0.98f, 0.95f, 0.98f));
            bg.raycastTarget = true;
            float ch = size.y + 0.014f / px + hPx, pad = size.x * 0.05f;
            var txt = Txt(conf.transform, "Text", pad, pad * 0.6f, size.x - 2 * pad, ch * 0.58f, "", Mathf.Max(14f, 0.022f / px), Ink, TextAlignmentOptions.TopLeft);
            txt.enableAutoSizing = true; txt.fontSizeMax = Mathf.Max(14f, 0.024f / px); txt.fontSizeMin = Mathf.Max(8f, 0.012f / px);
            float bw = (size.x - 3 * pad) / 2f, bh = Mathf.Min(ch * 0.26f, 0.075f / px), by = ch - bh - pad * 0.6f;
            var ok = Btn(conf.transform, "Btn_ConfirmEnd", pad, by, bw, bh, "ยืนยันสิ้นสุดการตรวจ", Red);
            var cancel = Btn(conf.transform, "Btn_Cancel", pad * 2 + bw, by, bw, bh, "กลับไปตรวจต่อ", Blue);
            conf.transform.SetAsLastSibling();
            var eb = p.AddComponent<EndExamButton>();
            eb.btnEnd = end; eb.btnConfirm = ok; eb.btnCancel = cancel; eb.confirmPage = conf; eb.txtConfirm = txt;
            conf.SetActive(false);
            var canvas = rt.GetComponentInParent<Canvas>(true);
            if (canvas && !canvas.GetComponent<GraphicRaycaster>()) canvas.gameObject.AddComponent<GraphicRaycaster>();
            if (canvas && !canvas.GetComponent<VRCanvas>()) canvas.gameObject.AddComponent<VRCanvas>();
            log.AppendLine($"- {p.name}: panel {size.x:F0}x{size.y:F0} px ({size.x * px:F2} x {size.y * px:F2} m), end button {wPx * px:F2} x {hPx * px:F2} m below it + confirmation over the panel");
        }
    }

    // ============================================================================================ play tests
    static int step; static double next; static StringBuilder plog; static string mode;
    const BindingFlags NP = BindingFlags.NonPublic | BindingFlags.Instance;

    [MenuItem("Tools/Claude Look/Fix5: play test (two crates, Scene 05 playing)")]
    static void PlayCrates() => StartPlay("crates");

    [MenuItem("Tools/Claude Look/Fix5: play test (end button, Scene 04 playing)")]
    static void PlayEnd() => StartPlay("end");

    static void StartPlay(string m)
    {
        if (!Application.isPlaying) { Debug.LogWarning("Enter Play mode first"); return; }
        mode = m; plog = new StringBuilder($"# Fix5 play test ({m})\n\n");
        step = 0; next = EditorApplication.timeSinceStartup + 1.0;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (!Application.isPlaying) { EditorApplication.update -= Tick; Flush(); return; }
        if (EditorApplication.timeSinceStartup < next) return;
        try { if (mode == "crates") Crates(); else End(); } catch (System.Exception e) { plog.AppendLine("EXCEPTION " + e); step = 99; }
        if (step >= 99) { EditorApplication.update -= Tick; Flush(); }
    }

    static void Flush()
    {
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText($"SceneCaptures/fix5_play_{mode}.md", plog.ToString()); Debug.Log(plog.ToString());
    }

    static void Crates()
    {
        switch (step)
        {
            case 0:
            {
                var f = Object.FindFirstObjectByType<PingPongAnswerFlow>();
                if (f) { AssessmentSession.SetSelected(PingPongSelector.PingPongColor.Yellow); typeof(PingPongAnswerFlow).GetMethod("LockAnswer", NP).Invoke(f, null); }
                plog.AppendLine($"- crates in scene: {HealthChoiceCrate.All.Count} ({string.Join(", ", HealthChoiceCrate.All.Select(c => c.kind + " " + c.transform.parent.name))})");
                var good = HealthChoiceCrate.All.First(c => c.kind == HealthChoiceCrate.Kind.Good);
                var bad = HealthChoiceCrate.All.First(c => c.kind == HealthChoiceCrate.Kind.Bad);
                // healthy → ควรทำ (+ 1 mistake), unhealthy → ไม่ควรทำ (+ 1 mistake)
                var toDo = new[] { "brown_rice", "water", "yoga_mat", "meditation_cushion", "postit_sleep", "soda" };
                var toNot = new[] { "cigarette", "beer_can", "fried_chicken", "postit_late_eating", "broccoli" };
                int placed = 0, caught = 0;
                var items = Object.FindObjectsByType<HealthChoiceItem>(FindObjectsSortMode.None);
                void Drop(string[] keys, HealthChoiceCrate cr)
                {
                    int i = 0;
                    foreach (var it in items.Where(x => keys.Contains(x.key)))
                    {
                        var np = cr.transform.position + cr.transform.right * ((i % 3 - 1) * 0.1f) + Vector3.up * (0.12f + 0.05f * (i / 3));
                        it.transform.SetParent(null, true);
                        it.rb.isKinematic = true; it.transform.position = np; it.rb.position = np;
                        i++; placed++;
                    }
                    Physics.SyncTransforms();
                    foreach (var it in items.Where(x => keys.Contains(x.key))) if (HealthChoiceCrate.TryCatch(it)) caught++;
                }
                Drop(toDo, good); Drop(toNot, bad);
                plog.AppendLine($"- placed {placed}, caught {caught}");
                plog.AppendLine($"- ควรทำ: {string.Join(", ", good.Items.Select(x => x.key))}");
                plog.AppendLine($"- ไม่ควรทำ: {string.Join(", ", bad.Items.Select(x => x.key))}");
                // taking one out of a crate and dropping it in the other crate
                var moved = bad.Items.FirstOrDefault(x => x.key == "broccoli");
                if (moved)
                {
                    bad.Remove(moved);
                    var np = good.transform.position + Vector3.up * 0.2f; moved.transform.position = np; moved.rb.position = np; Physics.SyncTransforms();
                    bool ok = HealthChoiceCrate.TryCatch(moved);
                    plog.AppendLine($"- broccoli moved from ไม่ควรทำ to ควรทำ: {ok} (now in {(moved.inCrate ? moved.inCrate.kind.ToString() : "none")})");
                }
                var cam = good.transform.position - good.transform.forward * 0.9f + Vector3.up * 0.75f + good.transform.right * 0.35f;
                ClaudeSceneCapture.Capture("SceneCaptures/fix5_play_crates.png", cam, Quaternion.LookRotation(good.transform.position + good.transform.right * 0.35f - cam), 65, GameObject.Find("XR Rig Advanced"));
                step = 1; next = EditorApplication.timeSinceStartup + 1.5; break;
            }
            case 1:
            {
                var hc = Object.FindFirstObjectByType<HealthChoiceAnswerFlow>();
                plog.AppendLine($"- flow crate {(hc.crate ? hc.crate.kind.ToString() : "null")} / crateBad {(hc.crateBad ? hc.crateBad.kind.ToString() : "null")}");
                hc.OnConfirmPressed();
                step = 2; next = EditorApplication.timeSinceStartup + 1; break;
            }
            case 2:
            {
                var hc = Object.FindFirstObjectByType<HealthChoiceAnswerFlow>();
                typeof(ConfirmDialog).GetMethod("Close", NP).Invoke(hc.dialog, new object[] { true });
                var s = HealthChoiceSession.Evaluate();
                plog.AppendLine($"- stored ควรทำ [{string.Join(",", HealthChoiceSession.Picked)}] ไม่ควรทำ [{string.Join(",", HealthChoiceSession.Rejected)}]");
                plog.AppendLine($"- score {s.Score}% (correct {s.Good}, wrong {s.Bad}, precision {s.Precision}%, groups {s.GroupsCovered}/{s.GroupsRequired} missing [{string.Join(",", s.MissingGroups)}])");
                plog.AppendLine($"  ควรทำ ✓ {string.Join(", ", s.DoRightNames)} | ✗ {string.Join(", ", s.DoWrongNames)}");
                plog.AppendLine($"  ไม่ควรทำ ✓ {string.Join(", ", s.NotDoRightNames)} | ✗ {string.Join(", ", s.NotDoWrongNames)}");
                step = 3; next = EditorApplication.timeSinceStartup + 6; break;
            }
            case 3:
            {
                plog.AppendLine($"- active scene now: {UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}");
                var r = Object.FindFirstObjectByType<ResultCaseController>();
                if (r) plog.AppendLine("- result tablet extra text:\n```\n" + (r.txtExtra ? r.txtExtra.text : "(none)") + "\n```");
                step = 99; break;
            }
        }
    }

    static void End()
    {
        switch (step)
        {
            case 0:
            {
                var bs = Object.FindObjectsByType<EndExamButton>(FindObjectsInactive.Include, FindObjectsSortMode.None);
                plog.AppendLine($"- station end buttons: {bs.Length} ({string.Join(", ", bs.Select(b => b.name))})");
                var tb = Object.FindFirstObjectByType<ExamToolbar>(FindObjectsInactive.Include);
                plog.AppendLine($"- wall board: {(tb ? tb.transform.position.ToString("F2") : "none")}, follows gaze: {(tb && tb.GetComponent<GazeFollowPanel>() != null)}");
                var eb = bs.FirstOrDefault();
                if (!eb) { step = 99; break; }
                eb.Ask();
                plog.AppendLine($"- Ask → confirm page {eb.confirmPage.activeSelf}; text: {eb.txtConfirm.text.Replace("\n", " / ")}");
                eb.Confirm();                                     // too soon: must be ignored
                plog.AppendLine($"- immediate confirm ignored: EndedEarly={ExamSession.EndedEarly}");
                step = 1; next = EditorApplication.timeSinceStartup + 1.0; break;
            }
            case 1:
            {
                var eb = Object.FindObjectsByType<EndExamButton>(FindObjectsInactive.Include, FindObjectsSortMode.None).First();
                eb.Cancel();
                plog.AppendLine($"- cancel → page {eb.confirmPage.activeSelf}, EndedEarly={ExamSession.EndedEarly}");
                eb.Ask();
                step = 2; next = EditorApplication.timeSinceStartup + 1.0; break;
            }
            case 2:
            {
                var eb = Object.FindObjectsByType<EndExamButton>(FindObjectsInactive.Include, FindObjectsSortMode.None).First();
                eb.Confirm();
                var c = ExamStationsController.Instance;
                plog.AppendLine($"- confirm → EndedEarly={ExamSession.EndedEarly} Finished={ExamSession.Finished} analysis open={(c && c.analysisPanel && c.analysisPanel.gameObject.activeSelf)}");
                step = 99; break;
            }
        }
    }

    // ============================================================================================ helpers
    static IEnumerable<Transform> All() => UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true));
    static Transform Find(string name) => All().FirstOrDefault(t => t.name == name);

    static Bounds B(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>(true).Where(r => !r.GetComponentInParent<Canvas>(true) && !(r is LineRenderer)).ToArray();
        if (rs.Length == 0) return new Bounds(t.position, Vector3.zero);
        var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
    }

    static Canvas WorldCanvas(string name, Transform parent, Vector3 pos, Quaternion rot, float w, float h, float scale)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        if (parent) go.transform.SetParent(parent, false);
        var cv = go.AddComponent<Canvas>(); cv.renderMode = RenderMode.WorldSpace;
        go.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 10;
        var rt = (RectTransform)go.transform; rt.sizeDelta = new Vector2(w, h);
        rt.SetPositionAndRotation(pos, rot);
        var ls = parent ? parent.lossyScale : Vector3.one;
        rt.localScale = new Vector3(scale / ls.x, scale / ls.y, scale / ls.z);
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

    static Button Btn(Transform parent, string name, float x, float y, float w, float h, string label, Color col)
    {
        float pad = Mathf.Min(w, h) * 0.12f;
        var halo = Img(parent, "Glow_" + name, x - pad, y - pad, w + 2 * pad, h + 2 * pad, Glow); halo.sprite = sHalo; halo.type = Image.Type.Sliced; halo.pixelsPerUnitMultiplier = 1.4f;
        var img = Img(parent, name, x, y, w, h, col);
        img.raycastTarget = true;
        var b = img.gameObject.AddComponent<Button>();
        b.colors = new ColorBlock { normalColor = Color.white, highlightedColor = Color.white, pressedColor = new Color(0.85f, 0.85f, 0.85f), selectedColor = Color.white, disabledColor = Color.white, colorMultiplier = 1, fadeDuration = 0.08f };
        var poke = new GameObject("PokeCollider", typeof(RectTransform)).transform as RectTransform;
        poke.SetParent(img.transform, false); poke.anchorMin = poke.anchorMax = new Vector2(0.5f, 0.5f); poke.sizeDelta = new Vector2(w, h);
        var bc = poke.gameObject.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(w, h, h * 0.45f); bc.center = new Vector3(0, 0, -h * 0.11f);
        var u = poke.gameObject.AddComponent<UIButtonCollider>(); u.CanBeHeldDown = false;
        var vp = img.gameObject.AddComponent<VRPokeButton>(); vp.glow = halo; vp.glowColor = new Color(Glow.r, Glow.g, Glow.b, 1f);
        vp.SetBaseColor(col);
        var t = Txt(b.transform, "Label", 8, 0, w - 16, h, "<b>" + label + "</b>", h * 0.42f, Color.white, TextAlignmentOptions.Center);
        t.enableAutoSizing = true; t.fontSizeMax = h * 0.46f; t.fontSizeMin = h * 0.18f;
        return b;
    }

    static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }

    static void Cap(string file, Vector3 eye, Vector3 target, float fov, Transform rig)
    {
        try { ClaudeSceneCapture.Capture(System.IO.Path.Combine(OutDir, file), eye, Quaternion.LookRotation(target - eye), fov, rig ? rig.gameObject : null); log.AppendLine($"- capture {file}"); }
        catch (System.Exception e) { log.AppendLine($"- capture {file} failed {e.Message}"); }
    }

    static void Write(string file) { File.WriteAllText(System.IO.Path.Combine(OutDir, file), log.ToString()); Debug.Log(log.ToString()); }
}
