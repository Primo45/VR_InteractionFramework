// Play-mode check for Scene 04 station placement (ExamStationsController.AutoPlaceStations) and the arrows.
// Menu: Tools > Claude Signs > Station check (Scene 04 playing)
// Log + pictures: SceneCaptures/station_check.md, station_check_blood.png, station_check_top.png
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ClaudeStationCheck
{
    [MenuItem("Tools/Claude Signs/Station check (Scene 04 playing)")]
    static void Run()
    {
        var log = new StringBuilder("# Station check\n\n");
        if (!Application.isPlaying) { log.AppendLine("- not playing"); Save(log); return; }
        var c = Object.FindFirstObjectByType<ExamStationsController>();
        if (!c) { log.AppendLine("- no controller"); Save(log); return; }
        var stations = new (string k, Transform equip, Transform anchor, GameObject arrow, GameObject panel)[]
        {
            ("anthro", c.equipAnthro, c.anchorAnthro, c.arrowAnthro, c.panelAnthro),
            ("bp", c.equipBP, c.anchorBP, c.arrowBP, c.panelBP),
            ("blood", c.equipBlood, c.anchorBlood, c.arrowBlood, c.panelBlood),
            ("analyzer", c.equipAnalyzer, c.anchorAnalyzer, c.arrowAnalyzer, c.panelAnalyzer),
        };
        foreach (var s in stations)
        {
            var e = s.equip ? s.equip.position : Vector3.zero;
            log.AppendLine($"## {s.k}");
            log.AppendLine($"- equipment {(s.equip ? s.equip.name : "-")} {e:F2}");
            if (s.anchor) log.AppendLine($"- stand spot {s.anchor.position:F2} ({Flat(s.anchor.position - e):F2} m from the equipment)");
            if (s.arrow) log.AppendLine($"- arrow {s.arrow.transform.position:F2} ({Flat(s.arrow.transform.position - e):F2} m sideways from the equipment)");
            if (s.panel) log.AppendLine($"- panel {s.panel.transform.position:F2} ({Flat(s.panel.transform.position - e):F2} m from the equipment)");
        }
        // which station would open for a player standing around the blood table (the red circle in the request)
        log.AppendLine("\n## who opens where (nearest stand spot within the station radius)");
        if (c.anchorBlood && c.equipBlood)
        {
            var front = c.anchorBlood.position;
            foreach (var off in new[] { Vector3.zero, new Vector3(0.4f, 0, 0), new Vector3(-0.4f, 0, 0), new Vector3(0, 0, 0.3f), new Vector3(0.3f, 0, 0.5f) })
            {
                var p = front + off;
                string want = null; float best = c.stationRadius;
                foreach (var s in stations)
                {
                    if (!s.anchor) continue;
                    if (s.k == "bp" && !ExamSession.NeedsBP) continue;
                    if ((s.k == "blood" || s.k == "analyzer") && !ExamSession.NeedsBlood) continue;
                    float d = Flat(s.anchor.position - p);
                    if (d < best) { best = d; want = s.k; }
                }
                if (want == "analyzer" && !ExamSession.Drawn) want = "blood";
                log.AppendLine($"- standing at {p.x:F2},{p.z:F2}: {want ?? "none"}");
            }
        }
        log.AppendLine($"\n- case {ExamSession.Vitals?.Code}: needs BP {ExamSession.NeedsBP}, blood {ExamSession.NeedsBlood}");

        // pictures (arrows are on once history is done; show them for the picture)
        var ia = c.arrowBlood ? c.arrowBlood.transform.parent : null;
        bool iaWas = ia && ia.gameObject.activeSelf;
        if (ia) ia.gameObject.SetActive(true);
        var shown = stations.Where(s => s.arrow).Select(s => (s.arrow, s.arrow.activeSelf)).ToList();
        foreach (var s in stations) if (s.arrow) s.arrow.SetActive(true);
        var outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        if (c.anchorBlood && c.equipBlood)
        {
            var eye = new Vector3(c.anchorBlood.position.x, c.equipBlood.position.y + 0.85f, c.anchorBlood.position.z);
            var toward = (c.equipBlood.position - eye); toward.y = 0; eye -= toward.normalized * 0.9f;
            ClaudeSceneCapture.Capture(Path.Combine(outDir, "station_check_blood.png"), eye, Quaternion.LookRotation(c.equipBlood.position + Vector3.up * 0.3f - eye), 80f, null);
        }
        var cen = c.anchorBlood ? c.anchorBlood.position : c.transform.position;
        ClaudeSceneCapture.Capture(Path.Combine(outDir, "station_check_top.png"), cen + Vector3.up * 3.2f, Quaternion.Euler(90, 0, 0), 100f, null);
        foreach (var (a, on) in shown) a.SetActive(on);
        if (ia) ia.gameObject.SetActive(iaWas);
        Save(log);
    }

    static float Flat(Vector3 v) { v.y = 0; return v.magnitude; }

    static void Save(StringBuilder log)
    {
        var outDir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        Directory.CreateDirectory(outDir);
        File.WriteAllText(Path.Combine(outDir, "station_check.md"), log.ToString());
        Debug.Log(log.ToString());
    }
}
