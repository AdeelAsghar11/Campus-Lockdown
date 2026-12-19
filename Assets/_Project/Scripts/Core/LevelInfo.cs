using System;
using UnityEngine;

namespace CampusLockdown
{
    /// <summary>One per level: its name, what to do next and the hints. Entering the level is the checkpoint.</summary>
    public class LevelInfo : MonoBehaviour
    {
        [Serializable]
        public class Step
        {
            public string flag;        // set by the thing that completes the step; empty for the last one
            public string objective;
            public string hint;
        }

        public string title;
        public string intro;    // Majid's line on arriving
        public string ending;   // added to the victory screen; set on the last level
        public Step[] steps = Array.Empty<Step>();

        /// <summary>The first step not done yet, or null.</summary>
        public Step Current => Array.Find(steps, s => !Game.Instance.State.Flag(s.flag));

        void Start() => Game.Instance.State.Checkpoint();
    }
}
