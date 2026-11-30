// Stand-in for CharacterCustomizer's PhysicsManager.
// The original references CharacterCustomizer classes (ModifyBone, HeadColliders) that were not
// exported with the character prefabs, so it would not compile here. This keeps the same class
// (and the same .meta GUID) so the prefabs stay valid: rigidbodies kinematic, colliders off.
using UnityEngine;

namespace CC
{
    [DefaultExecutionOrder(100)]
    public class PhysicsManager : MonoBehaviour
    {
        public Animator animator;
        public bool useGravity = true;
        public bool ragdolling;
        public bool customizing;

        private void Awake()
        {
            if (animator == null) animator = GetComponent<Animator>();
            foreach (var rb in GetComponentsInChildren<Rigidbody>(true))
            {
                if (rb.gameObject == gameObject) continue;
                rb.useGravity = useGravity;
                rb.isKinematic = true;
            }
            foreach (var c in GetComponentsInChildren<Collider>(true)) c.enabled = customizing;
        }
    }
}
