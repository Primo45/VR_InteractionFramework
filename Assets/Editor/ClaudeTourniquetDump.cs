// Read-only: what the tourniquet in Scene 04 is made of (components, collider, grab settings) and the arm band visual.
// Menu: Tools > Claude Look > Tourniquet: dump (Scene 04)
using System.IO;
using System.Linq;
using System.Text;
using BNG;
using UnityEditor;
using UnityEngine;

public static class ClaudeTourniquetDump
{
    [MenuItem("Tools/Claude Look/Exam: tourniquet dump (Scene 04)")]
    static void Dump()
    {
        var log = new StringBuilder("# Tourniquet dump\n\n");
        var all = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true)).ToList();
        log.AppendLine("scene: " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().path);
        foreach (var t in all.Where(t => t.name.ToLower().Contains("tourniquet")))
        {
            log.AppendLine($"\n## {Path(t)}  active {t.gameObject.activeInHierarchy} layer {LayerMask.LayerToName(t.gameObject.layer)} pos {t.position:F3} rot {t.eulerAngles:F0} lossy {t.lossyScale:F3}");
            foreach (var c in t.GetComponents<Component>())
            {
                string extra = "";
                if (c is BoxCollider bc) extra = $" center {bc.center:F3} size {bc.size:F3} trigger {bc.isTrigger} enabled {bc.enabled} world {Vector3.Scale(bc.size, t.lossyScale):F3}";
                if (c is Rigidbody rb) extra = $" kinematic {rb.isKinematic} gravity {rb.useGravity}";
                if (c is Grabbable g) extra = $" enabled {g.enabled} grabButton {g.GrabButton} grabPhysics {g.GrabPhysics} grabMechanic {g.GrabMechanic} remote {g.RemoteGrabbable} remoteDist {g.RemoteGrabDistance}";
                if (c is BloodTool bt) extra = $" tool {bt.tool} reach {bt.reach} tip {bt.tipRadius} enabled {bt.enabled}";
                if (c is Renderer r) extra = $" bounds {r.bounds.size:F3} mat {(r.sharedMaterial ? r.sharedMaterial.name : "-")}";
                if (c is MeshFilter mf) extra = $" mesh {(mf.sharedMesh ? mf.sharedMesh.name + " " + mf.sharedMesh.bounds.size.ToString("F3") : "-")}";
                log.AppendLine($"  - {c.GetType().Name}{extra}");
            }
        }
        var ctl = Object.FindFirstObjectByType<ExamStationsController>(FindObjectsInactive.Include);
        if (ctl)
        {
            var v = ctl.tourniquetVisual;
            log.AppendLine($"\n## controller.tourniquetVisual = {(v ? Path(v.transform) : "none")}");
            if (v) foreach (var c in v.GetComponents<Component>()) log.AppendLine($"  - {c.GetType().Name}{(c is Renderer r ? " mat " + (r.sharedMaterial ? r.sharedMaterial.name : "-") : "")}");
        }
        foreach (var gb in all.Select(t => t.GetComponent<Grabbable>()).Where(g => g).Take(6))
            log.AppendLine($"\nreference grabbable {Path(gb.transform)} layer {LayerMask.LayerToName(gb.gameObject.layer)} button {gb.GrabButton} physics {gb.GrabPhysics} remote {gb.RemoteGrabbable}");
        var grabbers = Object.FindObjectsByType<Grabber>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var gr in grabbers.Take(4)) log.AppendLine($"grabber {Path(gr.transform)}");
        var body = Object.FindObjectsByType<PatientBodyInfo>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var b in body.Take(3)) log.AppendLine($"body {b.name}: upperArmRadius {b.upperArmRadius:F3} forearmRadius {b.forearmRadius:F3}");
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/tourniquet_dump.md", log.ToString());
        Debug.Log(log.ToString());
    }

    static string Path(Transform t) { var s = t.name; for (var p = t.parent; p; p = p.parent) s = p.name + "/" + s; return s; }
}
