using UnityEngine;

namespace LanternHollow
{
    // Behaviour for the way-out / exit door.
    // Attach this to the door sprite with a BoxCollider2D set as a trigger.
    // When the player touches it, the level is complete.
    [RequireComponent(typeof(BoxCollider2D))]
    public class Exit : MonoBehaviour
    {
        public bool PlayerReached { get; private set; }

        private void Awake()
        {
            var collider = GetComponent<BoxCollider2D>();
            collider.size = new Vector2(Tuning.ExitColliderWidth, Tuning.ExitColliderHeight);
            collider.offset = Vector2.zero;
            collider.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<PlayerController>() != null)
            {
                PlayerReached = true;
            }
        }

        public void ResetReached() => PlayerReached = false;
    }
}