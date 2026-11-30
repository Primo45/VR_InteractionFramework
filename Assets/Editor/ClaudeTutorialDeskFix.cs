// Scene_03_Tutorial: closes the open 4th wall of the copied exam room, puts the player square in front of
// the doctor's PC (locked), and fits the tutorial Canvas onto the monitor screen.
// Menu: Tools > Claude > Tutorial: Desk + Monitor Canvas
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudeTutorialDeskFix
{
    [MenuItem("Tools/Claude/Tutorial: Desk + Monitor Canvas")]
    public static void Run()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        // stray file from the debug run
        var stray = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Tutorial_desk_closeup.png");
        if (File.Exists(stray)) File.Delete(stray);

        var scene = EditorSceneManager.OpenScene("Assets/_Scenes/Scene_03_Tutorial.unity", OpenSceneMode.Single);
        GameObject R(string n) => scene.GetRootGameObjects().FirstOrDefault(g => g.name == n);
        var room = R("exam_room");
        var rig = R("XR Rig Advanced");
        var canvasGo = R("Canvas");
        var floorGo = R("ExamRoom_FloorCollider");
        if (!room || !rig || !canvasGo) { Debug.LogError("[TutorialDesk] missing exam_room / rig / Canvas"); return; }

        // ---------- 1) 4th wall: mirror Wall_Back across the room centre
        var floorR = room.transform.Find("Floor").GetComponent<Renderer>().bounds;
        var wallBack = room.transform.Find("Wall_Back");
        if (wallBack && !room.transform.Find("Wall_Front"))
        {
            var wb = wallBack.GetComponent<Renderer>().bounds;
            var front = Object.Instantiate(wallBack.gameObject, room.transform);
            front.name = "Wall_Front";
            Vector3 p = wallBack.position;
            if (wb.size.z < wb.size.x) p.z = 2f * floorR.center.z - p.z; else p.x = 2f * floorR.center.x - p.x;
            front.transform.position = p;
            front.transform.rotation = wallBack.rotation;
        }

        // ---------- 2) monitor screen frame
        var screen = room.transform.Find("Monitor_Screen");
        var sb = screen.GetComponent<Renderer>().bounds;
        var desk = room.transform.Find("Desk_Top").GetComponent<Renderer>().bounds;
        var chair = room.transform.Find("DocChair_Seat").GetComponent<Renderer>().bounds;
        Vector3 c = sb.center;
        bool thinZ = sb.size.z <= sb.size.x;              // screen faces ±Z or ±X
        Vector3 n = thinZ ? Vector3.forward : Vector3.right;
        if (Vector3.Dot(n, chair.center - c) < 0) n = -n;  // toward the doctor side
        float W = thinZ ? sb.size.x : sb.size.z, H = sb.size.y;

        // ---------- 3) player: square in front of the screen, behind the desk, locked
        float floorY = floorGo ? floorGo.GetComponent<Collider>().bounds.max.y : floorR.max.y;
        float deskEdge = Vector3.Dot(desk.center - c, n) + Vector3.Dot(desk.extents, new Vector3(Mathf.Abs(n.x), Mathf.Abs(n.y), Mathf.Abs(n.z)));
        Vector3 stand = c + n * (deskEdge + 0.35f); stand.y = floorY;
        rig.transform.rotation = Quaternion.LookRotation(-n, Vector3.up);
        var pc = rig.transform.Find("PlayerController");
        Vector3 off = pc ? pc.position - rig.transform.position : Vector3.zero; off.y = 0;
        rig.transform.position = stand - off;
        if (pc)
            foreach (var mb in pc.GetComponents<MonoBehaviour>())
            {
                var tn = mb.GetType().Name;
                if (tn == "SmoothLocomotion" || tn == "PlayerTeleport" || tn == "PlayerRotation" || tn == "LocomotionManager")
                { mb.enabled = false; EditorUtility.SetDirty(mb); }
            }

        // ---------- 4) canvas on the screen (aspect of the screen, background fills it)
        var canvas = canvasGo.GetComponent<Canvas>();
        var follow = canvasGo.GetComponent("CanvasFollowCamera") as Behaviour;
        if (follow) follow.enabled = false;
        canvas.renderMode = RenderMode.WorldSpace;
        var rt = (RectTransform)canvasGo.transform;
        const float hPx = 800f;
        rt.sizeDelta = new Vector2(Mathf.Round(hPx * W / H), hPx);
        var bg = canvasGo.transform.Find("Background_Image") as RectTransform;
        if (bg) { bg.anchorMin = Vector2.zero; bg.anchorMax = Vector2.one; bg.sizeDelta = Vector2.zero; bg.anchoredPosition = Vector2.zero; bg.localScale = Vector3.one; }
        var panel = canvasGo.transform.Find("Tutorial_Panel") as RectTransform;
        if (panel)
        {
            panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 0.5f);
            panel.anchoredPosition = Vector2.zero;
            float k = Mathf.Min(rt.sizeDelta.x / panel.sizeDelta.x, hPx / panel.sizeDelta.y) * 0.95f;
            panel.localScale = new Vector3(k, k, 1f);
        }
        float scale = H * 0.98f / hPx;
        for (int i = 0; i < 2; i++) // second pass: the mode switch can re-drive the transform once
        {
            rt.localScale = new Vector3(scale, scale, scale);
            rt.SetPositionAndRotation(c + n * 0.006f, Quaternion.LookRotation(-n, Vector3.up));
            Canvas.ForceUpdateCanvases();
        }
        EditorUtility.SetDirty(rt);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // close-up check image
        string outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        Vector3 eye = stand + Vector3.up * 1.6f;
        ClaudeSceneCapture.Capture(Path.Combine(outDir, "Tutorial_desk_closeup.png"), eye, Quaternion.LookRotation(c - eye), 60f, rig);
        Debug.Log($"[TutorialDesk] screen {W:0.00}x{H:0.00} n{n} stand {stand} canvas pos {rt.position} size {rt.sizeDelta} scale {scale:0.00000}");
    }
}
