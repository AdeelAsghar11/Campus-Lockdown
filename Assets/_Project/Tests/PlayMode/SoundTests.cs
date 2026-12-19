using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CampusLockdown.Tests
{
    /// <summary>Game events reach Sfx. Its clip cache shows which sounds have been asked for.</summary>
    public class SoundTests : SandboxTests
    {
        static SfxPlayback Playback => Object.FindAnyObjectByType<SfxPlayback>();

        static Dictionary<string, AudioClip> Cache => (Dictionary<string, AudioClip>)typeof(SfxPlayback)
            .GetField("clips", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(Playback);

        static AudioSource Source(string name) => Playback.transform.Find(name).GetComponent<AudioSource>();
        static string Music => Source("Music").clip != null ? Source("Music").clip.name : "none";

        static void Heard(string sound, System.Action action)
        {
            Cache.Remove(sound);
            action();
            Assert.IsTrue(Cache.ContainsKey(sound), $"'{sound}' was not played.");
        }

        [UnityTest]
        public IEnumerator PuzzlesAndButtonsMakeTheirSounds()
        {
            Assert.AreEqual("ambient", Music);
            Heard("wrong", () => Use("KeyDoor"));
            Heard("pickup", () => Use("TornNote"));
            Use("Bag");
            Hold("ClassroomKey");
            Heard("unlock", () => Use("KeyDoor"));

            Use("IdCard");
            Hold("IdCard");
            Heard("beep", () => Use("Keypad"));
            Heard("beep", () => Click("1"));
            Heard("wrong", () => { Click("1"); Click("1"); Click("1"); });
            Heard("click", () => Click("Close"));
            yield return null;

            Heard("footstep", () =>
            {
                for (int i = 0; i < 20; i++) player.Move(Vector2.down, false, 0.05f);
            });
        }

        [UnityTest]
        public IEnumerator TheGuardRaisesTensionAndCatchingAndWinningAreHeard()
        {
            Use("Alarm");
            yield return null;
            yield return null;
            Assert.Greater(Source("Suspense").volume, 0.1f);

            Heard("caught", () => Use("Alarm"));
            yield return null;
            yield return null;
            yield return null;
            Assert.AreEqual(0f, Source("Suspense").volume, "Calm again after the restart.");

            Heard("victory", () => Game.Instance.Finish(true));
            Assert.AreEqual("ending", Music);
        }

        [UnityTest]
        public IEnumerator RunningOutOfTimeStopsTheMusic()
        {
            Cache.Remove("gameover");
            Run.Spend(Run.TimeLeft);
            yield return null;
            yield return null;
            Assert.IsTrue(Cache.ContainsKey("gameover"));
            Assert.AreEqual("none", Music);
        }
    }
}
