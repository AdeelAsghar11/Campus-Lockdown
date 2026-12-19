using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CampusLockdown.Tests
{
    /// <summary>A fresh run in the test room, and the things a player can do there.</summary>
    public abstract class SandboxTests
    {
        protected PlayerController player;
        protected RunState Run => Game.Instance.State;

        [UnitySetUp]
        public IEnumerator LoadSandbox()
        {
            if (Game.Instance != null) Game.Instance.Stop();   // fresh run for every test
            yield return SceneManager.LoadSceneAsync("Sandbox");
            player = Object.FindAnyObjectByType<PlayerController>();
            yield return null;
        }

        protected static T Find<T>(string name) where T : Component => GameObject.Find(name).GetComponent<T>();

        protected static void Click(string button)
        {
            var found = GameObject.Find("Button:" + button);
            Assert.IsNotNull(found, button + " is not on screen");
            found.GetComponent<Button>().onClick.Invoke();
        }

        protected void Use(string name) => Find<Interactable>(name).Interact(player);
        protected void Hold(string item) => Run.Select(Run.Items.ToList().IndexOf(item));

        /// <summary>Runs 'body' with a virtual keyboard the unfocused editor will listen to.</summary>
        protected static IEnumerator WithKeyboard(System.Func<System.Func<Key, IEnumerator>, IEnumerator> body)
        {
            var settings = InputSystem.settings;
            var background = settings.backgroundBehavior;
            var inPlayMode = settings.editorInputBehaviorInPlayMode;
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            IEnumerator Tap(Key key)
            {
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
                yield return null;
                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                yield return null;
            }
            try
            {
                yield return body(Tap);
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
