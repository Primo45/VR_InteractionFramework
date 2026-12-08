#if UNITY_EDITOR
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Reads (does not change) the result tablet in Scene 06: canvas size, scale, distance from the player start, and a picture.</summary>
public static class ClaudeResultDump
{
    [MenuItem("Tools/Claude Result/Read tablet (Scene 06)")]
    static void Run()
    {
        var sb = new StringBuilder("# Result tablet\n\n");
        var pivot = GameObject.Find("ResultTabletPivot");
        var cam = Camera.main;
        sb.Append($"- scene {SceneManager.GetActiveScene().name}\n");
        if (cam) sb.Append($"- camera {cam.transform.position:F2} fwd {cam.transform.forward:F2}\n");
        var rig = GameObject.Find("XR Rig Advanced");
        if (rig) sb.Append($"- rig {rig.transform.position:F2}\n");
        var spot = GameObject.Find("PatientSpot");
        if (spot) sb.Append($"- PatientSpot {spot.transform.position:F2}\n");
        if (!pivot) { sb.Append("- no ResultTabletPivot\n"); }
        else Dump(pivot.transform, 0, sb);
        foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var rt = (RectTransform)c.transform;
            var w = Vector3.Scale(rt.rect.size, rt.lossyScale);
            sb.Append($"- CANVAS {Path(c.transform)} mode {c.renderMode} active {c.gameObject.activeInHierarchy} rect {rt.rect.size} lossy {rt.lossyScale.x:F5} → {w.x:F2}×{w.y:F2} m at {rt.position:F2} rot {rt.eulerAngles:F0}\n");
        }
        Directory.CreateDirectory("SceneCaptures");
        File.WriteAllText("SceneCaptures/result_tablet.md", sb.ToString());
        if (pivot && cam) Shot(cam.transform.position, pivot.transform.position, "SceneCaptures/result_tablet_view.png");
        Debug.Log("[Claude] result tablet read");
    }

    static void Dump(Transform t, int d, StringBuilder sb)
    {
        if (d > 3) return;
        var rt = t as RectTransform;
        sb.Append(new string(' ', d * 2)).Append($"- {t.name} pos {t.position:F2} local {t.localPosition:F2} scale {t.localScale:F4} rot {t.eulerAngles:F0}");
        if (rt) sb.Append($" rect {rt.rect.size}");
        sb.Append('\n');
        foreach (Transform c in t) Dump(c, d + 1, sb);
    }

    static string Path(Transform t) { var s = t.name; while (t.parent) { t = t.parent; s = t.name + "/" + s; } return s; }

    static void Shot(Vector3 eye, Vector3 at, string file)
    {
        var go = new GameObject("tmpcam"); var c = go.AddComponent<Camera>();
        c.transform.position = eye; c.transform.LookAt(at); c.fieldOfView = 90; c.nearClipPlane = 0.02f;
        var rtx = new RenderTexture(1600, 900, 24); c.targetTexture = rtx; c.Render();
        RenderTexture.active = rtx; var tex = new Texture2D(1600, 900, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); tex.Apply(); RenderTexture.active = null;
        File.WriteAllBytes(file, tex.EncodeToPNG());
        c.targetTexture = null; Object.DestroyImmediate(rtx); Object.DestroyImmediate(go); Object.DestroyImmediate(tex);
    }
}
#endif
