using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Shows the project's own patient model that matches the current case on the result screen.
/// Put each patient model (scene object or prefab instance) under this object and list it below with its case code(s):
///   "P02"            -> only case P02
///   "HT05, HT06"     -> several cases
///   "HT" / "DL" / "P" -> every case whose code starts with it
///   "*"              -> fallback for any case without its own model
/// The most specific match wins; every other listed model is hidden.
/// </summary>
public class CasePatientSwitcher : MonoBehaviour
{
    [System.Serializable]
    public class Entry
    {
        [Tooltip("Case code(s), comma separated, a prefix such as HT, or * for any")]
        public string caseCodes = "*";
        public GameObject patient;
    }

    public List<Entry> patients = new List<Entry>();

    [Tooltip("Editor-only silhouette that marks the seat until a patient model is assigned")]
    public GameObject placeholder;

    [Tooltip("Loads the case's model from Resources/Patients when no listed model matches")]
    public CasePatientSpawner spawner;

    public GameObject Active { get; private set; }

    public void Show(PatientRecordDatabase.PatientRecord p)
    {
        string code = p != null ? p.Code : "";
        Entry best = null; int bestScore = -1;
        foreach (var e in patients)
        {
            if (e == null || e.patient == null) continue;
            int s = Score(e.caseCodes, code);
            if (s > bestScore) { bestScore = s; best = e; }
        }
        Active = bestScore > 0 ? best.patient : null;
        foreach (var e in patients)
            if (e != null && e.patient != null) e.patient.SetActive(e.patient == Active);
        if (Active == null && spawner != null) Active = spawner.Show(p);
        else if (spawner != null) spawner.Clear();
        if (placeholder != null) placeholder.SetActive(Active == null);
    }

    // 3 = exact code, 2 = prefix, 1 = "*", 0 = no match
    static int Score(string codes, string code)
    {
        int best = 0;
        foreach (var raw in (codes ?? "").Split(','))
        {
            var c = raw.Trim();
            if (c.Length == 0) continue;
            if (c == "*") best = Mathf.Max(best, 1);
            else if (string.Equals(c, code, System.StringComparison.OrdinalIgnoreCase)) best = 3;
            else if (code.StartsWith(c, System.StringComparison.OrdinalIgnoreCase)) best = Mathf.Max(best, 2);
        }
        return best;
    }
}
