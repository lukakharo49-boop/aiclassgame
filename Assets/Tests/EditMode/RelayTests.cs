using LanternHollow.Tests;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace LanternHollow.Tests
{
    public class RelayTests
    {
        [Test]
        public void RemembersFurthestRelay()
        {
            CheckRoute(Tuning.Checkpoint2X);
        }

        private static void CheckRoute(float secondX)
        {
            // Create inactive player GameObject with PlayerController
            GameObject playerObj = new GameObject("TempPlayer");
            playerObj.SetActive(false);
            PlayerController player = playerObj.AddComponent<PlayerController>();

            // Create marker GameObject with BoxCollider2D and Checkpoint
            GameObject markerObj = new GameObject("TempMarker");
            markerObj.isStatic = true;
            BoxCollider2D markerCollider = markerObj.AddComponent<BoxCollider2D>();
            markerCollider.isTrigger = true;
            Checkpoint markerCheckpoint = markerObj.AddComponent<Checkpoint>();

            // Get the private OnTriggerEnter2D method via reflection
            MethodInfo onTriggerEnter = typeof(PlayerController).GetMethod("OnTriggerEnter2D",
                BindingFlags.NonPublic | BindingFlags.Instance);

            try
            {
                // Move marker to Checkpoint1X and invoke OnTriggerEnter2D
                markerObj.transform.position = new Vector3(Tuning.Checkpoint1X, 0f, 0f);
                onTriggerEnter.Invoke(player, new object[] { markerCollider });
                Assert.AreEqual(Tuning.Checkpoint1X, player.CheckpointX,
                    $"Expected {Tuning.Checkpoint1X} (first relay) after first trigger call, got {player.CheckpointX}");

                // Move marker to secondX and invoke OnTriggerEnter2D
                markerObj.transform.position = new Vector3(secondX, 0f, 0f);
                onTriggerEnter.Invoke(player, new object[] { markerCollider });
                Assert.AreEqual(Tuning.Checkpoint2X, player.CheckpointX,
                    $"Expected {Tuning.Checkpoint2X} (second relay) after second trigger call, got {player.CheckpointX}");

                // Move marker back to Checkpoint1X and invoke OnTriggerEnter2D
                markerObj.transform.position = new Vector3(Tuning.Checkpoint1X, 0f, 0f);
                onTriggerEnter.Invoke(player, new object[] { markerCollider });
                Assert.AreEqual(Tuning.Checkpoint2X, player.CheckpointX,
                    $"Expected {Tuning.Checkpoint2X} (furthest relay remembered) after third trigger call, got {player.CheckpointX}");
            }
            finally
            {
                // Clean up temporary objects
                Object.DestroyImmediate(playerObj);
                Object.DestroyImmediate(markerObj);
            }
        }
    }
}