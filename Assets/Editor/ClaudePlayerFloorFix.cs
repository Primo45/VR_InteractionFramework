// Fixes the player starting below the floor (and then falling out of the room) in the active scene:
// lifts the XR rig so the PlayerController starts 0.5 m above the floor surface (as in Scene 00),
// and thickens thin floor box colliders downward so the character controller cannot slip through.
// Menu: Tools > Claude > Fix: Player starts on floor (active scene)
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ClaudePlayerFloorFix
{
    [MenuItem("Tools/Claude/Fix: Player starts on floor (active scene)")]
    public static void Run()
    {
        var rig = GameObject.Find("XR Rig Advanced");
        var cc = Object.FindObjectOfType<CharacterController>(true);
        if (rig == null || cc == null) { Debug.LogError("[FloorFix] rig/controller not found"); return; }

        // thicken floor colliders: keep the top surface, extend 1 m down
        foreach (var box in Object.FindObjectsOfType<BoxCollider>(true))
        {
            if (!box.name.Contains("Floor") || box.isTrigger) continue;
            var t = box.transform;
            float top = t.TransformPoint(box.center + Vector3.up * box.size.y / 2f).y;
            float scaleY = Mathf.Abs(t.lossyScale.y) > 1e-4f ? Mathf.Abs(t.lossyScale.y) : 1f;
            if (box.size.y * scaleY >= 0.9f) continue;
            Undo.RecordObject(box, "thicken floor");
            float h = 1f / scaleY;
            var c = box.center; c.y = t.InverseTransformPoint(new Vector3(0, top, 0)).y - h / 2f;
            box.size = new Vector3(box.size.x, h, box.size.z);
            box.center = new Vector3(box.center.x, c.y, box.center.z);
            Debug.Log($"[FloorFix] thickened {box.name}, top stays at {top:F2}");
        }

        // find the floor surface under the player
        var p = cc.transform.position;
        float floorY = float.NaN;
        foreach (var h in Physics.RaycastAll(p + Vector3.up * 3f, Vector3.down, 10f, ~0, QueryTriggerInteraction.Ignore))
        {
            if (h.collider.transform.IsChildOf(rig.transform)) continue;
            if (float.IsNaN(floorY) || h.point.y < floorY) floorY = h.point.y;
        }
        if (float.IsNaN(floorY)) { Debug.LogError("[FloorFix] no floor under player"); return; }
        // use the highest surface below the head (desk tops etc. excluded by requiring below player + 0.3)
        float best = float.NegativeInfinity;
        foreach (var h in Physics.RaycastAll(p + Vector3.up * 3f, Vector3.down, 10f, ~0, QueryTriggerInteraction.Ignore))
        {
            if (h.collider.transform.IsChildOf(rig.transform)) continue;
            if (h.point.y <= p.y + 0.3f && h.point.y > best) best = h.point.y;
        }
        if (!float.IsInfinity(best)) floorY = best;

        float want = floorY + 0.5f;
        float dy = want - p.y;
        Undo.RecordObject(rig.transform, "lift rig");
        rig.transform.position += Vector3.up * dy;
        Debug.Log($"[FloorFix] floor {floorY:F2}, player y {p.y:F2} -> {want:F2}");
        EditorSceneManager.MarkSceneDirty(rig.scene);
        EditorSceneManager.SaveScene(rig.scene);
    }
}
