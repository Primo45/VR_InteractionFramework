using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Optional AI reviewer for the round result (free tier of Google Gemini by default, or any
/// OpenAI-compatible free endpoint such as Groq / OpenRouter). The official score always comes from
/// ScoringRubric (deterministic, so 100 % is reachable and criteria stay clear); the AI reads the full
/// round report + rubric and writes strengths / misses / pain points, checks the score against the rubric,
/// and lists any extra information it would need — the game shows where to put that information.
/// Settings: &lt;persistentDataPath&gt;/scoring/ai_config.json (created on first run).
/// </summary>
public class AIEvaluator : MonoBehaviour
{
    [Serializable]
    public class Config
    {
        public bool enabled = true;
        public string provider = "gemini";                 // "gemini" or "openai" (OpenAI-compatible)
        public string apiKey = "";                          // free key: https://aistudio.google.com/apikey
        public string[] models = { "gemini-3.5-flash-lite", "gemini-3.8-flash", "gemini-2.5-flash" };
        public string endpoint = "";                        // openai provider only, e.g. https://api.groq.com/openai/v1
        public int timeoutSeconds = 45;
        public string help = "ใส่ apiKey ฟรีจาก https://aistudio.google.com/apikey (provider = gemini) หรือใช้ provider = openai กับ endpoint ที่รองรับ OpenAI API เช่น https://api.groq.com/openai/v1";
    }

    [Serializable]
    public class Result
    {
        public string overall_comment = "";
        public string[] strengths = new string[0];
        public string[] misses = new string[0];
        public string[] pain_points = new string[0];
        public string[] recommendations = new string[0];
        public string rubric_check = "";
        public string[] missing_data = new string[0];
    }

    public static string ConfigPath => Path.Combine(ScoringRubric.Folder, "ai_config.json");

    public static Config LoadConfig()
    {
        var c = new Config();
        try
        {
            Directory.CreateDirectory(ScoringRubric.Folder);
            if (File.Exists(ConfigPath)) JsonUtility.FromJsonOverwrite(File.ReadAllText(ConfigPath), c);
            else File.WriteAllText(ConfigPath, JsonUtility.ToJson(c, true));
        }
        catch (Exception e) { Debug.LogWarning("[AI] " + e.Message); }
        return c;
    }

    public bool Busy { get; private set; }

    /// <summary>Runs the review. onDone(result, error): result null when the AI is off / unreachable.</summary>
    public void Evaluate(RoundReport report, Action<Result, string> onDone)
    {
        if (Busy) return;
        StartCoroutine(Run(report, onDone));
    }

    IEnumerator Run(RoundReport report, Action<Result, string> onDone)
    {
        Busy = true;
        var cfg = LoadConfig();
        if (!cfg.enabled) { Busy = false; onDone(null, "ปิดการใช้งาน AI ไว้ใน ai_config.json"); yield break; }
        if (string.IsNullOrWhiteSpace(cfg.apiKey)) { Busy = false; onDone(null, "ยังไม่ได้ใส่ API key ของ AI"); yield break; }
        if (Application.internetReachability == NetworkReachability.NotReachable) { Busy = false; onDone(null, "ไม่มีอินเทอร์เน็ต"); yield break; }

        string prompt = Prompt(report);
        string lastError = "";
        foreach (var model in cfg.models)
        {
            if (string.IsNullOrWhiteSpace(model)) continue;
            UnityWebRequest req;
            if (cfg.provider == "openai")
            {
                string url = cfg.endpoint.TrimEnd('/') + "/chat/completions";
                string body = "{\"model\":" + Q(model) + ",\"response_format\":{\"type\":\"json_object\"},\"messages\":[{\"role\":\"user\",\"content\":" + Q(prompt) + "}]}";
                req = Post(url, body);
                req.SetRequestHeader("Authorization", "Bearer " + cfg.apiKey.Trim());
            }
            else
            {
                string url = "https://generativelanguage.googleapis.com/v1beta/models/" + model.Trim() + ":generateContent";
                string body = "{\"contents\":[{\"role\":\"user\",\"parts\":[{\"text\":" + Q(prompt) + "}]}],\"generationConfig\":{\"responseMimeType\":\"application/json\"}}";
                req = Post(url, body);
                req.SetRequestHeader("x-goog-api-key", cfg.apiKey.Trim());
            }
            req.timeout = Mathf.Max(10, cfg.timeoutSeconds);
            yield return req.SendWebRequest();
            if (req.result != UnityWebRequest.Result.Success)
            {
                lastError = $"{model}: {req.responseCode} {req.error}";
                req.Dispose();
                continue;
            }
            string text = ExtractText(req.downloadHandler.text, cfg.provider);
            req.Dispose();
            var res = Parse(text);
            if (res != null) { Busy = false; onDone(res, null); yield break; }
            lastError = $"{model}: อ่านผลจาก AI ไม่ได้";
        }
        Busy = false;
        onDone(null, "เชื่อมต่อ AI ไม่สำเร็จ (" + lastError + ")");
    }

    static UnityWebRequest Post(string url, string json)
    {
        var req = new UnityWebRequest(url, "POST");
        req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        return req;
    }

    [Serializable] class GPart { public string text; }
    [Serializable] class GContent { public GPart[] parts; }
    [Serializable] class GCand { public GContent content; }
    [Serializable] class GResp { public GCand[] candidates; }
    [Serializable] class OMsg { public string content; }
    [Serializable] class OChoice { public OMsg message; }
    [Serializable] class OResp { public OChoice[] choices; }

    static string ExtractText(string raw, string provider)
    {
        try
        {
            if (provider == "openai")
            {
                var o = JsonUtility.FromJson<OResp>(raw);
                return o?.choices != null && o.choices.Length > 0 ? o.choices[0].message?.content : null;
            }
            var g = JsonUtility.FromJson<GResp>(raw);
            if (g?.candidates == null || g.candidates.Length == 0 || g.candidates[0].content?.parts == null) return null;
            var sb = new StringBuilder();
            foreach (var p in g.candidates[0].content.parts) if (p != null && p.text != null) sb.Append(p.text);
            return sb.ToString();
        }
        catch { return null; }
    }

    static Result Parse(string text)
    {
        if (string.IsNullOrEmpty(text)) return null;
        int a = text.IndexOf('{'), b = text.LastIndexOf('}');
        if (a < 0 || b <= a) return null;
        try { return JsonUtility.FromJson<Result>(text.Substring(a, b - a + 1)); }
        catch { return null; }
    }

    static string Prompt(RoundReport report)
    {
        return
            "คุณคืออาจารย์ผู้ประเมินผลการฝึกในเกม VR \"ประเมินความเสี่ยงโรคด้วยปิงปอง 7 สี\" " +
            "ผู้เล่นทำ 10 เคส: ซักประวัติ 6 หัวข้อ → ตรวจร่างกาย → เลือกสีปิงปอง (กลุ่มเสี่ยง) → เลือกสิ่งของตามหลัก 3อ. 3ส.\n" +
            "คะแนนทางการคำนวณตามเกณฑ์ด้านล่างแล้ว ห้ามเปลี่ยนคะแนน ให้ตรวจว่าคะแนนสอดคล้องกับเกณฑ์หรือไม่ และวิเคราะห์การเล่นอย่างเป็นรูปธรรมโดยอ้างอิงเคส/หัวข้อจริง\n\n" +
            "เกณฑ์การให้คะแนน:\n" + report.rubricText + "\n\n" +
            "เกณฑ์เพิ่มเติมจากอาจารย์:\n- " + string.Join("\n- ", report.extraCriteria) + "\n\n" +
            "ข้อมูลการเล่นทั้งหมด (JSON):\n" + report.ToJson() + "\n\n" +
            "ตอบเป็น JSON ภาษาไทยเท่านั้น ตามรูปแบบนี้ (แต่ละรายการสั้น กระชับ ไม่เกิน 4 รายการต่อหัวข้อ):\n" +
            "{\"overall_comment\":\"สรุปภาพรวม 1-2 ประโยค\",\"strengths\":[\"จุดแข็ง\"],\"misses\":[\"จุดที่พลาด\"]," +
            "\"pain_points\":[\"รูปแบบปัญหาที่เกิดซ้ำ\"],\"recommendations\":[\"สิ่งที่ควรฝึกต่อ\"]," +
            "\"rubric_check\":\"คะแนนสอดคล้องกับเกณฑ์หรือไม่ เพราะอะไร\"," +
            "\"missing_data\":[\"ข้อมูลที่ยังขาดและจำเป็นต่อการประเมินให้แม่นยำขึ้น (ถ้าไม่มีให้เป็นอาร์เรย์ว่าง)\"]}";
    }

    static string Q(string s)
    {
        var sb = new StringBuilder("\"");
        foreach (char c in s)
        {
            switch (c)
            {
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': break;
                case '\t': sb.Append("\\t"); break;
                default: if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4")); else sb.Append(c); break;
            }
        }
        return sb.Append('"').ToString();
    }

    /// <summary>Text for the summary screen.</summary>
    public static string Format(Result r)
    {
        var sb = new StringBuilder();
        if (!string.IsNullOrEmpty(r.overall_comment)) sb.Append(r.overall_comment).Append('\n');
        List(sb, "จุดแข็ง", "#28A862", r.strengths);
        List(sb, "จุดที่พลาด", "#E05A38", r.misses);
        List(sb, "Pain points", "#E0901F", r.pain_points);
        List(sb, "ควรฝึกต่อ", "#2F7DE1", r.recommendations);
        if (!string.IsNullOrEmpty(r.rubric_check)) sb.Append("<b>ตรวจเกณฑ์:</b> ").Append(r.rubric_check).Append('\n');
        return sb.ToString().TrimEnd();
    }

    static void List(StringBuilder sb, string title, string col, string[] items)
    {
        if (items == null || items.Length == 0) return;
        sb.Append($"<b><color={col}>{title}:</color></b> ").Append(string.Join(" · ", items)).Append('\n');
    }
}
