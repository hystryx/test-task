using System;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Build.Reporting;
using ZLinq;

namespace TreasureHunt.Build
{
    /// <summary>
    /// Builds the Addressables content and then the player into Builds/.
    /// Run from the menu or with -batchmode -quit -executeMethod TreasureHunt.Build.PlayerBuild.Android (or Windows).
    /// </summary>
    public static class PlayerBuild
    {
        [MenuItem("Treasure Hunt/Build Android APK")]
        public static void Android() => Build(BuildTarget.Android, "Builds/Android/TreasureHunt.apk");

        [MenuItem("Treasure Hunt/Build Windows Player")]
        public static void Windows() => Build(BuildTarget.StandaloneWindows64, "Builds/Windows/TreasureHunt.exe");

        private static void Build(BuildTarget target, string path)
        {
            var group = BuildPipeline.GetBuildTargetGroup(target);
            if (EditorUserBuildSettings.activeBuildTarget != target
                && !EditorUserBuildSettings.SwitchActiveBuildTarget(group, target))
            {
                throw new InvalidOperationException($"Cannot switch to {target}");
            }

            var settings = AddressableAssetSettingsDefaultObject.Settings;
            var withPlayer = settings.BuildAddressablesWithPlayerBuild;
            // The content is built here, so that its errors stop the build; not a second time by the player build.
            settings.BuildAddressablesWithPlayerBuild =
                AddressableAssetSettings.PlayerBuildOption.DoNotBuildWithPlayer;
            try
            {
                AddressableAssetSettings.BuildPlayerContent(out var content);
                if (!string.IsNullOrEmpty(content.Error))
                {
                    throw new InvalidOperationException($"Addressables build failed: {content.Error}");
                }

                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = EditorBuildSettings.scenes.AsValueEnumerable().Where(scene => scene.enabled).Select(scene => scene.path)
                        .ToArray(),
                    target = target,
                    targetGroup = group,
                    locationPathName = path
                });
                if (report.summary.result != BuildResult.Succeeded)
                {
                    throw new InvalidOperationException($"Player build failed: {report.summary.result}");
                }
            }
            finally
            {
                settings.BuildAddressablesWithPlayerBuild = withPlayer;
            }
        }
    }
}
