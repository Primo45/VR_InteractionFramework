// Captures the EMR tablet from the front (player side) to SceneCaptures/tablet_front.png.
// Menu: Tools > Claude > Debug: EMR tablet picture
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class ClaudeTabletShot
{
    [MenuItem("Tools/Claude/Debug: EMR tablet picture")]
    public static void Run()
    {
        var t = Object.FindObjectsOfType<Transform>(true).FirstOrDefault(x => x.name == "07_EMR_Tablet_BMI");
        if (t == null) { Debug.LogError("no tablet"); return; }
        var rs = t.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        var pos = b.center + new Vector3(0, 0.25f, -0.75f);
        ClaudeSceneCapture.Capture(Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "tablet_front.png"),
            pos, Quaternion.LookRotation(b.center - pos), 40f, GameObject.Find("XR Rig Advanced"));
        Debug.Log("[TabletShot] done");
    }
}
