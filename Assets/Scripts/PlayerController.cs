using UnityEngine;

namespace LanternHollow
{
    // Reads input, drives Player, moves the transform.
    // Box is 0.48 tall, so the centre is 0.24 above the feet (geometric constant, not in Tuning).
    public class PlayerController : MonoBehaviour
    {
        private const float FeetToCentreY = 0.24f;

        private Player player;

        private void Awake()
        {
            Vector2 feet = (Vector2)transform.position - new Vector2(0f, FeetToCentreY);
            player = new Player(feet);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            bool moveLeft = Input.GetKey(KeyCode.LeftArrow);
            bool moveRight = Input.GetKey(KeyCode.RightArrow);
            bool jumpPressed = Input.GetKeyDown(KeyCode.Space);

            player.Update(dt, moveLeft, moveRight, jumpPressed);

            Vector3 pos = transform.position;
            pos.x = player.Position.x;
            pos.y = player.Position.y + FeetToCentreY;
            transform.position = pos;
        }
    }
}