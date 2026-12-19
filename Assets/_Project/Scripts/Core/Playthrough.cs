using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CampusLockdown
{
    /// <summary>
    /// Plays the story by itself: on foot from the main menu to the street, acting only on what E would act on.
    /// The guard is switched off; stealth is tested separately. Used by the tests and by the built game.
    /// </summary>
    public class Playthrough
    {
        /// <summary>Called after arriving on each level, and on the ending.</summary>
        public Action<string> Arrived = _ => { };

        PlayerController player;
        static RunState Run => Game.Instance.State;

        public IEnumerator Story()
        {
            yield return SceneManager.LoadSceneAsync("MainMenu");
            yield return null;
            Arrived("menu");
            yield return null;
            Click("Play Game");

            yield return Arrive("Level1_Classroom");
            yield return Walk((-1.4f, -2.5f), (-1.4f, -1.5f));
            yield return Act("Photo_Classroom");
            yield return Walk((0f, -1.5f), (0f, 1.7f));
            yield return Act("TornNote");
            yield return Walk((2.45f, 1.6f));
            yield return Act("MyBag");
            Hold("ClassroomKey");
            yield return Walk((4.2f, 1.42f));
            yield return Act("ClassroomDoor Lock");
            yield return Walk((5.6f, 1.42f));

            yield return Arrive("Level2_Corridor");
            yield return Walk((-9.45f, 1.4f));
            yield return Act("NoticeBoard");
            yield return Walk((-7.6f, 1.4f));
            yield return Act("Photo_Corridor");
            yield return Walk((-8f, 0f), (-2.4f, 0f), (-2.4f, -1.4f));
            yield return Act("Poster");
            yield return Walk((-2.4f, 0f), (1.64f, 0f), (1.64f, 1.1f));
            yield return Act("Locker");
            yield return Walk((1.64f, 0f), (6.95f, 0f), (6.95f, -1.6f));
            Hold("IdCard");
            yield return Act("Keypad");
            var pad = UnityEngine.Object.FindAnyObjectByType<Keypad>();
            foreach (var digit in pad.code) Click(digit.ToString());
            yield return Walk((8.4f, -1.6f));
            yield return Act("LabDoor Lock");
            yield return Walk((8.4f, -3.3f));

            yield return Arrive("Level_Offices");
            // out of the screened bay, past the timetable to the key board
            yield return Walk((-11.45f, -3.9f), (-11.45f, -2.2f), (-5.3f, -2.2f), (-5.3f, -3.5f));
            yield return Act("Timetable");
            yield return Walk((-2.5f, -3.5f));
            yield return Act("OfficeKey");
            Hold("OfficeKey");
            yield return Walk((-2.5f, -2.2f), (3.6f, -2.2f), (3.6f, -0.45f));
            yield return Act("OfficeDoor Lock");
            yield return Walk((3.6f, 1.2f), (1.82f, 3.0f));
            yield return Act("Photo_Offices");
            yield return Walk((3.9f, 2.5f));
            yield return Act("Drawer");
            var drawer = UnityEngine.Object.FindAnyObjectByType<Keypad>();
            foreach (var digit in drawer.code) Click(digit.ToString());
            yield return Act("DrawerSearch");
            Check(Hud.Instance.Panels.IsOpen, "The note in the drawer did not open.");
            Hud.Instance.Panels.Close();
            Hold("LibraryKey");
            yield return Walk((3.6f, 1.2f), (3.6f, -1.82f), (11.2f, -1.82f));
            yield return Act("LibraryDoor Lock");
            yield return Walk((12.6f, -1.82f));

            yield return Arrive("Level_Library");
            // out from behind the screen and along to the loan counter
            yield return Walk((2.6f, -5.2f), (0.4f, -3.6f), (-1.2f, -3.6f));
            yield return Act("Photo_Library");
            var shelf = new[] { (-5.7f, -2.48f), (-5.7f, 2.42f), (2.18f, -1.8f), (-1.85f, 2.6f) }[Run.Codes.Shelf];
            yield return Walk((-3.5f, 0.2f), shelf);
            yield return Act("BookSearch");
            Hold("Book");
            yield return Walk((-3.5f, 0.2f), (-1f, 2.4f), (4.85f, 2.7f));
            var memory = UnityEngine.Object.FindAnyObjectByType<Memory>();
            memory.secondsPerLine = 0.2f;
            yield return Act("Memory");
            for (int frame = 0; memory.Playing; frame++)
            {
                Check(frame < 2000, "The memory never ended.");
                yield return null;
            }
            yield return Act("LabKey");
            Hold("LabKey");
            yield return Walk((7.2f, 1.35f));
            yield return Act("LabEntry Lock");
            yield return Walk((8.6f, 1.35f));

            yield return Arrive("Level3_Lab");
            yield return Walk((0f, -3.4f), (1.6f, -3.4f), (1.6f, -1.85f));
            yield return Act("Photo_Lab");
            yield return Walk((1.6f, -3.4f), (-4.9f, -3.4f), (-4.9f, -1.85f));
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
            foreach (var drive in UnityEngine.Object.FindAnyObjectByType<UsbCabinet>().order) Click(drive.title);
            yield return Act("Laptop");
            Check(Run.Has("Laptop"), "The laptop was not recovered.");
            yield return Walk((4.9f, 1.6f), (4.6f, 1.95f));
            yield return Act("Phone");
            Check(Run.Has("Phone") && Hud.Instance.Panels.IsOpen, "The phone did not show its message.");
            Hud.Instance.Panels.Close();
            yield return Walk((4.9f, 1.6f), (4.9f, -0.85f), (0f, -0.85f), (0f, -3.4f), (-4.9f, -3.4f), (-4.9f, 2.84f));
            yield return Act("ExitDoor Lock");
            yield return Walk((-6.6f, 2.84f));

            yield return Arrive("Level4_Gate");
            yield return Walk((0f, 6f), (8f, 6f), (8f, 8f));
            yield return Act("GateKey");
            Hold("GateKey");
            yield return Walk((8f, 6f), (0f, 6f), (0f, 13f));
            yield return Act("Gate Lock");
            yield return Walk((0f, 16.5f));

            Check(!Game.Instance.Running && Hud.Instance.Panels.Final, "The run did not end in victory.");
            Check(Run.Count(Keepsake.Prefix) == Keepsake.Total, "Not every memory photo was found.");
            Arrived("ending");
            yield return null;
        }

        public static void Click(string button)
        {
            var found = GameObject.Find("Button:" + button);
            Check(found != null, $"The button '{button}' is not on screen.");
            found.GetComponent<Button>().onClick.Invoke();
        }

        static void Check(bool ok, string problem)
        {
            if (!ok) throw new InvalidOperationException(problem);
        }

        static void Hold(string item) => Run.Select(Run.Items.ToList().IndexOf(item));

        IEnumerator Arrive(string scene)
        {
            for (int i = 0; i < 100 && SceneManager.GetActiveScene().name != scene; i++) yield return null;
            Check(SceneManager.GetActiveScene().name == scene, $"Never reached {scene}.");
            yield return null;
            yield return null;
            player = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
            var guard = UnityEngine.Object.FindAnyObjectByType<GuardAI>();
            if (guard) guard.enabled = false;
            Arrived(scene);
        }

        // Straight lines through (x, z) points, stopping early if an exit loads the next level.
        IEnumerator Walk(params (float x, float z)[] route)
        {
            foreach (var (x, z) in route)
                for (int frame = 0; player != null; frame++)
                {
                    var offset = new Vector3(x, 0f, z) - player.transform.position;
                    offset.y = 0f;
                    if (offset.magnitude < 0.15f) break;
                    Check(frame < 400, $"Stuck on the way to ({x}, {z}), at {player.transform.position}.");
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
            var aimed = player.Target != null ? player.Target.name : "nothing";
            Check(aimed == thing, $"Expected to be able to use {thing}, but E would act on {aimed}.");
            player.Interact();
            yield return null;
        }
    }
}
