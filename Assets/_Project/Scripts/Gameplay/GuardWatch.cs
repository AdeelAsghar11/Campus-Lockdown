using UnityEngine;

namespace CampusLockdown
{
    /// <summary>Connects a level's guard to the game: the alert meter, and being caught.</summary>
    public class GuardWatch : MonoBehaviour
    {
        public GuardAI guard;
        public SecurityCamera securityCamera;   // only where there is one

        void OnEnable()
        {
            guard.Caught += Catch;
            if (securityCamera != null) securityCamera.Spotted += Warn;
        }

        void OnDisable()
        {
            guard.Caught -= Catch;
            if (securityCamera != null) securityCamera.Spotted -= Warn;
        }

        void Warn() => Hud.Instance.Say("The camera saw me. He is coming to look.");
        void Update() => Hud.Instance.Alert = guard.Alert;

        void Catch() => Game.Instance.Caught();
    }
}
