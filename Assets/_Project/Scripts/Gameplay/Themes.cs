using System;
using UnityEngine;

namespace CampusLockdown
{
    /// <summary>
    /// The main menu's night groove and the memory's love theme: original tunes, synthesized like the rest of the
    /// game's sound. A note that runs past the end wraps to the start, so both loop without a seam.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // a destroyed clip compares equal to null
    public static class Themes
    {
        const int Rate = 32000;
        static AudioClip menu, love;

        public static AudioClip Menu => menu != null ? menu : menu = NightGroove();
        public static AudioClip Love => love != null ? love : love = Afternoon();

        /// <summary>Loops the clip for as long as the object lives.</summary>
        public static AudioSource Play(GameObject on, AudioClip clip, float volume)
        {
            var source = on.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.volume = volume;
            source.Play();
            return source;
        }

        // 8 bars of 4/4 at 92 bpm: pad, bass, swung arpeggio and soft drums, with a tune in the second half.
        static AudioClip NightGroove()
        {
            const float beat = 60f / 92f;
            var mix = new float[Mathf.RoundToInt(32 * beat * Rate)];
            var drums = new float[mix.Length];
            var random = new System.Random(92);
            // Am7, Fmaj7, Cmaj7, G6
            int[][] chords = { new[] { 57, 60, 64, 67 }, new[] { 53, 57, 60, 64 }, new[] { 55, 59, 60, 64 }, new[] { 55, 59, 62, 64 } };
            int[] roots = { 45, 41, 48, 43 };
            int[] arpeggio = { 0, 1, 2, 3, 2, 1, 2, 3 };

            for (int bar = 0; bar < 8; bar++)
            {
                float at = bar * 4 * beat;
                var chord = chords[bar % 4];
                foreach (int note in chord) Pad(mix, at, 4 * beat, note, 0.04f);
                for (int i = 0; i < 8; i++)
                    Pluck(mix, at + (i * 0.5f + (i % 2) * 0.08f) * beat, chord[arpeggio[i]] + 12, i % 2 == 0 ? 0.085f : 0.055f);

                int root = roots[bar % 4];
                Bass(mix, at, 1.2f * beat, root, 0.26f);
                Bass(mix, at + 1.5f * beat, 0.8f * beat, root, 0.2f);
                Bass(mix, at + 2.5f * beat, 0.8f * beat, root + 7, 0.18f);
                Bass(mix, at + 3.5f * beat, 0.45f * beat, root + 12, 0.14f);

                foreach (float b in new[] { 0f, 2f, 2.75f }) Kick(drums, at + b * beat, b == 2.75f ? 0.2f : 0.36f);
                foreach (float b in new[] { 1f, 3f }) Snare(drums, at + b * beat, 0.13f, random);
                for (int i = 0; i < 8; i++) Hat(drums, at + (i * 0.5f + (i % 2) * 0.08f) * beat, i % 2 == 0 ? 0.045f : 0.025f, random);
            }

            // bars 5 to 8: (note, beats)
            (int, float)[] tune =
            {
                (76, 1f), (79, 0.5f), (81, 1.5f), (79, 1f), (76, 1.5f), (72, 0.5f), (76, 2f),
                (79, 1f), (76, 0.5f), (74, 0.5f), (72, 2f), (74, 1.5f), (76, 0.5f), (74, 1f), (71, 1f)
            };
            float start = 16 * beat;
            foreach (var (note, beats) in tune)
            {
                Voice(mix, start, beats * beat, note, 0.11f);
                start += beats * beat;
            }

            Echo(mix, 0.75f * beat, 0.28f);
            for (int i = 0; i < mix.Length; i++) mix[i] += drums[i];
            return Clip("menu-theme", mix);
        }

        // 8 bars of 3/4 at 96 bpm in D major: rolling keys, a warm pad and a singing line.
        static AudioClip Afternoon()
        {
            const float beat = 60f / 96f;
            var mix = new float[Mathf.RoundToInt(24 * beat * Rate)];
            int[] d = { 50, 57, 62, 66 }, bm = { 47, 54, 59, 62 }, g = { 43, 50, 55, 59 }, a = { 45, 52, 57, 61 };
            int[][] bars = { d, bm, g, a, d, bm, g, d };
            int[] roll = { 0, 1, 2, 3, 2, 1 };

            for (int bar = 0; bar < 8; bar++)
            {
                for (int i = 0; i < 6; i++)
                {
                    var chord = bar == 6 && i >= 4 ? a : bars[bar];   // the seventh bar turns to A at its end
                    Keys(mix, (bar * 3 + i * 0.5f) * beat, chord[roll[i]], i == 0 ? 0.17f : 0.1f);
                }
                for (int i = 1; i < 4; i++) Pad(mix, bar * 3 * beat, 3 * beat, bars[bar][i], 0.035f);
            }

            (int, float)[] melody =
            {
                (78, 2f), (81, 1f), (86, 1.5f), (85, 0.5f), (83, 1f), (83, 1f), (81, 1f), (79, 1f), (81, 3f),
                (78, 1f), (79, 1f), (81, 1f), (86, 2f), (78, 1f), (79, 1f), (83, 1f), (85, 1f), (86, 3f)
            };
            float start = 0f;
            foreach (var (note, beats) in melody)
            {
                Voice(mix, start, beats * beat, note, 0.17f);
                start += beats * beat;
            }

            Echo(mix, 0.5f * beat, 0.3f);
            Echo(mix, 1.3f * beat, 0.15f);
            return Clip("love-theme", mix);
        }

        static AudioClip Clip(string name, float[] mix)
        {
            float peak = 0f;
            foreach (float sample in mix) peak = Mathf.Max(peak, Mathf.Abs(sample));
            for (int i = 0; i < mix.Length; i++) mix[i] *= 0.8f / peak;
            var clip = AudioClip.Create(name, mix.Length, 1, Rate, false);
            clip.SetData(mix, 0);
            return clip;
        }

        static void Add(float[] mix, float start, float length, Func<float, float> wave)
        {
            int first = Mathf.RoundToInt(start * Rate), count = Mathf.RoundToInt(length * Rate);
            for (int i = 0; i < count; i++) mix[(first + i) % mix.Length] += wave((float)i / Rate);
        }

        static void Echo(float[] mix, float seconds, float gain)
        {
            var dry = (float[])mix.Clone();
            int delay = Mathf.RoundToInt(seconds * Rate);
            for (int i = 0; i < mix.Length; i++) mix[(i + delay) % mix.Length] += gain * dry[i];
        }

        static float Hz(int note) => 440f * Mathf.Pow(2f, (note - 69) / 12f);   // MIDI note numbers
        static float Sine(float hz, float t) => Mathf.Sin(2f * Mathf.PI * hz * t);

        static float Shape(float t, float length, float attack, float release)
            => Mathf.Clamp01(t / attack) * Mathf.Clamp01((length - t) / release);

        static void Pad(float[] mix, float start, float length, int note, float gain)
        {
            float hz = Hz(note);
            Add(mix, start, length + 0.4f, t => gain * Shape(t, length + 0.4f, 0.4f, 0.5f) *
                (Sine(hz, t) + 0.5f * Sine(hz * 1.004f, t) + 0.12f * Sine(hz * 2f, t)));
        }

        static void Pluck(float[] mix, float start, int note, float gain)
        {
            float hz = Hz(note);
            Add(mix, start, 0.5f, t => gain * Shape(t, 0.5f, 0.004f, 0.1f) * Mathf.Exp(-7f * t) *
                (Sine(hz, t) + 0.35f * Sine(hz * 2f, t) + 0.15f * Sine(hz * 3f, t)));
        }

        static void Keys(float[] mix, float start, int note, float gain)
        {
            float hz = Hz(note);
            Add(mix, start, 1.6f, t => gain * Shape(t, 1.6f, 0.008f, 0.4f) * Mathf.Exp(-2.2f * t) *
                (Sine(hz, t) + 0.3f * Mathf.Exp(-4f * t) * Sine(hz * 2f, t)));
        }

        // A soft, flute-like lead whose vibrato comes in as the note is held.
        static void Voice(float[] mix, float start, float length, int note, float gain)
        {
            float hz = Hz(note), depth = hz * 0.005f / 5.2f;
            Add(mix, start, length + 0.12f, t =>
            {
                float phase = 2f * Mathf.PI * hz * t +
                    depth * Mathf.Clamp01((t - 0.15f) / 0.3f) * Sine(5.2f, t);
                return gain * Shape(t, length + 0.12f, 0.05f, 0.22f) *
                    (Mathf.Sin(phase) + 0.16f * Mathf.Sin(2f * phase) + 0.05f * Mathf.Sin(3f * phase));
            });
        }

        static void Bass(float[] mix, float start, float length, int note, float gain)
        {
            float hz = Hz(note);
            Add(mix, start, length, t => gain * Shape(t, length, 0.01f, 0.08f) * Mathf.Exp(-1.5f * t) *
                (Sine(hz, t) + 0.25f * Sine(hz * 2f, t)));
        }

        static void Kick(float[] mix, float start, float gain)
            => Add(mix, start, 0.3f, t => gain * Shape(t, 0.3f, 0.003f, 0.08f) * Mathf.Exp(-11f * t) *
                Mathf.Sin(2f * Mathf.PI * (45f * t + 2.5f * (1f - Mathf.Exp(-30f * t)))));

        static void Snare(float[] mix, float start, float gain, System.Random random)
            => Add(mix, start, 0.2f, t => gain * Shape(t, 0.2f, 0.002f, 0.05f) * Mathf.Exp(-20f * t) *
                ((float)random.NextDouble() * 2f - 1f + 0.5f * Sine(185f, t)));

        static void Hat(float[] mix, float start, float gain, System.Random random)
        {
            float last = 0f;
            Add(mix, start, 0.08f, t =>
            {
                float white = (float)random.NextDouble() * 2f - 1f, high = white - last;   // keeps only the hiss
                last = white;
                return gain * Shape(t, 0.08f, 0.001f, 0.02f) * Mathf.Exp(-55f * t) * high;
            });
        }
    }
}
