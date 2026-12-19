using UnityEngine;

namespace CampusLockdown
{
    /// <summary>Something that can be carried. Assets live in Resources/Items; the asset name is its id.</summary>
    [CreateAssetMenu(menuName = "Campus Lockdown/Item")]
    public class ItemDefinition : ScriptableObject
    {
        public string title;
        [TextArea] public string description;
        public Color colour = Color.white;

        public static ItemDefinition Find(string id) =>
            string.IsNullOrEmpty(id) ? null : Resources.Load<ItemDefinition>("Items/" + id);
    }
}
