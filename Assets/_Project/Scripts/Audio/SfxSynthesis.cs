using System;
using UnityEngine;

namespace CampusLockdown
{
    /// <summary>Original, deterministic mono waveforms generated on demand.</summary>
    public static class SfxSynthesis
    {
        const int SampleRate = 32000;
        const float Tau = 2f * Mathf.PI;
        const float AmbientLength = 12f;

        public static AudioClip CreateClip(string name)
        {
            return name switch
            {
                "click" => Render(name, 0.075f, (t, n) => Tick(t, n)),
                "pickup" => Render(name, 0.45f, (t, n) =>
                    0.36f * Note(t, 659.25f, 0.23f) + 0.32f * Note(t - 0.12f, 880f, 0.32f)),
                "unlock" => Render(name, 0.34f, (t, n) =>
                    Tick(t, n) + 0.8f * Tick(t - 0.11f, n) + 0.19f * Note(t - 0.12f, 520f, 0.20f)),
                "beep" => Render(name, 0.14f, (t, n) =>
                    0.48f * Envelope(t, 0.14f, 0.006f, 0.035f) * (Wave(t, 880f) + 0.12f * Wave(t, 1760f))),
                "wrong" => Render(name, 0.38f, (t, n) =>
                    0.43f * Envelope(t, 0.38f, 0.012f, 0.09f) *
                    (Sweep(t, 220f, 112f, 0.38f) + 0.3f * Sweep(t, 440f, 224f, 0.38f))),
                "footstep" => Render(name, 0.20f, (t, n) =>
                    Envelope(t, 0.20f, 0.008f, 0.09f) * Mathf.Exp(-12f * t) *
                    (0.43f * Sweep(t, 115f, 42f, 0.20f) + 0.36f * n)),
                "caught" => Render(name, 0.62f, (t, n) => Alarm(t) + Alarm(t - 0.27f)),
                "victory" => Render(name, 1.45f, (t, n) => Victory(t)),
                "gameover" => Render(name, 1.65f, (t, n) =>
                    0.32f * Note(t, 440f, 0.58f) +
                    0.28f * Note(t - 0.38f, 349.23f, 0.58f) +
                    0.34f * Note(t - 0.78f, 261.63f, 0.86f) +
                    0.12f * Note(t - 0.78f, 130.81f, 0.86f)),
                "camera" => Render(name, 0.32f, (t, n) => CameraChirp(t) + 0.78f * CameraChirp(t - 0.13f)),
                "ambient" => Render(name, AmbientLength, (t, n) => Ambient(t)),
                "memory" => Render(name, 12f, (t, n) => Memory(t)),
                "ending" => Render(name, 6.2f, (t, n) => Ending(t)),
                "tension" => Render(name, 4f, (t, n) => Suspense(t)),
                "heartbeat" => Render(name, 1f, (t, n) => Heart(t, n) + 0.7f * Heart(t - 0.21f, n)),
                _ => null
            };
        }

        static AudioClip Render(string name, float duration, Func<float, float, float> signal)
        {
            var samples = new float[Mathf.RoundToInt(duration * SampleRate)];
            var random = new System.Random(517);
            float lowNoise = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float white = (float)(random.NextDouble() * 2.0 - 1.0);
                lowNoise += 0.19f * (white - lowNoise);
                float noise = 0.25f * white + 0.75f * lowNoise;
                samples[i] = Mathf.Clamp(signal((float)i / SampleRate, noise), -1f, 1f);
            }
            var clip = AudioClip.Create(name, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        static float Wave(float t, float hz) => Mathf.Sin(Tau * hz * t);

        static float Sweep(float t, float start, float end, float duration)
            => Wave(t, start + (end - start) * t / (2f * duration));

        static float Envelope(float t, float duration, float attack, float release)
        {
            if (t < 0f || t >= duration) return 0f;
            return Mathf.Clamp01(t / attack) * Mathf.Clamp01((duration - t) / release);
        }

        static float Note(float t, float hz, float duration)
        {
            if (t < 0f || t >= duration) return 0f;
            float env = Envelope(t, duration, 0.015f, Mathf.Min(0.16f, duration * 0.4f)) * Mathf.Exp(-2.7f * t / duration);
            return env * (Wave(t, hz) + 0.22f * Wave(t, hz * 2f) + 0.08f * Wave(t, hz * 3f));
        }

        static float Tick(float t, float noise)
        {
            if (t < 0f || t >= 0.075f) return 0f;
            return Envelope(t, 0.075f, 0.0025f, 0.02f) * Mathf.Exp(-48f * t) *
                (0.54f * noise + 0.27f * Wave(t, 1460f));
        }

        static float Alarm(float t)
        {
            if (t < 0f || t >= 0.32f) return 0f;
            return 0.40f * Envelope(t, 0.32f, 0.018f, 0.09f) *
                (Sweep(t, 510f, 280f, 0.32f) + 0.3f * Sweep(t, 1020f, 560f, 0.32f));
        }

        static float Victory(float t)
        {
            return 0.29f * (Note(t, 392f, 0.34f) +
                Note(t - 0.16f, 493.88f, 0.36f) +
                Note(t - 0.32f, 587.33f, 0.43f) +
                Note(t - 0.52f, 783.99f, 0.90f)) +
                0.13f * (Note(t - 0.52f, 392f, 0.88f) + Note(t - 0.52f, 493.88f, 0.88f));
        }

        // Integer oscillator cycles and modulation cycles match the end of each loop to its start.
        static float Ambient(float t)
        {
            float breath = 0.72f + 0.28f * Wave(t, 1f / AmbientLength);
            float shimmer = 0.58f + 0.42f * Wave(t, 2f / AmbientLength);
            return breath * (0.13f * Wave(t, 73.5f) + 0.075f * Wave(t, 110f)) +
                shimmer * (0.047f * Wave(t, 146.75f) + 0.034f * Wave(t, 174.5f) + 0.012f * Wave(t, 293.5f));
        }

        static float Suspense(float t)
        {
            float pulse = 0.62f + 0.38f * Wave(t, 2f);
            return pulse * (0.15f * Wave(t, 73.5f) + 0.10f * Wave(t, 78f) + 0.045f * Wave(t, 147f));
        }

        static float Heart(float t, float noise)
        {
            if (t < 0f || t >= 0.19f) return 0f;
            return Envelope(t, 0.19f, 0.014f, 0.08f) * Mathf.Exp(-9f * t) *
                (0.54f * Sweep(t, 82f, 43f, 0.19f) + 0.06f * noise);
        }

        static float CameraChirp(float t)
        {
            if (t < 0f || t >= 0.16f) return 0f;
            return 0.35f * Envelope(t, 0.16f, 0.008f, 0.067f) *
                (Sweep(t, 1180f, 740f, 0.16f) + 0.16f * Sweep(t, 2360f, 1480f, 0.16f));
        }

        static float Memory(float t)
        {
            int bar = Mathf.Min(3, (int)(t / 3f));
            float beat = t - bar * 3f;
            var (root, third, fifth) = bar switch
            {
                0 => (130.81f, 164.81f, 196f),
                1 => (110f, 130.81f, 164.81f),
                2 => (87.31f, 110f, 130.81f),
                _ => (98f, 123.47f, 146.83f)
            };
            return 0.16f * Note(beat, root, 2.85f) +
                0.13f * Note(beat - 0.36f, third * 2f, 1.9f) +
                0.12f * Note(beat - 0.86f, fifth * 2f, 1.75f) +
                0.095f * Note(beat - 1.50f, root * 4f, 1.44f);
        }

        static float Ending(float t)
        {
            float melody = Note(t, 293.66f, 1.2f) +
                Note(t - 0.72f, 369.99f, 1.2f) +
                Note(t - 1.44f, 440f, 1.3f) +
                Note(t - 2.25f, 493.88f, 1.18f) +
                Note(t - 3.02f, 440f, 1.25f) +
                Note(t - 3.77f, 369.99f, 1.15f) +
                Note(t - 4.55f, 293.66f, 1.62f);
            float harmony = Note(t, 146.83f, 2.8f) + Note(t, 220f, 2.8f) +
                Note(t - 2.25f, 196f, 2.3f) + Note(t - 2.25f, 246.94f, 2.3f) +
                Note(t - 4.55f, 146.83f, 1.62f) + Note(t - 4.55f, 220f, 1.62f);
            return 0.27f * melody + 0.12f * harmony;
        }
    }
}
