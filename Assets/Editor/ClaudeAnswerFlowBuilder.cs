using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BNG;
using PhEngine.ThaiTextCare;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

/// <summary>
/// Scene 05: confirm-answer flow for the ping-pong jar and the 3อ. 3ส. crate.
/// Re-runnable: everything it adds is named "AF_*" and rebuilt each run.
/// </summary>
public static class ClaudeAnswerFlowBuilder
{
    const string ScenePath = "Assets/_Scenes/Scene_05_SelectPingPong.unity";
    const string UiDir = "Assets/_Scenes/Scene05_Look/AnswerFlowUI";
    const string FontPath = "Packages/com.phengine.thaitextcare/Examples/Fonts/Mitr-Regular SDF.asset";
    const string Out = "SceneCaptures";

    static TMP_FontAsset font;
    static Sprite sRound, sWarn, sArrow, sNeon, sHalo, sShine;
    static Material floorArrowMat;
    static StringBuilder log;

    static readonly Color Red = new Color(0.80f, 0.12f, 0.12f);
    static readonly Color PinkBg = new Color(1f, 0.93f, 0.93f);
    static readonly Color Green = new Color(0.15f, 0.62f, 0.38f);
    static readonly Color Slate = new Color(0.36f, 0.45f, 0.58f);
    static readonly Color Teal = new Color(0.06f, 0.55f, 0.52f);
    static readonly Color NeonRed = new Color(1f, 0.30f, 0.28f);
    static readonly Color NeonGreen = new Color(0.22f, 1f, 0.72f);
    const int NeonM = 18, HaloM = 30;          // glow margins baked into the neon sprites (px)

    [MenuItem("Tools/Claude Look/Answer flow (Scene 05)")]
    public static void Run()
    {
        log = new StringBuilder("# Answer flow build\n\n");
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        MakeAssets();

        RestoreDoor();
        foreach (var g in scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Where(t => t && t.name.StartsWith("AF_")).Select(t => t.gameObject).ToList())
            if (g) Object.DestroyImmediate(g);

        var rig = GameObject.Find("XR Rig Advanced");
        BuildPingPong();
        BuildHealthRoom();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // re-bake so the centre table/crate get light and the (now movable) items fall back to probes
        var rigLights = new List<Light>();
        if (rig) foreach (var l in rig.GetComponentsInChildren<Light>(true)) if (l.enabled) { rigLights.Add(l); l.enabled = false; }
        var t0 = System.DateTime.Now;
        bool ok = Lightmapping.Bake();
        log.AppendLine($"- bake ok={ok} in {(System.DateTime.Now - t0).TotalSeconds:F0}s");
        foreach (var l in rigLights) if (l) l.enabled = true;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Shoot(rig);
        File.WriteAllText(Path.Combine(Out, "answer_flow.md"), log.ToString());
        Debug.Log("[AnswerFlow] done\n" + log);
    }

    [MenuItem("Tools/Claude Look/Answer flow shots (Scene 05)")]
    public static void ShotsOnly()
    {
        Shoot(GameObject.Find("XR Rig Advanced"));
        Debug.Log("[AnswerFlow] shots written");
    }

    // =================================================================== ping-pong table
    static PingPongAnswerFlow ppFlow;

    static void BuildPingPong()
    {
        var setup = GameObject.Find("PingPongTable_Setup").transform;
        var jarGo = FindDeep(setup, "Jar_Clear");
        var jar = jarGo.GetComponent<PingPongJarController>();
        var pickAgain = FindDeep(setup, "Button_PickAgain");
        var pickBtn = pickAgain.GetComponentInChildren<Button>(true);

        ScaleBalls(setup, 1.35f);

        // bigger buttons beside the jar (pick-again on the right, confirm on the left)
        float jx = jarGo.transform.localPosition.x;
        if (pickAgain.localScale.x < 1.2f) pickAgain.localScale *= 1.6f;
        var lp = pickAgain.localPosition; lp.x = jx + 0.34f; pickAgain.localPosition = lp;
        Restyle(pickAgain.gameObject, "หยิบใหม่", NeonGreen, true);

        var confirmGo = Object.Instantiate(pickAgain.gameObject, pickAgain.parent);
        confirmGo.name = "AF_Button_ConfirmAnswer";
        confirmGo.transform.localPosition = new Vector3(jx - 0.34f, lp.y, lp.z);
        CleanCopy(confirmGo);
        var confirmBtn = Restyle(confirmGo, "ยืนยันคำตอบ", NeonRed, false);
        log.AppendLine($"- ping-pong buttons x1.6, confirm at {confirmGo.transform.position}");

        // warning dialog, floating above the jar, tilted toward the player
        Vector3 jp = jarGo.transform.position;
        var dlg = Dialog("AF_Dialog_PingPong", setup, jp + new Vector3(0f, 0.38f, -0.10f), Quaternion.Euler(18f, 0f, 0f), "หยิบใหม่อีกครั้ง");

        // the door of the 3อ. 3ส. room: closed + locked until the answer is confirmed
        var hcRoom = GameObject.Find("HealthChoice_Room").transform;
        var shell = FindDeep(hcRoom, "Room_Shell") ?? hcRoom;
        var doorComp = BuildDoor();

        // guide (shown after the door opens)
        var guide = new GameObject("AF_Guide_ToHealthRoom").transform;
        guide.SetParent(setup.parent, false);
        Sign(guide, "AF_Sign_Table", jp + new Vector3(0f, 0.55f, 0.35f), "ยืนยันคำตอบแล้ว",
             "ประตูห้อง 3อ. 3ส. เปิดแล้ว\nเดินตามลูกศรได้เลย (ด้านหลังคุณ)", true);
        float floorY = hcRoom.position.y + 0.012f;
        var door = shell.TransformPoint(new Vector3(-1.45f, 0f, 3.25f));
        var start = new Vector3(jp.x + 0.35f, floorY, jp.z - 0.95f);
        var pts = new List<Vector3> { start };
        int n = 4;
        var nearDoor = new Vector3(door.x, floorY, door.z) + (shell.forward * -0.5f);
        for (int i = 1; i <= n; i++) pts.Add(Vector3.Lerp(start, nearDoor, i / (float)n));
        foreach (var l in new[] { new Vector3(-1.45f, 0, 3.9f), new Vector3(-1.0f, 0, 4.8f), new Vector3(-0.55f, 0, 5.7f) })
        { var w = shell.TransformPoint(l); pts.Add(new Vector3(w.x, floorY, w.z)); }
        for (int i = 0; i < pts.Count; i++)
        {
            var dir = (i < pts.Count - 1 ? pts[i + 1] - pts[i] : pts[i] - pts[i - 1]); dir.y = 0;
            FloorArrow(guide, $"AF_FloorArrow_{i:00}", pts[i], dir, i * 0.6f);
        }
        Sign(guide, "AF_Sign_Door", new Vector3(door.x, hcRoom.position.y + 2.38f, door.z) - shell.forward * 0.25f,
             "ห้อง 3อ. 3ส.", "เข้าห้องนี้ แล้วเลือกสิ่งของใส่ลัง", true);
        guide.gameObject.SetActive(false);

        // instructions inside the room (after the player walks in)
        var intro = new GameObject("AF_RoomIntro").transform;
        intro.SetParent(setup.parent, false);
        Sign(intro, "AF_Sign_RoomIntro", shell.TransformPoint(new Vector3(0f, 1.95f, 8.05f)), "เลือกสิ่งของใส่ลัง",
             "หยิบ Post-it บนกระดาน และสิ่งของบนโต๊ะ\nที่ดีต่อสุขภาพผู้ป่วย ใส่ลงในลัง แล้วกดยืนยันคำตอบ", true);
        intro.gameObject.SetActive(false);

        var host = new GameObject("AF_AnswerFlow_PingPong");
        host.transform.SetParent(setup, false);
        ppFlow = host.AddComponent<PingPongAnswerFlow>();
        ppFlow.jar = jar; ppFlow.confirmButton = confirmBtn; ppFlow.pickAgainButton = pickBtn; ppFlow.dialog = dlg;
        ppFlow.guideRoot = guide.gameObject; ppFlow.roomShell = shell; ppFlow.roomIntro = intro.gameObject;
        ppFlow.door = doorComp;
        ppFlow.hideWhenLocked = new[] { confirmGo, pickAgain.gameObject };
        log.AppendLine($"- floor arrows: {pts.Count}, door at {door}");
    }

    static void ScaleBalls(Transform setup, float k)
    {
        var piles = FindDeep(setup, "ColorPiles").Cast<Transform>().Where(t => t.name.StartsWith("Pile_")).ToList();
        int done = 0;
        foreach (var b in Object.FindObjectsByType<PingPongBallItem>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!b.GetComponent<GrabGlow>()) b.gameObject.AddComponent<GrabGlow>();
            if (b.transform.localScale.x > 1.01f) continue;                    // already scaled on an earlier run
            var pile = piles.OrderBy(p => (Flat(p.position) - Flat(b.transform.position)).sqrMagnitude).First();
            float baseY = pile.position.y + 0.006f;
            var pp = b.transform.position;
            var np = new Vector3(pile.position.x + (pp.x - pile.position.x) * k, baseY + (pp.y - baseY) * k, pile.position.z + (pp.z - pile.position.z) * k);
            b.transform.position = np;
            b.transform.localScale *= k;
            done++;
        }
        log.AppendLine($"- balls scaled x{k}: {done}");
    }

    static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0, v.z);

    static Transform Architecture()
    {
        var room = GameObject.Find("BrightCozyRoom").transform;
        return FindDeep(room, "Architecture");
    }

    static Transform FindDoor()
    {
        var arch = Architecture();
        return arch ? arch.Cast<Transform>().FirstOrDefault(t => t.name == "Door") : null;
    }

    static void RestoreDoor()
    {
        var hinge = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(g => g.name == "AF_DoorHinge");
        if (hinge) Object.DestroyImmediate(hinge);
    }

    static HealthRoomDoor BuildDoor()
    {
        var door = FindDoor();
        if (!door) { log.AppendLine("- !! Door not found"); return null; }
        door.gameObject.SetActive(true);
        GameObjectUtility.SetStaticEditorFlags(door.gameObject, 0);
        foreach (var r in door.GetComponentsInChildren<MeshRenderer>(true)) { r.receiveGI = ReceiveGI.LightProbes; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.BlendProbes; }
        Physics.SyncTransforms();
        var b = door.GetComponent<Renderer>().bounds;
        var hd = door.GetComponent<HealthRoomDoor>(); if (!hd) hd = door.gameObject.AddComponent<HealthRoomDoor>();
        hd.hingeWorld = new Vector3(b.min.x + 0.02f, b.min.y, b.center.z);
        hd.openAngle = 95f;
        log.AppendLine($"- door closed+locked, hinge at {hd.hingeWorld}, size {b.size}");
        return hd;
    }

    // =================================================================== 3อ. 3ส. room
    static void BuildHealthRoom()
    {
        var hcRoom = GameObject.Find("HealthChoice_Room").transform;
        var shell = FindDeep(hcRoom, "Room_Shell") ?? hcRoom;
        var props = FindDeep(hcRoom, "HealthChoice_Props");
        var tables = props.Cast<Transform>().Where(t => t.name.StartsWith("Table_0")).ToList();
        var refGrab = Object.FindObjectsByType<PingPongBallItem>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                            .Select(b => b.GetComponent<Grabbable>()).First(g => g != null);
        int grabLayer = refGrab.gameObject.layer;

        // tables become solid so dropped items rest on them
        foreach (var t in tables)
        {
            var mesh = t.Cast<Transform>().FirstOrDefault(c => c.name.EndsWith("_Table"));
            if (mesh && !mesh.GetComponent<Collider>()) mesh.gameObject.AddComponent<BoxCollider>();
        }

        // items → grabbable
        int made = 0; var missing = new List<string>();
        foreach (var t in tables)
            foreach (Transform grp in t)
            {
                if (!grp.name.StartsWith("Group_")) continue;
                foreach (Transform it in grp)
                {
                    if (it.name.StartsWith("Mat_") || it.name.Contains("_Sign_") || !it.GetComponent<MeshRenderer>()) continue;
                    MakeItem(it.gameObject, refGrab, grabLayer);
                    if (!HealthChoiceCatalog.Contains(it.name)) missing.Add(it.name);
                    made++;
                }
            }
        var board = FindDeep(props, "Board_PostIts");
        if (board)
            foreach (Transform pi in board)
            {
                if (!pi.name.StartsWith("postit_") || !pi.GetComponent<MeshRenderer>()) continue;
                MakeItem(pi.gameObject, refGrab, grabLayer);
                if (!HealthChoiceCatalog.Contains(pi.name)) missing.Add(pi.name);
                made++;
            }
        log.AppendLine($"- grabbable items: {made}; not in catalog: {(missing.Count == 0 ? "none" : string.Join(", ", missing))}");

        // centre table = copy of the stress table without its items
        var src = tables.First(t => t.name.StartsWith("Table_06"));
        var old = props.Find("Table_00_Center_Crate"); if (old) Object.DestroyImmediate(old.gameObject);
        var centre = Object.Instantiate(src.gameObject, props).transform;
        centre.name = "Table_00_Center_Crate";
        foreach (var c in centre.Cast<Transform>().Where(c => c.name.StartsWith("Group_")).ToList()) Object.DestroyImmediate(c.gameObject);
        var cpos = shell.TransformPoint(new Vector3(0f, 0f, 7.45f));
        centre.position = new Vector3(cpos.x, src.position.y, cpos.z);
        var cMesh = centre.Cast<Transform>().First(c => c.name.EndsWith("_Table"));
        cMesh.name = "Table_00_Center_Crate_Table";
        Physics.SyncTransforms();
        var tb = cMesh.GetComponent<Renderer>().bounds;
        float top = tb.max.y;
        Vector3 fwd = Vector3.ProjectOnPlane(shell.forward, Vector3.up).normalized;      // from the door toward the far wall
        Vector3 right = Vector3.Cross(Vector3.up, fwd);
        float halfLen = Mathf.Abs(Vector3.Dot(tb.extents, new Vector3(Mathf.Abs(fwd.x), 0, Mathf.Abs(fwd.z))));
        log.AppendLine($"- centre table at {centre.position}, top {top:F2}, half length {halfLen:F2}");

        // crate (prepared earlier in PingPong7Colors_Props) on the centre table
        var crateMesh = GameObject.Find("PingPong7Colors_Props").transform.Find("CardboardBoxes_x3/CardboardBox_02");
        var crate = Object.Instantiate(crateMesh.gameObject, centre).transform;
        crate.name = "AF_Crate";
        crate.localScale = crateMesh.localScale * 1.4f;                      // roomier crate for many items
        crate.gameObject.SetActive(true);
        crate.rotation = Quaternion.LookRotation(fwd, Vector3.up) * Quaternion.Inverse(Quaternion.LookRotation(Vector3.forward)) * crateMesh.rotation;
        foreach (var mc in crate.GetComponents<Collider>()) Object.DestroyImmediate(mc);
        AddBackfaces(crate);
        GameObjectUtility.SetStaticEditorFlags(crate.gameObject, 0);
        { var cr = crate.GetComponent<MeshRenderer>(); cr.receiveGI = ReceiveGI.LightProbes; cr.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.BlendProbes; }
        Physics.SyncTransforms();
        var cb = MeshWorldBounds(crate);
        Vector3 want = tb.center + fwd * 0.08f; want.y = top;
        crate.position += new Vector3(want.x - cb.center.x, want.y - cb.min.y, want.z - cb.center.z);
        Physics.SyncTransforms();
        // the mesh bounds include the open flaps: measure the box body itself (frame: x = right, z = fwd)
        var frame = Quaternion.LookRotation(fwd);
        var body = BodyBounds(crate, frame, out float rimY);
        // centre the BODY on the table (the earlier placement centred the flaps)
        Vector3 bodyCenterW = frame * body.center;
        Vector3 shift = new Vector3(want.x - bodyCenterW.x, 0, want.z - bodyCenterW.z);
        crate.position += shift;
        body = BodyBounds(crate, frame, out rimY);
        bodyCenterW = frame * body.center;
        float w = body.size.x, d = body.size.z, h = rimY - (frame * body.min).y;
        cb = new Bounds(new Vector3(bodyCenterW.x, (frame * body.min).y + h / 2, bodyCenterW.z), new Vector3(w, h, d));
        log.AppendLine($"- crate body {w:F2} x {d:F2}, rim height {h:F2} (mesh incl. flaps was {MeshWorldBounds(crate).size})");
        var walls = new GameObject("AF_CrateColliders").transform;
        walls.SetParent(centre, false);
        walls.SetPositionAndRotation(new Vector3(cb.center.x, cb.min.y, cb.center.z), Quaternion.LookRotation(fwd));
        const float th = 0.02f;
        Box(walls, "Bottom", new Vector3(0, th / 2, 0), new Vector3(w, th, d), false);
        Box(walls, "Left", new Vector3(-w / 2 + th / 2, h / 2, 0), new Vector3(th, h, d), false);
        Box(walls, "Right", new Vector3(w / 2 - th / 2, h / 2, 0), new Vector3(th, h, d), false);
        Box(walls, "Front", new Vector3(0, h / 2, -d / 2 + th / 2), new Vector3(w, h, th), false);
        Box(walls, "Back", new Vector3(0, h / 2, d / 2 - th / 2), new Vector3(w, h, th), false);
        var inner = new GameObject("AF_CrateInner").transform;
        inner.SetParent(walls, false); inner.localPosition = new Vector3(0, th, 0);
        var crateComp = inner.gameObject.AddComponent<HealthChoiceCrate>();
        crateComp.width = w - 2 * th - 0.02f; crateComp.depth = d - 2 * th - 0.02f; crateComp.height = h - th - 0.03f;
        log.AppendLine($"- crate {w:F2} x {d:F2} x {h:F2} at {cb.center}");

        // confirm button = another copy of the pick-again button, at the front edge of the centre table
        var pickAgain = FindDeep(GameObject.Find("PingPongTable_Setup").transform, "Button_PickAgain");
        var btnGo = Object.Instantiate(pickAgain.gameObject, centre);
        btnGo.name = "AF_Button_ConfirmCrate";
        CleanCopy(btnGo);
        btnGo.transform.rotation = Quaternion.LookRotation(fwd);
        float pickBaseY = pickAgain.position.y - GetTop(GameObject.Find("PingPongTable_Setup").transform);
        btnGo.transform.position = tb.center - fwd * (halfLen - 0.12f) + Vector3.up * (top - tb.center.y + pickBaseY);
        var crateBtn = Restyle(btnGo, "ยืนยันคำตอบ", NeonRed, false);
        var dlg = Dialog("AF_Dialog_Crate", centre, tb.center - fwd * (halfLen - 0.32f) + Vector3.up * (top - tb.center.y + 0.42f),
                         Quaternion.LookRotation(fwd) * Quaternion.Euler(14f, 0, 0), "ตรวจสอบอีกครั้ง");

        var host = new GameObject("AF_AnswerFlow_HealthChoice");
        host.transform.SetParent(centre, false);
        var flow = host.AddComponent<HealthChoiceAnswerFlow>();
        flow.crate = crateComp; flow.confirmButton = crateBtn; flow.dialog = dlg;
        log.AppendLine($"- crate confirm button at {btnGo.transform.position}");
    }

    /// The cardboard mesh is single-sided (walls vanish when seen from outside): add a flipped copy.
    static void AddBackfaces(Transform t)
    {
        var src = t.GetComponent<MeshFilter>().sharedMesh;
        string path = UiDir + "/AF_Crate_Backfaces.asset";
        var m = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (!m) { m = new Mesh(); AssetDatabase.CreateAsset(m, path); }
        m.Clear();
        m.indexFormat = src.indexFormat;
        m.vertices = src.vertices;
        var nrm = src.normals; for (int i = 0; i < nrm.Length; i++) nrm[i] = -nrm[i];
        m.normals = nrm; m.uv = src.uv;
        if (src.tangents.Length == src.vertexCount) m.tangents = src.tangents;
        m.subMeshCount = src.subMeshCount;
        for (int sm = 0; sm < src.subMeshCount; sm++)
        {
            var tri = src.GetTriangles(sm);
            for (int i = 0; i < tri.Length; i += 3) { int a = tri[i + 1]; tri[i + 1] = tri[i + 2]; tri[i + 2] = a; }
            m.SetTriangles(tri, sm);
        }
        m.RecalculateBounds();
        EditorUtility.SetDirty(m);
        var go = new GameObject("AF_CrateBackfaces");
        go.transform.SetParent(t, false);
        go.AddComponent<MeshFilter>().sharedMesh = m;
        var r = go.AddComponent<MeshRenderer>();
        var srcR = t.GetComponent<MeshRenderer>();
        r.sharedMaterials = srcR.sharedMaterials; r.receiveGI = ReceiveGI.LightProbes; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.BlendProbes;
    }

    /// Box body (without flaps) in the given frame: footprint from the lowest vertices, rim = highest vertex inside the footprint.
    static Bounds BodyBounds(Transform t, Quaternion frame, out float rimWorldY)
    {
        var mesh = t.GetComponent<MeshFilter>().sharedMesh;
        var inv = Quaternion.Inverse(frame);
        var m = t.localToWorldMatrix;
        var pts = mesh.vertices.Select(v => inv * m.MultiplyPoint3x4(v)).ToArray();
        float minY = pts.Min(p => p.y), maxY = pts.Max(p => p.y);
        var low = pts.Where(p => p.y < minY + 0.25f * (maxY - minY)).ToArray();
        float x0 = low.Min(p => p.x), x1 = low.Max(p => p.x), z0 = low.Min(p => p.z), z1 = low.Max(p => p.z);
        const float e = 0.02f;
        // flaps stick out beyond the footprint and start at the rim: the lowest such point is the rim height
        var outside = pts.Where(p => p.x < x0 - e || p.x > x1 + e || p.z < z0 - e || p.z > z1 + e).ToArray();
        float rimLocal = outside.Length > 0 ? outside.Min(p => p.y) : maxY;
        rimWorldY = (frame * new Vector3(0, rimLocal, 0)).y;
        var b = new Bounds(); b.SetMinMax(new Vector3(x0, minY, z0), new Vector3(x1, rimLocal, z1));
        return b;
    }

    /// World AABB from the mesh itself (renderer.bounds can be stale right after activating a copy).
    static Bounds MeshWorldBounds(Transform t)
    {
        var mb = t.GetComponent<MeshFilter>().sharedMesh.bounds;
        var m = t.localToWorldMatrix;
        var b = new Bounds(m.MultiplyPoint3x4(mb.center), Vector3.zero);
        for (int i = 0; i < 8; i++)
        {
            var c = mb.center + Vector3.Scale(mb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
            b.Encapsulate(m.MultiplyPoint3x4(c));
        }
        return b;
    }

    static float GetTop(Transform setup)
    {
        var top = FindDeep(setup, "Top");
        return top && top.GetComponent<Collider>() ? top.GetComponent<Collider>().bounds.max.y : -0.64f;
    }

    static void MakeItem(GameObject go, Grabbable refGrab, int layer)
    {
        foreach (var t in go.GetComponentsInChildren<Transform>(true))
            GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0);                   // movable now
        foreach (var r in go.GetComponentsInChildren<MeshRenderer>(true))
        {
            r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.BlendProbes;
            r.receiveGI = ReceiveGI.LightProbes;
        }
        go.layer = layer;
        var bc = Get<BoxCollider>(go);
        var mf = go.GetComponent<MeshFilter>();
        if (mf && mf.sharedMesh) { var b = mf.sharedMesh.bounds; bc.center = b.center; bc.size = Vector3.Max(b.size, Vector3.one * 0.025f); }
        var rb = Get<Rigidbody>(go);
        rb.isKinematic = true; rb.useGravity = true; rb.mass = 0.3f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        foreach (var gg in go.GetComponents<GrabGlow>()) Object.DestroyImmediate(gg);
        var gs = go.GetComponents<Grabbable>();
        for (int i = 1; i < gs.Length; i++) Object.DestroyImmediate(gs[i]);   // duplicates from an earlier failed run
        ComponentUtility.CopyComponent(refGrab);
        if (gs.Length > 0) ComponentUtility.PasteComponentValues(gs[0]); else ComponentUtility.PasteComponentAsNew(go);
        var g = go.GetComponent<Grabbable>();
        g.ForceDisableKinematicOnDrop = true;
        g.CanBeSnappedToSnapZone = false;
        g.RemoteGrabbable = true;
        var item = Get<HealthChoiceItem>(go);
        Get<GrabGlow>(go);
        item.key = go.name;
    }

    // =================================================================== UI pieces
    /// Turns a copy of Button_PickAgain into a coloured text button; returns its Button.
    static void CleanCopy(GameObject go)
    {
        foreach (var t in go.GetComponentsInChildren<Transform>(true).Where(t => t && t.gameObject != go && t.name.StartsWith("AF_")).ToList())
            if (t) Object.DestroyImmediate(t.gameObject);
        foreach (var vp in go.GetComponentsInChildren<VRPokeButton>(true)) Object.DestroyImmediate(vp);
    }

    /// Turns a (copy of) Button_PickAgain into a neon text button; returns its Button.
    static Button Restyle(GameObject root, string label, Color col, bool keepListeners)
    {
        var btn = root.GetComponentInChildren<Button>(true);
        if (!keepListeners) while (btn.onClick.GetPersistentEventCount() > 0) UnityEventTools.RemovePersistentListener(btn.onClick, 0);
        var rt = (RectTransform)btn.transform;
        var lbl = Neon(btn.GetComponent<Image>(), col, label);
        foreach (var u in root.GetComponentsInChildren<UIButtonCollider>(true)) u.CanBeHeldDown = false;
        AddPoke(btn, col);
        return btn;
    }

    /// Neon look: dark glassy body, bright coloured rim, white flares, white label (one line).
    static TextMeshProUGUI Neon(Image img, Color col, string label)
    {
        var rt = img.rectTransform;
        float h = rt.rect.height;
        img.sprite = sNeon; img.type = Image.Type.Sliced; img.color = col;
        img.pixelsPerUnitMultiplier = Mathf.Max(0.5f, 46f / (0.42f * h));
        var cb = new ColorBlock { normalColor = Color.white, highlightedColor = Color.white, pressedColor = new Color(0.85f, 0.85f, 0.85f), selectedColor = Color.white, disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.6f), colorMultiplier = 1, fadeDuration = 0.08f };
        var btn = img.GetComponent<Button>(); if (btn) btn.colors = cb;
        float inset = NeonM / img.pixelsPerUnitMultiplier;
        Shine(rt, "AF_Shine_Top", new Vector2(0.5f, 1f), new Vector2(0, -inset + 1), new Vector2(rt.rect.width * 0.42f, h * 0.16f), 0.85f);
        Shine(rt, "AF_Shine_Bottom", new Vector2(0.62f, 0f), new Vector2(0, inset - 1), new Vector2(rt.rect.width * 0.30f, h * 0.12f), 0.6f);
        var old = rt.Find("AF_Label"); if (old) Object.DestroyImmediate(old.gameObject);
        foreach (Transform c in rt) if (c.GetComponent<TextMeshProUGUI>()) c.gameObject.SetActive(false);   // old label of a dialog button
        var t = Txt(rt, "AF_Label", 0, 0, 1, 1, label, h * 0.40f, Color.white, true);
        t.rectTransform.anchorMin = Vector2.zero; t.rectTransform.anchorMax = Vector2.one;
        t.rectTransform.sizeDelta = new Vector2(-2 * inset - 8, -2 * inset);
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.enableAutoSizing = true; t.fontSizeMax = h * 0.40f; t.fontSizeMin = 1f;
        return t;
    }

    static void Shine(RectTransform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size, float a)
    {
        var old = parent.Find(name); if (old) Object.DestroyImmediate(old.gameObject);
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform; rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = anchor; rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        var img = go.AddComponent<Image>(); img.sprite = sShine; img.raycastTarget = false; img.color = new Color(1, 1, 1, a);
    }

    static ConfirmDialog Dialog(string name, Transform parent, Vector3 pos, Quaternion rot, string cancelText)
    {
        const float W = 860, H = 380, S = 0.0008f;
        var cv = WorldCanvas(name, parent, pos, rot, W, H, S);
        var dlg = cv.gameObject.AddComponent<ConfirmDialog>();
        var panel = Img(cv.transform, "Panel", 0, 0, W, H, Red);                            // red frame
        var inner = Img(panel.transform, "Inner", 0, 0, W - 14, H - 14, PinkBg);
        var icon = Img(inner.transform, "Icon", -130, 125, 84, 75, Color.white); icon.sprite = sWarn; icon.type = Image.Type.Simple;
        dlg.titleText = Txt(inner.transform, "Title", 140, 125, 420, 80, "คำเตือน:", 52, Red, true);
        dlg.titleText.alignment = TextAlignmentOptions.Left;
        dlg.titleText.textWrappingMode = TextWrappingModes.NoWrap;
        dlg.bodyText = Txt(inner.transform, "Body", 0, 25, W - 70, 120, "", 38, Red, true);
        dlg.bodyText.textWrappingMode = TextWrappingModes.NoWrap;                    // one sentence on one line
        dlg.bodyText.enableAutoSizing = true; dlg.bodyText.fontSizeMax = 40; dlg.bodyText.fontSizeMin = 14;
        dlg.confirmButton = DlgButton(inner.transform, "Btn_Confirm", -190, -118, "ยืนยันคำตอบ", NeonRed, out dlg.confirmLabel);
        dlg.cancelButton = DlgButton(inner.transform, "Btn_Cancel", 190, -118, cancelText, NeonGreen, out dlg.cancelLabel);
        dlg.root = panel.gameObject;
        panel.gameObject.SetActive(false);
        return dlg;
    }

    /// Neon halo behind the button + fingertip/laser hover detection.
    static void AddPoke(Button btn, Color col)
    {
        var rt = (RectTransform)btn.transform;
        var old = rt.parent.Find("AF_Glow_" + btn.name); if (old) Object.DestroyImmediate(old.gameObject);
        var g = new GameObject("AF_Glow_" + btn.name, typeof(RectTransform));
        var grt = (RectTransform)g.transform;
        grt.SetParent(rt.parent, false);
        grt.SetSiblingIndex(rt.GetSiblingIndex());                       // drawn behind the button
        grt.anchorMin = grt.anchorMax = grt.pivot = new Vector2(0.5f, 0.5f);       // centred on the button whatever its anchors
        grt.localRotation = rt.localRotation; grt.localScale = rt.localScale;
        grt.localPosition = rt.parent.InverseTransformPoint(rt.TransformPoint(rt.rect.center));
        float ppum = btn.image ? btn.image.pixelsPerUnitMultiplier : 1f;
        float pad = (HaloM - NeonM) / ppum;
        grt.sizeDelta = new Vector2(rt.rect.width + 2 * pad, rt.rect.height + 2 * pad);
        var img = g.AddComponent<Image>(); img.sprite = sHalo; img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = ppum; img.raycastTarget = false;
        img.color = new Color(col.r, col.g, col.b, 1f);
        var vp = btn.GetComponent<VRPokeButton>(); if (!vp) vp = btn.gameObject.AddComponent<VRPokeButton>();
        vp.glow = img; vp.glowColor = new Color(col.r, col.g, col.b, 1f);
    }

    static Button DlgButton(Transform parent, string name, float x, float y, string label, Color col, out TextMeshProUGUI txt)
    {
        var img = Img(parent, name, x, y, 340, 112, col);
        var b = img.gameObject.AddComponent<Button>();
        txt = Neon(img, col, label);
        var poke = new GameObject("PokeCollider", typeof(RectTransform)).transform as RectTransform;
        poke.SetParent(img.transform, false); poke.sizeDelta = new Vector2(340, 112);
        var bc = poke.gameObject.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(340, 112, 40); bc.center = new Vector3(0, 0, -10);
        var u = poke.gameObject.AddComponent<UIButtonCollider>(); u.CanBeHeldDown = false;
        AddPoke(b, col);
        return b;
    }

    static void Sign(Transform parent, string name, Vector3 pos, string title, string body, bool face)
    {
        const float W = 620, H = 250, S = 0.0011f;
        var cv = WorldCanvas(name, parent, pos, Quaternion.identity, W, H, S);
        Img(cv.transform, "Bg", 0, 0, W, H, Teal);
        var ar = Img(cv.transform, "Arrow", -230, 0, 110, 110, Color.white); ar.sprite = sArrow; ar.type = Image.Type.Simple;
        ar.rectTransform.localRotation = Quaternion.Euler(0, 0, 180);                         // points down: "go below / follow the floor"
        Txt(cv.transform, "Title", 60, 62, 470, 80, title, 48, Color.white, true);
        Txt(cv.transform, "Body", 60, -40, 470, 120, body, 30, new Color(0.9f, 1f, 0.97f), false);
        var ga = cv.gameObject.AddComponent<GuideArrow>(); ga.faceCamera = face; ga.bob = 0.04f; ga.speed = 2f;
    }

    static void FloorArrow(Transform parent, string name, Vector3 pos, Vector3 dir, float phase)
    {
        var holder = new GameObject(name).transform;
        holder.SetParent(parent, false);
        holder.position = pos;
        var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Object.DestroyImmediate(q.GetComponent<Collider>());
        q.name = "Quad"; q.transform.SetParent(holder, false);
        q.transform.rotation = Quaternion.Euler(90f, Quaternion.LookRotation(dir.normalized).eulerAngles.y, 0f);
        q.transform.localScale = Vector3.one * 0.42f;
        var r = q.GetComponent<MeshRenderer>(); r.sharedMaterial = floorArrowMat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
        var ga = holder.gameObject.AddComponent<GuideArrow>(); ga.bob = 0.03f; ga.speed = 3.5f; ga.phase = -phase;
    }

    static Canvas WorldCanvas(string name, Transform parent, Vector3 pos, Quaternion rot, float w, float h, float scale)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var cv = go.AddComponent<Canvas>(); cv.renderMode = RenderMode.WorldSpace;
        go.AddComponent<CanvasScaler>().dynamicPixelsPerUnit = 10;
        go.AddComponent<GraphicRaycaster>();
        go.AddComponent<VRCanvas>();
        var rt = (RectTransform)go.transform; rt.sizeDelta = new Vector2(w, h);
        rt.SetPositionAndRotation(pos, rot); rt.localScale = Vector3.one * scale;
        return cv;
    }

    static Image Img(Transform parent, string name, float x, float y, float w, float h, Color col)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform; rt.sizeDelta = new Vector2(w, h); rt.anchoredPosition = new Vector2(x, y);
        var img = go.AddComponent<Image>(); img.sprite = sRound; img.type = Image.Type.Sliced; img.color = col;
        return img;
    }

    static TextMeshProUGUI Txt(Transform parent, string name, float x, float y, float w, float h, string text, float size, Color col, bool bold)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform; rt.sizeDelta = new Vector2(w, h); rt.anchoredPosition = new Vector2(x, y);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.font = font; t.text = text; t.fontSize = size; t.color = col; t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false; t.textWrappingMode = TextWrappingModes.Normal; t.richText = true;
        if (bold) t.fontStyle = FontStyles.Bold;
        go.AddComponent<ThaiTextNurse>();
        return t;
    }

    static Transform Box(Transform parent, string name, Vector3 c, Vector3 s, bool trigger)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = c;
        var bc = go.AddComponent<BoxCollider>(); bc.size = s; bc.isTrigger = trigger;
        return go.transform;
    }

    static T Get<T>(GameObject go) where T : Component { var c = go.GetComponent<T>(); return c ? c : go.AddComponent<T>(); }

    static Transform FindDeep(Transform root, string name)
    {
        foreach (var t in root.GetComponentsInChildren<Transform>(true)) if (t.name == name) return t;
        return null;
    }

    // =================================================================== generated sprites
    static void MakeAssets()
    {
        if (!AssetDatabase.IsValidFolder(UiDir)) AssetDatabase.CreateFolder(Path.GetDirectoryName(UiDir).Replace('\\', '/'), Path.GetFileName(UiDir));
        sRound = SpritePng("af_round.png", 64, (x, y) =>
        {
            float r = 22f, cx = Mathf.Clamp(x + 0.5f, r, 64 - r), cy = Mathf.Clamp(y + 0.5f, r, 64 - r);
            float dd = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
            return new Color(1, 1, 1, Mathf.Clamp01(r - dd + 0.5f));
        }, new Vector4(26, 26, 26, 26));
        sWarn = SpritePng("af_warning.png", 128, (x, y) =>
        {
            var p = new Vector2(x + 0.5f, y + 0.5f);
            Vector2 a = new Vector2(64, 120), b = new Vector2(6, 10), c = new Vector2(122, 10);
            float inside = Mathf.Min(Edge(a, b, p), Edge(b, c, p), Edge(c, a, p));
            if (inside < 0) return Color.clear;
            var col = new Color(0.86f, 0.13f, 0.12f, Mathf.Clamp01(inside + 0.5f));
            bool bar = Mathf.Abs(p.x - 64) < 8 && p.y > 46 && p.y < 96;
            bool dot = Vector2.Distance(p, new Vector2(64, 30)) < 9;
            return bar || dot ? Color.white : col;
        }, Vector4.zero);
        sArrow = SpritePng("af_arrow.png", 128, (x, y) => ArrowAlpha(x, y, Color.white), Vector4.zero);
        // neon button body: soft outer glow, bright rim, glowing inner edge, dark glass fill (tinted by Image.color)
        sNeon = SpritePng("af_neon_frame.png", 128, (x, y) =>
        {
            float d = RoundRectSD(x + 0.5f, y + 0.5f, 128, NeonM, 20f);
            if (d > 0) { float a = Mathf.Exp(-d / 5f) * 0.85f; return new Color(1, 1, 1, a); }
            if (d > -2.6f) return new Color(1, 1, 1, 1);
            if (d > -14f) { float k = (-d - 2.6f) / 11.4f; float v = Mathf.Lerp(0.95f, 0.30f, Mathf.Sqrt(k)); return new Color(v, v, v, Mathf.Lerp(1f, 0.86f, k)); }
            return new Color(0.26f, 0.26f, 0.26f, 0.86f);
        }, new Vector4(48, 48, 48, 48));
        sHalo = SpritePng("af_neon_halo.png", 128, (x, y) =>
        {
            float d = RoundRectSD(x + 0.5f, y + 0.5f, 128, HaloM, 22f);
            float a = d > 0 ? Mathf.Exp(-d / 9f) : Mathf.Exp(d / 5f);
            return new Color(1, 1, 1, a * 0.95f);
        }, new Vector4(56, 56, 56, 56));
        sShine = SpritePng("af_shine.png", 64, (x, y) =>
        {
            float u = (x + 0.5f) / 32f - 1f, v = (y + 0.5f) / 32f - 1f;
            float a = Mathf.Clamp01(1f - (u * u + v * v * 6f)); return new Color(1, 1, 1, a * a);
        }, Vector4.zero);
        var arrowTex = SpritePng("af_floor_arrow.png", 128, (x, y) => ArrowAlpha(x, y, new Color(0.10f, 0.85f, 0.62f)), Vector4.zero).texture;
        string mp = UiDir + "/AF_FloorArrow.mat";
        floorArrowMat = AssetDatabase.LoadAssetAtPath<Material>(mp);
        if (!floorArrowMat) { floorArrowMat = new Material(Shader.Find("Unlit/Transparent")); AssetDatabase.CreateAsset(floorArrowMat, mp); }
        floorArrowMat.mainTexture = arrowTex;
        EditorUtility.SetDirty(floorArrowMat);
    }

    static Color ArrowAlpha(int x, int y, Color c)
    {
        // chevron pointing to +y (texture up)
        float px = (x + 0.5f) / 128f - 0.5f, py = (y + 0.5f) / 128f;
        float d = Mathf.Abs(py - (0.85f - Mathf.Abs(px) * 1.3f));
        bool chevron = d < 0.13f && Mathf.Abs(px) < 0.42f;
        bool shaft = Mathf.Abs(px) < 0.09f && py > 0.08f && py < 0.75f;
        if (!(chevron || shaft)) return Color.clear;
        return new Color(c.r, c.g, c.b, 1f);
    }

    /// Signed distance to a rounded rectangle inset by m px inside a size x size image (negative inside).
    static float RoundRectSD(float px, float py, int size, float m, float r)
    {
        float hx = size / 2f - m, c = size / 2f;
        float qx = Mathf.Abs(px - c) - (hx - r), qy = Mathf.Abs(py - c) - (hx - r);
        float outside = new Vector2(Mathf.Max(qx, 0), Mathf.Max(qy, 0)).magnitude;
        return outside + Mathf.Min(Mathf.Max(qx, qy), 0) - r;
    }

    static float Edge(Vector2 a, Vector2 b, Vector2 p)
    {
        var n = new Vector2(b.y - a.y, a.x - b.x).normalized;   // distance to the edge line, positive inside (CW order)
        return Vector2.Dot(p - a, -n);
    }

    static Sprite SpritePng(string file, int size, System.Func<int, int, Color> px, Vector4 border)
    {
        string path = UiDir + "/" + file;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) tex.SetPixel(x, y, px(x, y));
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.textureType = TextureImporterType.Sprite; imp.spriteImportMode = SpriteImportMode.Single;
        imp.spriteBorder = border; imp.alphaIsTransparency = true; imp.mipmapEnabled = false;
        imp.wrapMode = TextureWrapMode.Clamp; imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    // =================================================================== screenshots (dialogs/guide forced visible)
    static void Shoot(GameObject rig)
    {
        var dlgs = Object.FindObjectsByType<ConfirmDialog>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var dlg in dlgs) { dlg.root.SetActive(true); }
        foreach (var dlg in dlgs)
        {
            bool crate = dlg.name.Contains("Crate");
            dlg.titleText.text = PingPongAnswerFlow.WarnTitle;
            dlg.bodyText.text = PingPongAnswerFlow.WarnBody;
            if (crate) dlg.cancelLabel.text = "ตรวจสอบอีกครั้ง";
        }
        var guide = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t => t.name == "AF_Guide_ToHealthRoom");
        Vector3 rp = rig ? rig.transform.position : Vector3.zero;
        var jar = GameObject.Find("Jar_Clear").transform.position;
        ClaudeSceneCapture.Capture(Path.Combine(Out, "af_1_pingpong_dialog.png"), new Vector3(rp.x, jar.y + 0.62f, rp.z - 0.1f),
            Quaternion.LookRotation(jar + Vector3.up * 0.25f - new Vector3(rp.x, jar.y + 0.62f, rp.z - 0.1f)), 70, rig);
        foreach (var dlg in dlgs) dlg.root.SetActive(false);
        ClaudeSceneCapture.Capture(Path.Combine(Out, "af_2_pingpong_buttons.png"), new Vector3(rp.x, jar.y + 0.62f, rp.z - 0.1f),
            Quaternion.LookRotation(jar - new Vector3(rp.x, jar.y + 0.62f, rp.z - 0.1f)), 60, rig);
        if (guide) guide.gameObject.SetActive(true);
        var hcRoom = GameObject.Find("HealthChoice_Room").transform;
        var shell = FindDeep(hcRoom, "Room_Shell") ?? hcRoom;
        var door = shell.TransformPoint(new Vector3(-1.45f, 0, 3.25f));
        var eye = new Vector3(rp.x - 0.2f, hcRoom.position.y + 1.6f, rp.z + 0.4f);
        ClaudeSceneCapture.Capture(Path.Combine(Out, "af_3_guide_to_door.png"), eye, Quaternion.LookRotation(new Vector3(door.x, hcRoom.position.y + 0.9f, door.z) - eye), 75, rig);
        var eye2 = shell.TransformPoint(new Vector3(-1.2f, 1.65f, 3.6f));
        var tgt = shell.TransformPoint(new Vector3(0f, 0.8f, 7.4f));
        ClaudeSceneCapture.Capture(Path.Combine(Out, "af_4_hc_room_entry.png"), eye2, Quaternion.LookRotation(tgt - eye2), 75, rig);
        foreach (var dlg in dlgs) if (dlg.name.Contains("Crate")) dlg.root.SetActive(true);
        var eye3 = shell.TransformPoint(new Vector3(0f, 1.6f, 6.1f));
        var tgt3 = shell.TransformPoint(new Vector3(0f, 0.85f, 7.3f));
        ClaudeSceneCapture.Capture(Path.Combine(Out, "af_5_crate_dialog.png"), eye3, Quaternion.LookRotation(tgt3 - eye3), 70, rig);
        foreach (var dlg in dlgs) dlg.root.SetActive(false);
        ClaudeSceneCapture.Capture(Path.Combine(Out, "af_6_crate_button.png"), eye3, Quaternion.LookRotation(tgt3 - eye3), 70, rig);
        if (guide) guide.gameObject.SetActive(false);
    }
}
