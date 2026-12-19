using UnityEngine;

namespace CampusLockdown
{
    /// <summary>Connects a level's guard to the game: the alert meter, and being caught.</summary>
    public class GuardWatch : MonoBehaviour
    {
        public GuardAI guard;

        void OnEnable() => guard.Caught += Catch;
        void OnDisable() => guard.Caught -= Catch;
        void Update() => Hud.Instance.Alert = guard.Alert;

        void Catch() => Game.Instance.Caught();
    }
}
