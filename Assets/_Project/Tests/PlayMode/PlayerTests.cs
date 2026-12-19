using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace CampusLockdown.Tests
{
    public class PlayerTests
    {
        PlayerController player;

        [UnitySetUp]
        public IEnumerator LoadSandbox()
        {
            yield return SceneManager.LoadSceneAsync("Sandbox");
            player = Object.FindAnyObjectByType<PlayerController>();
            yield return null;
        }

        // Drives Move for a while; the controller's own Update only adds gravity when no key is held.
        IEnumerator Walk(Vector2 input, bool run, float seconds)
        {
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                yield return null;
                player.Move(input, run, Time.deltaTime);
            }
        }

        [UnityTest]
        public IEnumerator RunningCoversMoreGroundThanWalking()
        {
            var start = player.transform.position;
            yield return Walk(Vector2.up, false, 0.8f);
            float walked = Vector3.Distance(start, player.transform.position);
            player.Teleport(start, Quaternion.identity);
            yield return Walk(Vector2.up, true, 0.8f);
            float ran = Vector3.Distance(start, player.transform.position);
            Assert.Greater(walked, 1f);
            Assert.Greater(ran, walked * 1.4f);
        }

        [UnityTest]
        public IEnumerator WallsStopThePlayerAndTheCamera()
        {
            yield return Walk(Vector2.up, true, 3f);
            Assert.Less(player.transform.position.z, 5.6f);
            Assert.Greater(player.transform.position.z, 5f);

            // Turn the camera so that the wall is behind it.
            player.view.yaw = 180f;
            yield return null;
            Assert.Less(player.view.transform.position.z, 5.85f);
        }

        [UnityTest]
        public IEnumerator InteractionNeedsToBeCloseAndShowsALine()
        {
            var crate = GameObject.Find("Crate").GetComponent<Inspectable>();
            Assert.IsNull(player.Target, "Nothing is in reach at the start.");
            player.Teleport(crate.transform.position + new Vector3(-1.2f, -0.4f, 0f), Quaternion.Euler(0, 90, 0));
            yield return null;
            yield return null;
            Assert.AreSame(crate, player.Target);
            Assert.That(Hud.Instance.PromptText, Does.Contain("Inspect"));
            player.Interact();
            Assert.AreEqual(crate.line, Hud.Instance.MessageText);
        }

        Transform Bone(string name) => System.Array.Find(player.GetComponentsInChildren<Transform>(), t => t.name == name);

        [UnityTest]
        public IEnumerator IdleArmsHangDownInsteadOfStayingInTheTPose()
        {
            yield return null;
            yield return null;
            Assert.Less(Bone("LeftHand").position.y, 1.1f);
            Assert.Less(Bone("RightHand").position.y, 1.1f);
        }

        [UnityTest]
        public IEnumerator TheWKeyWalksThePlayerForwardWithSwingingLegs()
        {
            var settings = InputSystem.settings;
            var background = settings.backgroundBehavior;
            var inPlayMode = settings.editorInputBehaviorInPlayMode;
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            try
            {
                float z = player.transform.position.z, widest = 0f;
                for (float t = 0; t < 0.8f; t += Time.deltaTime)
                {
                    InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.W));
                    yield return null;
                    widest = Mathf.Max(widest, Mathf.Abs(Bone("LeftFoot").position.z - Bone("RightFoot").position.z));
                }
                Assert.Greater(widest, 0.25f, "The feet should step apart.");
                Assert.Greater(player.transform.position.z, z + 0.6f);
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
                settings.backgroundBehavior = background;
                settings.editorInputBehaviorInPlayMode = inPlayMode;
            }
        }
    }
}
