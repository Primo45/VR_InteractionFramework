#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Scene 04: the blood-draw needle becomes the new 10 ml syringe in the stainless tray.
///  - the old butterfly needle + holder meshes under Tool_Needle are deleted
///  - the syringe meshes move under Tool_Needle (which keeps BloodTool "needle", Grabbable, Rigidbody, GrabGlow,
///    NameTag and every link the controller has), so the whole blood-draw logic stays exactly the same
///  - NeedleTipPoint marks the needle tip (it touches the skin, goes into the vein, and is what reaches the sharps bin)
///  - SyringeFill + a red blood column inside the barrel: it fills while the plunger is drawn back during the draw
/// </summary>
public static class ClaudeNeedleSwap
{
    static readonly string[] PlungerNames = { "Syringe_Stopper", "Syringe_PlungerRodA", "Syringe_PlungerRodB", "Syringe_PlungerSeat", "Syringe_PlungerThumb" };

    [MenuItem("Tools/Claude Props/Use the new syringe for the blood draw (Scene 04)")]
    static void Run()
    {
        var log = new StringBuilder("# New syringe = blood-draw needle\n\n");
        var scene = EditorSceneManager.GetActiveScene();
        if (!scene.name.Contains("Scene_04")) { Debug.LogError("[Claude] open Scene_04_PhysicalExam first"); return; }
        var set = FindNamed("Blood_Collection_Set");
        var tool = set ? set.Find("Tool_Needle") : null;
        var syr = set ? set.Find("Syringe_10ml") : null;
        if (!tool) { Debug.LogError("[Claude] Tool_Needle not found"); return; }
        if (!syr && tool.Find("Syringe_Barrel")) { Report(tool, log); return; }
        if (!syr)
        {
            // the syringe from Medical_Props, lying in the stainless tray where Tool_Needle now is
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Medical_Props/Syringe_10ml.fbx");
            if (!asset) { Debug.LogError("[Claude] Assets/Medical_Props/Syringe_10ml.fbx not found"); return; }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(asset, set);
            Undo.RegisterCreatedObjectUndo(go, "syringe");
            go.name = "Syringe_10ml";
            go.transform.SetPositionAndRotation(tool.position, Quaternion.Euler(0, 90, 0));
            syr = go.transform;
            log.Append($"- Syringe_10ml put back at {syr.position:F3}\n");
        }
        // a model instance cannot give its children away: make it plain objects first
        if (PrefabUtility.IsPartOfPrefabInstance(syr.gameObject))
            PrefabUtility.UnpackPrefabInstance(PrefabUtility.GetOutermostPrefabInstanceRoot(syr.gameObject), PrefabUnpackMode.Completely, InteractionMode.UserAction);

        // 1. the old butterfly needle + holder go
        foreach (Transform ch in tool.Cast<Transform>().ToList())
            if (ch.name != "NameTag") { log.Append($"- deleted old {ch.name}\n"); Undo.DestroyObjectImmediate(ch.gameObject); }

        // 2. Tool_Needle takes the syringe's place; the syringe meshes become its children
        Undo.RecordObject(tool, "needle");
        var nameTag = tool.Find("NameTag");
        Vector3 tagLocal = nameTag ? nameTag.localPosition : Vector3.zero;
        tool.SetPositionAndRotation(syr.position, Quaternion.Euler(0, syr.eulerAngles.y, 0));
        foreach (Transform ch in syr.Cast<Transform>().ToList()) Undo.SetTransformParent(ch, tool, "needle");
        if (syr.childCount > 0) { Debug.LogError("[Claude] could not move the syringe meshes — nothing deleted"); return; }
        Undo.DestroyObjectImmediate(syr.gameObject);
        log.Append($"- Tool_Needle moved into the stainless tray at {tool.position:F3}\n");

        // 3. needle end at local +Z (the draw lays the instrument along the forearm with +Z into the arm)
        var parts = tool.Cast<Transform>().Where(t => t.name.StartsWith("Syringe_")).ToList();
        Bounds Local(string n) { var t = tool.Find(n); return t ? LocalBounds(tool, t) : default; }
        var barrel = Local("Syringe_Barrel");
        var needleB = Local("Syringe_NeedleTip").size == Vector3.zero ? Local("Syringe_Needle") : Local("Syringe_NeedleTip");
        int ax = barrel.size.x >= barrel.size.y && barrel.size.x >= barrel.size.z ? 0 : barrel.size.y >= barrel.size.z ? 1 : 2;
        log.Append($"- barrel size (local) {barrel.size:F4}, long axis {"XYZ"[ax]}\n");
        if (ax != 2)
        {
            // turn the meshes so the long axis is Z
            var rot = ax == 0 ? Quaternion.Euler(0, 90, 0) : Quaternion.Euler(90, 0, 0);
            foreach (var p in parts) { p.localPosition = rot * (p.localPosition - barrel.center) + barrel.center; p.localRotation = rot * p.localRotation; }
            barrel = Local("Syringe_Barrel"); needleB = Local("Syringe_NeedleTip").size == Vector3.zero ? Local("Syringe_Needle") : Local("Syringe_NeedleTip");
        }
        if (needleB.center.z < barrel.center.z)
        {
            var rot = Quaternion.Euler(0, 180, 0);
            foreach (var p in parts) { p.localPosition = rot * (p.localPosition - barrel.center) + barrel.center; p.localRotation = rot * p.localRotation; }
            barrel = Local("Syringe_Barrel"); needleB = Local("Syringe_NeedleTip").size == Vector3.zero ? Local("Syringe_Needle") : Local("Syringe_NeedleTip");
            log.Append("- syringe turned so the needle points to +Z\n");
        }
        // keep the syringe where it lay in the tray (the turns were about the barrel centre)

        // 4. the needle tip
        var tip = new GameObject("NeedleTipPoint").transform;
        Undo.RegisterCreatedObjectUndo(tip.gameObject, "tip");
        tip.SetParent(tool, false);
        tip.localPosition = new Vector3(needleB.center.x, needleB.center.y, needleB.max.z);
        log.Append($"- needle tip (local) {tip.localPosition:F4}\n");

        // 5. grab box around the syringe (barrel, plunger, hub; the thin needle is part of it too)
        var all = new Bounds(); bool any = false;
        foreach (var p in parts) { var b = LocalBounds(tool, p); if (b.size == Vector3.zero) continue; if (!any) { all = b; any = true; } else all.Encapsulate(b); }
        var box = tool.GetComponent<BoxCollider>();
        Undo.RecordObject(box, "box");
        box.center = all.center;
        box.size = new Vector3(Mathf.Max(all.size.x, 0.035f), Mathf.Max(all.size.y, 0.035f), all.size.z + 0.01f);
        log.Append($"- grab box centre {box.center:F3} size {box.size:F3}\n");
        if (nameTag) { nameTag.localPosition = new Vector3(all.center.x, all.max.y + 0.11f, all.center.z); log.Append($"- name tag {tagLocal:F3} → {nameTag.localPosition:F3}\n"); }

        // 6. the blood column + plunger travel
        var stopper = Local("Syringe_Stopper");
        if (stopper.size == Vector3.zero) stopper = new Bounds(new Vector3(barrel.center.x, barrel.center.y, barrel.max.z - 0.01f), new Vector3(barrel.size.x * 0.8f, barrel.size.y * 0.8f, 0.006f));
        float room = stopper.min.z - barrel.min.z - 0.012f;                 // how far the stopper can go back inside the barrel
        float pull = Mathf.Clamp(Mathf.Min(0.032f, room), 0.01f, 0.05f);
        float dia = Mathf.Min(stopper.size.x, stopper.size.y) * 0.96f;
        log.Append($"- stopper front z {stopper.max.z:F4}, barrel z {barrel.min.z:F4}..{barrel.max.z:F4}, travel {pull * 1000f:F0} mm, blood diameter {dia * 1000f:F1} mm\n");

        var pivot = new GameObject("Syringe_Blood").transform;
        Undo.RegisterCreatedObjectUndo(pivot.gameObject, "blood");
        pivot.SetParent(tool, false);
        pivot.localPosition = new Vector3(stopper.center.x, stopper.center.y, stopper.max.z + 0.0005f);
        pivot.localRotation = Quaternion.FromToRotation(Vector3.up, Vector3.back);     // +Y toward the plunger end
        var cyl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Object.DestroyImmediate(cyl.GetComponent<Collider>());
        cyl.name = "Blood";
        cyl.transform.SetParent(pivot, false);
        cyl.transform.localPosition = new Vector3(0, 0.5f, 0);
        cyl.transform.localScale = new Vector3(dia, 0.5f, dia);
        var mat = FindMaterial("Med_Blood");
        if (mat) cyl.GetComponent<MeshRenderer>().sharedMaterial = mat;
        cyl.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        log.Append($"- blood material {(mat ? mat.name : "MISSING")}\n");

        var fill = tool.GetComponent<SyringeFill>();
        if (!fill) fill = Undo.AddComponent<SyringeFill>(tool.gameObject);
        fill.blood = pivot;
        fill.plunger = PlungerNames.Select(n => tool.Find(n)).Where(t => t).ToArray();
        fill.axisLocal = Vector3.back;
        fill.pull = pull;
        pivot.gameObject.SetActive(false);
        log.Append($"- plunger parts moved by the draw: {string.Join(", ", fill.plunger.Select(t => t.name))}\n");

        // 7. the BloodTool keeps its logic; its tip radius fits a needle point
        var bt = tool.GetComponent<BloodTool>();
        Undo.RecordObject(bt, "bt");
        bt.tipRadius = 0.004f;
        log.Append($"- BloodTool tool={bt.tool}, tipRadius {bt.tipRadius}\n");
        var grab = tool.GetComponent<BNG.Grabbable>();
        log.Append($"- Grabbable {(grab ? "kept" : "MISSING")}, Rigidbody {(tool.GetComponent<Rigidbody>() ? "kept" : "MISSING")}\n");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.Append($"- {scene.name} saved\n");

        // pictures: as it lies, and with a full draw (only for the picture)
        var c = tool.TransformPoint(all.center);
        Shot(c + new Vector3(0, 0.22f, 0) - tool.right * 0.18f, c, "SceneCaptures/syringe_tray.png");
        fill.SetFill(1f);
        Shot(c + new Vector3(0, 0.22f, 0) - tool.right * 0.18f, c, "SceneCaptures/syringe_full.png");
        fill.SetFill(0f);
        pivot.gameObject.SetActive(false);
        EditorSceneManager.SaveScene(scene);
        File.WriteAllText("SceneCaptures/syringe_swap.md", log.ToString());
        Selection.activeGameObject = tool.gameObject;
        Debug.Log("[Claude] the new syringe is the blood-draw needle");
    }

    /// <summary>Already set up: write what is there and take the two pictures (changes nothing in the scene).</summary>
    static void Report(Transform tool, StringBuilder log)
    {
        log.Append("- already set up; checking\n");
        var fill = tool.GetComponent<SyringeFill>(); var box = tool.GetComponent<BoxCollider>(); var bt = tool.GetComponent<BloodTool>();
        var tip = tool.Find("NeedleTipPoint");
        log.Append($"- Tool_Needle at {tool.position:F3} rot {tool.eulerAngles:F0}\n");
        log.Append($"- children: {string.Join(", ", tool.Cast<Transform>().Select(t => t.name))}\n");
        if (box) log.Append($"- grab box centre {box.center:F4} size {box.size:F4}\n");
        if (tip) log.Append($"- needle tip local {tip.localPosition:F4} world {tip.position:F3}\n");
        if (bt) log.Append($"- BloodTool {bt.tool} tipRadius {bt.tipRadius}\n");
        if (fill) log.Append($"- SyringeFill pull {fill.pull * 1000f:F0} mm axis {fill.axisLocal} blood {(fill.blood ? fill.blood.name : "none")} plunger {(fill.plunger == null ? 0 : fill.plunger.Length)}: {(fill.plunger == null ? "" : string.Join(", ", fill.plunger.Where(t => t).Select(t => t.name)))}\n");
        var all = new Bounds(); bool any = false;
        foreach (Transform p in tool) { var b = LocalBounds(tool, p); if (b.size == Vector3.zero) continue; if (!any) { all = b; any = true; } else all.Encapsulate(b); }
        log.Append($"- syringe meshes local bounds {all.center:F4} size {all.size:F4}\n");
        var c = tool.TransformPoint(all.center);
        Shot(c + new Vector3(0, 0.22f, 0) - tool.right * 0.18f, c, "SceneCaptures/syringe_tray.png");
        if (fill)
        {
            fill.SetFill(1f);
            Shot(c + new Vector3(0, 0.22f, 0) - tool.right * 0.18f, c, "SceneCaptures/syringe_full.png");
            fill.SetFill(0f);
            if (fill.blood) fill.blood.gameObject.SetActive(false);
        }
        File.WriteAllText("SceneCaptures/syringe_swap.md", log.ToString());
        Debug.Log("[Claude] syringe checked");
    }

    /// <summary>Bounds of a part's meshes in the tool's local space.</summary>
    static Bounds LocalBounds(Transform tool, Transform part)
    {
        var mf = part.GetComponent<MeshFilter>();
        if (!mf || !mf.sharedMesh) return default;
        var mb = mf.sharedMesh.bounds; bool first = true; var b = new Bounds();
        for (int i = 0; i < 8; i++)
        {
            var corner = mb.center + Vector3.Scale(mb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
            var p = tool.InverseTransformPoint(part.TransformPoint(corner));
            if (first) { b = new Bounds(p, Vector3.zero); first = false; } else b.Encapsulate(p);
        }
        return b;
    }

    static Material FindMaterial(string n)
    {
        foreach (var g in AssetDatabase.FindAssets(n + " t:Material"))
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(g));
            if (m && m.name == n) return m;
        }
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (r.sharedMaterial && r.sharedMaterial.name == n) return r.sharedMaterial;
        return null;
    }

    static Transform FindNamed(string n)
    {
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == n && t.gameObject.scene.IsValid()) return t;
        return null;
    }

    static void Shot(Vector3 eye, Vector3 at, string file)
    {
        Directory.CreateDirectory("SceneCaptures");
        var go = new GameObject("tmpcam"); var c = go.AddComponent<Camera>();
        c.transform.position = eye; c.transform.LookAt(at); c.fieldOfView = 40; c.nearClipPlane = 0.01f;
        var rt = new RenderTexture(1280, 800, 24); c.targetTexture = rt; c.Render();
        RenderTexture.active = rt; var tex = new Texture2D(1280, 800, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1280, 800), 0, 0); tex.Apply(); RenderTexture.active = null;
        File.WriteAllBytes(file, tex.EncodeToPNG());
        c.targetTexture = null; Object.DestroyImmediate(rt); Object.DestroyImmediate(go); Object.DestroyImmediate(tex);
    }
}
#endif
