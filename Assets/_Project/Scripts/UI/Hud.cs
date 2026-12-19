using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CampusLockdown
{
    /// <summary>Prompt, inner-voice lines and inventory bar; owns the cursor and the inventory keys during play.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // reset in Awake
    public class Hud : MonoBehaviour
    {
        static readonly Color SlotColour = new(0.04f, 0.05f, 0.09f, 0.75f), HeldColour = new(0.78f, 0.4f, 0.11f, 0.95f);

        public static Hud Instance { get; private set; }

        public PlayerController player;

        public GamePanels Panels { get; private set; }
        public string PromptText => prompt.text;
        public string MessageText => message.text;

        readonly Image[] slots = new Image[RunState.Slots];
        readonly Text[] slotTexts = new Text[RunState.Slots];
        Text prompt, message;
        float messageUntil;

        void Awake()
        {
            Instance = this;
            PlayerController.Locked = false;
            if (!Game.Instance.Running) Game.Instance.NewRun();   // also when a level is played directly
            Game.Instance.Finished += ShowResult;

            if (EventSystem.current == null) UiKit.EventSystem(transform);
            var canvas = UiKit.Canvas("HudCanvas", transform);
            var bottom = new Vector2(0.5f, 0f);
            for (int i = 0; i < slots.Length; i++)
            {
                var box = UiKit.Box(canvas, new Vector2(170, 90));
                UiKit.Place(box, bottom, new Vector2((i - (slots.Length - 1) / 2f) * 180, 20), box.sizeDelta);
                slots[i] = box.GetComponent<Image>();
                slots[i].raycastTarget = false;
                slotTexts[i] = UiKit.Label(box, "", 24, new Vector2(0.5f, 0.5f), Vector2.zero, box.sizeDelta);
            }
            prompt = UiKit.Label(canvas, "", 34, bottom, new Vector2(0, 160), new Vector2(1200, 60));
            message = UiKit.Label(canvas, "", 32, bottom, new Vector2(0, 240), new Vector2(1300, 120));
            Panels = gameObject.AddComponent<GamePanels>();
            Capture(true);
        }

        void OnDestroy()
        {
            if (Game.Instance) Game.Instance.Finished -= ShowResult;
        }

        // shortcut: a line of text until the victory and game-over screens (C3).
        void ShowResult(bool won) => Say(won ? "Out. With the laptop. Never again without a backup." : "Time's up.", 8f);

        public void Say(string line, float seconds = 4f)
        {
            message.text = line;
            messageUntil = Time.unscaledTime + seconds;
        }

        public static void Capture(bool on)
        {
            Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !on;
        }

        void Update()
        {
            prompt.text = !PlayerController.Locked && player != null && player.Target != null
                ? $"[E]  {player.Target.Prompt}" : "";
            if (Time.unscaledTime > messageUntil) message.text = "";

            var keys = Keyboard.current;
            var mouse = Mouse.current;
            bool escape = keys != null && keys.escapeKey.wasPressedThisFrame;
            bool rightClick = mouse != null && mouse.rightButton.wasPressedThisFrame;

            // One key press is handled once: by the open panel, or else by the game.
            if (Panels.IsOpen)
            {
                if (escape || rightClick) Panels.Close();
                else Panels.ReadKeys(keys);
            }
            else
            {
                // Esc frees the mouse, a click takes it back.
                if (escape) Capture(false);
                else if (mouse != null && mouse.leftButton.wasPressedThisFrame && !PlayerController.Locked) Capture(true);
                if (!PlayerController.Locked) Inventory(keys, mouse, rightClick);
            }
            DrawSlots();
        }

        void Inventory(Keyboard keys, Mouse mouse, bool rightClick)
        {
            var run = Game.Instance.State;
            if (keys != null)
            {
                for (int i = 0; i < slots.Length; i++)
                    if (keys[Key.Digit1 + i].wasPressedThisFrame) run.Select(i);
                var held = ItemDefinition.Find(run.Selected);
                if (keys.fKey.wasPressedThisFrame && held != null) Panels.Inspect(held.title, held.description);
            }
            if (mouse == null) return;
            float wheel = mouse.scroll.ReadValue().y;
            if (wheel != 0f) run.Cycle(wheel < 0f ? 1 : -1);
            if (rightClick) run.Select(-1);
        }

        void DrawSlots()
        {
            var run = Game.Instance.State;
            for (int i = 0; i < slots.Length; i++)
            {
                var item = i < run.Items.Count ? ItemDefinition.Find(run.Items[i]) : null;
                slotTexts[i].text = item == null ? (i + 1).ToString() : $"{i + 1}\n{item.title}";
                slotTexts[i].color = item == null ? new Color(1, 1, 1, 0.45f) : item.colour;
                slots[i].color = item != null && item.name == run.Selected ? HeldColour : SlotColour;
            }
        }
    }
}
