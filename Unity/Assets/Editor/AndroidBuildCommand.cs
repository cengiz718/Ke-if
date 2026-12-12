#if UNITY_EDITOR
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
            BootstrapSceneBuilder.Build();

            PlayerSettings.productName = "Emir Ali'nin Keşif Dünyası";
            PlayerSettings.companyName = "Mehmet Cengiz Akdağ";
            PlayerSettings.applicationIdentifier = "com.mehmetcengizakdag.emiralikesifdunyasi";
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;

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
                throw new System.Exception("Android APK build failed: " + report.summary.result +
                    " | " + report.summary.totalErrors + " errors");

            Debug.Log("APK created: " + apkPath);
        }
    }
}
#endif
