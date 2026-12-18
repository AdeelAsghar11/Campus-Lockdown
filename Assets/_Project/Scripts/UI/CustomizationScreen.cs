using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CampusLockdown
{
    /// <summary>One row per category, a live 3D preview, and saving.</summary>
    public class CustomizationScreen : MonoBehaviour
    {
        static readonly string[] Titles =
        {
            "Outfit", "Outfit colour", "Waistcoat", "Waistcoat colour", "Hair", "Hair colour", "Beard",
            "Eyewear", "Headwear", "Watch"
        };

        // Camera positions, looking along +Z at the character standing on the origin.
        public static readonly Vector3 FullBody = new(-0.85f, 0.95f, -3.5f);
        static readonly Vector3 HeadClose = new(-0.2f, 1.66f, -1f),
            WristClose = new(0.08f, 0.93f, -1.15f);

        CharacterRig rig;
        Transform view;
        CosmeticDefinition[] look;
        CosmeticDefinition[][] options;
        Text[] values;
        Text status;
        Button first;
        Vector3 framing = FullBody;
        bool open;

        public void Build(RectTransform panel, CharacterRig preview, Transform camera, Action back)
        {
            rig = preview;
            view = camera;
            options = CharacterCustomizationManager.Categories.Select(CharacterCustomizationManager.Options).ToArray();
            values = new Text[options.Length];

            var top = new Vector2(0.5f, 1f);
            var bottom = new Vector2(0.5f, 0f);
            UiKit.Label(panel, "CUSTOMIZE", 48, top, new Vector2(0, -60), new Vector2(800, 70));
            for (int i = 0; i < options.Length; i++)
            {
                int category = i;
                values[i] = UiKit.Stepper(panel, Titles[i], 150 + i * 66, step => Step(category, step));
            }
            status = UiKit.Label(panel, "", 26, bottom, new Vector2(0, 215), new Vector2(800, 40));
            UiKit.Button(panel, "Apply and Save", bottom, new Vector2(0, 130), new Vector2(520, 72), Save);
            UiKit.Button(panel, "Reset to Default", bottom, new Vector2(-200, 40), new Vector2(360, 66), ResetToDefault);
            UiKit.Button(panel, "Back to Menu", bottom, new Vector2(200, 40), new Vector2(360, 66), back);
            first = panel.Find("Button:Next Outfit").GetComponent<Button>();

            // Turn buttons sit beside the panel, under the preview.
            UiKit.Button(panel, "Turn left", bottom, new Vector2(690, 40), new Vector2(220, 60), () => Turn(30f));
            UiKit.Button(panel, "Turn right", bottom, new Vector2(930, 40), new Vector2(220, 60), () => Turn(-30f));
        }

        public void Open()
        {
            open = true;
            look = CharacterCustomizationManager.Load();
            status.text = "Drag the character to turn it.";
            Refresh();
            UiKit.Select(first);
        }

        /// <summary>Drops unsaved changes and puts the preview back.</summary>
        public void Close()
        {
            open = false;
            framing = FullBody;
            rig.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            CharacterCustomizationManager.Apply(rig, CharacterCustomizationManager.Load());
        }

        void Step(int category, int step)
        {
            var list = options[category];
            look[category] = list[(Array.IndexOf(list, look[category]) + step + list.Length) % list.Length];
            var changed = (CosmeticCategory)category;
            framing = changed is CosmeticCategory.Hair or CosmeticCategory.HairColour or CosmeticCategory.Beard
                    or CosmeticCategory.Eyewear or CosmeticCategory.Headwear ? HeadClose
                : changed == CosmeticCategory.Watch ? WristClose : FullBody;
            status.text = look.SequenceEqual(CharacterCustomizationManager.Load()) ? "" : "Not saved yet.";
            Refresh();
        }

        void Save()
        {
            CharacterCustomizationManager.Save(look);
            status.text = "Saved. Majid will wear this in every level.";
        }

        void ResetToDefault()
        {
            look = CharacterCustomizationManager.Defaults();
            framing = FullBody;
            status.text = "Default look. Press Apply and Save to keep it.";
            Refresh();
        }

        void Refresh()
        {
            CharacterCustomizationManager.Apply(rig, look);
            for (int i = 0; i < values.Length; i++) values[i].text = look[i].title;
        }

        void Turn(float degrees) => rig.transform.Rotate(0f, degrees, 0f);

        void Update()
        {
            if (view == null) return;
            view.position = Vector3.Lerp(view.position, framing, 1f - Mathf.Exp(-8f * Time.deltaTime));

            var mouse = Mouse.current;
            if (open && mouse != null && mouse.leftButton.isPressed && !EventSystem.current.IsPointerOverGameObject())
                Turn(-mouse.delta.ReadValue().x * 0.4f);
        }
    }
}
