using UnityEngine;

namespace CampusLockdown
{
    /// <summary>Dresses a character other than the player.</summary>
    public class Wardrobe : MonoBehaviour
    {
        public CosmeticDefinition[] look;   // one per category

        void Start() => CharacterCustomizationManager.Apply(GetComponentInChildren<CharacterRig>(), look);
    }
}
