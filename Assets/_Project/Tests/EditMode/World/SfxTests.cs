using NUnit.Framework;
using UnityEngine;

namespace CampusLockdown.Tests
{
    public class SfxTests
    {
        [TestCase("click")]
        [TestCase("pickup")]
        [TestCase("unlock")]
        [TestCase("beep")]
        [TestCase("wrong")]
        [TestCase("footstep")]
        [TestCase("caught")]
        [TestCase("victory")]
        [TestCase("gameover")]
        [TestCase("ambient")]
        [TestCase("camera")]
        [TestCase("memory")]
        [TestCase("ending")]
        [TestCase("tension")]
        [TestCase("heartbeat")]
        public void NamedClipContainsAudibleUnclippedSamples(string name)
        {
            var clip = SfxSynthesis.CreateClip(name);
            Assert.IsNotNull(clip, name);
            try
            {
                Assert.AreEqual(name, clip.name);
                Assert.AreEqual(1, clip.channels);
                Assert.Greater(clip.samples, 0);
                var samples = new float[clip.samples];
                Assert.IsTrue(clip.GetData(samples, 0));

                float peak = 0f;
                double energy = 0;
                foreach (float sample in samples)
                {
                    peak = Mathf.Max(peak, Mathf.Abs(sample));
                    energy += sample * sample;
                }
                Assert.That(peak, Is.GreaterThan(0.015f).And.LessThan(0.98f), name);
                Assert.That(System.Math.Sqrt(energy / samples.Length), Is.GreaterThan(0.005), name);
                Assert.Less(Mathf.Abs(samples[0]), 0.02f);
                Assert.Less(Mathf.Abs(samples[samples.Length - 1]), 0.025f);
            }
            finally { Object.DestroyImmediate(clip); }
        }

        [TestCase("ambient")]
        [TestCase("tension")]
        [TestCase("heartbeat")]
        [TestCase("memory")]
        public void LoopHasNoAmplitudeJumpAtItsBoundary(string name)
        {
            var clip = SfxSynthesis.CreateClip(name);
            try
            {
                var first = new float[1];
                var last = new float[1];
                Assert.IsTrue(clip.GetData(first, 0));
                Assert.IsTrue(clip.GetData(last, clip.samples - 1));
                Assert.That(Mathf.Abs(first[0] - last[0]), Is.LessThan(0.025f));
            }
            finally { Object.DestroyImmediate(clip); }
        }

        [Test]
        public void SilenceAndUnknownNamesDoNotGenerateClips()
        {
            Assert.IsNull(SfxSynthesis.CreateClip("none"));
            Assert.IsNull(SfxSynthesis.CreateClip("unknown"));
            Assert.IsNull(SfxSynthesis.CreateClip(null));
        }
    }
}
