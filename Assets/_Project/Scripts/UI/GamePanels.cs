using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CampusLockdown
{
    /// <summary>The close-up, keypad and USB panels. While one is open the player stands still.</summary>
    public class GamePanels : MonoBehaviour
    {
        static readonly Vector2 Top = new(0.5f, 1f), Middle = new(0.5f, 0.5f), Bottom = new(0.5f, 0f);

        RectTransform canvas, panel;
        Text display;
        Keypad keypad;
        UsbCabinet cabinet;
        string entry = "";
        readonly List<ItemDefinition> chosen = new();

        public bool IsOpen => panel != null;

        void Awake() => canvas = UiKit.Canvas("PanelCanvas", transform, 10);

        public void Inspect(string title, string text)
        {
            var box = Open(title, 620f);
            UiKit.Label(box, text, 34, Middle, new Vector2(0, 10), new Vector2(720, 380));
        }

        public void Keypad(Keypad target)
        {
            var box = Open("KEYPAD", 800f);
            keypad = target;
            entry = "";
            display = UiKit.Label(box, "", 56, Top, new Vector2(0, -110), new Vector2(700, 80));
            for (int digit = 0; digit <= 9; digit++)
            {
                int d = digit;
                // 1-9 in rows of three, 0 underneath
                var at = d == 0 ? new Vector2(0, -540) : new Vector2(((d - 1) % 3 - 1) * 130, -210 - (d - 1) / 3 * 110);
                UiKit.Button(box, d.ToString(), Top, at, new Vector2(110, 95), () => Press(d));
            }
            ShowEntry();
        }

        public void Usb(UsbCabinet target)
        {
            var box = Open("PLUG IN THE DRIVES", 560f);
            cabinet = target;
            chosen.Clear();
            display = UiKit.Label(box, "Choose them in order.", 34, Top, new Vector2(0, -130), new Vector2(760, 90));
            // listed by name, so the buttons never give the answer away
            var drives = target.order.OrderBy(drive => drive.name).ToArray();
            for (int i = 0; i < drives.Length; i++)
            {
                var drive = drives[i];
                var button = UiKit.Button(box, drive.title, Middle,
                    new Vector2((i - (drives.Length - 1) / 2f) * 250, -20), new Vector2(230, 120), () => Plug(drive));
                button.GetComponentInChildren<Text>().color = drive.colour;
            }
        }

        public void Close()
        {
            if (panel == null) return;
            panel.gameObject.SetActive(false);   // Destroy waits for the end of the frame
            Destroy(panel.gameObject);
            panel = null;
            keypad = null;
            cabinet = null;
            PlayerController.Locked = false;
            Hud.Capture(true);
        }

        RectTransform Open(string title, float height)
        {
            Close();
            panel = UiKit.Box(canvas, new Vector2(820, height));
            UiKit.Label(panel, title.ToUpperInvariant(), 40, Top, new Vector2(0, -30), new Vector2(760, 60));
            var close = UiKit.Button(panel, "Close", Bottom, new Vector2(0, 30), new Vector2(260, 70), Close);
            PlayerController.Locked = true;
            Hud.Capture(false);
            UiKit.Select(close);
            return panel;
        }

        void Press(int digit)
        {
            entry += digit;
            if (entry.Length < keypad.code.Length)
            {
                ShowEntry();
                return;
            }
            if (keypad.Enter(entry))
            {
                Close();
                Hud.Instance.Say("Click. Unlocked.");
                return;
            }
            entry = "";
            display.text = $"WRONG   -{Game.Instance.Settings.wrongAnswerPenalty:0} s";
        }

        void ShowEntry() => display.text = string.Join("  ", entry.PadRight(keypad.code.Length, '_').ToCharArray());

        void Plug(ItemDefinition drive)
        {
            if (chosen.Contains(drive)) return;
            chosen.Add(drive);
            display.text = string.Join("  >  ", chosen.Select(c => c.title));
            if (chosen.Count < cabinet.order.Length) return;
            if (cabinet.Enter(chosen))
            {
                Close();
                Hud.Instance.Say("The cabinet clicks open.");
                return;
            }
            chosen.Clear();
            display.text = $"WRONG ORDER   -{Game.Instance.Settings.wrongAnswerPenalty:0} s";
        }

        /// <summary>The number keys work on the keypad too.</summary>
        public void ReadKeys(Keyboard keys)
        {
            if (keypad == null || keys == null) return;
            for (int d = 0; d <= 9 && keypad != null; d++)
                if (keys[d == 0 ? Key.Digit0 : Key.Digit1 + d - 1].wasPressedThisFrame ||
                    keys[Key.Numpad0 + d].wasPressedThisFrame)
                    Press(d);
        }
    }
}
