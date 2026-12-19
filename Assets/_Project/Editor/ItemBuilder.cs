using UnityEditor;
using UnityEngine;

namespace CampusLockdown.EditorTools
{
    /// <summary>The story's items, and the settings asset the first time.</summary>
    public static class ItemBuilder
    {
        public static void Build()
        {
            void Item(string id, string title, string description, string colour = "FFFFFF")
            {
                var item = ScriptableObject.CreateInstance<ItemDefinition>();
                item.title = title;
                item.description = description;
                item.colour = AssetStore.Hex(colour);
                AssetStore.Save(item, "Resources/Items", id + ".asset");
            }
            Item("TornNote", "Torn note", "\"Your laptop is safe where code opens the way.\"");
            Item("ClassroomKey", "Room key", "A small key. The tag says CLASSROOM.");
            Item("IdCard", "ID card", "A staff ID card. The keypad by the faculty door reads these.");
            Item("OfficeKey", "Office key", "A small key with a paper tag: FACULTY OFFICE.");
            Item("LibraryKey", "Library key", "Ismail left it with his note. LIBRARY, says the tag.");
            Item("Book", "Blue book", "The book she was reading, that afternoon.", "8FB8FF");
            Item("LabKey", "Lab key", "The key to the computer lab.");
            Item("UsbRed", "Red drive", "A red USB drive.", "FF6B6B");
            Item("UsbGreen", "Green drive", "A green USB drive.", "6BE08A");
            Item("UsbBlue", "Blue drive", "A blue USB drive.", "6BB4FF");
            Item("Laptop", "Laptop", "My laptop. The project is still on it.");
            Item("Phone", "Phone", "Ismail: \"I'm waiting outside the main gate. Be quick!\"", "9FD8FF");
            Item("GateKey", "Gate key", "A heavy key with a brass tag: MAIN GATE.");

            // Created once: tuned values survive a rebuild.
            AssetStore.Folder("Resources");
            string path = AssetStore.Root + "/Resources/GameSettings.asset";
            if (AssetDatabase.LoadAssetAtPath<GameSettings>(path) == null)
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<GameSettings>(), path);
        }
    }
}
