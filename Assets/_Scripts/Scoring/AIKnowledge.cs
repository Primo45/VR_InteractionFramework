using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>
/// The AI's knowledge base ("training data"): text files the AI reads every time it evaluates a round.
/// Built-in files ship with the game in Resources/AIKnowledge (criteria, 3อ. 3ลด, history taking, and the
/// doctor-checked records of all 30 patients). On first run they are copied to
/// &lt;persistentDataPath&gt;/scoring/knowledge/ — teachers can edit them or add more .txt / .md files there.
/// Files with "### CODE" sections (patients) only send the sections of the patients played in the round,
/// so each request stays small enough for the free AI tier.
/// </summary>
public static class AIKnowledge
{
    public const string ResourceFolder = "AIKnowledge";
    public const int MaxChars = 90000;
    public static string Folder => Path.Combine(ScoringRubric.Folder, "knowledge");

    /// <summary>Copies the built-in files into the knowledge folder (never overwrites a teacher's edits).</summary>
    public static void EnsureFolder()
    {
        try
        {
            Directory.CreateDirectory(Folder);
            foreach (var ta in Resources.LoadAll<TextAsset>(ResourceFolder))
            {
                string path = Path.Combine(Folder, ta.name + ".txt");
                if (!File.Exists(path)) File.WriteAllText(path, ta.text, new UTF8Encoding(false));
            }
        }
        catch (Exception e) { Debug.LogWarning("[AIKnowledge] " + e.Message); }
    }

    /// <summary>All knowledge files: name → text (folder files win over built-in ones of the same name).</summary>
    public static SortedDictionary<string, string> LoadAll()
    {
        var files = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var ta in Resources.LoadAll<TextAsset>(ResourceFolder)) files[ta.name] = ta.text;
        try
        {
            EnsureFolder();
            foreach (var path in Directory.GetFiles(Folder))
            {
                string ext = Path.GetExtension(path).ToLowerInvariant();
                if (ext != ".txt" && ext != ".md") continue;
                files[Path.GetFileNameWithoutExtension(path)] = File.ReadAllText(path);
            }
        }
        catch (Exception e) { Debug.LogWarning("[AIKnowledge] " + e.Message); }
        return files;
    }

    static readonly Regex Section = new Regex(@"^###\s*([A-Za-z]+\d+)\s*$", RegexOptions.Multiline);

    /// <summary>Text to put in the AI prompt for a round with these patient codes. usedFiles lists what was sent.</summary>
    public static string Build(IEnumerable<string> codes, out List<string> usedFiles)
    {
        var want = new HashSet<string>(codes.Where(c => !string.IsNullOrEmpty(c)), StringComparer.OrdinalIgnoreCase);
        usedFiles = new List<string>();
        var sb = new StringBuilder();
        foreach (var kv in LoadAll())
        {
            string text = kv.Value ?? "";
            var marks = Section.Matches(text);
            if (marks.Count > 0)
            {
                // keep the file header + only the patients played in this round
                var part = new StringBuilder(text.Substring(0, marks[0].Index));
                int kept = 0;
                for (int i = 0; i < marks.Count; i++)
                {
                    int end = i + 1 < marks.Count ? marks[i + 1].Index : text.Length;
                    if (!want.Contains(marks[i].Groups[1].Value)) continue;
                    part.Append(text, marks[i].Index, end - marks[i].Index);
                    kept++;
                }
                if (kept == 0) continue;
                text = part.ToString();
            }
            if (sb.Length + text.Length > MaxChars) { Debug.LogWarning("[AIKnowledge] skipped (too long): " + kv.Key); continue; }
            sb.Append("\n===== ไฟล์: ").Append(kv.Key).Append(" =====\n").Append(text.Trim()).Append('\n');
            usedFiles.Add(kv.Key);
        }
        return sb.ToString();
    }
}
