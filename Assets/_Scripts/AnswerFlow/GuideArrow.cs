using UnityEngine;

/// <summary>Gentle bob + pulse so guide arrows catch the eye. Optional: keep a label turned to the player.</summary>
public class GuideArrow : MonoBehaviour
{
    public float bob = 0.05f;
    public float speed = 3f;
    public float phase = 0f;
    public bool faceCamera = false;      // for floating signs

    Vector3 start; Vector3 baseScale; Camera cam;

    void OnEnable() { start = transform.localPosition; baseScale = transform.localScale; }

    void Update()
    {
        float s = Mathf.Sin(Time.time * speed + phase);
        transform.localPosition = start + Vector3.up * (s * 0.5f + 0.5f) * bob;
        if (!faceCamera) transform.localScale = baseScale * (1f + 0.08f * s);
        else
        {
            if (!cam || !cam.isActiveAndEnabled) cam = GazeFollowPanel.ViewCamera();
            if (cam)
            {
                var d = transform.position - cam.transform.position; d.y = 0;
                if (d.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(d, Vector3.up);
            }
        }
    }
}
