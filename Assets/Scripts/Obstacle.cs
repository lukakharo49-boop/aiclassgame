using UnityEngine;

namespace LanternHollow
{
    // Marker / behaviour for obstacle GameObjects (e.g. the broken panel).
    // Attach this to a sprite with a BoxCollider2D so the player cannot pass through it.
    [RequireComponent(typeof(BoxCollider2D))]
    public class Obstacle : MonoBehaviour
    {
        private void Awake()
        {
            var collider = GetComponent<BoxCollider2D>();
            collider.size = new Vector2(Tuning.ObstacleColliderWidth, Tuning.ObstacleColliderHeight);
            collider.offset = Vector2.zero;
            collider.isTrigger = false;
        }
    }
}