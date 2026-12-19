using NUnit.Framework;

namespace CampusLockdown.Tests
{
    public class RunStateTests
    {
        [Test]
        public void CodesComeFromTheSeedAndStayInRange()
        {
            var seen = new System.Collections.Generic.HashSet<string>();
            for (int seed = 1; seed <= 200; seed++)
            {
                var codes = new Codes(seed);
                Assert.AreEqual(codes.Corridor, new Codes(seed).Corridor, "same seed, same code");
                Assert.AreEqual(4, codes.Corridor.Length);
                Assert.That(codes.Locker, Is.InRange(7, 9));
                Assert.That(codes.Course, Is.InRange(100, 999));
                Assert.That(codes.Shelf, Is.InRange(0, 3));
                CollectionAssert.AreEquivalent(new[] { 0, 1, 2 }, codes.UsbOrder);
                seen.Add(codes.Corridor);
            }
            Assert.Greater(seen.Count, 100, "runs should differ");
        }

        [Test]
        public void TheSeventhItemIsRefused()
        {
            var run = new RunState(900f);
            for (int i = 0; i < RunState.Slots; i++) Assert.IsTrue(run.Add("item" + i));
            Assert.IsFalse(run.Add("one too many"));
            Assert.AreEqual(6, run.Items.Count);
        }

        [Test]
        public void SelectionTogglesCyclesAndClearsWithTheItem()
        {
            var run = new RunState(900f);
            run.Add("a");
            run.Add("b");
            run.Select(1);
            Assert.AreEqual("b", run.Selected);
            run.Select(1);
            Assert.IsNull(run.Selected);
            run.Cycle(1);
            Assert.AreEqual("a", run.Selected);
            run.Cycle(-1);
            Assert.AreEqual("b", run.Selected);
            run.Remove("b");
            Assert.IsNull(run.Selected);
            run.Select(5);
            Assert.IsNull(run.Selected);
        }

        [Test]
        public void BeingCaughtReturnsToTheCheckpointButNotTheClock()
        {
            var run = new RunState(900f);
            run.Add("key");
            run.Set("door");
            run.Checkpoint();
            run.Remove("key");
            run.Add("card");
            run.Set("lab");
            run.Spend(30f);

            Assert.IsTrue(run.LoseChance());
            Assert.AreEqual(2, run.Chances);
            CollectionAssert.AreEqual(new[] { "key" }, run.Items);
            Assert.IsTrue(run.Flag("door"));
            Assert.IsFalse(run.Flag("lab"));
            Assert.AreEqual(870f, run.TimeLeft);

            Assert.IsTrue(run.LoseChance());
            Assert.IsFalse(run.LoseChance(), "The third time is the last.");
            Assert.AreEqual(0, run.Chances);
        }

        [Test]
        public void ThreeHintsCostTimeAndRereadingIsFree()
        {
            var run = new RunState(900f);
            Assert.IsTrue(run.BuyHint("a", 20f));
            Assert.IsTrue(run.BuyHint("a", 20f));
            Assert.AreEqual(880f, run.TimeLeft);
            Assert.AreEqual(2, run.Hints);
            Assert.IsTrue(run.BuyHint("b", 20f));
            Assert.IsTrue(run.BuyHint("c", 20f));
            Assert.IsFalse(run.BuyHint("d", 20f));
            Assert.AreEqual(840f, run.TimeLeft);
        }

        [Test]
        public void TheClockStopsAtZero()
        {
            var run = new RunState(8f);
            run.Spend(5f);
            Assert.IsFalse(run.TimeUp);
            run.Spend(5f);
            Assert.AreEqual(0f, run.TimeLeft);
            Assert.IsTrue(run.TimeUp);
        }
    }
}
