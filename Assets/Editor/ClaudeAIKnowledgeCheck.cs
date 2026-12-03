// Checks the AI knowledge base: every patient in PatientRecordDatabase has a doctor-checked section with the same
// answer colour, and previews the prompt the AI would get for a simulated 10-case round.
// Menu: Tools > Claude Look > AI: check knowledge + preview prompt
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static class ClaudeAIKnowledgeCheck
{
    static readonly (string th, PingPongJarTrigger.JarColor c)[] ThaiColors =
    {
        ("เขียวอ่อน", PingPongJarTrigger.JarColor.LightGreen), ("เขียวเข้ม", PingPongJarTrigger.JarColor.DarkGreen),
        ("ขาว", PingPongJarTrigger.JarColor.White), ("เหลือง", PingPongJarTrigger.JarColor.Yellow),
        ("ส้ม", PingPongJarTrigger.JarColor.Orange), ("แดง", PingPongJarTrigger.JarColor.Red), ("ดำ", PingPongJarTrigger.JarColor.Black),
    };

    [MenuItem("Tools/Claude Look/AI: check knowledge + preview prompt")]
    public static void Run()
    {
        var log = new StringBuilder("# AI knowledge check\n\n");
        var files = AIKnowledge.LoadAll();
        log.AppendLine($"- knowledge folder: {AIKnowledge.Folder.Replace('\\', '/')}");
        foreach (var kv in files) log.AppendLine($"  - {kv.Key}: {kv.Value.Length} chars");
        string all = string.Join("\n", files.Values);

        int ok = 0, bad = 0;
        foreach (var p in PatientRecordDatabase.AllPatients)
        {
            var m = Regex.Match(all, @"^###\s*" + p.Code + @"\s*$([\s\S]*?)(?=^###\s|\z)", RegexOptions.Multiline);
            if (!m.Success) { log.AppendLine($"- {p.Code}: NO SECTION"); bad++; continue; }
            string body = m.Groups[1].Value;
            string colour = null;
            var a = Regex.Match(body, @"เฉลยสีปิงปอง\s*\|\s*(\S+)");
            if (a.Success) colour = a.Groups[1].Value;
            else { var b = Regex.Match(body, @"^(ขาว|เขียวอ่อน|เขียวเข้ม|เหลือง|ส้ม|แดง|ดำ)\s*\|", RegexOptions.Multiline); if (b.Success) colour = b.Groups[1].Value; }
            var mapped = ThaiColors.FirstOrDefault(t => t.th == colour);
            bool same = colour != null && mapped.th != null && mapped.c == p.CorrectColor;
            if (same) ok++; else bad++;
            log.AppendLine($"- {p.Code} {p.FullName}: game {p.CorrectColor}, knowledge '{colour}' {(same ? "OK" : "<-- MISMATCH")}");
        }
        log.AppendLine($"\n**{ok} match, {bad} problems**\n");

        // preview the prompt for a simulated round
        CaseRound.StartNew(10);
        CaseRound.DebugFill(10, 8, i => i % 2 == 0 ? 100 : 60);
        var report = RoundReport.Build();
        var mi = typeof(AIEvaluator).GetMethod("Prompt", BindingFlags.NonPublic | BindingFlags.Static);
        string prompt = mi != null ? (string)mi.Invoke(null, new object[] { report }) : "(Prompt method not found)";
        log.AppendLine($"- simulated round: {string.Join(", ", report.caseList.Select(c => c.code))}");
        log.AppendLine($"- prompt length {prompt.Length} chars, knowledge files used: {string.Join(", ", AIEvaluator.LastKnowledgeFiles)}");
        CaseRound.Reset();

        string dir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "SceneCaptures");
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "ai_knowledge_check.md"), log.ToString());
        File.WriteAllText(Path.Combine(dir, "ai_prompt_preview.md"), prompt);
        Debug.Log("[AIKnowledgeCheck]\n" + log);
    }
}
