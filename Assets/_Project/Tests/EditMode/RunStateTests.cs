using NUnit.Framework;

namespace CampusLockdown.Tests
{
    public class RunStateTests
    {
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
