using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CampusLockdown
{
    /// <summary>The close-up, keypad, USB, pause and end panels. While one is open the player stands still.</summary>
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

        /// <summary>The run is over: the panel only offers a way out.</summary>
        public bool Final { get; private set; }

        void Awake() => canvas = UiKit.Canvas("PanelCanvas", transform, 10);

        /// <summary>Stops the clock and everything that moves with it until closed.</summary>
        public void Pause()
        {
            var box = Open("Paused", 420f, null);
            UiKit.Select(UiKit.Button(box, "Resume", Middle, new Vector2(0, 70), new Vector2(360, 72), Close));
            WaysOut(box, -20f);
            Time.timeScale = 0f;
        }

        public void Result(bool won, string line)
        {
            var box = Open(won ? "You escaped" : "Game over", 600f, null);
            Final = true;
            UiKit.Label(box, line, 32, Middle, new Vector2(0, 80), new Vector2(760, 220));
            UiKit.Select(WaysOut(box, -100f));
        }

        Button WaysOut(RectTransform box, float y)
        {
            var restart = UiKit.Button(box, "Restart", Middle, new Vector2(0, y), new Vector2(360, 72),
                () => Leave(MainMenu.PlayScene));
            UiKit.Button(box, "Main Menu", Middle, new Vector2(0, y - 90), new Vector2(360, 72), () => Leave("MainMenu"));
            return restart;
        }

        static void Leave(string scene)
        {
            Game.Instance.Stop();   // the next level starts a new run
            SceneManager.LoadScene(scene);
        }

        public void Inspect(string title, string text)
        {
            var box = Open(title, 620f);
            UiKit.Label(box, text, 34, Middle, new Vector2(0, 10), new Vector2(720, 380));
        }

        public void Notebook()
        {
            var box = Open("Notebook", 820f);
            var notes = Game.Instance.State.Notes;
            UiKit.Label(box, notes.Count == 0 ? "Nothing written down yet." : "- " + string.Join("\n- ", notes), 28,
                Middle, new Vector2(0, 0), new Vector2(740, 620));
        }

        public void Keypad(Keypad target)
        {
            var box = Open(target.title, 800f);
            keypad = target;
            entry = "";
            display = UiKit.Label(box, "", 56, Top, new Vector2(0, -110), new Vector2(700, 80));
            for (int digit = 0; digit <= 9; digit++)
            {
                int d = digit;
                // 1-9 in rows of three, 0 underneath
                var at = d == 0 ? new Vector2(0, -540) : new Vector2(((d - 1) % 3 - 1) * 130, -210 - (d - 1) / 3 * 110);
                UiKit.Button(box, d.ToString(), Top, at, new Vector2(110, 95), () => Press(d), sound: "");   // Press beeps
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
            Final = false;
            Time.timeScale = 1f;
            PlayerController.Locked = false;
            Hud.Capture(true);
        }

        RectTransform Open(string title, float height, string closeText = "Close")
        {
            Close();
            panel = UiKit.Box(canvas, new Vector2(820, height));
            UiKit.Label(panel, title.ToUpperInvariant(), 40, Top, new Vector2(0, -30), new Vector2(760, 60));
            PlayerController.Locked = true;
            Hud.Capture(false);
            if (closeText != null)
                UiKit.Select(UiKit.Button(panel, closeText, Bottom, new Vector2(0, 30), new Vector2(260, 70), Close));
            return panel;
        }

        void Press(int digit)
        {
            Sfx.Play("beep");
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
