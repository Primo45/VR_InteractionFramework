using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// A real button on an instrument (scale ON/ZERO, blood-pressure START): pressed when a fingertip touches it.
/// The cap moves in a few millimetres and lights up while pressed.
/// </summary>
public class TouchButton3D : MonoBehaviour
{
    [Tooltip("Key passed to ExamStationsController.UseTool when pressed")]
    public string action = "scale_zero";
    public float radius = 0.035f;
    public Transform cap;
    public Renderer lamp;
    public Color lampOn = new Color(0.3f, 1f, 0.45f);
    public UnityEvent onPressed;

    bool down; float cooldown; Vector3 capRest; Color lampOff;

    void Start()
    {
        if (cap) capRest = cap.localPosition;
        if (lamp) lampOff = lamp.material.color;
    }

    void Update()
    {
        bool touch = HandTouch.Within(transform.position, radius);
        if (cap) cap.localPosition = capRest - (cap.parent ? cap.parent.InverseTransformVector(Vector3.up * 0.005f) : Vector3.up * 0.005f) * (touch ? 1f : 0f);
        if (cooldown > 0) cooldown -= Time.deltaTime;
        if (touch && !down && cooldown <= 0f) Press();
        down = touch;
        if (lamp) lamp.material.color = Color.Lerp(lamp.material.color, down ? lampOn : lampOff, Time.deltaTime * 10f);
    }

    public void Press()
    {
        cooldown = 0.8f;
        if (lamp) lamp.material.color = lampOn;
        var c = ExamStationsController.Instance;
        if (c) c.UseTool(action);
        onPressed?.Invoke();
    }
}
