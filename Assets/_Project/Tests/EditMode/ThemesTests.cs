using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace CampusLockdown.Tests
{
    public class ThemesTests
    {
        [Test]
        public void BothThemesAreAudibleUnclippedAndLoopWithoutAClick()
        {
            foreach (var clip in new[] { Themes.Menu, Themes.Love })
            {
                var samples = new float[clip.samples];
                clip.GetData(samples, 0);
                Assert.Greater(clip.length, 14f, clip.name);
                Assert.Greater(Mathf.Sqrt(samples.Average(s => s * s)), 0.08f, clip.name);
                Assert.LessOrEqual(samples.Max(Mathf.Abs), 0.81f, clip.name);
                Assert.Less(Mathf.Abs(samples[0] - samples[samples.Length - 1]), 0.1f, clip.name);
            }
        }
    }
}
