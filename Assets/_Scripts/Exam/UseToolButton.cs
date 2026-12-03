using UnityEngine;
using UnityEngine.UI;

/// <summary>A world-space UI key on an instrument (BP START, scale ON/ZERO): finger poke or laser + trigger both work.</summary>
[RequireComponent(typeof(Button))]
public class UseToolButton : MonoBehaviour
{
    public string action = "bp_start";
    float last = -10f;

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            if (Time.unscaledTime - last < 0.8f) return;
            last = Time.unscaledTime;
            var c = ExamStationsController.Instance;
            if (c) c.UseTool(action);
        });
    }
}
