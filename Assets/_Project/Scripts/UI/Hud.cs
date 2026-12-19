using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CampusLockdown
{
    /// <summary>Everything drawn over play; owns the cursor, pause, hints and the inventory keys.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // reset in Awake
    public class Hud : MonoBehaviour
    {
        static readonly Color SlotColour = new(0.04f, 0.05f, 0.09f, 0.75f), HeldColour = new(0.78f, 0.4f, 0.11f, 0.95f);
        static readonly Color Warning = new(1f, 0.42f, 0.36f);

        public static Hud Instance { get; private set; }

        public PlayerController player;

        /// <summary>0..1, how close the guard is to catching the player. The meter shows while it is above 0.</summary>
        public float Alert { get; set; }

        public GamePanels Panels { get; private set; }
        public string PromptText => prompt.text;
        public string MessageText => message.text;
        public string ClockText => clock.text;
        public string ObjectiveText => objective.text;

        readonly Image[] slots = new Image[RunState.Slots];
        readonly Text[] slotTexts = new Text[RunState.Slots];
        Text prompt, message, clock, objective, counters;
        RectTransform meter, meterFill;
        LevelInfo level;
        float messageUntil;

        void Awake()
        {
            Instance = this;
            PlayerController.Locked = false;
            var game = Game.Instance;
            if (!game.Running) game.NewRun();   // also when a level is played directly
            game.Finished += ShowResult;

            if (EventSystem.current == null) UiKit.EventSystem(transform);
            var canvas = UiKit.Canvas("HudCanvas", transform);
            Vector2 bottom = new(0.5f, 0f), top = new(0.5f, 1f), topLeft = new(0f, 1f), topRight = new(1f, 1f);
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
            objective = UiKit.Label(canvas, "", 28, topLeft, new Vector2(30, -24), new Vector2(650, 140), TextAnchor.UpperLeft);
            clock = UiKit.Label(canvas, "", 56, top, new Vector2(0, -16), new Vector2(260, 70));
            counters = UiKit.Label(canvas, "", 28, topRight, new Vector2(-30, -24), new Vector2(400, 130), TextAnchor.UpperRight);

            meter = UiKit.Box(canvas, new Vector2(320, 18));
            UiKit.Place(meter, top, new Vector2(0, -96), meter.sizeDelta);
            var fill = new GameObject("AlertFill", typeof(Image)).GetComponent<Image>();
            fill.color = Warning;
            meterFill = fill.rectTransform;
            meterFill.SetParent(meter, false);
            meterFill.anchorMin = meterFill.offsetMin = meterFill.offsetMax = Vector2.zero;

            Panels = gameObject.AddComponent<GamePanels>();
            Capture(true);
        }

        void Start()
        {
            level = FindAnyObjectByType<LevelInfo>();
            Sfx.Music("ambient");
            Sfx.Tension = 0f;
            if (Game.Instance.Notice != null)
            {
                Say(Game.Instance.Notice);
                Game.Instance.Notice = null;
            }
            else if (level != null && !string.IsNullOrEmpty(level.intro)) Say(level.intro, 7f);
        }

        void OnDestroy()
        {
            Time.timeScale = 1f;   // never leave the next scene paused
            if (Game.Instance) Game.Instance.Finished -= ShowResult;
        }

        void ShowResult(bool won)
        {
            var run = Game.Instance.State;
            Sfx.Music(won ? "ending" : "none");
            Sfx.Play(won ? "victory" : "gameover");
            string ending = level != null && !string.IsNullOrEmpty(level.ending) ? level.ending : "Time to make a backup.";
            Panels.Result(won,
                won ? $"Out, with the laptop, and {Clock(run.TimeLeft)} to spare.\n{ending}\n" +
                      $"Memory photos: {run.Count(Keepsake.Prefix)} of {Keepsake.Total}"
                : run.TimeUp ? "Time's up. The guard's final round has begun."
                : "Caught for the third time. The night is over.");
        }

        static string Clock(float seconds)
        {
            int whole = Mathf.CeilToInt(seconds);
            return $"{whole / 60}:{whole % 60:00}";
        }

        public void Say(string line, float seconds = 4f)
        {
            message.text = line;
            messageUntil = Time.unscaledTime + seconds;
        }

        public static void Capture(bool on)
        {
            on &= !Autotest.Running;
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
                if ((escape || rightClick) && !Panels.Final) Panels.Close();
                else Panels.ReadKeys(keys);
            }
            else if (escape) Panels.Pause();
            else
            {
                // a click takes the mouse back after alt-tabbing
                if (mouse != null && mouse.leftButton.wasPressedThisFrame && !PlayerController.Locked) Capture(true);
                if (!PlayerController.Locked) Play(keys, mouse, rightClick);
            }
            Draw();
        }

        void Play(Keyboard keys, Mouse mouse, bool rightClick)
        {
            var run = Game.Instance.State;
            if (keys != null)
            {
                for (int i = 0; i < slots.Length; i++)
                    if (keys[Key.Digit1 + i].wasPressedThisFrame) run.Select(i);
                var held = ItemDefinition.Find(run.Selected);
                if (keys.fKey.wasPressedThisFrame && held != null) Panels.Inspect(held.title, held.description);
                if (keys.hKey.wasPressedThisFrame) Hint();
                if (keys.jKey.wasPressedThisFrame) Panels.Notebook();
            }
            if (mouse == null) return;
            float wheel = mouse.scroll.ReadValue().y;
            if (wheel != 0f) run.Cycle(wheel < 0f ? 1 : -1);
            if (rightClick) run.Select(-1);
        }

        void Hint()
        {
            var step = level != null ? level.Current : null;
            if (step == null) return;
            if (Game.Instance.State.BuyHint(step.hint, Game.Instance.Settings.hintCost)) Say(step.hint, 8f);
            else Say("No hints left.");
        }

        void Draw()
        {
            var run = Game.Instance.State;
            message.enabled = !Panels.IsOpen;   // it would show through the panel
            clock.text = Clock(run.TimeLeft);
            clock.color = run.TimeLeft <= 60f ? Warning : Color.white;
            counters.text = $"Chances  {run.Chances}\nHints  {run.Hints}   [H]\nNotebook   [J]";
            var step = level != null ? level.Current : null;
            objective.text = level == null ? "" : $"{level.title}\n{step?.objective}";

            Sfx.Tension = Time.timeScale > 0f ? Alert : 0f;   // no heartbeat while paused
            meter.gameObject.SetActive(Alert > 0f);
            meterFill.anchorMax = new Vector2(Mathf.Clamp01(Alert), 1f);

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
