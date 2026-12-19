using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace CampusLockdown.Tests
{
    public class SecondRoundTests
    {
        static RunState Run => Game.Instance.State;

        [TearDown]
        public void StopRun()
        {
            Time.timeScale = 1f;
            Game.Instance.Stop();
        }

        static IEnumerator Load(string scene)
        {
            Game.Instance.NewRun();
            yield return SceneManager.LoadSceneAsync(scene);
            yield return null;
            yield return null;
        }

        static string Sign(string name, string parent = null) => Object.FindObjectsByType<TextMesh>()
            .Single(t => t.name == name && (parent == null || t.transform.parent.name == parent)).text;

        [UnityTest]
        public IEnumerator CorridorSignsSpellThisRunsCode()
        {
            yield return Load("Level2_Corridor");
            var pad = Object.FindAnyObjectByType<Keypad>();
            string room = Sign("Room Number").Split(' ').Last();
            string date = Sign("Poster Date").Split('\n')[0];
            string locker = Sign("Number", "Locker 9");   // the circled one
            Assert.AreEqual(Run.Codes.Corridor, pad.code);
            Assert.AreEqual(pad.code, room + date + locker);
            var numbers = Enumerable.Range(7, 4).Select(i => Sign("Number", "Locker " + i)).ToArray();
            CollectionAssert.AreEquivalent(new[] { "7", "8", "9", "10" }, numbers, "two lockers show the same number");
        }

        [UnityTest]
        public IEnumerator LabScreenShowsTheOrderTheCabinetWants()
        {
            yield return Load("Level3_Lab");
            var cabinet = Object.FindAnyObjectByType<UsbCabinet>();
            var colours = Object.FindObjectsByType<TextMesh>().Where(t => t.name == "Sequence Color").ToArray();
            foreach (var number in Object.FindObjectsByType<TextMesh>().Where(t => t.name == "Sequence Number"))
            {
                var nearest = colours.OrderBy(c => Vector3.Distance(c.transform.position, number.transform.position)).First();
                Assert.AreEqual(cabinet.order[int.Parse(number.text) - 1].title.Split(' ')[0].ToUpperInvariant(), nearest.text);
            }
        }

        [UnityTest]
        public IEnumerator TheDrawerTakesTheCourseOnTheTimetable()
        {
            yield return Load("Level_Offices");
            var drawer = Object.FindAnyObjectByType<Keypad>();
            Assert.AreEqual("CSC " + drawer.code, Sign("Course Code"));
            var closed = drawer.drawer.position;
            Assert.IsFalse(drawer.Enter("000"));
            Assert.IsTrue(drawer.Enter(drawer.code));
            Assert.AreEqual(0.35f, Vector3.Distance(closed, drawer.drawer.position), 0.001f);
        }

        [UnityTest]
        public IEnumerator HerBookIsOnExactlyOneOfTheFourShelves()
        {
            yield return Load("Level_Library");
            var searches = Interactable.All.Where(i => i.Prompt == "Search the shelf").ToArray();
            Assert.AreEqual(4, searches.Length);
            Assert.AreEqual(4, searches.Select(s => s.transform.position).Distinct().Count());
            Assert.AreEqual(1, searches.Count(s => s is Pickup));
        }

        [UnityTest]
        public IEnumerator TheLabExitWantsBothTheLaptopAndThePhone()
        {
            yield return Load("Level3_Lab");
            var door = Object.FindObjectsByType<Door>().Single();
            Run.Set("took:Laptop");
            door.Interact(null);
            Assert.IsTrue(door.Available, "opened without the phone");
            Run.Set("took:Phone");
            door.Interact(null);
            Assert.IsFalse(door.Available);
        }

        [UnityTest]
        public IEnumerator CluesReadAreWrittenInTheNotebook()
        {
            yield return Load("Level2_Corridor");
            var poster = Object.FindObjectsByType<Inspectable>().Single(i => i.name == "Poster");
            poster.Interact(null);
            poster.Interact(null);
            CollectionAssert.AreEqual(new[] { $"Poster: submission on {Run.Codes.Date} December." }, Run.Notes);

            Hud.Instance.Panels.Notebook();
            Assert.IsTrue(Object.FindObjectsByType<UnityEngine.UI.Text>().Any(t => t.text.Contains(Run.Notes[0])));
            Hud.Instance.Panels.Close();

            Run.LoseChance();
            Assert.AreEqual(1, Run.Notes.Count, "being caught must not erase what was read");
        }

        [UnityTest]
        public IEnumerator TheMenuHasItsTheme()
        {
            yield return Load("MainMenu");
            var source = Object.FindAnyObjectByType<MainMenu>().GetComponent<AudioSource>();
            Assert.AreSame(Themes.Menu, source.clip);
            Assert.IsTrue(source.loop && source.isPlaying);
        }

        [UnityTest]
        public IEnumerator TheMemoryHoldsThePlayerThenLetsGo()
        {
            yield return Load("Sandbox");
            var player = Object.FindAnyObjectByType<PlayerController>();
            var memory = Object.FindAnyObjectByType<Memory>();
            memory.secondsPerLine = 0.1f;
            Assert.IsFalse(memory.visitor.activeSelf);

            memory.Interact(player);
            yield return null;
            Assert.IsTrue(memory.visitor.activeSelf);
            Assert.IsTrue(PlayerController.Locked);
            Assert.IsFalse(Run.Flag(memory.flag));
            Assert.AreSame(Themes.Love, memory.GetComponent<AudioSource>().clip);

            float giveUp = Time.time + 5f;
            while (memory.Playing && Time.time < giveUp) yield return null;
            Assert.IsFalse(memory.visitor.activeSelf);
            Assert.IsFalse(PlayerController.Locked);
            Assert.IsTrue(Run.Flag(memory.flag));
            Assert.IsFalse(memory.Available);
            yield return null;   // destroyed at the end of its frame
            Assert.IsNull(memory.GetComponent<AudioSource>(), "The love theme ends with the memory.");
        }
    }
}
