using LanternHollow;
using NUnit.Framework;
using UnityEngine;

namespace LanternHollow.Tests
{
    public class PlayerTests
    {
        [Test]
        public void Jump_Peaks_Around_0_96_Units()
        {
            // Arrange: player starts with feet on the floor (y = 0).
            var player = new Player(new Vector2(0f, 0f));

            float gravity = Tuning.Gravity;
            float jumpSpeed = Tuning.JumpSpeed;
            float expectedPeak = jumpSpeed * jumpSpeed / (2f * gravity);

            // Act: drive 90 frames at 1/60 s, jump on the first frame.
            float dt = 1f / 60f;
            float peak = 0f;
            for (int frame = 0; frame < 90; frame++)
            {
                bool jumpPressed = (frame == 0);
                player.Update(dt, false, false, jumpPressed);
                if (player.Position.y > peak)
                {
                    peak = player.Position.y;
                }
            }

            // Assert: peak matches the analytical value from Tuning, and JumpSpeed is correct.
            Assert.That(peak, Is.EqualTo(expectedPeak).Within(0.02f));
            Assert.That(Tuning.JumpSpeed, Is.EqualTo(5.88f).Within(0.001f));
        }
    }
}