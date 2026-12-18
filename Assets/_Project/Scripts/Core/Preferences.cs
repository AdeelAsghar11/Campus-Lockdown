using UnityEngine;

namespace CampusLockdown
{
    /// <summary>Player settings kept in PlayerPrefs.</summary>
    public static class Preferences
    {
        [RuntimeInitializeOnLoadMethod]
        static void ApplyVolume() => AudioListener.volume = Volume;

        public static float Volume
        {
            get => PlayerPrefs.GetFloat("volume", 0.8f);
            set { PlayerPrefs.SetFloat("volume", value); AudioListener.volume = value; }
        }

        public static float Sensitivity
        {
            get => PlayerPrefs.GetFloat("sensitivity", 1f);
            set => PlayerPrefs.SetFloat("sensitivity", value);
        }

        public static bool InvertY
        {
            get => PlayerPrefs.GetInt("invertY", 0) == 1;
            set => PlayerPrefs.SetInt("invertY", value ? 1 : 0);
        }
    }
}
