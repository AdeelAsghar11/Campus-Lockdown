using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace CampusLockdown.EditorTools
{
    /// <summary>The Windows build. Writes Logs/build.txt so that scripts can tell when and how it ended.</summary>
    public static class PlayerBuild
    {
        public const string Output = "Builds/Windows/CampusLockdown.exe";

        [MenuItem("Campus Lockdown/Build Windows")]
        public static void BuildWindows()
        {
            string result = "Failed: see the Unity console.";
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/build.txt", "Running");
            try
            {
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    // the test room stays in the project for the tests, not in the game
                    scenes = EditorBuildSettings.scenes.Select(s => s.path)
                        .Where(p => !p.EndsWith("/Sandbox.unity", StringComparison.Ordinal)).ToArray(),
                    locationPathName = Output,
                    target = BuildTarget.StandaloneWindows64,
                });
                var summary = report.summary;
                result = $"{summary.result}: {summary.totalErrors} errors, {summary.totalWarnings} warnings, " +
                         $"{summary.totalSize / (1024 * 1024)} MB";
            }
            finally
            {
                File.WriteAllText("Logs/build.txt", result);
            }
        }
    }
}
