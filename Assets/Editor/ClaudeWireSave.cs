// Wires the "Btn_SaveExam" buttons the user added to the station panels (Scene 04): label "บันทึกข้อมูล",
// SaveExamButton on the bar (saves every measurement that is ready), and a feedback line under the button.
// Menus: Tools > Claude Look > Fix5: wire save buttons (Scene 04)
//        Tools > Claude Look > Fix5: play test (save button, Scene 04 playing)
using System.IO;
using Path = System.IO.Path;
using System.Linq;
using System.Text;
using TMPro;
using PhEngine.ThaiTextCare;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class ClaudeWireSave
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    static string OutDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    [MenuItem("Tools/Claude Look/Fix5: wire save buttons (Scene 04)")]
    public static void Wire()
    {
        var log = new StringBuilder("# Fix5: wire save buttons (Scene 04)\n\n");
        Directory.CreateDirectory(OutDir);
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.path != Scene04)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            scene = EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);
        }
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        var btns = all.Where(t => t.name == "Btn_SaveExam").ToList();
        log.AppendLine($"- Btn_SaveExam found: {btns.Count}");
        Transform firstBar = null;
        foreach (var bt in btns)
        {
            var b = bt.GetComponent<Button>();
            var bar = bt.parent;
            if (!b || !bar) { log.AppendLine($"  - {PathOf(bt)}: no Button / parent"); continue; }
            if (!firstBar) firstBar = bar;
            // label
            var label = bt.GetComponentsInChildren<TextMeshProUGUI>(true).FirstOrDefault(t => t.name == "Label");
            if (!label) label = bt.GetComponentInChildren<TextMeshProUGUI>(true);
            if (label) { label.text = "<b>บันทึกข้อมูล</b>"; EditorUtility.SetDirty(label); }
            // no listeners copied from the end button
            b.onClick.RemoveAllListeners();
            for (int i = b.onClick.GetPersistentEventCount() - 1; i >= 0; i--) UnityEditor.Events.UnityEventTools.RemovePersistentListener(b.onClick, i);
            // feedback line under the button
            var old = bar.Find("SaveFeedback"); if (old) Object.DestroyImmediate(old.gameObject);
            var fb = new GameObject("SaveFeedback", typeof(RectTransform)); fb.layer = bar.gameObject.layer;
            var rt = (RectTransform)fb.transform; rt.SetParent(bar, false);
            var brt = (RectTransform)bt;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.pivot = new Vector2(0.5f, 1f);
            float bw = Mathf.Max(brt.rect.width, 400f), bh = brt.rect.height;
            rt.anchoredPosition = brt.anchoredPosition + new Vector2(0, -bh / 2f - 8f);
            rt.sizeDelta = new Vector2(bw * 1.6f, bh * 1.5f);
            var tx = fb.AddComponent<TextMeshProUGUI>();
            if (label) tx.font = label.font;
            tx.fontSize = bh * 0.32f; tx.enableAutoSizing = true; tx.fontSizeMax = bh * 0.34f; tx.fontSizeMin = bh * 0.16f;
            tx.color = new Color(0.12f, 0.15f, 0.2f); tx.alignment = TextAlignmentOptions.Top; tx.richText = true; tx.raycastTarget = false;
            tx.textWrappingMode = TextWrappingModes.Normal; tx.text = "";
            fb.AddComponent<ThaiTextNurse>();
            // behaviour
            var sb = bar.GetComponent<SaveExamButton>(); if (!sb) sb = bar.gameObject.AddComponent<SaveExamButton>();
            sb.button = b; sb.feedback = tx;
            EditorUtility.SetDirty(sb);
            var panel = bt.GetComponentsInParent<Transform>(true).FirstOrDefault(t => t.name.StartsWith("Station"));
            log.AppendLine($"  - {PathOf(bt)} (panel {(panel ? panel.name : "-")}): label บันทึกข้อมูล, size {brt.rect.width:F0}x{bh:F0}, feedback under it");
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        if (firstBar)
        {
            try
            {
                var cs = new Vector3[4]; ((RectTransform)firstBar).GetWorldCorners(cs);
                var c = (cs[0] + cs[2]) / 2f; var f = firstBar.forward;
                var fbT = firstBar.Find("SaveFeedback").GetComponent<TextMeshProUGUI>();
                fbT.text = "<color=#28A862><b>บันทึกแล้ว:</b></color> น้ำหนัก/ส่วนสูง\n<color=#E05A38>ยังไม่มีค่าให้บันทึก:</color> ความดันโลหิต";
                var rig = all.FirstOrDefault(t => t.name == "XR Rig Advanced");
                ClaudeSceneCapture.Capture(Path.Combine(OutDir, "fix5_save_button.png"), c - f * 0.75f + Vector3.up * 0.1f, Quaternion.LookRotation(c - (c - f * 0.75f + Vector3.up * 0.1f)), 60f, rig ? rig.gameObject : null);
                fbT.text = "";
                log.AppendLine("- capture fix5_save_button.png (feedback shown for the picture only)");
            }
            catch (System.Exception e) { log.AppendLine("- capture failed " + e.Message); }
        }
        File.WriteAllText(Path.Combine(OutDir, "fix5_save_wire.md"), log.ToString());
        Debug.Log(log.ToString());
    }

    static string PathOf(Transform t) { var s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }

    // ---------------------------------------------------------------------------------------------- play test
    static int step; static double next; static StringBuilder plog;

    [MenuItem("Tools/Claude Look/Fix5: play test (save button, Scene 04 playing)")]
    static void Play()
    {
        if (!Application.isPlaying) { Debug.LogWarning("Enter Play mode first"); return; }
        plog = new StringBuilder("# Fix5 play test (save button)\n\n");
        step = 0; next = EditorApplication.timeSinceStartup + 1;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
    }

    static void Tick()
    {
        if (!Application.isPlaying || EditorApplication.timeSinceStartup < next) { if (!Application.isPlaying) EditorApplication.update -= Tick; return; }
        try
        {
            var sb = Object.FindObjectsByType<SaveExamButton>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (step == 0)
            {
                plog.AppendLine($"- save buttons: {sb.Length}; patient {ExamSession.PatientCode}, needs BP {ExamSession.NeedsBP}, needs blood {ExamSession.NeedsBlood}");
                sb[0].Save();
                plog.AppendLine($"- nothing measured → '{sb[0].feedback.text.Replace("\n", " / ")}', AnthroSaved={ExamSession.AnthroSaved}");
                ExamSession.WeightMeasured = true; ExamSession.HeightMeasured = true;     // as if the scale and stadiometer were used
                sb[0].Save();
                plog.AppendLine($"- weight+height measured → '{sb[0].feedback.text.Replace("\n", " / ")}', AnthroSaved={ExamSession.AnthroSaved}");
                sb[0].Save();
                plog.AppendLine($"- pressed again → '{sb[0].feedback.text.Replace("\n", " / ")}'");
                step = 99;
            }
        }
        catch (System.Exception e) { plog.AppendLine("EXCEPTION " + e); step = 99; }
        if (step >= 99)
        {
            EditorApplication.update -= Tick;
            File.WriteAllText(Path_(OutDir, "fix5_play_save.md"), plog.ToString()); Debug.Log(plog.ToString());
        }
    }

    static string Path_(string a, string b) => System.IO.Path.Combine(a, b);
}
