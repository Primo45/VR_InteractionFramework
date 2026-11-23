// Places the medical-device FBX models from Assets/Model/Medical_Devices_FBX into the open scene,
// arranged as stations inside "exam_room". Menu: Tools > Medical Devices > Place In Exam Room
// Re-running replaces the previous "Medical_Equipment" group.
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class PlaceMedicalDevices
{
    const string Folder = "Assets/Model/Medical_Devices_FBX/";
    const string RootName = "Medical_Equipment";

    // Room frame (from exam_room.fbx, Blender coords): x = toward right wall, y = toward back wall.
    static Vector3 O, R, B, Up = Vector3.up;
    static float S = 1f, FloorY;
    static Transform room;

    [MenuItem("Tools/Medical Devices/Place In Exam Room")]
    public static void Place()
    {
        var roomGo = GameObject.Find("exam_room");
        if (roomGo == null) { EditorUtility.DisplayDialog("Medical Devices", "ไม่พบ GameObject ชื่อ exam_room ในซีน", "OK"); return; }
        room = roomGo.transform;

        Bounds floor = B_("Floor"), wl = B_("Wall_Left"), wr = B_("Wall_Right"), wb = B_("Wall_Back");
        R = Flat(wr.center - wl.center); float lr = R.magnitude; R.Normalize();
        S = lr / 5.3f;
        B = Flat(wb.center - floor.center).normalized;
        FloorY = floor.max.y;
        O = floor.center - B * (0.15f * S); O.y = FloorY;

        var old = GameObject.Find(RootName);
        if (old != null) Undo.DestroyObjectImmediate(old);

        var root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Place Medical Devices");

        // ---- 1) Weight & height station (left wall) ----
        var gWH = Group(root, "Station_1_Weight_Height");
        // rod/back (+y of model) against left wall, display facing into the room
        Put("02_Stadiometer", gWH, -2.33f, -0.90f, -R, FloorY);
        Put("01_Digital_Scale", gWH, -2.28f, -1.55f, -R, FloorY);

        // ---- 2) Doctor's desk: BP monitor (facing patient) + EMR/BMI tablet (facing doctor) ----
        float deskY = B_("Desk_Top").max.y;
        var gDesk = Group(root, "Station_2_BP_EMR_Desk");
        Put("03_BP_Monitor_Cuffs", gDesk, 0.05f, 0.88f, B, deskY);
        Put("06_07_EMR_Tablet_BMI", gDesk, -1.05f, 1.18f, -B, deskY);

        // ---- 3) Blood-draw station (right wall, next to the stool) ----
        var gBlood = Group(root, "Station_3_Blood_Draw");
        var table = Put("00_Exam_Table", gBlood, 2.18f, 0.15f, R, FloorY); // long side along the right wall
        float topY = FindChildBounds(table.transform, "Table_Top").max.y;
        Put("04_Blood_Collection_Set", gBlood, 2.15f, 0.55f, R, topY);
        Put("05_Blood_Analyzer", gBlood, 2.20f, -0.05f, R, topY);
        Put("08a_Sharps_Container", gBlood, 2.30f, -0.42f, R, topY);
        Put("08b_Medical_Waste_Bin", gBlood, 2.28f, -0.88f, R, FloorY);

        Selection.activeGameObject = root;
        EditorSceneManager.MarkSceneDirty(root.scene);
        Debug.Log("[PlaceMedicalDevices] วางอุปกรณ์การแพทย์ 9 ชิ้นใน exam_room เรียบร้อย");
    }

    static GameObject Group(GameObject parent, string name)
    {
        var g = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(g, "Group");
        g.transform.SetParent(parent.transform, false);
        return g;
    }

    // bx,by = target centre in room (Blender) coords; backDir = world direction the model's +y (back) should face
    static GameObject Put(string file, GameObject parent, float bx, float by, Vector3 backDir, float surfaceY)
    {
        var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + file + ".fbx");
        if (asset == null) { Debug.LogWarning("Missing " + file); return null; }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
        Undo.RegisterCreatedObjectUndo(go, "Place " + file);
        go.name = file.Substring(file.IndexOf('_') + 1);

        // same import frame/scale as the room, then yaw so the model's back points along backDir
        go.transform.SetPositionAndRotation(Vector3.zero, room.rotation);
        go.transform.localScale = room.lossyScale;
        go.transform.rotation = Quaternion.FromToRotation(B, Flat(backDir).normalized) * room.rotation;

        // snap: horizontal bounds centre to target, bottom on surface
        var b = Bounds(go.transform);
        Vector3 target = O + R * (bx * S) + B * (by * S);
        go.transform.position += new Vector3(target.x - b.center.x, surfaceY - b.min.y + 0.001f, target.z - b.center.z);

        go.transform.SetParent(parent.transform, true);
        return go;
    }

    static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

    static Bounds B_(string child)
    {
        var b = FindChildBounds(room, child);
        if (b.size == Vector3.zero) Debug.LogWarning("exam_room child not found: " + child);
        return b;
    }

    static Bounds FindChildBounds(Transform t, string name)
    {
        var c = t.GetComponentsInChildren<Transform>(true).FirstOrDefault(x => x.name == name);
        return c ? Bounds(c) : new Bounds();
    }

    static Bounds Bounds(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>(true);
        if (rs.Length == 0) return new Bounds(t.position, Vector3.zero);
        var b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        return b;
    }
}
