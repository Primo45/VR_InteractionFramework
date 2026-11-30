// Translates the game's TextMeshPro UI texts (outside the VRIF rig) to Thai in every Build Settings scene,
// switches them to the Thai Text Care "Mitr-Regular SDF" font and adds ThaiTextNurse (Thai word wrapping).
// Menu: Tools > Claude > Thai Text: Translate Scenes to Thai
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using PhEngine.ThaiTextCare;

public static class ClaudeThaiLocalizeScenes
{
    const string FontPath = "Packages/com.phengine.thaitextcare/Examples/Fonts/Mitr-Regular SDF.asset";

    // English (as stored in scenes, trimmed) -> Thai
    static readonly Dictionary<string, string> Map = new Dictionary<string, string>
    {
        { "PingPong 7 Colors\nDisease Risk Assessment System", "ระบบประเมินความเสี่ยงของโรค\nด้วยปิงปอง 7 สี" },
        { "Log in", "เข้าสู่ระบบ" },
        { "Login", "เข้าสู่ระบบ" },
        { "Create Account", "สมัครสมาชิก" },
        { "Register", "สมัครสมาชิก" },
        { "Input Username...", "กรอกชื่อผู้ใช้..." },
        { "Input Password...", "กรอกรหัสผ่าน..." },
        { "Create Username...", "ตั้งชื่อผู้ใช้..." },
        { "Create Password...", "ตั้งรหัสผ่าน..." },
        { "Submit", "ยืนยัน" },
        { "Back", "ย้อนกลับ" },
        { "Next", "ถัดไป" },
        { "Tutorial", "วิธีการเล่น" },
        { "Start", "เริ่มเล่น" },
        { "\"Select the Patient's Ping Pong Color Category\"", "เลือกกลุ่มสีปิงปองของผู้ป่วย" },
        { "Button", "สีขาว" },
        { "<color=#AAAAAA><b>[ SELECT A COLOR BALL ]</b></color>", "<color=#AAAAAA><b>[ เลือกลูกปิงปอง ]</b></color>" },
        { "Click on any color ball above to view its category criteria, clinical status, and health advice.",
          "แตะลูกปิงปองสีใดก็ได้ด้านบน เพื่อดูเกณฑ์ของกลุ่ม สถานะทางคลินิก และคำแนะนำด้านสุขภาพ" },
        { "[ PATIENT MEDICAL HISTORY ]", "[ ประวัติผู้ป่วย ]" },
        { "Assessment Failed", "การประเมินไม่ผ่าน" },
        { "Start New Game", "เริ่มเกมใหม่" },
        { "Exit", "ออกจากเกม" },
        { "Note : Incorrect \"3E 3R\" health advice provided to the patient",
          "หมายเหตุ : ให้คำแนะนำด้านสุขภาพตามหลัก \"3อ. 3ลด\" แก่ผู้ป่วยไม่ถูกต้อง" },
        // previous translation (3อ. 2ส.) -> corrected (3อ. 3ลด)
        { "หมายเหตุ : ให้คำแนะนำด้านสุขภาพตามหลัก \"3อ. 2ส.\" แก่ผู้ป่วยไม่ถูกต้อง",
          "หมายเหตุ : ให้คำแนะนำด้านสุขภาพตามหลัก \"3อ. 3ลด\" แก่ผู้ป่วยไม่ถูกต้อง" },
    };

    [MenuItem("Tools/Claude/Thai Text: Translate Scenes to Thai")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        if (font == null) { EditorUtility.DisplayDialog("Thai", "ไม่พบฟอนต์ Mitr ของ Thai Text Care", "OK"); return; }

        string prev = EditorSceneManager.GetActiveScene().path;
        int translated = 0, styled = 0;
        var untranslated = new List<string>();

        foreach (var s in EditorBuildSettings.scenes)
        {
            if (!s.enabled) continue;
            var scene = EditorSceneManager.OpenScene(s.path, OpenSceneMode.Single);
            bool dirty = false;
            foreach (var root in scene.GetRootGameObjects())
            {
                if (root.name.StartsWith("XR Rig")) continue; // VRIF rig debug/demo UI is left as is

                foreach (var input in root.GetComponentsInChildren<TMP_InputField>(true))
                {
                    Undo.RecordObject(input, "Thai font");
                    input.fontAsset = font;
                    EditorUtility.SetDirty(input);
                }

                foreach (var t in root.GetComponentsInChildren<TMP_Text>(true))
                {
                    Undo.RecordObject(t, "Thai text");
                    string key = (t.text ?? "").Replace("\r", "").Trim();
                    if (Map.TryGetValue(key, out var th))
                    {
                        t.text = th;
                        translated++;
                    }
                    else if (key.Length > 0 && key != "​" && System.Text.RegularExpressions.Regex.IsMatch(key, "[A-Za-z]{3,}"))
                    {
                        untranslated.Add(scene.name + ": " + t.name + " = " + key);
                    }

                    t.font = font;
                    if (t.GetComponentInParent<TMP_InputField>(true) == null && !t.enableAutoSizing && t.fontSize >= 20)
                    {
                        // Thai lines can be longer than the English ones: shrink instead of overflowing
                        t.fontSizeMax = t.fontSize;
                        t.fontSizeMin = Mathf.Max(10f, t.fontSize * 0.55f);
                        t.enableAutoSizing = true;
                    }
                    bool inInput = t.GetComponentInParent<TMP_InputField>(true) != null;
                    var nurse = t.GetComponent<ThaiTextNurse>();
                    if (inInput)
                    {
                        // Plugin note: ThaiTextNurse breaks the caret position inside TMP_InputField
                        if (nurse != null) Undo.DestroyObjectImmediate(nurse);
                    }
                    else if (nurse == null) Undo.AddComponent<ThaiTextNurse>(t.gameObject);

                    if (t.name == "Title_Text" && scene.name == "Scene_00_Launcher")
                    {
                        // Launcher title: two fixed lines, shrink to fit instead of wrapping into 3 lines
                        t.text = "ปิงปอง 7 สี\nระบบประเมินความเสี่ยงของโรค";
                        t.enableWordWrapping = false;
                        t.enableAutoSizing = true;
                        t.fontSizeMax = 45f;
                        t.fontSizeMin = 18f;
                        t.verticalAlignment = VerticalAlignmentOptions.Middle;
                    }
                    t.ForceMeshUpdate();
                    EditorUtility.SetDirty(t);
                    styled++;
                    dirty = true;
                }
            }
            if (dirty) { EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); }
        }

        if (!string.IsNullOrEmpty(prev)) EditorSceneManager.OpenScene(prev, OpenSceneMode.Single);
        Debug.Log($"[ThaiText] translated {translated} texts, set Mitr + ThaiTextNurse on {styled} texts." +
                  (untranslated.Count > 0 ? "\nNot in map:\n" + string.Join("\n", untranslated) : ""));
    }
}
