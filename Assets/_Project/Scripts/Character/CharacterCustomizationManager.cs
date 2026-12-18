using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CampusLockdown
{
    /// <summary>The cosmetic catalog, the saved choice, and putting a choice on a character.</summary>
    public static class CharacterCustomizationManager
    {
        public const string Key = "appearance";

        [Serializable]
        class Saved { public string[] items; }

        public static IEnumerable<CosmeticCategory> Categories =>
            (CosmeticCategory[])Enum.GetValues(typeof(CosmeticCategory));

        public static CosmeticDefinition[] Options(CosmeticCategory category) =>
            Resources.LoadAll<CosmeticDefinition>("Cosmetics")
                .Where(c => c.category == category).OrderBy(c => c.order).ToArray();

        /// <summary>A look is one option per category, in category order.</summary>
        public static CosmeticDefinition[] Defaults() => Categories.Select(c => Options(c)[0]).ToArray();

        public static CosmeticDefinition[] Load()
        {
            string[] saved = null;
            try { saved = JsonUtility.FromJson<Saved>(PlayerPrefs.GetString(Key, "{}")).items; }
            catch (ArgumentException) { Debug.LogWarning("Saved appearance is unreadable; using the default."); }

            // By name, so that added or removed options never break an old save.
            return Categories.Select(c =>
            {
                var options = Options(c);
                return options.FirstOrDefault(o => saved != null && saved.Contains(o.name)) ?? options[0];
            }).ToArray();
        }

        public static void Save(IEnumerable<CosmeticDefinition> look)
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(new Saved { items = look.Select(i => i.name).ToArray() }));
            PlayerPrefs.Save();
        }

        public static void Apply(CharacterRig rig, IReadOnlyList<CosmeticDefinition> look)
        {
            foreach (var item in look)
            {
                foreach (var part in item.parts)
                {
                    var slot = rig.Slot(part.slot);
                    slot.sharedMesh = part.mesh;
                    slot.sharedMaterials = part.materials;
                }
                if (!string.IsNullOrEmpty(item.attachPoint)) Wear(rig.AttachPoint(item.attachPoint), item.accessory);
            }
            Tint(rig, look);
        }

        static void Wear(Transform point, GameObject accessory)
        {
            for (int i = point.childCount - 1; i >= 0; i--)
            {
                var old = point.GetChild(i).gameObject;
                old.transform.SetParent(null);   // Destroy waits for the end of the frame
                if (Application.isPlaying) UnityEngine.Object.Destroy(old);
                else UnityEngine.Object.DestroyImmediate(old);
            }
            if (accessory != null) UnityEngine.Object.Instantiate(accessory, point, false);
        }

        static void Tint(CharacterRig rig, IReadOnlyList<CosmeticDefinition> look)
        {
            var block = new MaterialPropertyBlock();
            foreach (var renderer in rig.GetComponentsInChildren<Renderer>(true))
            {
                var materials = renderer.sharedMaterials;
                for (int i = 0; i < materials.Length; i++)
                {
                    var colour = look.FirstOrDefault(item => item.tinted != null && item.tinted == materials[i]);
                    if (colour != null) block.SetColor("_BaseColor", colour.colour);
                    renderer.SetPropertyBlock(colour != null ? block : null, i);
                }
            }
        }
    }
}
