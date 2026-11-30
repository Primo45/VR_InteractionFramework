// Reports floor colliders and player physics setup in the active scene.
// Menu: Tools > Claude > Debug: Player floor check
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ClaudeFloorDebug
{
    [MenuItem("Tools/Claude/Debug: Player floor check")]
    public static void Run()
    {
        var sb = new StringBuilder();
        var pc = Object.FindObjectsOfType<CharacterController>(true);
        foreach (var c in pc)
            sb.AppendLine($"CC {c.name} enabled={c.enabled} active={c.gameObject.activeInHierarchy} layer={LayerMask.LayerToName(c.gameObject.layer)} pos={c.transform.position} center={c.center} h={c.height} r={c.radius} step={c.stepOffset}");
        var bng = Object.FindObjectOfType<BNG.BNGPlayerController>(true);
        if (bng) sb.AppendLine($"BNG minElev={bng.MinElevation} maxElev={bng.MaxElevation} grounded={bng.GroundedLayers.value}");
        var grav = Object.FindObjectOfType<BNG.PlayerGravity>(true);
        if (grav) sb.AppendLine($"Gravity enabled={grav.enabled} gravityEnabled={grav.GravityEnabled}");
        foreach (var col in Object.FindObjectsOfType<Collider>(true))
        {
            var b = col.bounds;
            if (b.size.x < 1.5f || b.size.z < 1.5f) continue;
            sb.AppendLine($"COL {Path(col.transform)} type={col.GetType().Name} enabled={col.enabled} active={col.gameObject.activeInHierarchy} trigger={col.isTrigger} layer={LayerMask.LayerToName(col.gameObject.layer)} center={b.center} size={b.size}");
        }
        if (pc.Length > 0)
        {
            int pl = pc[0].gameObject.layer;
            for (int i = 0; i < 32; i++) if (!string.IsNullOrEmpty(LayerMask.LayerToName(i)) && Physics.GetIgnoreLayerCollision(pl, i)) sb.AppendLine("player ignores layer " + LayerMask.LayerToName(i));
        }
        File.WriteAllText(System.IO.Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "floor_debug.txt"), sb.ToString());
        Debug.Log("[FloorDebug] written");
    }

    static string Path(Transform t) { var s = t.name; while (t.parent) { t = t.parent; s = t.name + "/" + s; } return s; }
}
