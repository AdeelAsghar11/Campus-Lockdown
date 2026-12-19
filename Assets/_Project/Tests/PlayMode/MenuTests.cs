using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Manager = CampusLockdown.CharacterCustomizationManager;

namespace CampusLockdown.Tests
{
    public class MenuTests
    {
        string saved;

        [UnitySetUp]
        public IEnumerator LoadMenu()
        {
            saved = PlayerPrefs.HasKey(Manager.Key) ? PlayerPrefs.GetString(Manager.Key) : null;
            PlayerPrefs.DeleteKey(Manager.Key);
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
        }

        [TearDown]
        public void RestoreSave()
        {
            if (saved == null) PlayerPrefs.DeleteKey(Manager.Key);
            else PlayerPrefs.SetString(Manager.Key, saved);
        }

        // Only finds buttons that are on screen.
        static void Click(string name)
        {
            var button = GameObject.Find("Button:" + name);
            Assert.IsNotNull(button, name + " is not on screen");
            button.GetComponent<Button>().onClick.Invoke();
        }

        static Mesh Hair() => Object.FindAnyObjectByType<CharacterRig>().Slot("Hair").sharedMesh;

        [UnityTest]
        public IEnumerator EveryMenuScreenOpensAndReturns()
        {
            Assert.IsNotNull(GameObject.Find("Campus"), "The campus is behind the menu.");
            Click("How to Play");
            Click("Back");
            Click("Settings");
            Click("Back");
            Click("Customize Character");
            Click("Back to Menu");
            Click("How to Play");
            yield return null;
        }

        [UnityTest]
        public IEnumerator LeavingWithoutSavingKeepsTheOldLook()
        {
            var before = Hair();
            Click("Customize Character");
            Click("Next Hair");
            Assert.AreNotSame(before, Hair(), "The preview changes at once.");
            Click("Back to Menu");
            Assert.AreSame(before, Hair());
            yield return null;
        }

        [UnityTest]
        public IEnumerator SavedLookIsWornInTheNextScene()
        {
            var before = Hair();
            Click("Customize Character");
            Click("Next Hair");
            var chosen = Hair();
            Click("Apply and Save");
            yield return SceneManager.LoadSceneAsync("Sandbox");
            yield return null;
            Assert.AreNotSame(before, chosen);
            Assert.AreSame(chosen, Hair());
        }

        [UnityTest]
        public IEnumerator ResetReturnsThePreviewToTheDefault()
        {
            var before = Hair();
            Click("Customize Character");
            Click("Previous Hair");
            Click("Reset to Default");
            Assert.AreSame(before, Hair());
            yield return null;
        }
    }
}
