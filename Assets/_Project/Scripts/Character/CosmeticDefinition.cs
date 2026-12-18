using System;
using UnityEngine;

namespace CampusLockdown
{
    // New entries go at the end: the order is the order of the customization screen.
    public enum CosmeticCategory
    {
        Outfit, OutfitColour, Waistcoat, WaistcoatColour, Hair, HairColour, Beard, Eyewear, Headwear, Watch
    }

    /// <summary>One selectable option. Assets live in Resources/Cosmetics, so adding one needs no code.</summary>
    [CreateAssetMenu(menuName = "Campus Lockdown/Cosmetic")]
    public class CosmeticDefinition : ScriptableObject
    {
        [Serializable]
        public struct Part
        {
            public string slot;
            public Mesh mesh;              // null empties the slot
            public Material[] materials;
        }

        public CosmeticCategory category;
        public string title;
        public int order;                  // the lowest in a category is the default

        [Header("Garments")]
        public Part[] parts;

        [Header("Accessories")]
        public string attachPoint;         // Head, Face or Wrist
        public GameObject accessory;       // null takes the accessory off

        [Header("Colours")]
        public Material tinted;            // every use of this material gets the colour
        public Color colour;
    }
}
