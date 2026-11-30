// One-off restructure (2026-11-30):
//  - remove Scene_04_PatientInfo, Scene_07_HealthAdvice, Scene_09_ResultSuccess (moved to _Scenes/_Removed, kept in git)
//  - copy the exam room (exam_room + Medical_Equipment + Lighting_Rig) from Scene_05 into Scene_08
//  - renumber:  05 PhysicalExam -> 04,  06 SelectPingPong -> 05,  08 ResultFail -> 06_Result
//  - fix scene-name strings in scenes, Build Settings; backups moved to _Scenes/_Backups
//  - adds a floor collider to the exam room (it had none -> player fell through)
// Menu: Tools > Claude > Restructure Scenes (remove 4,7,9 / room -> 8 / renumber)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class ClaudeRestructureScenes
{
    const string D = "Assets/_Scenes/";
    static readonly (string from, string to)[] NameMap = {
        ("Scene_04_PatientInfo", "Scene_04_PhysicalExam"),
        ("Scene_05_PhysicalExam", "Scene_04_PhysicalExam"),
        ("Scene_06_SelectPingPong", "Scene_05_SelectPingPong"),
        ("Scene_07_HealthAdvice", "Scene_06_Result"),
        ("Scene_08_ResultFail", "Scene_06_Result"),
        ("Scene_09_ResultSuccess", "Scene_06_Result"),
    };

    [MenuItem("Tools/Claude/Restructure Scenes (remove 4,7,9 - room to 8 - renumber)")]
    public static void Run()
    {
        if (!File.Exists(D + "Scene_05_PhysicalExam.unity") || !File.Exists(D + "Scene_08_ResultFail.unity"))
        { EditorUtility.DisplayDialog("Restructure", "ทำไปแล้ว หรือไม่พบ Scene_05 / Scene_08", "OK"); return; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        // ---------- 1) exam room: Scene_05 -> Scene_08 ----------
        var s5 = EditorSceneManager.OpenScene(D + "Scene_05_PhysicalExam.unity", OpenSceneMode.Single);
        var s8 = EditorSceneManager.OpenScene(D + "Scene_08_ResultFail.unity", OpenSceneMode.Additive);

        AddFloorCollider(s5);
        var rig5 = Root(s5, "XR Rig Advanced");
        var sun5 = Root(s5, "Directional Light");

        SceneManager.SetActiveScene(s5);
        var amb = (RenderSettings.ambientMode, RenderSettings.ambientSkyColor, RenderSettings.ambientEquatorColor, RenderSettings.ambientGroundColor, RenderSettings.ambientIntensity, RenderSettings.reflectionIntensity);

        string[] copyNames = { "exam_room", "Medical_Equipment", "Lighting_Rig", "ExamRoom_FloorCollider" };
        var src = copyNames.Select(n => Root(s5, n)).Where(g => g).ToArray();
        Selection.objects = src;
        Unsupported.DuplicateGameObjectsUsingPasteboard();
        var dups = Selection.gameObjects.ToArray();
        if (dups.Length != src.Length)
        {   // fallback (loses prefab links but keeps everything visible)
            dups = src.Select(g => (GameObject)Object.Instantiate(g)).ToArray();
        }
        foreach (var d in dups)
        {
            d.name = copyNames.First(n => d.name.StartsWith(n));
            SceneManager.MoveGameObjectToScene(d, s8);
        }

        SceneManager.SetActiveScene(s8);
        RenderSettings.ambientMode = amb.Item1; RenderSettings.ambientSkyColor = amb.Item2; RenderSettings.ambientEquatorColor = amb.Item3;
        RenderSettings.ambientGroundColor = amb.Item4; RenderSettings.ambientIntensity = amb.Item5; RenderSettings.reflectionIntensity = amb.Item6;

        var rig8 = Root(s8, "XR Rig Advanced");
        if (rig8 && rig5) rig8.transform.SetPositionAndRotation(rig5.transform.position, rig5.transform.rotation);
        var sun8 = Root(s8, "Directional Light");
        if (sun8 && sun5)
        {
            sun8.transform.rotation = sun5.transform.rotation;
            var a = sun5.GetComponent<Light>(); var b = sun8.GetComponent<Light>();
            if (a && b) { b.color = a.color; b.intensity = a.intensity; b.shadows = a.shadows; b.shadowStrength = a.shadowStrength; b.lightmapBakeType = a.lightmapBakeType; }
        }
        var plane = Root(s8, "Plane"); if (plane) plane.SetActive(false);   // old floor plane would cut through the room

        EditorSceneManager.MarkSceneDirty(s5); EditorSceneManager.MarkSceneDirty(s8);
        EditorSceneManager.SaveScene(s5); EditorSceneManager.SaveScene(s8);

        // ---------- 2) close everything, then move / rename files ----------
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Folder("_Removed"); Folder("_Backups");
        foreach (var n in new[] { "Scene_04_PatientInfo", "Scene_07_HealthAdvice", "Scene_09_ResultSuccess" })
            Move(D + n + ".unity", D + "_Removed/" + n + ".unity");
        foreach (var p in Directory.GetFiles(D, "*_backup_*.unity"))
            Move(p.Replace('\\', '/'), D + "_Backups/" + Path.GetFileName(p));

        // scene-name strings stored in scenes (button arguments, serialized fields)
        foreach (var p in Directory.GetFiles(D, "Scene_*.unity", SearchOption.TopDirectoryOnly))
        {
            string t = File.ReadAllText(p), o = t;
            foreach (var (f, to) in NameMap) t = t.Replace(f, to);
            if (t != o) File.WriteAllText(p, t);
        }
        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);

        Rename(D + "Scene_05_PhysicalExam.unity", "Scene_04_PhysicalExam");
        Rename(D + "Scene_05_PhysicalExam_Lighting.lighting", "Scene_04_PhysicalExam_Lighting");
        Rename(D + "Scene_06_SelectPingPong.unity", "Scene_05_SelectPingPong");
        Rename(D + "Scene_08_ResultFail.unity", "Scene_06_Result");

        EditorBuildSettings.scenes = new[] {
            "Scene_00_Launcher", "Scene_01_Login", "Scene_02_Register", "Scene_03_Tutorial",
            "Scene_04_PhysicalExam", "Scene_05_SelectPingPong", "Scene_06_Result" }
            .Select(n => new EditorBuildSettingsScene(D + n + ".unity", true)).ToArray();
        AssetDatabase.SaveAssets();

        EditorSceneManager.OpenScene(D + "Scene_06_Result.unity", OpenSceneMode.Single);
        Debug.Log("[Restructure] done: 00 Launcher, 01 Login, 02 Register, 03 Tutorial, 04 PhysicalExam, 05 SelectPingPong, 06 Result");
    }

    static GameObject Root(Scene s, string name) => s.GetRootGameObjects().FirstOrDefault(g => g.name == name);

    static void AddFloorCollider(Scene s)
    {
        var room = Root(s, "exam_room");
        if (!room || Root(s, "ExamRoom_FloorCollider")) return;
        var floor = room.GetComponentsInChildren<Renderer>(true).FirstOrDefault(r => r.name == "Floor");
        if (!floor) return;
        var b = floor.bounds;
        var go = new GameObject("ExamRoom_FloorCollider");
        SceneManager.MoveGameObjectToScene(go, s);
        go.transform.position = new Vector3(b.center.x, b.max.y - 0.25f, b.center.z);
        var bc = go.AddComponent<BoxCollider>(); bc.size = new Vector3(b.size.x, 0.5f, b.size.z);
        var rig = Root(s, "XR Rig Advanced");
        if (rig) { var p = rig.transform.position; p.y = b.max.y; rig.transform.position = p; }   // stand on the floor, no long fall
    }

    static void Folder(string n) { if (!AssetDatabase.IsValidFolder(D + n)) AssetDatabase.CreateFolder(D.TrimEnd('/'), n); }
    static void Move(string from, string to) { if (File.Exists(from)) { var e = AssetDatabase.MoveAsset(from, to); if (!string.IsNullOrEmpty(e)) Debug.LogWarning(e); } }
    static void Rename(string path, string newName) { if (File.Exists(path)) { var e = AssetDatabase.RenameAsset(path, newName); if (!string.IsNullOrEmpty(e)) Debug.LogWarning(e); } }
}
