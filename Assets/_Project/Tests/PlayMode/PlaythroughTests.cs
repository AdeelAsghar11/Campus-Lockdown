using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CampusLockdown.Tests
{
    /// <summary>The story levels: the whole game on foot, and the guard as each level wires it up.</summary>
    public class PlaythroughTests
    {
        PlayerController player;
        float frameTime;
        static RunState Run => Game.Instance.State;

        [SetUp]
        public void FixedFrames()
        {
            frameTime = Time.captureDeltaTime;
            Time.captureDeltaTime = 0.05f;   // the same walk every time, as fast as frames can be drawn
            if (Game.Instance != null) Game.Instance.Stop();
        }

        [TearDown]
        public void Restore() => Time.captureDeltaTime = frameTime;

        IEnumerator Arrive(string scene)
        {
            for (int i = 0; i < 30 && SceneManager.GetActiveScene().name != scene; i++) yield return null;
            Assert.AreEqual(scene, SceneManager.GetActiveScene().name);
            yield return null;
            yield return null;
            player = Object.FindAnyObjectByType<PlayerController>();
        }

        [UnityTest]
        public IEnumerator TheStoryCanBePlayedFromTheMenuToTheStreet()
        {
            yield return new Playthrough().Story();
            Assert.AreEqual(3, Run.Chances);
            Assert.IsTrue(Object.FindObjectsByType<Text>().Any(t => t.text.Contains("Ismail")), "The ending is told.");
        }

        [UnityTest]
        public IEnumerator BeingSeenByTheCorridorGuardCostsAChance()
        {
            yield return SceneManager.LoadSceneAsync("Level2_Corridor");
            yield return Arrive("Level2_Corridor");
            var guard = Object.FindAnyObjectByType<GuardAI>();
            for (int frame = 0; frame < 200 && Run.Chances == 3; frame++)
            {
                player.Teleport(guard.transform.position + guard.transform.forward * 2f, Quaternion.identity);
                yield return null;
                if (frame == 30) Assert.Greater(Hud.Instance.Alert, 0.2f, "The meter follows the guard.");
            }
            yield return null;
            yield return null;
            Assert.AreEqual(2, Run.Chances);
            Assert.That(Hud.Instance.MessageText, Does.Contain("Caught"));
            Assert.Less(Hud.Instance.Alert, 0.2f, "A fresh guard after the reload.");
        }

        [UnityTest]
        public IEnumerator ArrivingInTheNewPlacesIsSafeForAWhile()
        {
            foreach (var scene in new[] { "Level_Offices", "Level_Library" })
            {
                Game.Instance.Stop();
                yield return SceneManager.LoadSceneAsync(scene);
                yield return Arrive(scene);
                for (int frame = 0; frame < 600; frame++) yield return null;   // 30 s, standing still
                Assert.AreEqual(3, Run.Chances, scene);
            }
        }

        [UnityTest]
        public IEnumerator EachLaterLevelHasAFasterGuardWatchingThePlayer()
        {
            var levels = new[]
            {
                ("Level2_Corridor", 20f, 5), ("Level_Offices", 18f, 4), ("Level_Library", 18f, 4),
                ("Level3_Lab", 16f, 4), ("Level4_Gate", 12f, 4)
            };
            foreach (var (scene, cycle, points) in levels)
            {
                yield return SceneManager.LoadSceneAsync(scene);
                yield return Arrive(scene);
                var guard = Object.FindAnyObjectByType<GuardAI>();
                Assert.AreSame(player, guard.player, scene);
                Assert.AreEqual(cycle, guard.cycleSeconds, scene);
                Assert.AreEqual(points, guard.waypoints.Count(p => p != null), scene);
            }
        }
    }
}
