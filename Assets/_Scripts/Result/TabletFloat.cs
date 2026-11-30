using UnityEngine;

/// <summary>Gentle hover for the floating result tablet (a few millimetres), so it reads as a real object in the room.</summary>
public class TabletFloat : MonoBehaviour
{
    public float bobAmount = 0.004f;
    public float bobSpeed = 1.6f;
    public float swayDegrees = 0.6f;
    Vector3 basePos; Quaternion baseRot;

    void Start() { basePos = transform.localPosition; baseRot = transform.localRotation; }

    void Update()
    {
        float t = Time.time;
        transform.localPosition = basePos + Vector3.up * Mathf.Sin(t * bobSpeed) * bobAmount;
        transform.localRotation = baseRot * Quaternion.Euler(Mathf.Sin(t * 0.9f) * swayDegrees, Mathf.Sin(t * 0.7f) * swayDegrees, 0);
    }
}
