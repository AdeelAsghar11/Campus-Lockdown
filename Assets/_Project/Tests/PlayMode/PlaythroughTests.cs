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

        // Walks in straight lines through (x, z) points, stopping early if an exit loads the next level.
        IEnumerator Walk(params (float x, float z)[] route)
        {
            foreach (var (x, z) in route)
                for (int frame = 0; player != null; frame++)
                {
                    var offset = new Vector3(x, 0f, z) - player.transform.position;
                    offset.y = 0f;
                    if (offset.magnitude < 0.15f) break;
                    Assert.Less(frame, 400, $"Stuck on the way to ({x}, {z}), at {player.transform.position}.");
                    player.view.yaw = Mathf.Atan2(offset.x, offset.z) * Mathf.Rad2Deg;
                    player.Move(Vector2.up, false, Time.deltaTime);
                    yield return null;
                }
        }

        // Turns to the thing and presses "E": it must be what E would act on.
        IEnumerator Act(string thing)
        {
            var target = Interactable.All.Single(i => i.name == thing);
            var to = target.transform.position - player.transform.position;
            to.y = 0f;
            player.Teleport(player.transform.position, Quaternion.LookRotation(to));
            yield return null;
            yield return null;
            Assert.AreEqual(thing, player.Target != null ? player.Target.name : "nothing");
            player.Interact();
            yield return null;
        }

        static void Hold(string item) => Run.Select(Run.Items.ToList().IndexOf(item));
        static void SendGuardHome() => Object.FindAnyObjectByType<GuardAI>().enabled = false;

        [UnityTest]
        public IEnumerator TheStoryCanBePlayedFromTheMenuToTheStreet()
        {
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            SandboxTests.Click("Play Game");

            yield return Arrive("Level1_Classroom");
            yield return Walk((0f, 1.7f));
            yield return Act("TornNote");
            yield return Walk((2.45f, 1.6f));
            yield return Act("MyBag");
            Hold("ClassroomKey");
            yield return Walk((4.2f, 1.42f));
            yield return Act("ClassroomDoor Lock");
            yield return Walk((5.6f, 1.42f));

            yield return Arrive("Level2_Corridor");
            SendGuardHome();
            yield return Walk((-9.45f, 1.4f));
            yield return Act("NoticeBoard");
            yield return Walk((-8f, 0f), (-2.4f, 0f), (-2.4f, -1.4f));
            yield return Act("Poster");
            yield return Walk((-2.4f, 0f), (1.64f, 0f), (1.64f, 1.1f));
            yield return Act("Locker");
            yield return Walk((1.64f, 0f), (6.95f, 0f), (6.95f, -1.6f));
            Hold("IdCard");
            yield return Act("Keypad");
            foreach (var digit in "4179") SandboxTests.Click(digit.ToString());
            yield return Walk((8.4f, -1.6f));
            yield return Act("LabDoor Lock");
            yield return Walk((8.4f, -3.3f));

            yield return Arrive("Level3_Lab");
            SendGuardHome();
            yield return Walk((0f, -3.4f), (-4.9f, -3.4f), (-4.9f, -1.85f));
            yield return Act("UsbRed");
            yield return Walk((-4.9f, 2.45f));
            yield return Act("UsbBlue");
            yield return Walk((-4.9f, -3.4f), (0f, -3.4f), (0f, -0.85f), (4.9f, -0.85f), (4.9f, 0.35f));
            yield return Act("UsbGreen");
            yield return Walk((4.9f, -0.85f), (0f, -0.85f), (0f, 2.6f));
            yield return Act("Monitor");
            Hud.Instance.Panels.Close();
            yield return Walk((0f, -0.85f), (4.9f, -0.85f), (4.9f, 1.6f), (4.5f, 3.25f));
            yield return Act("Cabinet");
            foreach (var drive in new[] { "Blue drive", "Red drive", "Green drive" }) SandboxTests.Click(drive);
            yield return Act("Laptop");
            Assert.IsTrue(Run.Has("Laptop"));
            yield return Walk((4.9f, 1.6f), (4.9f, -0.85f), (0f, -0.85f), (0f, -3.4f), (-4.9f, -3.4f), (-4.9f, 2.84f));
            yield return Act("ExitDoor Lock");
            yield return Walk((-6.6f, 2.84f));

            yield return Arrive("Level4_Gate");
            SendGuardHome();
            yield return Walk((0f, 6f), (8f, 6f), (8f, 8f));
            yield return Act("GateKey");
            Hold("GateKey");
            yield return Walk((8f, 6f), (0f, 6f), (0f, 13f));
            yield return Act("Gate Lock");
            yield return Walk((0f, 16.5f));

            Assert.IsFalse(Game.Instance.Running);
            Assert.IsTrue(Hud.Instance.Panels.Final);
            Assert.AreEqual(3, Run.Chances);
            Assert.IsTrue(Object.FindObjectsByType<Text>().Any(t => t.text.Contains("Hamza")), "The ending is told.");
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
        public IEnumerator EachLaterLevelHasAFasterGuardWatchingThePlayer()
        {
            var levels = new[] { ("Level2_Corridor", 20f, 5), ("Level3_Lab", 16f, 4), ("Level4_Gate", 12f, 4) };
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
