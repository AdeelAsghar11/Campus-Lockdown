using System;
using UnityEngine;

namespace CampusLockdown
{
    /// <summary>Owns the current run and its clock. Created before the first scene and kept between scenes.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // a destroyed instance compares equal to null
    public class Game : MonoBehaviour
    {
        public static Game Instance { get; private set; }

        public GameSettings Settings { get; private set; }
        public RunState State { get; private set; }
        public bool Running { get; private set; }

        /// <summary>The run ended; true when the player escaped.</summary>
        public event Action<bool> Finished;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Create()
        {
            if (Instance != null) return;
            var go = new GameObject("Game");
            DontDestroyOnLoad(go);
            go.AddComponent<Game>();
        }

        void Awake()
        {
            Instance = this;
            var saved = Resources.Load<GameSettings>("GameSettings");
            Settings = saved != null ? saved : ScriptableObject.CreateInstance<GameSettings>();
            State = new RunState(Settings.timeLimit);
        }

        public void NewRun()
        {
            State = new RunState(Settings.timeLimit);
            Running = true;
        }

        public void Stop() => Running = false;

        public void Penalize() => State.Spend(Settings.wrongAnswerPenalty);

        public void Finish(bool won)
        {
            if (!Running) return;
            Running = false;
            Finished?.Invoke(won);
        }

        void Update()
        {
            if (!Running) return;
            State.Spend(Time.deltaTime);
            if (State.TimeUp) Finish(false);
        }
    }
}
