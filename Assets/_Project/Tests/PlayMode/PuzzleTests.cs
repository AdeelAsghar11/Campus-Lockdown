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
    public class PuzzleTests
    {
        PlayerController player;
        RunState Run => Game.Instance.State;

        [UnitySetUp]
        public IEnumerator LoadSandbox()
        {
            if (Game.Instance != null) Game.Instance.Stop();   // fresh run for every test
            yield return SceneManager.LoadSceneAsync("Sandbox");
            player = Object.FindAnyObjectByType<PlayerController>();
            yield return null;
        }

        static T Find<T>(string name) where T : Component => GameObject.Find(name).GetComponent<T>();

        static void Click(string button)
        {
            var found = GameObject.Find("Button:" + button);
            Assert.IsNotNull(found, button + " is not on screen");
            found.GetComponent<Button>().onClick.Invoke();
        }

        static void Type(string digits)
        {
            foreach (var digit in digits) Click(digit.ToString());
        }

        void Use(string name) => Find<Interactable>(name).Interact(player);
        void Hold(string item) => Run.Select(Run.Items.ToList().IndexOf(item));

        [UnityTest]
        public IEnumerator PickingUpFillsTheInventoryAndASeventhItemIsRefused()
        {
            var note = Find<Pickup>("TornNote");
            for (int i = 0; i < RunState.Slots; i++) Run.Add("filler" + i);
            note.Interact(player);
            Assert.AreEqual("My pockets are full.", Hud.Instance.MessageText);
            Assert.IsTrue(note.Available, "The note stays where it is.");

            Run.Remove("filler0");
            note.Interact(player);
            yield return null;
            Assert.IsTrue(Run.Has("TornNote"));
            Assert.IsNull(GameObject.Find("TornNote"), "Taken things disappear.");
        }

        // Stands where a player would and checks that E would act on the right thing.
        IEnumerator Aim(string thing, float x, float z, float yaw)
        {
            player.Teleport(new Vector3(x, 0.02f, z), Quaternion.Euler(0f, yaw, 0f));
            yield return null;
            yield return null;
            Assert.AreEqual(thing, player.Target != null ? player.Target.name : "nothing");
        }

        [UnityTest]
        public IEnumerator EveryThingCanBeTargetedFromTheFloor()
        {
            yield return Aim("TornNote", 3.6f, -3.3f, 0f);
            yield return Aim("Bag", 4.5f, -1.7f, 0f);
            yield return Aim("KeyDoor", 4f, 2f, 0f);
            yield return Aim("IdCard", -4.6f, -2.3f, 0f);
            yield return Aim("Keypad", -2.7f, 2f, 0f);
            yield return Aim("LabDoor", -3.8f, 2f, 0f);
            yield return Aim("UsbRed", -4.4f, 4f, -90f);
            yield return Aim("UsbGreen", -4.4f, 5.2f, -90f);
            yield return Aim("UsbBlue", -4f, 4.6f, 0f);
            yield return Aim("Monitor", -3f, 4.9f, 0f);
            yield return Aim("Cabinet", -3.4f, 4.2f, 90f);
            Run.Set("cabinet_open");
            yield return Aim("LaptopSearch", -3.4f, 4.2f, 90f);
        }

        [UnityTest]
        public IEnumerator TheKeyDoorNeedsTheKeyInHand()
        {
            var door = Find<Door>("KeyDoor");
            door.Interact(player);
            Assert.IsTrue(door.Available, "Locked without the key.");

            Use("Bag");
            door.Interact(player);
            Assert.IsTrue(door.Available, "Carrying the key is not enough.");

            Hold("ClassroomKey");
            door.Interact(player);
            yield return null;
            Assert.IsFalse(door.Available);
            Assert.AreEqual(90f, door.leaf.localEulerAngles.y, 0.1f);
            Assert.IsFalse(Run.Has("ClassroomKey"), "The key is used up.");
        }

        [UnityTest]
        public IEnumerator KeypadNeedsTheCardAndAWrongCodeCostsFiveSeconds()
        {
            var door = Find<Door>("LabDoor");
            Use("Keypad");
            Assert.IsFalse(Hud.Instance.Panels.IsOpen, "No card, no keypad.");

            Use("IdCard");
            Hold("IdCard");
            Use("Keypad");
            Assert.IsTrue(Hud.Instance.Panels.IsOpen);
            Assert.IsTrue(PlayerController.Locked, "The player stands still at a panel.");

            float before = Run.TimeLeft;
            Type("1111");
            Assert.AreEqual(5f, before - Run.TimeLeft, 0.01f);
            door.Interact(player);
            Assert.IsTrue(door.Available);

            Type("4179");
            Assert.IsFalse(Hud.Instance.Panels.IsOpen);
            Assert.IsFalse(PlayerController.Locked);
            door.Interact(player);
            yield return null;
            Assert.IsFalse(door.Available);
        }

        [UnityTest]
        public IEnumerator TheCabinetNeedsAllDrivesInTheRightOrder()
        {
            var laptop = Find<Pickup>("LaptopSearch");
            var cabinet = Find<UsbCabinet>("Cabinet");
            Assert.IsFalse(laptop.Available, "The laptop is shut in.");
            Use("UsbRed");
            Use("UsbGreen");
            cabinet.Interact(player);
            Assert.IsFalse(Hud.Instance.Panels.IsOpen, "Two drives are not enough.");

            Use("UsbBlue");
            cabinet.Interact(player);
            float before = Run.TimeLeft;
            Click("Red drive");
            Click("Green drive");
            Click("Blue drive");
            Assert.AreEqual(5f, before - Run.TimeLeft, 0.1f);
            Assert.IsTrue(cabinet.Available);

            Click("Blue drive");
            Click("Red drive");
            Click("Green drive");
            yield return null;
            Assert.IsFalse(cabinet.Available);
            Assert.Less(GameObject.Find("CabinetDoor").transform.position.x, -2.7f, "The door swings out.");
            Assert.IsTrue(laptop.Available);
            Assert.AreEqual(0, Run.Items.Count, "The drives stay in the cabinet.");
        }

        [UnityTest]
        public IEnumerator TheExitWantsTheLaptop()
        {
            bool? won = null;
            void Record(bool result) => won = result;
            Game.Instance.Finished += Record;
            var exit = GameObject.Find("Exit").transform.position + Vector3.down * 0.98f;

            player.Teleport(exit, Quaternion.identity);
            yield return Physics();
            Assert.IsNull(won);
            Assert.AreEqual("I'm not leaving without my laptop.", Hud.Instance.MessageText);

            player.Teleport(Vector3.up * 0.02f, Quaternion.identity);
            yield return Physics();
            Run.Add("Laptop");
            player.Teleport(exit, Quaternion.identity);
            yield return Physics();
            Game.Instance.Finished -= Record;
            Assert.AreEqual(true, won);
        }

        static IEnumerator Physics()
        {
            for (int i = 0; i < 4; i++) yield return new WaitForFixedUpdate();
            yield return null;
        }

        static IEnumerator Tap(Keyboard keyboard, Key key)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
            yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;
        }

        [UnityTest]
        public IEnumerator TheKeyboardSelectsExaminesAndTypesTheCode()
        {
            var settings = InputSystem.settings;
            var background = settings.backgroundBehavior;
            var inPlayMode = settings.editorInputBehaviorInPlayMode;
            settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            try
            {
                Use("IdCard");
                yield return Tap(keyboard, Key.Digit1);
                Assert.AreEqual("IdCard", Run.Selected);
                yield return Tap(keyboard, Key.F);
                Assert.IsTrue(Hud.Instance.Panels.IsOpen, "F examines the held item.");
                yield return Tap(keyboard, Key.Escape);
                Assert.IsFalse(Hud.Instance.Panels.IsOpen);

                Use("Keypad");
                foreach (var key in new[] { Key.Digit4, Key.Numpad1, Key.Digit7, Key.Numpad9 })
                    yield return Tap(keyboard, key);
                Assert.IsTrue(Run.Flag("lab_unlocked"), "4179 typed on both sets of number keys.");
                Assert.IsFalse(Hud.Instance.Panels.IsOpen);
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
                settings.backgroundBehavior = background;
                settings.editorInputBehaviorInPlayMode = inPlayMode;
            }
        }

        [UnityTest]
        public IEnumerator RunningOutOfTimeLosesTheRun()
        {
            bool? won = null;
            void Record(bool result) => won = result;
            Game.Instance.Finished += Record;
            Run.Spend(Run.TimeLeft - 0.05f);
            yield return new WaitForSeconds(0.2f);
            Game.Instance.Finished -= Record;
            Assert.AreEqual(false, won);
        }
    }
}
