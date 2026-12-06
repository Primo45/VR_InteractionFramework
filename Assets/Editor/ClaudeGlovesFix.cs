// Scene 04 gloves: logs the grab setup of Tool_Gloves and, if the grab point is away from the gloves themselves,
// moves it onto the gloves (children keep their world positions) and makes the grab box cover them.
// Menus: Tools > Claude Look > Exam: gloves grab fix (Scene 04)
//        Tools > Claude Look > Exam: gloves play test (Scene 04 playing)
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeGlovesFix
{
    const string Scene04 = "Assets/_Scenes/Scene_04_PhysicalExam.unity";
    static string OutDir => System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");

    [MenuItem("Tools/Claude Look/Exam: gloves grab fix (Scene 04)")]
    static void Fix()
    {
        var log = new StringBuilder("# Gloves grab fix\n\n");
        if (Application.isPlaying) { Debug.LogWarning("Stop Play mode first"); return; }
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (scene.path != Scene04)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            scene = EditorSceneManager.OpenScene(Scene04, OpenSceneMode.Single);
        }
        var all = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        var t = all.FirstOrDefault(x => x.name == "Tool_Gloves");
        if (!t) { log.AppendLine("- Tool_Gloves not found"); Write(log); return; }
        var rends = t.GetComponentsInChildren<MeshRenderer>(true).Where(r => !r.GetComponentInParent<Canvas>(true) && !InTag(r.transform, t)).ToList();
        foreach (Transform k in t) log.AppendLine($"- child {k.name} active {k.gameObject.activeSelf}");
        var rb = t.GetComponent<Rigidbody>(); var g = t.GetComponent<BNG.Grabbable>();
        var cols = t.GetComponents<Collider>();
        log.AppendLine($"- rigidbody {(rb ? $"kinematic {rb.isKinematic} gravity {rb.useGravity}" : "none")}, grabbable {(g ? $"enabled {g.enabled}, grab type {g.GrabButton}, remote {g.RemoteGrabbable}, distance {g.RemoteGrabDistance}" : "none")}");
        foreach (var c in cols) log.AppendLine($"- collider {c.GetType().Name} enabled {c.enabled} trigger {c.isTrigger} bounds {c.bounds.center:F3} size {c.bounds.size:F3}");
        if (rends.Count == 0) { log.AppendLine("- no glove mesh found"); Write(log); return; }
        var b = rends[0].bounds; foreach (var r in rends) b.Encapsulate(r.bounds);
        log.AppendLine($"- glove meshes {string.Join(", ", rends.Select(r => r.name))}: centre {b.center:F3} size {b.size:F3}; pivot {t.position:F3} ({Vector3.Distance(t.position, b.center) * 100f:F1} cm away)");
        var bc = t.GetComponent<BoxCollider>();
        bool changed = false;
        if (Vector3.Distance(t.position, b.center) > 0.03f)
        {
            Vector3 delta = b.center - t.position;
            var kids = t.Cast<Transform>().ToList();
            Undo.RecordObject(t, "gloves pivot");
            t.position = b.center;
            foreach (var k in kids) { Undo.RecordObject(k, "gloves pivot"); k.position -= delta; }
            changed = true;
            log.AppendLine($"- pivot moved onto the gloves: {t.position:F3}");
        }
        if (bc)
        {
            Vector3 localSize = t.InverseTransformVector(b.size); localSize = new Vector3(Mathf.Abs(localSize.x), Mathf.Abs(localSize.y), Mathf.Abs(localSize.z));
            Vector3 want = Vector3.Max(localSize + Vector3.one * 0.02f, Vector3.one * 0.06f);
            Vector3 wantCentre = t.InverseTransformPoint(b.center);
            bool covers = (bc.center - wantCentre).magnitude < 0.02f && bc.size.x >= want.x - 0.005f && bc.size.y >= want.y - 0.005f && bc.size.z >= want.z - 0.005f;
            if (!covers)
            {
                Undo.RecordObject(bc, "gloves collider");
                bc.center = wantCentre; bc.size = Vector3.Max(bc.size, want);
                changed = true;
                log.AppendLine($"- grab box now centre {bc.center:F3} size {bc.size:F3} (covers both gloves)");
            }
            else log.AppendLine("- grab box already covers the gloves");
        }
        if (changed)
        {
            EditorUtility.SetDirty(t.gameObject);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            log.AppendLine("- Scene 04 saved");
        }
        else log.AppendLine("- nothing to change in the scene");
        Write(log);
    }

    static bool InTag(Transform x, Transform root) { for (var p = x; p && p != root; p = p.parent) if (p.name.Contains("NameTag")) return true; return false; }

    // ---------------------------------------------------------------- play test: grab the gloves while the patient walks
    static int step; static double next; static StringBuilder plog;

    [MenuItem("Tools/Claude Look/Exam: gloves play test (Scene 04 playing)")]
    static void Play()
    {
        if (!Application.isPlaying) { Debug.LogWarning("Enter Play mode first"); return; }
        plog = new StringBuilder("# Gloves play test\n\n");
        step = 0; next = EditorApplication.timeSinceStartup + 0.5;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
    }

    static BloodTool Gloves() => Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(b => b.tool == "gloves");

    static void Tick()
    {
        if (!Application.isPlaying) { EditorApplication.update -= Tick; return; }
        if (EditorApplication.timeSinceStartup < next) return;
        var c = ExamStationsController.Instance;
        try
        {
            switch (step)
            {
                case 0:
                    var rec = PatientRecordDatabase.FindByCode("DL03");
                    PatientRecordDatabase.SelectPatient(rec);
                    c.spawner.Show(rec);
                    ExamSession.Begin("DL03");
                    HistorySession.Begin("DL03");
                    for (int i = 0; i < HistorySession.TopicCount; i++) { HistorySession.Ask(i, 0); HistorySession.Save(i); }
                    typeof(HistoryTakingPanel).GetProperty("FolderClosed").SetValue(null, true);
                    var hp = Object.FindFirstObjectByType<HistoryTakingPanel>(); if (hp) hp.gameObject.SetActive(false);
                    step = 1; next = EditorApplication.timeSinceStartup + 1.5; break;
                case 1:
                    c.btnGoBed.onClick.Invoke();                         // the patient starts walking (the controller is busy)
                    step = 2; next = EditorApplication.timeSinceStartup + 0.4; break;
                case 2:
                    plog.AppendLine($"- patient walking to the bed: moving {c.spawner.Moving}");
                    Gloves().debugHeld = true;                           // the player grabs the gloves right now
                    step = 3; next = EditorApplication.timeSinceStartup + 0.8; break;
                case 3:
                    var g = Gloves(); g.debugHeld = false;
                    plog.AppendLine($"- gloves on {ExamSession.Gloves}, hands gloved {HandTouch.GlovesOn} ({HandTouch.GlovedRenderers} hand meshes), gloves box gone {!g.gameObject.activeSelf}");
                    plog.AppendLine($"- blood panel: {(c.txtBloodStatus ? c.txtBloodStatus.text : "-")}");
                    step = 99; break;
            }
        }
        catch (System.Exception e) { plog.AppendLine("EXCEPTION " + e); step = 99; }
        if (step >= 99) { EditorApplication.update -= Tick; Directory.CreateDirectory(OutDir); File.WriteAllText(System.IO.Path.Combine(OutDir, "gloves_play.md"), plog.ToString()); Debug.Log(plog.ToString()); }
    }

    static void Write(StringBuilder log) { Directory.CreateDirectory(OutDir); File.WriteAllText(System.IO.Path.Combine(OutDir, "gloves_fix.md"), log.ToString()); Debug.Log(log.ToString()); }
}
