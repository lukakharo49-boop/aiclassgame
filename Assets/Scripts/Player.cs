using UnityEngine;

namespace LanternHollow
{
    // Plain game logic: player movement and jumping. Not a MonoBehaviour.
    // Position is the feet; the box centre is 0.24 above it.
    // All game numbers are read from Tuning.cs.
    public class Player
    {
        private Vector2 position;
        private Vector2 velocity;

        public Vector2 Position => position;
        public Vector2 Velocity => velocity;
        public bool IsOnGround { get; private set; }

        public Player(Vector2 startFeetPosition)
        {
            position = startFeetPosition;
            velocity = Vector2.zero;
            IsOnGround = true;
        }

        public void Update(float dt, bool moveLeft, bool moveRight, bool jumpPressed)
        {
            // Horizontal movement (instant, no acceleration).
            float move = 0f;
            if (moveRight) move += Tuning.MoveSpeed;
            if (moveLeft) move -= Tuning.MoveSpeed;
            velocity.x = move;

            // Jump only when on the ground.
            if (jumpPressed && IsOnGround)
            {
                velocity.y = Tuning.JumpSpeed;
                IsOnGround = false;
            }

            // Gravity.
            float previousY = velocity.y;
            velocity.y -= Tuning.Gravity * dt;

            // Trapezoidal integration (average velocity * dt).
            position.y += (previousY + velocity.y) * 0.5f * dt;
            position.x += velocity.x * dt;

            // Floor at y = 0 (feet).
            if (position.y < 0f)
            {
                position.y = 0f;
                velocity.y = 0f;
                IsOnGround = true;
            }
        }
    }
}