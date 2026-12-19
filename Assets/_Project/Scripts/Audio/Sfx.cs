using UnityEngine;

namespace CampusLockdown
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup] // A destroyed playback instance compares equal to null.
    public static class Sfx
    {
        static SfxPlayback playback;

        static SfxPlayback Playback
        {
            get
            {
                if (playback != null) return playback;
                var root = new GameObject("Sfx");
                Object.DontDestroyOnLoad(root);
                playback = root.AddComponent<SfxPlayback>();
                return playback;
            }
        }

        public static void Play(string name)
        {
            if (Application.isPlaying && !string.IsNullOrEmpty(name))
                Playback.Play(name);
        }

        public static void Music(string name)
        {
            if (!Application.isPlaying || (name == "none" && playback == null)) return;
            Playback.Music(name);
        }

        public static float Tension
        {
            set
            {
                if (Application.isPlaying && (playback != null || value > 0f))
                    Playback.Tension = value;
            }
        }
    }
}
