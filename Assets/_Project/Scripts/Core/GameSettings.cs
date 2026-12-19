using UnityEngine;

namespace CampusLockdown
{
    /// <summary>Tunable numbers. Edit Resources/GameSettings.asset; a rebuild keeps your values.</summary>
    [CreateAssetMenu(menuName = "Campus Lockdown/Game Settings")]
    public class GameSettings : ScriptableObject
    {
        public float timeLimit = 900f;
        public float wrongAnswerPenalty = 5f;
        public int chances = 3;
        public int hints = 3;
        public float hintCost = 20f;
    }
}
