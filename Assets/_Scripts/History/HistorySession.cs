using System.Collections.Generic;
using System.Text;
using UnityEngine;

/// <summary>
/// History taking of the current case (kept across scenes until the next case starts).
/// Records which questions the player actually asked and the answers received; a topic is locked for good
/// once it is saved. "Completed" (all 6 topics saved) is kept apart from "key information obtained".
/// </summary>
public static class HistorySession
{
    public const int TopicCount = 6;

    public class AskedItem { public int Topic, Question; public string Text; public bool Key; public float Time; }

    public struct Summary
    {
        public int TopicsSaved, QuestionsAsked, QuestionsTotal;
        public int KeyGot, KeyTotal;
        public int Score;                          // key information obtained, 0-100
        public bool Complete;                      // all 6 topics saved (not the same as Score = 100)
        public List<int> TopicsFull;               // every key item of the topic obtained
        public List<int> TopicsMissed;             // a key item of the topic was not asked
        public List<string> MissedKeyQuestions;    // "หัวข้อ: คำถาม"
        public int QuickSaves;                     // topics saved after asking 0-1 question while key info remained
    }

    public static string PatientCode { get; private set; }
    static readonly bool[,] asked = new bool[TopicCount, PatientHistoryDatabase.QuestionsPerTopic];
    static readonly bool[] saved = new bool[TopicCount];
    public static readonly List<AskedItem> Log = new List<AskedItem>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Clear();

    public static bool HasData => PatientCode != null;

    /// <summary>Starts history taking for a patient (keeps the progress when it is the same patient).</summary>
    public static void Begin(string code)
    {
        if (code == PatientCode) return;
        Clear();
        PatientCode = code;
    }

    public static void Clear()
    {
        PatientCode = null;
        System.Array.Clear(asked, 0, asked.Length);
        System.Array.Clear(saved, 0, saved.Length);
        Log.Clear();
    }

    public static bool IsAsked(int t, int q) => asked[t, q];
    public static bool IsSaved(int t) => saved[t];
    public static int SavedCount { get { int n = 0; foreach (var s in saved) if (s) n++; return n; } }
    public static bool AllSaved => SavedCount >= TopicCount;

    /// <summary>Asks a question; returns the patient's answer (null when the topic is locked).</summary>
    public static string Ask(int t, int q)
    {
        if (saved[t]) return null;
        var a = PatientHistoryDatabase.Get(PatientCode, t, q);
        if (!asked[t, q])
        {
            asked[t, q] = true;
            Log.Add(new AskedItem { Topic = t, Question = q, Text = a.Text, Key = a.Key, Time = UnityEngine.Time.realtimeSinceStartup });
        }
        return a.Text;
    }

    /// <summary>Saves the topic with whatever was obtained so far and locks it for good.</summary>
    public static void Save(int t) { saved[t] = true; }

    /// <summary>Answers actually received in a topic (in asking order).</summary>
    public static List<AskedItem> Received(int t)
    {
        var l = new List<AskedItem>();
        foreach (var a in Log) if (a.Topic == t) l.Add(a);
        return l;
    }

    public static Summary Evaluate()
    {
        var s = new Summary
        {
            TopicsFull = new List<int>(), TopicsMissed = new List<int>(), MissedKeyQuestions = new List<string>(),
            QuestionsTotal = TopicCount * PatientHistoryDatabase.QuestionsPerTopic,
        };
        for (int t = 0; t < TopicCount; t++)
        {
            if (saved[t]) s.TopicsSaved++;
            int keyT = 0, gotT = 0, askedT = 0;
            for (int q = 0; q < PatientHistoryDatabase.QuestionsPerTopic; q++)
            {
                bool k = PatientHistoryDatabase.Get(PatientCode, t, q).Key;
                if (asked[t, q]) { s.QuestionsAsked++; askedT++; }
                if (!k) continue;
                keyT++; s.KeyTotal++;
                if (asked[t, q]) { gotT++; s.KeyGot++; }
                else s.MissedKeyQuestions.Add($"{PatientHistoryDatabase.Topics[t].Title}: {PatientHistoryDatabase.Topics[t].Questions[q]}");
            }
            if (keyT > 0 && gotT == keyT) s.TopicsFull.Add(t);
            if (gotT < keyT) { s.TopicsMissed.Add(t); if (saved[t] && askedT <= 1) s.QuickSaves++; }
        }
        s.Score = s.KeyTotal > 0 ? Mathf.RoundToInt(100f * s.KeyGot / s.KeyTotal) : 0;
        s.Complete = s.TopicsSaved >= TopicCount;
        return s;
    }

    /// <summary>Short text for the result tablet.</summary>
    public static string ResultText()
    {
        if (!HasData) return "";
        var s = Evaluate();
        string col = s.Score >= 80 ? "#28A862" : s.Score >= 50 ? "#E0901F" : "#E05A38";
        var t = new StringBuilder();
        t.Append($"<b>ผลการซักประวัติ</b>  ได้ข้อมูลสำคัญ <color={col}><b>{s.Score}%</b></color>  (ถาม {s.QuestionsAsked}/{s.QuestionsTotal} ข้อ, บันทึก {s.TopicsSaved}/{TopicCount} หัวข้อ)");
        if (s.TopicsFull.Count > 0)
            t.Append("\n<color=#28A862><b>ทำได้ดี:</b></color> ").Append(string.Join(", ", s.TopicsFull.ConvertAll(i => PatientHistoryDatabase.Topics[i].Title)));
        if (s.MissedKeyQuestions.Count > 0)
            t.Append("\n<color=#E05A38><b>ข้อมูลสำคัญที่ยังไม่ได้ถาม:</b></color> ").Append(string.Join(" · ", s.MissedKeyQuestions));
        return t.ToString();
    }
}
