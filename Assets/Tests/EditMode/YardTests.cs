using NUnit.Framework;
using UnityEngine;

namespace LanternHollow.Tests
{
    public class YardTests
    {
        [Test]
        public void BothGapsLeaveRoomForAnEarlyTakeoff()
        {
            float flight = 2 * Tuning.JumpSpeed / Tuning.Gravity - Time.fixedDeltaTime;
            float reach = flight * Tuning.MoveSpeed;
            foreach (float spacing in new[] {Tuning.Floor2X-Tuning.Floor1X, Tuning.Floor3X-Tuning.Floor2X})
            {
                float gap = spacing - Tuning.FloorSegmentWidth;
                Assert.That(gap, Is.Positive);
                Assert.That(reach, Is.GreaterThan(gap + Tuning.PlayerColliderWidth));
            }
        }

        [Test]
        public void PanelsLeaveClearanceForTheWholeSuit()
        {
            float peak = Tuning.JumpSpeed*Tuning.JumpSpeed/(2*Tuning.Gravity);
            float margin = peak - Tuning.JumpSpeed * Time.fixedDeltaTime - Tuning.ObstacleColliderHeight;
            Assert.That(margin, Is.Positive);
            float abovePanel = 2*Mathf.Sqrt(2*margin/Tuning.Gravity)*Tuning.MoveSpeed;
            Assert.That(abovePanel, Is.GreaterThan(Tuning.ObstacleColliderWidth+Tuning.PlayerColliderWidth));
        }

        [Test]
        public void CheckpointsAndAirlockAreOnSafeGround()
        {
            float[] floors = {Tuning.Floor1X,Tuning.Floor2X,Tuning.Floor3X};
            float[] targets = {Tuning.Checkpoint1X,Tuning.Checkpoint2X,Tuning.ExitX};
            float[] panels = {Tuning.Obstacle1X,Tuning.Obstacle2X,Tuning.Obstacle3X};
            for (int i=0;i<floors.Length;++i)
            {
                Assert.That(Mathf.Abs(targets[i]-floors[i])+Tuning.ExitColliderWidth/2, Is.LessThan(Tuning.FloorSegmentWidth/2));
                Assert.That(targets[i]-panels[i], Is.GreaterThan(Tuning.PlayerColliderWidth+Tuning.ObstacleColliderWidth));
            }
        }

        [TestCase("Pip")]
        [TestCase("Panel")]
        [TestCase("Door")]
        [TestCase("Orbit")]
        public void ArtworkLoads(string key)
        {
            Assert.That(Resources.Load<Texture2D>(key), Is.Not.Null);
        }
    }
}
