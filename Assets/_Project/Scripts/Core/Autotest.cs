using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

namespace CampusLockdown
{
    /// <summary>
    /// The built game testing itself, then quitting:
    ///   CampusLockdown.exe -autotest report.txt                 plays the story, then saves a changed look and volume
    ///   CampusLockdown.exe -autotest report2.txt -expect-saved  checks they survived, and puts the old ones back
    /// Screenshots land beside the report. Does nothing without -autotest.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Autotest : MonoBehaviour
    {
        const string Before = "autotest.before.";

        /// <summary>True while testing, so the mouse is left alone.</summary>
        public static bool Running { get; private set; }

        string report;
        bool expectSaved, finished;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Launch()
        {
            var args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, "-autotest");
            if (at < 0 || at + 1 >= args.Length) return;

            Running = true;
            Application.runInBackground = true;
            var go = new GameObject("Autotest");
            DontDestroyOnLoad(go);
            var test = go.AddComponent<Autotest>();
            test.report = Path.GetFullPath(args[at + 1]);
            test.expectSaved = args.Contains("-expect-saved");
        }

        IEnumerator Start()
        {
            Application.logMessageReceived += OnLog;
            Time.captureDeltaTime = 0.05f;   // the same walk every time
            StartCoroutine(Watchdog());
            yield return expectSaved ? CheckSaved() : PlayAndSave();
            Finish(null);
        }

        IEnumerator PlayAndSave()
        {
            yield return new WaitForSecondsRealtime(3f);   // let the splash screen fade, for the menu shot
            var story = new Playthrough { Arrived = Shot };
            yield return story.Story();

            Playthrough.Click("Main Menu");
            yield return null;
            yield return null;

            // Remember what was there, then change things from the menus as a player would.
            if (!PlayerPrefs.HasKey(Before + "volume"))   // a repeated first launch must not back up its own changes
            {
                PlayerPrefs.SetString(Before + "appearance", PlayerPrefs.GetString(CharacterCustomizationManager.Key, ""));
                PlayerPrefs.SetFloat(Before + "volume", PlayerPrefs.GetFloat("volume", -1f));
            }
            PlayerPrefs.DeleteKey(CharacterCustomizationManager.Key);
            PlayerPrefs.DeleteKey("volume");
            Playthrough.Click("Customize Character");
            Playthrough.Click("Next Headwear");
            Playthrough.Click("Apply and Save");
            yield return new WaitForSecondsRealtime(1f);
            Shot("customize");
            yield return null;
            Playthrough.Click("Back to Menu");
            Playthrough.Click("Settings");
            Playthrough.Click("Previous Volume");
            // the full screen switch, and back again
            for (int i = 0; i < 2; i++)
            {
                bool was = Screen.fullScreen;
                Playthrough.Click("Next Full screen");
                yield return new WaitForSecondsRealtime(1f);
                Require(Screen.fullScreen != was, "The full screen switch did nothing.");
                Shot("screen" + i);
                yield return null;
            }
            PlayerPrefs.Save();
        }

        IEnumerator CheckSaved()
        {
            var headwear = CharacterCustomizationManager.Options(CosmeticCategory.Headwear)[1];
            Require(CharacterCustomizationManager.Load()[(int)CosmeticCategory.Headwear] == headwear,
                "The headwear saved by the first launch is gone.");
            Require(Mathf.Approximately(Preferences.Volume, 0.7f), $"Volume is {Preferences.Volume}, not the saved 0.7.");

            Playthrough.Click("Play Game");
            yield return new WaitForSecondsRealtime(1f);
            var rig = FindAnyObjectByType<PlayerController>().GetComponentInChildren<CharacterRig>();
            Require(rig.AttachPoint(headwear.attachPoint).childCount > 0, "Majid is not wearing the saved headwear.");
            Shot("persisted");
            yield return null;

            var look = PlayerPrefs.GetString(Before + "appearance", "");
            var volume = PlayerPrefs.GetFloat(Before + "volume", -1f);
            if (look == "") PlayerPrefs.DeleteKey(CharacterCustomizationManager.Key);
            else PlayerPrefs.SetString(CharacterCustomizationManager.Key, look);
            if (volume < 0f) PlayerPrefs.DeleteKey("volume");
            else PlayerPrefs.SetFloat("volume", volume);
            PlayerPrefs.DeleteKey(Before + "appearance");
            PlayerPrefs.DeleteKey(Before + "volume");
            PlayerPrefs.Save();
        }

        static void Require(bool ok, string problem)
        {
            if (!ok) throw new InvalidOperationException(problem);
        }

        void Shot(string name) =>
            ScreenCapture.CaptureScreenshot(Path.Combine(Path.GetDirectoryName(report), name + ".png"));

        IEnumerator Watchdog()
        {
            yield return new WaitForSecondsRealtime(180f);
            Finish("Timed out.");
        }

        // Any error fails the run, including an exception that stops the script.
        void OnLog(string message, string trace, LogType type)
        {
            if (type is LogType.Error or LogType.Exception or LogType.Assert) Finish(message + "\n" + trace);
        }

        void Finish(string problem)
        {
            if (finished) return;
            finished = true;
            File.WriteAllText(report, problem == null ? "PASS\n" : "FAIL\n" + problem + "\n");
            Application.Quit(problem == null ? 0 : 1);
        }
    }
}
