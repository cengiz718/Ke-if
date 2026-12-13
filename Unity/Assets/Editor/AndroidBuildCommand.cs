#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace EmirAli.Kesif.Editor
{
    public static class AndroidBuildCommand
    {
        public static void BuildAndroidApk()
        {
            SyncBundledContent();
            BootstrapSceneBuilder.Build();

            PlayerSettings.productName = "Emir Ali'nin Keşif Dünyası";
            PlayerSettings.companyName = "Mehmet Cengiz Akdağ";
            PlayerSettings.applicationIdentifier = "com.mehmetcengizakdag.emiralikesifdunyasi";
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.runInBackground = false;
            PlayerSettings.stripEngineCode = true;

            string outputDirectory = Path.GetFullPath(Path.Combine(Application.dataPath, "../../Build"));
            Directory.CreateDirectory(outputDirectory);
            string apkPath = Path.Combine(outputDirectory, "EmirAliKesifDunyasi.apk");

            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/DiscoveryWorld.unity" },
                locationPathName = apkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("Android APK build failed: " + report.summary.result +
                    " | " + report.summary.totalErrors + " errors");

            Debug.Log("APK created: " + apkPath + " | Size: " +
                new FileInfo(apkPath).Length + " bytes");
        }

        private static void SyncBundledContent()
        {
            string sourceRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "../../Content"));
            string destinationRoot = Path.Combine(Application.dataPath, "Resources/Content");
            string activitiesDestination = Path.Combine(destinationRoot, "Activities");
            string modulesFile = Path.Combine(sourceRoot, "modules.json");

            if (!Directory.Exists(sourceRoot) || !File.Exists(modulesFile))
                throw new DirectoryNotFoundException("Content folder missing: " + sourceRoot);

            Directory.CreateDirectory(destinationRoot);
            Directory.CreateDirectory(activitiesDestination);
            File.Copy(modulesFile, Path.Combine(destinationRoot, "modules.json"), true);

            string sourceActivities = Path.Combine(sourceRoot, "activities");
            if (!Directory.Exists(sourceActivities))
                throw new DirectoryNotFoundException("Activity content folder missing: " + sourceActivities);

            string[] files = Directory.GetFiles(sourceActivities, "*.json");
            if (files.Length != 20)
                throw new InvalidOperationException("Expected 20 activity modules; found " + files.Length);

            foreach (string file in files)
            {
                string destination = Path.Combine(activitiesDestination, Path.GetFileName(file));
                File.Copy(file, destination, true);
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("Bundled offline content copied: 20 modules, " + files.Length + " module files.");
        }
    }
}
#endif
