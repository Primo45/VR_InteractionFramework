// Scene 04 follow-up fixes
//  Tools/Claude Look/Exam: dump BP panel (Scene 04)        — layout of the BP panel (every element, its rect in panel space)
//  Tools/Claude Look/Exam: scale keys + sign (Scene 04)    — the whole head of the scale console is a laser key (all faces,
//                                                             so the green round button on the side works too), the green
//                                                             ON/ZERO sign stands upright and turns to the player
// Logs: SceneCaptures/clinic/bp_dump.md, scale2.md
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class ClaudeClinicFix2
{
    static string OutDir => Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures", "clinic");
    static Transform Find(string n) =>
        UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()
            .SelectMany(g => g.GetComponentsInChildren<Transform>(true)).FirstOrDefault(t => t.name == n);

    // ------------------------------------------------------------------------------------------- BP panel dump
    [MenuItem("Tools/Claude Look/Exam: dump BP panel (Scene 04)")]
    static void DumpBP()
    {
        var log = new StringBuilder("# BP panel layout\n\n");
        var p = Find("Station2_BP_Panel");
        if (!p) { log.AppendLine("- not found"); Save(log, "bp_dump.md"); return; }
        Dump(p, p, 0, log);
        // overlaps between visible texts / buttons (panel space, metres*1000)
        log.AppendLine("\n## overlaps (active elements)");
        var els = p.GetComponentsInChildren<RectTransform>(false)
            .Where(r => r != p && (r.GetComponent<TextMeshProUGUI>() || r.GetComponent<Selectable>()))
            .ToList();
        for (int i = 0; i < els.Count; i++)
            for (int j = i + 1; j < els.Count; j++)
            {
                if (els[i].IsChildOf(els[j]) || els[j].IsChildOf(els[i])) continue;
                var a = R(p, els[i]); var b = R(p, els[j]);
                if (a.Overlaps(b)) log.AppendLine($"- {els[i].name} {a} × {els[j].name} {b}");
            }
        Save(log, "bp_dump.md");
    }

    static Rect R(Transform panel, RectTransform r)
    {
        var c = new Vector3[4]; r.GetWorldCorners(c);
        var a = panel.InverseTransformPoint(c[0]); var b = panel.InverseTransformPoint(c[2]);
        return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
    }

    static void Dump(Transform panel, Transform t, int depth, StringBuilder log)
    {
        var r = t as RectTransform;
        string s = new string(' ', depth * 2) + "- " + t.name + (t.gameObject.activeSelf ? "" : " [off]");
        if (r) s += $" pos {r.anchoredPosition} size {r.sizeDelta} amin {r.anchorMin} amax {r.anchorMax} pivot {r.pivot} rect {R(panel, r)}";
        var tx = t.GetComponent<TextMeshProUGUI>();
        if (tx) s += $" font {tx.fontSize} auto {tx.enableAutoSizing} wrap {tx.textWrappingMode} overflow {tx.overflowMode} text \"{tx.text.Replace("\n", "\\n")}\"";
        var lg = t.GetComponent<LayoutGroup>(); if (lg) s += $" LAYOUT {lg.GetType().Name}";
        var le = t.GetComponent<LayoutElement>(); if (le) s += $" LE min {le.minHeight} pref {le.preferredHeight} ignore {le.ignoreLayout}";
        var csf = t.GetComponent<ContentSizeFitter>(); if (csf) s += " CSF";
        log.AppendLine(s);
        if (depth < 6) foreach (Transform ch in t) Dump(panel, ch, depth + 1, log);
    }

    // ------------------------------------------------------------------------------------------- scale console
    [MenuItem("Tools/Claude Look/Exam: scale keys + sign (Scene 04)")]
    static void ScaleKeys()
    {
        var log = new StringBuilder("# Scale console: side keys + sign\n\n");
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var box = Find("Scale_ControlBox"); var sign = Find("Scale_ZeroKey"); var zb = Find("ZeroButton");
        if (!box) { log.AppendLine("- console missing"); Save(log, "scale2.md"); return; }
        var mf = box.GetComponent<MeshFilter>();
        var lb = mf && mf.sharedMesh ? mf.sharedMesh.bounds : new Bounds(Vector3.zero, new Vector3(0.12f, 0.06f, 0.16f));
        Vector3 ls = box.lossyScale; ls = new Vector3(Mathf.Abs(ls.x), Mathf.Abs(ls.y), Mathf.Abs(ls.z));
        Vector3 sz = Vector3.Scale(lb.size, ls);                       // metres
        log.AppendLine($"- console mesh {sz.x * 100:0.0}×{sz.y * 100:0.0}×{sz.z * 100:0.0} cm (x×y×z), world {box.position:F3}");
        if (zb) log.AppendLine($"- green button at {zb.position:F3}, local in the box {box.InverseTransformPoint(zb.position):F3} (mesh centre {lb.center:F3}, extents {lb.extents:F3})");

        var old = box.Find("Scale_SideKeys"); if (old) Undo.DestroyObjectImmediate(old.gameObject);
        var holder = new GameObject("Scale_SideKeys"); Undo.RegisterCreatedObjectUndo(holder, "scale keys");
        holder.transform.SetParent(box, false);
        // a key on each side face (the top already has Scale_FaceKey); 6 mm outside the box so the laser stops on it
        float gap = 0.006f;
        // face: outward local direction, the two in-face local axes
        var faces = new (string n, Vector3 nrm, Vector3 u, Vector3 v)[]
        {
            ("PlusX", Vector3.right, Vector3.forward, Vector3.up),
            ("MinusX", Vector3.left, Vector3.back, Vector3.up),
            ("PlusZ", Vector3.forward, Vector3.left, Vector3.up),
            ("MinusZ", Vector3.back, Vector3.right, Vector3.up),
        };
        foreach (var f in faces)
        {
            float wu = Mathf.Abs(Vector3.Dot(sz, f.u)) * 1.2f;               // width along the face (m), 20% bigger
            float hv = Mathf.Min(Mathf.Abs(Vector3.Dot(sz, f.v)), 0.10f);      // only the head of the console (top 10 cm), never down the pole
            float wv = hv * 1.15f;
            var go = new GameObject("Key_" + f.n, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(BNG.VRCanvas));
            Undo.RegisterCreatedObjectUndo(go, "scale keys");
            var rt = go.GetComponent<RectTransform>(); rt.SetParent(holder.transform, false);
            go.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            // place in world, then convert to local (the box may be non-uniformly scaled)
            Vector3 nW = box.TransformDirection(f.nrm).normalized, uW = box.TransformDirection(f.u).normalized, vW = box.TransformDirection(f.v).normalized;
            Vector3 topW = box.TransformPoint(new Vector3(lb.center.x, lb.max.y, lb.center.z));
            Vector3 cW = topW - vW * (hv * 0.5f) + nW * (Mathf.Abs(Vector3.Dot(sz, f.nrm)) * 0.5f + gap);
            rt.sizeDelta = new Vector2(wu * 1000f, wv * 1000f);
            rt.SetPositionAndRotation(cW, Quaternion.LookRotation(-nW, vW));   // the canvas faces outward (its front looks back along -forward)
            // world scale 1 mm per unit
            var want = Vector3.one * 0.001f;
            rt.localScale = Vector3.one; var cur = rt.lossyScale;
            rt.localScale = new Vector3(want.x / Mathf.Max(1e-6f, Mathf.Abs(cur.x)), want.y / Mathf.Max(1e-6f, Mathf.Abs(cur.y)), want.z / Mathf.Max(1e-6f, Mathf.Abs(cur.z)));
            var hit = new GameObject("Hit", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(UnityEngine.UI.Button), typeof(UseToolButton));
            hit.transform.SetParent(rt, false);
            var hr = hit.GetComponent<RectTransform>(); hr.anchorMin = Vector2.zero; hr.anchorMax = Vector2.one; hr.offsetMin = hr.offsetMax = Vector2.zero;
            hit.GetComponent<Image>().color = new Color(1, 1, 1, 0.001f);
            hit.GetComponent<UnityEngine.UI.Button>().transition = Selectable.Transition.None;
            hit.GetComponent<UseToolButton>().action = "scale_zero";
            log.AppendLine($"- key {f.n}: {wu * 100:0}×{wv * 100:0} cm at {rt.position:F3}, facing {nW:F2}, world scale {rt.lossyScale.x:F4}");
        }
        // which key covers the green button
        if (zb)
        {
            var best = holder.GetComponentsInChildren<RectTransform>().Where(r => r.name.StartsWith("Key_"))
                .OrderBy(r => Vector3.Distance(r.position, zb.position)).First();
            var lp = best.InverseTransformPoint(zb.position);
            bool inside = Mathf.Abs(lp.x) <= best.rect.width / 2 && Mathf.Abs(lp.y) <= best.rect.height / 2;
            log.AppendLine($"- the green button lies under {best.name}: {(inside ? "inside the key" : "OUTSIDE the key")} (local {lp:F1}, key {best.rect.size})");
        }

        // the green ON/ZERO sign: upright, turns to the player (only yaw + a small tilt), stays where it is
        if (sign)
        {
            Undo.RecordObject(sign, "scale sign");
            var e = sign.eulerAngles; sign.rotation = Quaternion.Euler(0, e.y, 0);
            var fv = sign.GetComponent<FaceViewer>() ?? Undo.AddComponent<FaceViewer>(sign.gameObject);
            Undo.RecordObject(fv, "scale sign");
            fv.maxPitch = 10f; fv.smooth = 8f; fv.maxSlide = 0f; fv.maxDistance = 0f; fv.pullIn = 0f; fv.avoidWalls = false;
            log.AppendLine($"- sign {sign.name} at {sign.position:F3}: upright, FaceViewer (turns to the player, tilt ≤ 10°)");
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine("\n- Scene 04 saved");
        // picture from the weight/height spot
        var eye = new Vector3(1.05f, -1.57f, 7.45f);
        if (sign) { var fv = sign.GetComponent<FaceViewer>(); fv.FaceNow(eye); }
        var rig = Find("XR Rig Advanced");
        ClaudeSceneCapture.Capture(Path.Combine(OutDir, "scale2_from_spot.png"), eye, Quaternion.LookRotation(box.position - eye), 45f, rig ? rig.gameObject : null);
        ClaudeSceneCapture.Capture(Path.Combine(OutDir, "scale2_close.png"), box.position + (eye - box.position).normalized * 0.45f + Vector3.up * 0.05f, Quaternion.LookRotation(box.position - (box.position + (eye - box.position).normalized * 0.45f + Vector3.up * 0.05f)), 50f, rig ? rig.gameObject : null);
        Save(log, "scale2.md");
    }


    // ------------------------------------------------------------------------------------------- BP panel layout
    // The status line (-820..-970) sat under the End exam / Save buttons (-893..-973) and the "saved" feedback lay on
    // top of the Save button. The panel grows downwards: status first, then the two buttons, then the feedback line.
    [MenuItem("Tools/Claude Look/Exam: BP panel layout (Scene 04)")]
    static void BPLayout()
    {
        var log = new StringBuilder("# BP panel layout fix\n\n");
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        var p = Find("Station2_BP_Panel") as RectTransform;
        if (!p) { log.AppendLine("- not found"); Save(log, "bp_layout.md"); return; }
        const float H = 1180f;
        void SetH(Transform t, float h) { var r = t as RectTransform; if (!r) return; Undo.RecordObject(r, "bp layout"); r.sizeDelta = new Vector2(r.sizeDelta.x, h); }
        void SetY(Transform t, float y) { var r = t as RectTransform; if (!r) return; Undo.RecordObject(r, "bp layout"); r.anchoredPosition = new Vector2(r.anchoredPosition.x, y); }
        float oldH = p.sizeDelta.y;
        if (oldH < H)
        {
            // keep the top edge where it was: the panel grows downwards only
            var topBefore = p.TransformPoint(new Vector3(0, p.rect.yMax, 0));
            SetH(p, H);
            var topAfter = p.TransformPoint(new Vector3(0, p.rect.yMax, 0));
            Undo.RecordObject(p, "bp layout"); p.position += topBefore - topAfter;
            var fv = p.GetComponent<FaceViewer>(); if (fv) fv.SetHome(p.position);
            log.AppendLine($"- panel {oldH:0} → {H:0} high, top edge kept, centre now {p.position:F3}");
        }
        var bg = p.Find("Bg"); if (bg) SetH(bg, H);
        var status = p.Find("Status"); if (status) { SetY(status, -820f); SetH(status, 150f); }
        var end = p.Find("EndExamBar"); if (end) SetY(end, -990f);
        var save = p.Find("SaveExamBar"); if (save) SetY(save, -990f);
        var fb = save ? save.Find("SaveFeedback") as RectTransform : null;
        if (fb)
        {
            Undo.RecordObject(fb, "bp layout");
            fb.anchorMin = fb.anchorMax = new Vector2(0.5f, 0f); fb.pivot = new Vector2(0.5f, 1f);
            fb.anchoredPosition = new Vector2(0f, -8f);
            log.AppendLine("- saved feedback now under the Save button (was on top of it)");
        }
        var conf = p.Find("EndExamConfirm");
        if (conf) { SetH(conf, H); var cb = conf.Find("Bg"); if (cb) SetH(cb, H); }
        log.AppendLine("- status -820..-970, End exam / Save -990..-1070, feedback below");
        EditorUtility.SetDirty(p);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        log.AppendLine("- Scene 04 saved\n");
        foreach (var n in new[] { "Station1_Panel", "Station2_BP_Panel", "Station3_Blood_Panel", "Station4_Analyzer_Panel" }) Overlaps(n, log);
        Save(log, "bp_layout.md");
    }

    static void Overlaps(string name, StringBuilder log)
    {
        var p = Find(name); if (!p) return;
        // every element that can show at some point (inactive ones too), except the end-exam confirm overlay
        var els = p.GetComponentsInChildren<RectTransform>(true)
            .Where(r => r != p && (r.GetComponent<TextMeshProUGUI>() || r.GetComponent<Selectable>()))
            .Where(r => !r.GetComponentsInParent<Transform>(true).Any(x => x.name == "EndExamConfirm"))
            .ToList();
        int n = 0;
        for (int i = 0; i < els.Count; i++)
            for (int j = i + 1; j < els.Count; j++)
            {
                if (els[i].IsChildOf(els[j]) || els[j].IsChildOf(els[i])) continue;
                // the cuff-size row and the hand hint swap places by design (one or the other is shown)
                var a = R(p, els[i]); var b = R(p, els[j]);
                if (!a.Overlaps(b)) continue;
                var ov = Rect.MinMaxRect(Mathf.Max(a.xMin, b.xMin), Mathf.Max(a.yMin, b.yMin), Mathf.Min(a.xMax, b.xMax), Mathf.Min(a.yMax, b.yMax));
                if (ov.width < 4 || ov.height < 4) continue;
                n++; log.AppendLine($"  - {name}: {Path2(els[i], p)} × {Path2(els[j], p)} ({ov.width:0}×{ov.height:0})");
            }
        log.AppendLine($"- {name}: {n} overlaps (including elements that are hidden now)");
    }
    static string Path2(Transform t, Transform root) => t.parent && t.parent != root ? t.parent.name + "/" + t.name : t.name;

    static void Save(StringBuilder log, string f)
    {
        Directory.CreateDirectory(OutDir);
        File.WriteAllText(Path.Combine(OutDir, f), log.ToString());
        Debug.Log(log.ToString());
    }
}
