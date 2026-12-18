using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace CampusLockdown
{
    /// <summary>On-screen interaction prompt and Majid's inner-voice lines; owns the cursor during play.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // reset in Awake
    public class Hud : MonoBehaviour
    {
        public static Hud Instance { get; private set; }

        public PlayerController player;

        public string PromptText => prompt.text;
        public string MessageText => message.text;

        Text prompt, message;
        float messageUntil;

        void Awake()
        {
            Instance = this;
            PlayerController.Locked = false;
            var canvas = UiKit.Canvas("HudCanvas", transform);
            prompt = UiKit.Label(canvas, "", 34, new Vector2(0.5f, 0f), new Vector2(0, 160), new Vector2(1200, 60));
            message = UiKit.Label(canvas, "", 32, new Vector2(0.5f, 0f), new Vector2(0, 240), new Vector2(1300, 120));
            Capture(true);
        }

        public void Say(string line, float seconds = 4f)
        {
            message.text = line;
            messageUntil = Time.unscaledTime + seconds;
        }

        static void Capture(bool on)
        {
            Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !on;
        }

        void Update()
        {
            prompt.text = player != null && player.Target != null ? $"[E]  {player.Target.Prompt}" : "";
            if (Time.unscaledTime > messageUntil) message.text = "";

            // Esc frees the mouse, a click takes it back.
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Capture(false);
            else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && !PlayerController.Locked) Capture(true);
        }
    }
}
