// The exam room (exam_room.fbx instance) was placed at scale ~3.28 -> 17 m wide room, 9 m ceiling.
// This scales the room + Medical_Equipment + Lighting_Rig + floor collider back to real size (1:1),
// around the player's start point, in Scene_04_PhysicalExam and Scene_06_Result.
// Also turns on "camera at 1.65 m when no headset" for desktop testing.
// Menu: Tools > Claude > Exam Room: Scale to Real Size
using System.Linq;
using BNG;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ClaudeExamRoomRealScale
{
    [MenuItem("Tools/Claude/Exam Room: Scale to Real Size")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        foreach (var path in new[] { "Assets/_Scenes/Scene_04_PhysicalExam.unity", "Assets/_Scenes/Scene_06_Result.unity" })
        {
            var s = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            var room = Root(s, "exam_room");
            if (!room) { Debug.LogWarning("[RealScale] no exam_room in " + s.name); continue; }
            float sc = room.transform.localScale.x;
            if (Mathf.Abs(sc - 1f) < 0.02f) { Debug.Log("[RealScale] already 1:1 in " + s.name); continue; }
            float k = 1f / sc;

            var rig = Root(s, "XR Rig Advanced");
            Vector3 pivot = rig ? rig.transform.position : room.transform.position;

            foreach (var n in new[] { "exam_room", "Medical_Equipment", "Lighting_Rig", "ExamRoom_FloorCollider" })
            {
                var g = Root(s, n); if (!g) continue;
                Undo.RecordObject(g.transform, "scale");
                g.transform.position = pivot + (g.transform.position - pivot) * k;
                g.transform.localScale = g.transform.localScale * k;
            }
            var lr = Root(s, "Lighting_Rig");
            if (lr)
            {
                foreach (var l in lr.GetComponentsInChildren<Light>(true)) { l.range *= k; l.areaSize *= k; }
                foreach (var rp in lr.GetComponentsInChildren<ReflectionProbe>(true)) rp.size *= k;
            }
            // player stands a little inside the doorway, facing the room
            if (rig)
            {
                var floor = room.GetComponentsInChildren<Renderer>(true).FirstOrDefault(r => r.name == "Floor");
                if (floor)
                {
                    var b = floor.bounds; var p = rig.transform.position;
                    Vector3 inward = Vector3.ProjectOnPlane(b.center - p, Vector3.up);
                    if (inward.magnitude > 1.2f) p += inward.normalized * 0.8f;
                    p.y = b.max.y; rig.transform.position = p;
                }
            }
            ElevateNoHmdCamera();
            EditorSceneManager.MarkSceneDirty(s);
            EditorSceneManager.SaveScene(s);
            Debug.Log($"[RealScale] {s.name}: scaled x{k:F3} (from {sc:F2})");
        }
        ElevateIn("Assets/_Scenes/Scene_05_SelectPingPong.unity");
        EditorSceneManager.OpenScene("Assets/_Scenes/Scene_04_PhysicalExam.unity", OpenSceneMode.Single);
    }

    static void ElevateIn(string path)
    {
        var s = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        ElevateNoHmdCamera(); EditorSceneManager.MarkSceneDirty(s); EditorSceneManager.SaveScene(s);
    }

    static void ElevateNoHmdCamera()
    {
        foreach (var e in Object.FindObjectsOfType<VREmulator>(true)) { e.ElevatePlayerHeightOnDisconnect = true; EditorUtility.SetDirty(e); PrefabUtility.RecordPrefabInstancePropertyModifications(e); }
        foreach (var p in Object.FindObjectsOfType<BNGPlayerController>(true)) { p.ElevateCameraIfNoHMDPresent = true; if (p.ElevateCameraHeight < 1f) p.ElevateCameraHeight = 1.65f; EditorUtility.SetDirty(p); PrefabUtility.RecordPrefabInstancePropertyModifications(p); }
    }

    static GameObject Root(Scene s, string n) => s.GetRootGameObjects().FirstOrDefault(g => g.name == n);
}
