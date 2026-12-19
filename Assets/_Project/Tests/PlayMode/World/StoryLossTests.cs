using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace CampusLockdown.Tests
{
    public class StoryLossTests
    {
        float oldFrameTime;
        float oldTimeScale;

        [SetUp]
        public void SetUp()
        {
            oldFrameTime = Time.captureDeltaTime;
            oldTimeScale = Time.timeScale;
            Time.captureDeltaTime = 0.05f;
            Time.timeScale = 1f;
            Game.Instance.Stop();
        }

        [TearDown]
        public void TearDown()
        {
            Time.captureDeltaTime = oldFrameTime;
            Time.timeScale = oldTimeScale;
            Game.Instance.Stop();
        }

        [UnityTest]
        public IEnumerator RealCorridorGuardCanExhaustAllChances()
        {
            const string corridor = "Level2_Corridor";
            yield return SceneManager.LoadSceneAsync(corridor);
            yield return null;
            var run = Game.Instance.State;
            float levelEntryTime = run.TimeLeft;
            Assert.IsTrue(run.Add("IdCard"));

            for (int left = 2; left >= 0; left--)
            {
                var guard = Object.FindAnyObjectByType<GuardAI>();
                var player = Object.FindAnyObjectByType<PlayerController>();
                var sceneHandle = SceneManager.GetActiveScene().handle;
                for (int frame = 0; frame < 180 && run.Chances > left; frame++)
                {
                    player.Teleport(guard.transform.position + guard.transform.forward * 1.6f, Quaternion.identity);
                    yield return null;
                }
                Assert.AreEqual(left, run.Chances);
                if (left == 0) break;

                for (int frame = 0; frame < 100 && SceneManager.GetActiveScene().handle == sceneHandle; frame++)
                    yield return null;
                Assert.AreNotEqual(sceneHandle, SceneManager.GetActiveScene().handle);
                Assert.AreEqual(corridor, SceneManager.GetActiveScene().name);
                yield return null;
                Assert.IsFalse(run.Has("IdCard"), "Losing a chance restores checkpoint inventory.");
                Assert.Less(run.TimeLeft, levelEntryTime);
            }

            Assert.IsFalse(Game.Instance.Running);
            Assert.IsTrue(Hud.Instance.Panels.Final);
            Assert.IsTrue(PlayerController.Locked);
            Playthrough.Click("Restart");
            for (int frame = 0; frame < 100 && SceneManager.GetActiveScene().name != "Level1_Classroom"; frame++)
                yield return null;
            yield return null;
            Assert.AreEqual("Level1_Classroom", SceneManager.GetActiveScene().name);
            Assert.AreEqual(3, Game.Instance.State.Chances);
            Assert.IsTrue(Game.Instance.Running);
        }

        [UnityTest]
        public IEnumerator StoryTimerCanExpireWithChancesRemaining()
        {
            yield return SceneManager.LoadSceneAsync("Level1_Classroom");
            yield return null;
            var run = Game.Instance.State;
            run.Spend(run.TimeLeft - 0.15f);
            for (int frame = 0; frame < 12 && Game.Instance.Running; frame++) yield return null;
            yield return null;
            Assert.IsFalse(Game.Instance.Running);
            Assert.AreEqual(3, run.Chances);
            Assert.AreEqual("0:00", Hud.Instance.ClockText);
            Assert.IsTrue(Hud.Instance.Panels.Final);
            Playthrough.Click("Main Menu");
            for (int frame = 0; frame < 100 && SceneManager.GetActiveScene().name != "MainMenu"; frame++)
                yield return null;
            Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name);
        }
    }
}
