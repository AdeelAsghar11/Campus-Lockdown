using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace CampusLockdown.Tests
{
    /// <summary>Winning, losing, restarting, pausing and hints.</summary>
    public class FlowTests : SandboxTests
    {
        static IEnumerator Reloaded()
        {
            yield return null;
            yield return null;
            yield return null;
        }

        /// <summary>Trips the alarm until caught, then finds the reloaded player.</summary>
        IEnumerator GetCaught()
        {
            Use("Alarm");
            Use("Alarm");
            yield return Reloaded();
            player = Object.FindAnyObjectByType<PlayerController>();
        }

        [UnityTest]
        public IEnumerator BeingCaughtCostsAChanceAndRestoresTheLevel()
        {
            Use("TornNote");
            Run.Spend(60f);
            Use("Alarm");
            yield return null;
            Assert.AreEqual(0.5f, Hud.Instance.Alert);

            yield return GetCaught();
            Assert.AreEqual(2, Run.Chances);
            Assert.IsFalse(Run.Has("TornNote"), "Progress since entering the level is undone.");
            Assert.IsNotNull(GameObject.Find("TornNote"), "The note is back where it was.");
            Assert.Less(Run.TimeLeft, 841f, "The clock keeps running.");
            Assert.AreEqual(0f, Hud.Instance.Alert);
            Assert.AreEqual("Caught! 2 chances left.", Hud.Instance.MessageText);
        }

        [UnityTest]
        public IEnumerator BeingCaughtThreeTimesEndsTheRunAndRestartBeginsAgain()
        {
            yield return GetCaught();
            yield return GetCaught();
            yield return GetCaught();
            Assert.IsFalse(Game.Instance.Running);
            Assert.IsTrue(Hud.Instance.Panels.Final);
            Assert.IsTrue(PlayerController.Locked);

            Click("Restart");
            yield return Reloaded();
            Assert.IsTrue(Game.Instance.Running);
            Assert.AreEqual(3, Run.Chances);
            Assert.Greater(Run.TimeLeft, 899f);
            Assert.IsFalse(Hud.Instance.Panels.IsOpen);
        }

        [UnityTest]
        public IEnumerator RunningOutOfTimeEndsTheRunWithAWayToTheMenu()
        {
            Run.Spend(Run.TimeLeft - 0.05f);
            yield return new WaitForSeconds(0.2f);
            Assert.IsFalse(Game.Instance.Running);
            Assert.IsTrue(Hud.Instance.Panels.Final);
            Assert.AreEqual("0:00", Hud.Instance.ClockText);

            Click("Main Menu");
            yield return Reloaded();
            Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name);
            Assert.IsFalse(Game.Instance.Running);
        }

        [UnityTest]
        public IEnumerator WalkingOutWithTheLaptopWinsAndOffersARestart()
        {
            Run.Add("Laptop");
            player.Teleport(GameObject.Find("Exit").transform.position + Vector3.down * 0.98f, Quaternion.identity);
            for (int i = 0; i < 4; i++) yield return new WaitForFixedUpdate();
            Assert.IsFalse(Game.Instance.Running);
            Assert.IsTrue(Hud.Instance.Panels.Final);

            Click("Restart");
            yield return Reloaded();
            Assert.IsTrue(Game.Instance.Running);
            Assert.IsFalse(Run.Has("Laptop"));
        }

        [UnityTest]
        public IEnumerator EscapePausesTheClockAndAHintCostsTwentySeconds() => WithKeyboard(PauseAndHint);

        IEnumerator PauseAndHint(System.Func<Key, IEnumerator> tap)
        {
            yield return tap(Key.Escape);
            Assert.AreEqual(0f, Time.timeScale);
            Assert.IsTrue(PlayerController.Locked);
            float paused = Run.TimeLeft;
            yield return new WaitForSecondsRealtime(0.2f);
            Assert.AreEqual(paused, Run.TimeLeft);
            yield return tap(Key.H);
            Assert.AreEqual(3, Run.Hints, "No hints while paused.");
            yield return tap(Key.Escape);
            Assert.AreEqual(1f, Time.timeScale);

            Assert.That(Hud.Instance.ObjectiveText, Does.Contain("Look around for a clue."));
            float before = Run.TimeLeft;
            yield return tap(Key.H);
            Assert.AreEqual(2, Run.Hints);
            Assert.AreEqual(20f, before - Run.TimeLeft, 0.5f);
            Assert.That(Hud.Instance.MessageText, Does.Contain("floor"));

            Use("TornNote");
            yield return null;
            Assert.That(Hud.Instance.ObjectiveText, Does.Contain("Find the key"), "The objective moves on.");
        }
    }
}
