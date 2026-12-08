using UnityEngine;

/// <summary>
/// The blood that fills the syringe during the draw (Scene 04): the red column inside the barrel grows from the
/// nozzle end while the plunger (stopper, rod, thumb rest) is pulled back by the same distance, like a real draw.
/// Set up by Tools/Claude Props/Use the new syringe for the blood draw; driven by ExamStationsController.Draw().
/// </summary>
public class SyringeFill : MonoBehaviour
{
    [Tooltip("Pivot of the blood column, at the stopper's front face; its local +Y points toward the plunger end")]
    public Transform blood;
    [Tooltip("Parts that move back as blood is drawn (stopper, plunger rod, thumb rest)")]
    public Transform[] plunger;
    [Tooltip("Direction (this object's local space) from the needle end toward the plunger end")]
    public Vector3 axisLocal = Vector3.back;
    [Tooltip("How far the plunger travels for a full draw (m); the blood column is this long at the end")]
    public float pull = 0.03f;

    [System.NonSerialized] Vector3[] rest;
    public float Fill { get; private set; }

    void Awake() { Cache(); SetFill(0f); }

    void Cache()
    {
        if (plunger == null || (rest != null && rest.Length == plunger.Length)) return;
        rest = new Vector3[plunger.Length];
        for (int i = 0; i < plunger.Length; i++) if (plunger[i]) rest[i] = plunger[i].localPosition;
    }

    /// <summary>0 = empty syringe, 1 = full draw.</summary>
    public void SetFill(float t)
    {
        Cache();
        Fill = Mathf.Clamp01(t);
        float d = pull * Fill;
        if (plunger != null)
            for (int i = 0; i < plunger.Length; i++)
                if (plunger[i] && plunger[i].parent)
                {
                    // the axis is in this object's space; each part moves in its own parent's space
                    Vector3 w = transform.TransformVector(axisLocal.normalized * d);
                    plunger[i].localPosition = rest[i] + plunger[i].parent.InverseTransformVector(w);
                }
        if (blood)
        {
            blood.gameObject.SetActive(Fill > 0.001f);
            var s = blood.localScale; s.y = Mathf.Max(0.0005f, d); blood.localScale = s;
        }
    }
}
