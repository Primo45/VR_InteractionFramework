// Play mode check: why can't the player walk? Reports the player rig (locomotion components, character controller),
// what the player's body capsule touches, and tries a small move in 4 directions.
// Menu: Tools > Claude Look > Exam: walk check (playing)
using System.IO;
using System.Linq;
using System.Text;
using BNG;
using UnityEditor;
using UnityEngine;

public static class ClaudeWalkCheck
{
    static string OutDir => System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
    static string PathOf(Transform x) => x.parent ? PathOf(x.parent) + "/" + x.name : x.name;

    [MenuItem("Tools/Claude Look/Exam: walk check (playing)")]
    static void Check()
    {
        var log = new StringBuilder("# Walk check\n\n");
        if (!Application.isPlaying) { log.AppendLine("- not playing"); Write(log); return; }
        foreach (var pc in Object.FindObjectsByType<BNGPlayerController>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            log.AppendLine($"- BNGPlayerController {PathOf(pc.transform)} active {pc.gameObject.activeInHierarchy} enabled {pc.enabled}");
        foreach (var lm in Object.FindObjectsByType<LocomotionManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            log.AppendLine($"- LocomotionManager {PathOf(lm.transform)} active {lm.gameObject.activeInHierarchy} enabled {lm.enabled} type {lm.SelectedLocomotion}");
        foreach (var sl in Object.FindObjectsByType<SmoothLocomotion>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            log.AppendLine($"- SmoothLocomotion {PathOf(sl.transform)} active {sl.gameObject.activeInHierarchy} enabled {sl.enabled} speed {sl.MovementSpeed}");
        foreach (var tp in Object.FindObjectsByType<PlayerTeleport>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            log.AppendLine($"- PlayerTeleport {PathOf(tp.transform)} active {tp.gameObject.activeInHierarchy} enabled {tp.enabled}");
        foreach (var cc in Object.FindObjectsByType<CharacterController>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            log.AppendLine($"- CharacterController {PathOf(cc.transform)} active {cc.gameObject.activeInHierarchy} enabled {cc.enabled} pos {cc.transform.position:F3} centre {cc.center:F3} height {cc.height:F2} radius {cc.radius:F2} grounded {cc.isGrounded}");
            if (!cc.enabled || !cc.gameObject.activeInHierarchy) continue;
            Vector3 c = cc.transform.TransformPoint(cc.center);
            float half = Mathf.Max(cc.height * 0.5f - cc.radius, 0f);
            var hits = Physics.OverlapCapsule(c + Vector3.up * half, c - Vector3.up * half, cc.radius + 0.02f, ~0, QueryTriggerInteraction.Ignore);
            foreach (var h in hits.Where(h => h.transform != cc.transform && !h.transform.IsChildOf(cc.transform)))
                log.AppendLine($"  - touches {PathOf(h.transform)} ({h.GetType().Name}, layer {LayerMask.LayerToName(h.gameObject.layer)}) bounds {h.bounds.center:F2} size {h.bounds.size:F2}");
            Vector3 start = cc.transform.position;
            foreach (var d in new[] { Vector3.forward, Vector3.back, Vector3.left, Vector3.right })
            {
                cc.Move(d * 0.3f);
                log.AppendLine($"  - try move {d}: moved {(cc.transform.position - start).magnitude * 100f:F1} cm");
                cc.enabled = false; cc.transform.position = start; cc.enabled = true;
            }
        }
        foreach (var rb in Object.FindObjectsByType<Rigidbody>(FindObjectsSortMode.None).Where(r => r.name.Contains("Player") || r.name.Contains("XR Rig")))
            log.AppendLine($"- Rigidbody {PathOf(rb.transform)} kinematic {rb.isKinematic} constraints {rb.constraints}");
        Write(log);
    }

    static void Write(StringBuilder log) { Directory.CreateDirectory(OutDir); File.WriteAllText(System.IO.Path.Combine(OutDir, "walk_check.md"), log.ToString()); Debug.Log(log.ToString()); }
}
