// Play mode check: can the player's hand grab the tourniquet (and, for comparison, the gloves)?
// For each tool: what colliders / grabbables are around it, which grabbable a hand placed just above it would pick,
// and whether the real BNG Grabber can hold it.
// Menu: Tools > Claude Look > Exam: grab check tourniquet (playing)
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BNG;
using UnityEditor;
using UnityEngine;

public static class ClaudeGrabCheck
{
    static string OutDir => System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
    static string PathOf(Transform x) => x.parent ? PathOf(x.parent) + "/" + x.name : x.name;
    static int step; static double next; static StringBuilder log; static Grabber hand; static string[] tools = { "tourniquet", "gloves" }; static int ti;
    static Vector3 handHome; static Transform handParent;

    [MenuItem("Tools/Claude Look/Exam: grab check tourniquet (playing)")]
    static void Run()
    {
        log = new StringBuilder("# Grab check\n\n");
        if (!Application.isPlaying) { log.AppendLine("- not playing"); Write(); return; }
        var grabbers = Object.FindObjectsByType<Grabber>(FindObjectsSortMode.None);
        foreach (var g in grabbers) log.AppendLine($"- grabber {PathOf(g.transform)} side {g.HandSide} active {g.isActiveAndEnabled} trigger {(g.GetComponent<SphereCollider>() ? g.GetComponent<SphereCollider>().radius * g.transform.lossyScale.x : -1f):F3} m, grabs layers {g.GetComponent<GrabbablesInTrigger>()?.RemoteCollisionLayers.value}");
        hand = grabbers.FirstOrDefault(g => g.HandSide == ControllerHand.Right && g.isActiveAndEnabled) ?? grabbers.FirstOrDefault();
        ti = 0; step = 0; next = EditorApplication.timeSinceStartup + 0.2;
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
    }

    static BloodTool Tool(string n) => Object.FindObjectsByType<BloodTool>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(b => b.tool == n);

    static void Tick()
    {
        if (!Application.isPlaying) { EditorApplication.update -= Tick; return; }
        if (EditorApplication.timeSinceStartup < next) return;
        try
        {
            var t = Tool(tools[ti]);
            switch (step)
            {
                case 0:
                {
                    log.AppendLine($"\n## {tools[ti]}  ({(t ? PathOf(t.transform) : "missing")})");
                    if (!t) { step = 9; break; }
                    var g = t.GetComponent<Grabbable>(); var col = t.GetComponent<Collider>();
                    log.AppendLine($"- active {t.gameObject.activeInHierarchy}, grabbable enabled {(g ? g.enabled : false)}, layer {LayerMask.LayerToName(t.gameObject.layer)}, used {t.Used}, pivot {t.transform.position:F3}, box {(col ? col.bounds.center.ToString("F3") + " size " + col.bounds.size.ToString("F3") : "none")}");
                    var mesh = t.GetComponentsInChildren<MeshRenderer>(true).Where(r => !r.GetComponentInParent<Canvas>(true)).Select(r => r.bounds).ToList();
                    if (mesh.Count > 0) { var b = mesh[0]; foreach (var m in mesh) b.Encapsulate(m); log.AppendLine($"- visible mesh centre {b.center:F3} size {b.size:F3}"); }
                    Vector3 p = col ? col.bounds.center : t.transform.position;
                    foreach (var c in Physics.OverlapSphere(p, 0.12f, ~0, QueryTriggerInteraction.Collide).OrderBy(c => Vector3.Distance(c.ClosestPoint(p), p)))
                    {
                        var gg = c.GetComponentInParent<Grabbable>();
                        log.AppendLine($"  - near: {PathOf(c.transform)} ({c.GetType().Name}{(c.isTrigger ? ", trigger" : "")}, layer {LayerMask.LayerToName(c.gameObject.layer)}){(gg ? $" grabbable={gg.name} pivot {Vector3.Distance(gg.transform.position, p) * 100f:F0} cm" : "")}");
                    }
                    // the hand comes down onto the tool
                    handParent = hand.transform.parent; handHome = hand.transform.position;
                    hand.transform.position = p + Vector3.up * 0.03f;
                    step = 1; next = EditorApplication.timeSinceStartup + 0.3; break;
                }
                case 1:
                {
                    hand.transform.position = (t.GetComponent<Collider>() ? t.GetComponent<Collider>().bounds.center : t.transform.position) + Vector3.up * 0.03f;
                    var git = hand.GetComponent<GrabbablesInTrigger>();
                    log.AppendLine($"- hand placed 3 cm above: nearby [{(git && git.NearbyGrabbables != null ? string.Join(", ", git.NearbyGrabbables.Values.Where(v => v).Select(v => v.name)) : "-")}], valid [{(git && git.ValidGrabbables != null ? string.Join(", ", git.ValidGrabbables.Values.Where(v => v).Select(v => v.name)) : "-")}], closest = {(git && git.ClosestGrabbable ? git.ClosestGrabbable.name : "none")}");
                    var g = t.GetComponent<Grabbable>();
                    hand.GrabGrabbable(g);
                    step = 2; next = EditorApplication.timeSinceStartup + 0.5; break;
                }
                case 2:
                {
                    var g = t.GetComponent<Grabbable>();
                    log.AppendLine($"- after Grabber.GrabGrabbable: held {g.BeingHeld}, tool active {t.gameObject.activeInHierarchy}, tool at {t.transform.position:F3}, hand at {hand.transform.position:F3} ({Vector3.Distance(t.transform.position, hand.transform.position) * 100f:F0} cm)");
                    if (g.BeingHeld) g.DropItem(hand, false, false);
                    hand.transform.position = handHome;
                    step = 3; next = EditorApplication.timeSinceStartup + 1.2; break;
                }
                case 3:
                    log.AppendLine($"- after letting go: tool back at {t.transform.position:F3}, active {t.gameObject.activeInHierarchy}");
                    step = 9; break;
            }
        }
        catch (System.Exception e) { log.AppendLine("EXCEPTION " + e); step = 9; }
        if (step == 9)
        {
            ti++;
            if (ti < tools.Length && tools[ti] != "gloves") { step = 0; next = EditorApplication.timeSinceStartup + 0.3; return; }
            EditorApplication.update -= Tick; Write();
        }
    }

    static void Write() { Directory.CreateDirectory(OutDir); File.WriteAllText(System.IO.Path.Combine(OutDir, "grab_check.md"), log.ToString()); Debug.Log(log.ToString()); }
}
