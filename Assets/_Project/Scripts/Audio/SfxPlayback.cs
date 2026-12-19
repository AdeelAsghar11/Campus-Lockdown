using System.Collections.Generic;
using UnityEngine;

namespace CampusLockdown
{
    public sealed class SfxPlayback : MonoBehaviour
    {
        readonly Dictionary<string, AudioClip> clips = new();
        AudioSource effects, music, suspense, heartbeat;
        string currentMusic = "none";
        float tension;

        void Awake()
        {
            effects = Source("Effects", false);
            music = Source("Music", false);
            suspense = Source("Suspense", true);
            heartbeat = Source("Heartbeat", true);
            effects.volume = 0.8f;
            ApplyTension();
        }

        AudioSource Source(string name, bool loop)
        {
            var child = new GameObject(name);
            child.transform.SetParent(transform, false);
            var source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            source.ignoreListenerVolume = false;
            return source;
        }

        AudioClip Clip(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (clips.TryGetValue(name, out AudioClip clip)) return clip;
            clip = SfxSynthesis.CreateClip(name);
            if (clip != null) clips.Add(name, clip);
            return clip;
        }

        internal void Play(string name)
        {
            var clip = Clip(name);
            if (clip != null) effects.PlayOneShot(clip);
        }

        internal void Music(string name)
        {
            if (name != "ambient" && name != "ending" && name != "memory" && name != "none") return;
            if (name == currentMusic)
            {
                if (name == "none") Tension = 0f;
                return;
            }
            music.Stop();
            suspense.Stop();
            heartbeat.Stop();
            currentMusic = name;

            if (name != "ambient") tension = 0f;
            ApplyTension();

            music.clip = name == "none" ? null : Clip(name);
            music.loop = name == "ambient" || name == "memory";
            music.volume = music.loop ? 0.5f : 0.7f;
            if (music.clip != null) music.Play();

            if (name != "ambient") return;
            suspense.clip = Clip("tension");
            heartbeat.clip = Clip("heartbeat");
            suspense.Play();
            heartbeat.Play();
        }

        internal float Tension
        {
            set
            {
                tension = Mathf.Clamp01(value);
                ApplyTension();
            }
        }

        void ApplyTension()
        {
            float active = currentMusic == "ambient" ? tension : 0f;
            suspense.volume = active * 0.55f;
            heartbeat.volume = active * 0.65f;
            heartbeat.pitch = Mathf.Lerp(0.9f, 1.6f, active);
        }

        void OnDestroy()
        {
            foreach (var clip in clips.Values) Destroy(clip);
        }
    }
}
