using System.Collections;
using UnityEngine;

/// <summary>
/// Door to the 3อ. 3ส. room: closed (and blocking) until Open() is called after the ping-pong answer is confirmed.
/// Swings around a vertical hinge line (works on doors that live inside a prefab).
/// </summary>
public class HealthRoomDoor : MonoBehaviour
{
    public Vector3 hingeWorld;          // a point on the hinge line
    public float openAngle = 95f;
    public float duration = 1.6f;
    public AudioSource openSound;
    public bool IsOpen { get; private set; }

    Vector3 closedPos; Quaternion closedRot;
    void Awake() { closedPos = transform.position; closedRot = transform.rotation; }

    public void Open()
    {
        if (IsOpen) return;
        IsOpen = true;
        if (openSound) openSound.Play();
        StartCoroutine(Swing());
    }

    void Pose(float angle)
    {
        var q = Quaternion.AngleAxis(angle, Vector3.up);
        transform.SetPositionAndRotation(hingeWorld + q * (closedPos - hingeWorld), q * closedRot);
    }

    IEnumerator Swing()
    {
        for (float t = 0; t < 1f; t += Time.deltaTime / duration)
        {
            Pose(openAngle * (1f - Mathf.Pow(1f - t, 3f)));
            yield return null;
        }
        Pose(openAngle);
    }
}
