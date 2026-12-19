using System;
using UnityEngine;
using UnityEngine.SceneManagement;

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

        /// <summary>A line for the next level's HUD to show.</summary>
        public string Notice { get; set; }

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
            State = new RunState(Settings.timeLimit, Settings.chances, Settings.hints);
        }

        public void NewRun()
        {
            State = new RunState(Settings.timeLimit, Settings.chances, Settings.hints,
                UnityEngine.Random.Range(1, int.MaxValue));
            Notice = null;
            Running = true;
        }

        public void Stop() => Running = false;

        public void Penalize()
        {
            State.Spend(Settings.wrongAnswerPenalty);
            Sfx.Play("wrong");
        }

        /// <summary>Costs a chance: the level restarts from its checkpoint, or the run is over.</summary>
        public void Caught()
        {
            if (!Running || Notice != null) return;   // a notice: already on the way back
            if (!State.LoseChance())
            {
                Finish(false);
                return;
            }
            Sfx.Play("caught");
            Notice = State.Chances == 1 ? "Caught! One chance left." : $"Caught! {State.Chances} chances left.";
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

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
