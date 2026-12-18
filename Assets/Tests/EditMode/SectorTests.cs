using LanternHollow.Tests;
using NUnit.Framework;
using UnityEngine;

namespace LanternHollow.Tests
{
    public class SectorTests
    {
        [Test]
        public void PanelsOccupyDistinctDecks()
        {
            for (int s = 0; s < Tuning.SectorCount; s++)
            {
                for (int i = 0; i < 3; i++)
                {
                    float panelX = Tuning.PanelX(s, i);
                    float expected = Tuning.Floor1X + i * (Tuning.Floor2X - Tuning.Floor1X);
                    Assert.AreWithinDistance(panelX, expected, 1.6f, $"Sector {s}, Lane {i}: PanelX={panelX:F2}, expected={expected:F2}");
                }
            }
        }

        [Test]
        public void CourseDuration()
        {
            float duration = (Tuning.FinalX - Tuning.SpawnX) / Tuning.MoveSpeed;
            Assert.That(duration, Is.InRange(120f, 180f));
        }

        [Test]
        [TestCase("Cell")]
        [TestCase("Drone")]
        [TestCase("Dish")]
        [TestCase("Tug")]
        public void ResourcesLoad(string key)
        {
            var obj = Resources.Load<Texture2D>(key);
            Assert.That(obj, Is.Not.Null, $"{key} texture should not be null");
        }
    }
}