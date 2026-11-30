// Thai text for TextMeshPro using the existing open-source plugin "Thai Text Care for Unity" (MIT)
// https://github.com/phanphantz/ThaiTextCare-for-Unity  — embedded at Packages/com.phengine.thaitextcare
// This only wires the plugin up (nothing re-implemented):
//  1) runs the plugin's ThaiFontDoctor preset (Examples/ThaiFontDoctor.asset) on its Thai font (Mitr-Regular SDF)
//     -> glyph-pair adjustments so upper vowels / tone marks don't sink into or float above each other
//  2) adds that font to TMP Settings' global fallback list, so every TextMeshPro text can show Thai
//  3) renders a test image to SceneCaptures/ThaiText_Test.png
// Menu: Tools > Claude > Thai Text: Setup (Thai Text Care)
using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeThaiTextSetup
{
    const string Pkg = "Packages/com.phengine.thaitextcare";
    const string FontPath = Pkg + "/Examples/Fonts/Mitr-Regular SDF.asset";
    const string DoctorPath = Pkg + "/Examples/ThaiFontDoctor.asset";
    const string Test = "ภาษาไทย ปิ่น อื้อ จี๊ด ปั้น ตั๊ก ป้า สิทธิ์ ฎุ ฐู\nกลุ่มผู้ป่วยโรคแทรกซ้อน · กลุ่มผู้ป่วยเฝ้าระวัง\nปิงปองลงโหลนี้ · หยิบใหม่ · ถัดไป";

    [MenuItem("Tools/Claude/Thai Text: Setup (Thai Text Care)")]
    public static void Run()
    {
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        var doctor = AssetDatabase.LoadAssetAtPath<ScriptableObject>(DoctorPath);
        if (!font || !doctor) { EditorUtility.DisplayDialog("Thai Text", "ไม่พบปลั๊กอิน Thai Text Care ใน Packages/\nลอง Assets > Refresh แล้วรันใหม่", "OK"); return; }

        // make sure every Thai glyph is in the font asset, then let the plugin apply its adjustments
        font.TryAddCharacters(Enumerable.Range(0x0E01, 0x0E5B - 0x0E01 + 1).Select(c => (char)c).Aggregate("", (s, c) => s + c) + "◌", out _);
        var so = new SerializedObject(doctor);
        so.FindProperty("fontAsset").objectReferenceValue = font;
        so.ApplyModifiedPropertiesWithoutUndo();
        var apply = doctor.GetType().GetMethod("ApplyModifications");
        apply.Invoke(doctor, null);
        EditorUtility.SetDirty(font);

        // global fallback: any TMP text (default LiberationSans etc.) falls back to the Thai font for Thai characters
        var settings = TMP_Settings.instance;
        var sset = new SerializedObject(settings);
        var list = sset.FindProperty("m_fallbackFontAssets");
        bool has = false;
        for (int i = 0; i < list.arraySize; i++) if (list.GetArrayElementAtIndex(i).objectReferenceValue == font) has = true;
        if (!has) { list.InsertArrayElementAtIndex(0); list.GetArrayElementAtIndex(0).objectReferenceValue = font; }
        sset.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(settings);
        AssetDatabase.SaveAssets();

        RenderTest(font);
        Debug.Log("[ThaiText] Thai Text Care set up: Mitr-Regular SDF fixed by ThaiFontDoctor + added to TMP global fallback");
    }

    static void RenderTest(TMP_FontAsset thai)
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        string back = EditorSceneManager.GetActiveScene().path;
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camGo = new GameObject("cam"); var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.97f, 0.96f, 0.93f);
        cam.orthographic = true; cam.orthographicSize = 3.2f; cam.transform.position = new Vector3(0, 0, -10);
        var def = TMP_Settings.defaultFontAsset;
        Make("วิธีที่ 1: ฟอนต์หลักของโปรเจกต์ + fallback ไทย  (" + (def ? def.name : "default") + ")\n" + Test, def, new Vector3(0, 1.55f, 0));
        Make("วิธีที่ 2: ใช้ฟอนต์ Mitr โดยตรง\n" + Test, thai, new Vector3(0, -1.65f, 0));
        var rt = new RenderTexture(1800, 1000, 24) { antiAliasing = 4 };
        cam.aspect = 1.8f; cam.targetTexture = rt; cam.Render();
        RenderTexture.active = rt; var tex = new Texture2D(1800, 1000, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1800, 1000), 0, 0); tex.Apply(); RenderTexture.active = null;
        string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "SceneCaptures")); Directory.CreateDirectory(dir);
        File.WriteAllBytes(Path.Combine(dir, "ThaiText_Test.png"), tex.EncodeToPNG());
        cam.targetTexture = null; rt.Release();
        if (!string.IsNullOrEmpty(back)) EditorSceneManager.OpenScene(back, OpenSceneMode.Single);
    }

    static void Make(string text, TMP_FontAsset f, Vector3 pos)
    {
        var go = new GameObject("t"); go.transform.position = pos;
        var t = go.AddComponent<TextMeshPro>();
        if (f) t.font = f;
        t.text = text; t.fontSize = 4.2f; t.color = new Color(0.12f, 0.12f, 0.14f);
        t.alignment = TextAlignmentOptions.Center; t.enableWordWrapping = false;
        t.rectTransform.sizeDelta = new Vector2(10.5f, 3f);
        t.ForceMeshUpdate();
    }
}
