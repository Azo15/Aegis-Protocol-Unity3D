#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

namespace AegisProtocol.EditorTools
{
    /// <summary>Builds the configured project scenes to the user's itch.io WebGL output folder.</summary>
    public static class AegisWebGLBuildUtility
    {
        [MenuItem("Aegis Protocol/Build WebGL for itch.io")]
        public static void BuildWebGLForItch()
        {
            string outputPath = Path.Combine(
                System.Environment.GetFolderPath(System.Environment.SpecialFolder.DesktopDirectory),
                "AegisProtocol_WebGL");
            BuildTarget previousTarget = EditorUserBuildSettings.activeBuildTarget;

            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL))
                throw new BuildFailedException("Could not switch the active build target to WebGL.");

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = GetEnabledScenes(),
                locationPathName = outputPath,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException($"WebGL build failed: {report.summary.result}");

            Debug.Log($"Aegis Protocol WebGL build succeeded: {report.summary.totalSize} bytes at {outputPath}");
            if (previousTarget != BuildTarget.WebGL)
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(previousTarget), previousTarget);
        }

        private static string[] GetEnabledScenes()
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            var enabledScenes = new System.Collections.Generic.List<string>();
            foreach (EditorBuildSettingsScene scene in scenes)
            {
                if (scene.enabled)
                    enabledScenes.Add(scene.path);
            }
            return enabledScenes.ToArray();
        }
    }
}
#endif
