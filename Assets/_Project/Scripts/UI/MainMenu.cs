using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CampusLockdown
{
    /// <summary>Main menu, How to Play and Settings. The customization screen is its own component.</summary>
    public class MainMenu : MonoBehaviour
    {
        public const string PlayScene = "Level1_Classroom";   // where a new run starts

        public CharacterRig character;
        public Camera view;

        RectTransform main, howToPlay, settings, customize;
        CustomizationScreen customization;
        Button playButton, howToBack, settingsBack;
        Text volume, sensitivity, invert, fullScreen;

        void Start()
        {
            Game.Instance.Stop();   // the next level starts a new run
            Sfx.Music("none");
            Themes.Play(gameObject, Themes.Menu, 0.45f);   // stops when the menu scene goes
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            UiKit.EventSystem(transform);
            var canvas = UiKit.Canvas("MenuCanvas", transform);

            main = UiKit.Panel(canvas, "Main");
            howToPlay = UiKit.Panel(canvas, "HowToPlay");
            settings = UiKit.Panel(canvas, "Settings");
            customize = UiKit.Panel(canvas, "Customize");

            BuildMain();
            BuildHowToPlay();
            BuildSettings();
            customization = gameObject.AddComponent<CustomizationScreen>();
            customization.Build(customize, character, view.transform, () => Show(main));
            Show(main);
        }

        void BuildMain()
        {
            var top = new Vector2(0.5f, 1f);
            UiKit.Label(main, "CAMPUS LOCKDOWN", 68, top, new Vector2(0, -120), new Vector2(840, 100));
            UiKit.Label(main, "A night at COMSATS Wah", 30, top, new Vector2(0, -210), new Vector2(800, 50));

            Button Entry(string text, float fromTop, System.Action click) =>
                UiKit.Button(main, text, top, new Vector2(0, -fromTop), new Vector2(520, 80), click);
            playButton = Entry("Play Game", 340, () => SceneManager.LoadScene(PlayScene));
            Entry("Customize Character", 440, () =>
            {
                Show(customize);
                customization.Open();
            });
            Entry("How to Play", 540, () => Show(howToPlay));
            Entry("Settings", 640, () => Show(settings));
            Entry("Quit Game", 740, Quit);
        }

        void BuildHowToPlay()
        {
            var top = new Vector2(0.5f, 1f);
            UiKit.Label(howToPlay, "HOW TO PLAY", 52, top, new Vector2(0, -100), new Vector2(800, 80));
            UiKit.Label(howToPlay,
                "Majid's laptop, with his final project on it, has gone missing.\n" +
                "Search the campus at night, solve the clues and get out before time runs out.\n\n" +
                "Move:  W A S D          Run:  Shift\n" +
                "Look:  Mouse              Interact:  E or left click\n" +
                "Items:  1-6 or wheel   Examine:  F\n" +
                "Hint:  H                    Pause:  Esc\n" +
                "Notebook:  J\n\n" +
                "Stay out of the guard's sight. Hide when he comes close.\n" +
                "You have 15 minutes, three chances and three hints.\n" +
                "A wrong answer costs 5 seconds.",
                30, top, new Vector2(0, -220), new Vector2(760, 600), TextAnchor.UpperLeft);
            howToBack = Back(howToPlay);
        }

        void BuildSettings()
        {
            UiKit.Label(settings, "SETTINGS", 52, new Vector2(0.5f, 1f), new Vector2(0, -100), new Vector2(800, 80));
            volume = UiKit.Stepper(settings, "Volume", 280, step =>
            {
                Preferences.Volume = Mathf.Clamp01(Mathf.Round(Preferences.Volume * 10f + step) / 10f);
                RefreshSettings();
            });
            sensitivity = UiKit.Stepper(settings, "Mouse speed", 360, step =>
            {
                Preferences.Sensitivity = Mathf.Clamp(Mathf.Round(Preferences.Sensitivity * 10f + step) / 10f, 0.3f, 3f);
                RefreshSettings();
            });
            invert = UiKit.Stepper(settings, "Invert mouse Y", 440, _ =>
            {
                Preferences.InvertY = !Preferences.InvertY;
                RefreshSettings();
            });
            fullScreen = UiKit.Stepper(settings, "Full screen", 520, _ =>
            {
                // Unity remembers the choice for the next start
                if (Screen.fullScreen) Screen.SetResolution(1280, 720, FullScreenMode.Windowed);
                else Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
            });
            settingsBack = Back(settings);
            RefreshSettings();
        }

        Button Back(RectTransform panel) =>
            UiKit.Button(panel, "Back", new Vector2(0.5f, 0f), new Vector2(0, 80), new Vector2(360, 72), () => Show(main));

        void RefreshSettings()
        {
            volume.text = $"{Mathf.RoundToInt(Preferences.Volume * 100f)} %";
            sensitivity.text = $"{Preferences.Sensitivity:0.0}";
            invert.text = Preferences.InvertY ? "On" : "Off";
        }

        void Show(RectTransform panel)
        {
            if (customize.gameObject.activeSelf && panel != customize) customization.Close();
            foreach (var p in new[] { main, howToPlay, settings, customize }) p.gameObject.SetActive(p == panel);
            if (panel == main) UiKit.Select(playButton);
            else if (panel == howToPlay) UiKit.Select(howToBack);
            else if (panel == settings) UiKit.Select(settingsBack);
        }

        void Update()
        {
            // read back each frame: the change takes a frame, and Alt+Enter changes it too
            if (settings.gameObject.activeSelf) fullScreen.text = Screen.fullScreen ? "On" : "Off";
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame &&
                !main.gameObject.activeSelf) Show(main);
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
