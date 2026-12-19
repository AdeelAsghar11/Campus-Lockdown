using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CampusLockdown.Tests
{
    public class SfxPlaybackTests
    {
        [UnityTest]
        public IEnumerator ContractControlsMusicTensionAndMasterVolume()
        {
            bool hadVolume = PlayerPrefs.HasKey("volume");
            float savedVolume = Preferences.Volume;
            float savedListener = AudioListener.volume;
            SfxPlayback playback = null;
            try
            {
                Sfx.Music("none");
                Sfx.Play("victory");
                Sfx.Music("ambient");
                playback = Object.FindAnyObjectByType<SfxPlayback>();
                Assert.IsNotNull(playback);
                var music = playback.transform.Find("Music").GetComponent<AudioSource>();
                var suspense = playback.transform.Find("Suspense").GetComponent<AudioSource>();
                var heartbeat = playback.transform.Find("Heartbeat").GetComponent<AudioSource>();
                var effects = playback.transform.Find("Effects").GetComponent<AudioSource>();
                Assert.IsTrue(effects.isPlaying);
                Assert.AreEqual("ambient", music.clip.name);
                Assert.AreEqual("tension", suspense.clip.name);
                Assert.AreEqual("heartbeat", heartbeat.clip.name);
                Assert.IsTrue(music.loop && suspense.loop && heartbeat.loop);
                Assert.IsTrue(music.isPlaying && suspense.isPlaying && heartbeat.isPlaying);
                Assert.AreEqual("DontDestroyOnLoad", playback.gameObject.scene.name);
                Assert.AreEqual(0f, suspense.volume);
                Assert.AreEqual(0f, heartbeat.volume);

                Preferences.Volume = 0f;
                Assert.AreEqual(0f, AudioListener.volume);
                foreach (var source in playback.GetComponentsInChildren<AudioSource>())
                    Assert.IsFalse(source.ignoreListenerVolume, source.name);
                Preferences.Volume = 0.42f;
                Assert.That(AudioListener.volume, Is.EqualTo(0.42f).Within(0.001f));

                Sfx.Tension = 0.5f;
                Assert.That(suspense.volume, Is.GreaterThan(0f));
                float halfHeartbeat = heartbeat.volume;
                float halfPitch = heartbeat.pitch;
                Sfx.Tension = 2f;
                Assert.Greater(heartbeat.volume, halfHeartbeat);
                Assert.Greater(heartbeat.pitch, halfPitch);
                Sfx.Tension = -1f;
                Assert.AreEqual(0f, suspense.volume);
                Assert.AreEqual(0f, heartbeat.volume);

                var ambient = music.clip;
                Sfx.Music("ambient");
                Assert.AreSame(ambient, music.clip);
                Assert.AreEqual(1, Object.FindObjectsByType<SfxPlayback>(FindObjectsSortMode.None).Length);

                Sfx.Music("memory");
                Assert.AreEqual("memory", music.clip.name);
                Assert.IsTrue(music.loop && music.isPlaying);
                Assert.IsFalse(suspense.isPlaying || heartbeat.isPlaying);
                Sfx.Tension = 1f;
                Assert.AreEqual(0f, heartbeat.volume);

                Sfx.Music("ending");
                Assert.AreEqual("ending", music.clip.name);
                Assert.IsFalse(music.loop);
                Assert.IsTrue(music.isPlaying);
                Assert.IsFalse(suspense.isPlaying);
                Assert.IsFalse(heartbeat.isPlaying);
                Sfx.Tension = 1f;
                Assert.AreEqual(0f, suspense.volume);
                Assert.AreEqual(0f, heartbeat.volume);

                Sfx.Music("none");
                Assert.IsFalse(music.isPlaying);
                Assert.IsNull(music.clip);
                Assert.IsFalse(suspense.isPlaying);
                Assert.IsFalse(heartbeat.isPlaying);
                Sfx.Music("ambient");
                Assert.AreEqual(0f, suspense.volume);
                Assert.AreEqual(0f, heartbeat.volume);
            }
            finally
            {
                Sfx.Music("none");
                if (playback != null) Object.Destroy(playback.gameObject);
                Preferences.Volume = savedVolume;
                if (!hadVolume) PlayerPrefs.DeleteKey("volume");
                AudioListener.volume = savedListener;
            }
            yield return null;
        }
    }
}
