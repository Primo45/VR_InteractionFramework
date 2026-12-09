#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Scene 04 room-size helpers:
///  - "Room 80 - restore backup": puts back Assets/_Scenes/_Backups/Scene_04_before_room80.unity as Scene 04.
///  - "Room 80 - plan dump": lists every piece of furniture / wall item (the merged wall-decor mesh split into its
///    items, with their materials) with its box, to plan the smaller room. SceneCaptures/room80_plan.md
/// </summary>
public static class ClaudeRoomPlan04
{
    public const string Backup = "Assets/_Scenes/_Backups/Scene_04_before_room80.unity";
    const string ScenePath = "Assets/_Scenes/Scene_04_PhysicalExam.unity";

    [MenuItem("Tools/Claude Props/Room 80 - restore backup (Scene 04)")]
    public static void Restore()
    {
        if (!File.Exists(Backup)) { Debug.LogError("[Claude] no backup " + Backup); return; }
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        File.Copy(Backup, ScenePath, true);
        AssetDatabase.ImportAsset(ScenePath, ImportAssetOptions.ForceUpdate);
        EditorSceneManager.OpenScene(ScenePath);
        Debug.Log("[Claude] Scene 04 restored from the backup");
    }

    [MenuItem("Tools/Claude Props/Room 80 - plan dump (Scene 04)")]
    public static void Plan()
    {
        var sb = new StringBuilder("# Scene 04 room plan dump\n\n");
        var scene = EditorSceneManager.GetActiveScene();
        Transform Root(string n) => scene.GetRootGameObjects().FirstOrDefault(g => g.name == n)?.transform;
        var room = Root("NewDoc_Room");
        var shell = room.Find("Room_Shell");
        var shellB = shell.GetComponent<Renderer>().bounds;
        sb.Append($"- shell {B(shellB)}\n");
        void Line(string name, Bounds b, string extra = "") => sb.Append($"- {name}: {B(b)}{extra}\n");
        foreach (Transform c in room) if (c.gameObject.activeInHierarchy && c.name != "Wall_Decor_Equipment" && Bnd(c, out var b)) Line("room/" + c.name, b);
        foreach (var n in new[] { "NewDoc_Chairs", "NewDoc_FrontWall" }) { var r = Root(n); if (r) foreach (Transform c in r) if (Bnd(c, out var b)) Line(n + "/" + c.name, b); }
        foreach (var n in new[] { "NewDoc_BP_SideTable" }) { var r = Root(n); if (r && Bnd(r, out var b)) Line(n, b); }
        var me = Root("Medical_Equipment");
        if (me) foreach (Transform g in me) foreach (Transform c in g) if (c.gameObject.activeInHierarchy && Bnd(c, out var b)) Line(g.name + "/" + c.name, b);
        var rig = Root("Lighting_Rig");
        if (rig) foreach (var l in rig.GetComponentsInChildren<Light>(true)) sb.Append($"- light {l.name} {l.type} {l.lightmapBakeType} at {l.transform.position:F2}\n");

        // the merged decor mesh, split into items
        var decorT = room.Find("Wall_Decor_Equipment");
        var mesh = decorT.GetComponent<MeshFilter>().sharedMesh;
        var mats = decorT.GetComponent<Renderer>().sharedMaterials;
        var v = mesh.vertices; var world = v.Select(p => decorT.TransformPoint(p)).ToArray();
        var parent = Enumerable.Range(0, v.Length).ToArray();
        int Find(int a) { while (parent[a] != a) { parent[a] = parent[parent[a]]; a = parent[a]; } return a; }
        void Join(int a, int b) { a = Find(a); b = Find(b); if (a != b) parent[a] = b; }
        var weld = new Dictionary<Vector3Int, int>();
        for (int i = 0; i < world.Length; i++) { var k = Vector3Int.RoundToInt(world[i] * 1000f); if (weld.TryGetValue(k, out var j)) Join(i, j); else weld[k] = i; }
        var vMat = new int[v.Length];
        for (int s = 0; s < mesh.subMeshCount; s++) { var tri = mesh.GetTriangles(s); for (int i = 0; i < tri.Length; i += 3) { Join(tri[i], tri[i + 1]); Join(tri[i], tri[i + 2]); vMat[tri[i]] = vMat[tri[i + 1]] = vMat[tri[i + 2]] = s; } }
        var groups = new Dictionary<int, List<int>>();
        for (int i = 0; i < v.Length; i++) { int r = Find(i); if (!groups.TryGetValue(r, out var l)) groups[r] = l = new List<int>(); l.Add(i); }
        int id = 0;
        foreach (var g in groups.Values.OrderBy(g => g.Min()))
        {
            var pts = g.Where(i => world[i].y > shellB.min.y - 0.2f && world[i].y < shellB.max.y + 0.2f).Select(i => world[i]).ToList();
            if (pts.Count == 0) { sb.Append($"- decor piece {id++}: {g.Count} verts all outside the room height\n"); continue; }
            var b = new Bounds(pts[0], Vector3.zero); foreach (var p in pts) b.Encapsulate(p);
            var mm = string.Join("/", g.Select(i => vMat[i]).Distinct().Select(s => s < mats.Length && mats[s] ? mats[s].name : "?"));
            sb.Append($"- decor piece {id++}: {B(b)} {g.Count}v [{mm}]{(pts.Count < g.Count ? $" ({g.Count - pts.Count} stray verts)" : "")}\n");
        }
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/room80_plan.md", sb.ToString());
        Debug.Log("[Claude] room plan dump written");
    }

    static string B(Bounds b) => $"x {b.min.x:F2}..{b.max.x:F2} y {b.min.y:F2}..{b.max.y:F2} z {b.min.z:F2}..{b.max.z:F2}";
    static bool Bnd(Transform t, out Bounds b)
    {
        b = default; bool any = false;
        foreach (var r in t.GetComponentsInChildren<Renderer>(false))
        {
            if (!r.enabled || r is ParticleSystemRenderer || r is LineRenderer || r.GetComponentInParent<Canvas>(true)) continue;
            if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds);
        }
        return any;
    }
}
#endif
