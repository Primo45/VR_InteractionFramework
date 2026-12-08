// Scene 03 Tutorial: the "วิธีการเล่น" screen on the PC monitor.
//  - removes the click-to-zoom (CanvasZoomOnClick) and its hint line; the screen is simply bigger instead
//  - fills the screen with the how-to-play guide (Thai, framed boxes) using clones of the existing title text,
//    so the same font and the same Thai text component are used (vowels / tone marks stay in place)
//  - a normal, big "เริ่มเล่น" button (same button component and click event as before)
// Menu: Tools > Claude Tutorial > Tutorial screen: bigger + how to play (Scene 03)
// Log + pictures: SceneCaptures/tutorial_screen.md, tutorial_screen.png, tutorial_screen_close.png
using System.IO;
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class ClaudeTutorialScreen
{
    const string ScenePath = "Assets/_Scenes/Scene_03_Tutorial.unity";
    const float CanvasWidthM = 0.92f;          // was 0.56 m
    static readonly Color Box = new Color(0.13f, 0.17f, 0.26f, 1f);
    static readonly Color Edge = new Color(0.36f, 0.62f, 1f, 1f);
    static readonly Color Head = new Color(1f, 0.83f, 0.35f, 1f);
    static readonly Color Body = new Color(0.95f, 0.96f, 0.98f, 1f);

    [MenuItem("Tools/Claude Tutorial/Tutorial screen: bigger + how to play (Scene 03)")]
    static void Run()
    {
        if (Application.isPlaying) { Debug.LogWarning("Stop Play mode first"); return; }
        var log = new StringBuilder("# Tutorial screen\n\n");
        var scene = EditorSceneManager.GetActiveScene();
        if (scene.path != ScenePath) { EditorSceneManager.SaveOpenScenes(); scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single); }
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        var panel = all.FirstOrDefault(t => t.name == "Tutorial_Panel") as RectTransform;
        var canvasT = panel ? panel.parent as RectTransform : null;
        var title = panel ? panel.Find("Title_Text") : null;
        var start = panel ? panel.Find("Btn_Start") as RectTransform : null;
        if (!panel || !canvasT || !title || !start) { log.AppendLine("- tutorial screen parts missing"); Save(log); return; }

        // 1) no click-to-zoom
        var zoom = canvasT.GetComponent<CanvasZoomOnClick>();
        if (zoom) { Undo.DestroyObjectImmediate(zoom); log.AppendLine("- click-to-zoom removed"); }
        var hint = canvasT.Find("ZoomHint");
        if (hint && hint.gameObject.activeSelf) { Undo.RecordObject(hint.gameObject, "tutorial"); hint.gameObject.SetActive(false); log.AppendLine("- zoom hint hidden"); }

        // 2) bigger screen: same centre height of the bottom edge, a little in front of the monitor glass
        Undo.RecordObject(canvasT, "tutorial");
        float oldW = canvasT.rect.width * canvasT.lossyScale.x;
        var oldBottom = canvasT.TransformPoint(new Vector3(0, canvasT.rect.yMin, 0));
        float k = CanvasWidthM / Mathf.Max(0.01f, oldW);
        canvasT.localScale *= k;
        var newBottom = canvasT.TransformPoint(new Vector3(0, canvasT.rect.yMin, 0));
        canvasT.position += new Vector3(0, oldBottom.y - newBottom.y, 0) - canvasT.forward * 0.02f;
        log.AppendLine($"- screen {oldW:F2} m → {canvasT.rect.width * canvasT.lossyScale.x:F2} m wide, {canvasT.rect.height * canvasT.lossyScale.y:F2} m high, centre {canvasT.position:F2}");

        // 3) layout of the panel
        foreach (Transform c in panel.Cast<Transform>().ToList()) if (c.name.StartsWith("HowTo_")) Undo.DestroyObjectImmediate(c.gameObject);
        var titleRt = (RectTransform)title;
        Undo.RecordObject(titleRt, "tutorial");
        titleRt.anchorMin = titleRt.anchorMax = new Vector2(0.5f, 1f); titleRt.pivot = new Vector2(0.5f, 1f);
        titleRt.localScale = Vector3.one; titleRt.sizeDelta = new Vector2(1100, 64); titleRt.anchoredPosition = new Vector2(0, -14);
        var tt = title.GetComponent<TextMeshProUGUI>();
        Undo.RecordObject(tt, "tutorial");
        tt.margin = Vector4.zero; tt.text = "วิธีการเล่น"; tt.fontSize = 48; tt.enableAutoSizing = false; tt.alignment = TextAlignmentOptions.Center; tt.color = Color.white;

        var sub = Text(panel, title, "HowTo_Subtitle", new Vector2(0, -78), new Vector2(1120, 40), 22, Edge, TextAlignmentOptions.Center,
            "คุณคือพยาบาลคัดกรองเบาหวาน ความดันโลหิตสูง ไขมันในเลือดผิดปกติ · 1 รอบ = ผู้ป่วย 10 เคส");

        // two columns of framed boxes (panel is 1200 × 800, top-left origin used below)
        float colW = 566, gap = 14, top = -126;
        float xL = -colW / 2 - gap / 2, xR = colW / 2 + gap / 2;
        float y = top;
        y = BoxAt(panel, title, "HowTo_Controls", xL, y, colW, 170, "การควบคุม (Meta Quest 3)",
            "• ชี้เลเซอร์ แล้วกดไกนิ้วชี้ (Trigger) = กดปุ่ม\n• กำมือ (Grip) = หยิบ / ถืออุปกรณ์\n• ก้านโยกซ้าย = เดิน · ก้านโยกขวา = หันตัว\n• กด A/X ค้าง = ขยับเข้าใกล้ · B/Y ค้าง = ถอยกลับ") - gap;
        y = BoxAt(panel, title, "HowTo_Step1", xL, y, colW, 112, "ขั้นที่ 1  ซักประวัติ",
            "นั่งคุยกับผู้ป่วยที่โต๊ะแพทย์ เลือกคำถามในแฟ้มประวัติให้ครบ 6 หัวข้อ แล้วกดบันทึกทีละหัวข้อ (บันทึกแล้วแก้ไม่ได้)") - gap;
        BoxAt(panel, title, "HowTo_Step2", xL, y, colW, (y + 668f), "ขั้นที่ 2  ตรวจร่างกาย",
            "เดินไปทีละสถานี แผงคำแนะนำจะขึ้นเอง\n1. ชั่งน้ำหนัก + วัดส่วนสูง (ดู BMI ที่แท็บเล็ต)\n2. วัดความดันโลหิต 2 ครั้ง\n3. เจาะเลือด: ถุงมือ → รัดแขน → แอลกอฮอล์ → เจาะ → ติดฉลาก → ทิ้งเข็ม\n4. ใส่หลอดเลือดในเครื่องวิเคราะห์ แล้วบันทึกผล\nจบแล้วกด \"สิ้นสุดการตรวจร่างกาย\"");

        y = top;
        y = BoxAt(panel, title, "HowTo_Step3", xR, y, colW, 150, "ขั้นที่ 3  ประเมินด้วยปิงปอง 7 สี",
            "ดูผลซักประวัติและผลตรวจ แล้วหยิบลูกปิงปองสีที่ตรงกับระดับความเสี่ยงของผู้ป่วยใส่โถ จากนั้นกด \"ยืนยันคำตอบ\"") - gap;
        y = BoxAt(panel, title, "HowTo_Step4", xR, y, colW, 158, "ขั้นที่ 4  ห้อง 3อ. 3ลด",
            "หยิบสิ่งของบนโต๊ะใส่ลัง \"ควรทำ\" หรือ \"ไม่ควรทำ\" ให้เหมาะกับผู้ป่วยรายนี้ แล้วกด \"ยืนยันคำตอบ\"") - gap;
        BoxAt(panel, title, "HowTo_Result", xR, y, colW, (y + 668f), "ผลการประเมิน",
            "ดูคะแนนและคำแนะนำของเคสนี้ แล้วไปผู้ป่วยรายถัดไป\nคะแนน: ซักประวัติ 30% · ปิงปอง 40% · 3อ. 3ลด 30%\nครบ 10 เคส จะแสดงผลสรุปทั้งรอบ");

        // 4) a normal, big start button at the bottom (same Button + same click event)
        Undo.RecordObject(start, "tutorial");
        start.anchorMin = start.anchorMax = new Vector2(0.5f, 0f); start.pivot = new Vector2(0.5f, 0f);
        start.localScale = Vector3.one; start.sizeDelta = new Vector2(320, 64); start.anchoredPosition = new Vector2(0, 26);
        start.SetAsLastSibling();
        var img = start.GetComponent<Image>();
        if (img) { Undo.RecordObject(img, "tutorial"); img.color = new Color(0.16f, 0.66f, 0.38f, 1f); }
        var st = start.GetComponentInChildren<TextMeshProUGUI>(true);
        if (st)
        {
            Undo.RecordObject(st.rectTransform, "tutorial"); Undo.RecordObject(st, "tutorial");
            st.rectTransform.localScale = Vector3.one; st.rectTransform.anchorMin = Vector2.zero; st.rectTransform.anchorMax = Vector2.one;
            st.rectTransform.offsetMin = st.rectTransform.offsetMax = Vector2.zero;
            st.text = "เริ่มเล่น"; st.fontSize = 34; st.enableAutoSizing = false; st.color = Color.white; st.alignment = TextAlignmentOptions.Center;
        }
        log.AppendLine("- how-to-play boxes: controls, steps 1-4, result; start button 320 × 64 (was 160 × 30)");
        log.AppendLine($"- start button click events: {start.GetComponent<Button>()?.onClick.GetPersistentEventCount()}");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine("- Scene 03 saved");

        // pictures from the player's seat
        var eyeT = all.FirstOrDefault(t => t.name == "CenterEyeAnchor");
        var rig = all.FirstOrDefault(t => t.name == "XR Rig Advanced");
        Vector3 c0 = canvasT.position;
        Vector3 eye = eyeT ? eyeT.position : c0 - canvasT.forward * 0.75f;
        if (Vector3.Distance(eye, c0) > 2.5f || Vector3.Distance(eye, c0) < 0.2f) eye = c0 - canvasT.forward * 0.75f;
        log.AppendLine($"- eye {eye:F2}, distance to screen {Vector3.Distance(eye, c0):F2} m");
        var outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        try
        {
            ClaudeSceneCapture.Capture(Path.Combine(outDir, "tutorial_screen.png"), eye, Quaternion.LookRotation(c0 - eye), 90f, rig ? rig.gameObject : null);
            var close = c0 - canvasT.forward * 0.62f;
            ClaudeSceneCapture.Capture(Path.Combine(outDir, "tutorial_screen_close.png"), close, Quaternion.LookRotation(c0 - close), 75f, rig ? rig.gameObject : null);
        }
        catch (System.Exception e) { log.AppendLine("- picture failed: " + e.Message); }
        Save(log);
    }

    // a framed box: frame (Image) + inner fill + header + body text, top-left at (x - w/2, yTop) in panel space (top anchored)
    static float BoxAt(RectTransform panel, Transform template, string name, float xCentre, float yTop, float w, float h, string head, string body)
    {
        var frame = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        Undo.RegisterCreatedObjectUndo(frame, "tutorial");
        var fr = frame.GetComponent<RectTransform>(); fr.SetParent(panel, false);
        fr.anchorMin = fr.anchorMax = new Vector2(0.5f, 1f); fr.pivot = new Vector2(0.5f, 1f);
        fr.sizeDelta = new Vector2(w, h); fr.anchoredPosition = new Vector2(xCentre, yTop);
        var fi = frame.GetComponent<Image>(); fi.color = Edge; fi.raycastTarget = false;
        var inner = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var ir = inner.GetComponent<RectTransform>(); ir.SetParent(fr, false);
        ir.anchorMin = Vector2.zero; ir.anchorMax = Vector2.one; ir.offsetMin = new Vector2(3, 3); ir.offsetMax = new Vector2(-3, -3);
        var ii = inner.GetComponent<Image>(); ii.color = Box; ii.raycastTarget = false;
        var bar = new GameObject("HeadBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        var br = bar.GetComponent<RectTransform>(); br.SetParent(fr, false);
        br.anchorMin = new Vector2(0, 1); br.anchorMax = new Vector2(1, 1); br.pivot = new Vector2(0.5f, 1);
        br.sizeDelta = new Vector2(-6, 38); br.anchoredPosition = new Vector2(0, -3);
        var bi = bar.GetComponent<Image>(); bi.color = new Color(0.2f, 0.32f, 0.55f, 1f); bi.raycastTarget = false;
        Text(fr, template, "Head", new Vector2(0, -3), new Vector2(w - 28, 38), 25, Head, TextAlignmentOptions.MidlineLeft, head, stretch: true);
        var bt = Text(fr, template, "Body", new Vector2(0, -46), new Vector2(w - 28, h - 54), 21, Body, TextAlignmentOptions.TopLeft, body, stretch: true);
        bt.enableAutoSizing = true; bt.fontSizeMin = 16; bt.fontSizeMax = 21;
        bt.lineSpacing = 2;
        return yTop - h;
    }

    // a clone of the scene's own title text (same font, same Thai text component)
    static TextMeshProUGUI Text(Transform parent, Transform template, string name, Vector2 pos, Vector2 size, float fontSize, Color color,
        TextAlignmentOptions align, string text, bool stretch = false)
    {
        var go = Object.Instantiate(template.gameObject, parent, false);
        Undo.RegisterCreatedObjectUndo(go, "tutorial");
        go.name = name;
        go.SetActive(true);
        var r = go.GetComponent<RectTransform>();
        r.localScale = Vector3.one; r.localRotation = Quaternion.identity;
        if (stretch) { r.anchorMin = new Vector2(0, 1); r.anchorMax = new Vector2(1, 1); r.pivot = new Vector2(0.5f, 1); r.sizeDelta = new Vector2(-28, size.y); r.anchoredPosition = pos; }
        else { r.anchorMin = r.anchorMax = new Vector2(0.5f, 1f); r.pivot = new Vector2(0.5f, 1f); r.sizeDelta = size; r.anchoredPosition = pos; }
        var t = go.GetComponent<TextMeshProUGUI>();
        t.text = text; t.fontSize = fontSize; t.enableAutoSizing = false; t.color = color; t.alignment = align;
        t.textWrappingMode = TextWrappingModes.Normal; t.overflowMode = TextOverflowModes.Overflow; t.raycastTarget = false;
        t.fontStyle = FontStyles.Normal;
        t.margin = Vector4.zero;          // the template title had margins that pushed every clone sideways
        return t;
    }

    static void Save(StringBuilder log)
    {
        var outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        Directory.CreateDirectory(outDir);
        File.WriteAllText(Path.Combine(outDir, "tutorial_screen.md"), log.ToString());
        Debug.Log(log.ToString());
    }
}
