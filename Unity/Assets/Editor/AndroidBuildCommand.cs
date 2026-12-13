#if UNITY_EDITOR
using EmirAli.Kesif;
using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace EmirAli.Kesif.Editor
{
    public static class AndroidBuildCommand
    {
        public static void BuildAndroidApk()
        {
            string starterError;
            if (!StarterActivityCatalog.Validate(out starterError))
                throw new InvalidOperationException("Starter mini-game validation failed: " + starterError);
            SyncBundledContent();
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
            ContentModuleList moduleList = JsonUtility.FromJson<ContentModuleList>(File.ReadAllText(modulesFile));
            if (moduleList == null || moduleList.modules == null || moduleList.modules.Count != 20)
                throw new InvalidOperationException("Module catalogue must contain exactly 20 worlds.");
            var moduleIds = new HashSet<string>();
            foreach (ContentModule module in moduleList.modules)
                if (module == null || string.IsNullOrWhiteSpace(module.id) || !moduleIds.Add(module.id))
                    throw new InvalidOperationException("Module catalogue contains a missing or duplicate id.");

            string sourceActivities = Path.Combine(sourceRoot, "activities");
            if (!Directory.Exists(sourceActivities))
                throw new DirectoryNotFoundException("Activity content folder missing: " + sourceActivities);

            string[] files = Directory.GetFiles(sourceActivities, "*.json");
            if (files.Length != 20)
                throw new InvalidOperationException("Expected 20 activity modules; found " + files.Length);

            var ids = new HashSet<string>();
            var topicCounts = new Dictionary<string, int>();
            var topicPrompts = new Dictionary<string, string>();
            var distinctPrompts = new HashSet<string>();
            var supportedGameTypes = new HashSet<string>(new[] {
                "matching", "puzzle", "memory", "maze", "drag-drop", "drawing",
                "rhythm", "story-choice", "sorting", "find-difference", "simulation"
            });
            int totalActivities = 0;
            foreach (string file in files)
            {
                string json = File.ReadAllText(file);
                ActivityFile activityFile = JsonUtility.FromJson<ActivityFile>(json);
                string expectedModuleId = Path.GetFileNameWithoutExtension(file);
                if (!moduleIds.Contains(expectedModuleId) || activityFile == null ||
                    activityFile.moduleId != expectedModuleId ||
                    activityFile.activities == null || activityFile.activities.Count != 50)
                    throw new InvalidOperationException("Invalid 50-activity module file: " + file);

                foreach (ActivityDefinition activity in activityFile.activities)
                {
                    if (activity == null || string.IsNullOrWhiteSpace(activity.id) ||
                        !ids.Add(activity.id) || activity.moduleId != expectedModuleId ||
                        !activity.offline || activity.ageMin < 3 || activity.ageMax > 7 ||
                        activity.ageMin > activity.ageMax || activity.difficulty < 1 ||
                        activity.difficulty > 5 || activity.ageMin != Math.Max(3, activity.difficulty + 2) || string.IsNullOrWhiteSpace(activity.title) ||
                        string.IsNullOrWhiteSpace(activity.instruction) ||
                        string.IsNullOrWhiteSpace(activity.learningObjective) ||
                        string.IsNullOrWhiteSpace(activity.prompt) ||
                        activity.interactionMode != "multiple-choice" ||
                        activity.contentStatus != "playable-quiz" ||
                        activity.choices == null || activity.choices.Length != 3 ||
                        activity.choices[0] == activity.choices[1] ||
                        activity.choices[0] == activity.choices[2] ||
                        activity.choices[1] == activity.choices[2] ||
                        string.IsNullOrWhiteSpace(activity.choices[0]) ||
                        string.IsNullOrWhiteSpace(activity.choices[1]) ||
                        string.IsNullOrWhiteSpace(activity.choices[2]) ||
                        activity.correctChoiceIndex < 0 || activity.correctChoiceIndex >= activity.choices.Length ||
                        string.IsNullOrWhiteSpace(activity.hint) ||
                        !supportedGameTypes.Contains(activity.gameType))
                        throw new InvalidOperationException("Invalid or duplicate activity record in " + file);

                    int separator = activity.id.LastIndexOf('-');
                    if (separator <= 0)
                        throw new InvalidOperationException("Activity id has no topic/variant separator: " + activity.id);
                    string topicId = activity.id.Substring(0, separator);
                    int topicCount;
                    topicCounts.TryGetValue(topicId, out topicCount);
                    topicCounts[topicId] = topicCount + 1;
                    string priorPrompt;
                    if (topicPrompts.TryGetValue(topicId, out priorPrompt) && priorPrompt != activity.prompt)
                        throw new InvalidOperationException("Activity variants must share one topic prompt: " + topicId);
                    topicPrompts[topicId] = activity.prompt;
                    distinctPrompts.Add(activity.prompt);
                }

                totalActivities += activityFile.activities.Count;
                string destination = Path.Combine(activitiesDestination, Path.GetFileName(file));
                File.Copy(file, destination, true);
            }

            if (totalActivities != 1000)
                throw new InvalidOperationException("Expected 1,000 playable activities; found " + totalActivities);
            if (topicCounts.Count != 200 || distinctPrompts.Count != 200)
                throw new InvalidOperationException("Expected 200 distinct topic questions; found " + distinctPrompts.Count);
            foreach (var topic in topicCounts)
                if (topic.Value != 5)
                    throw new InvalidOperationException("Each topic must have exactly five variants: " + topic.Key);

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log("Bundled and validated offline content: 20 modules, " +
                totalActivities + " playable quiz records, 200 topic questions and five variants per topic.");
        }
    }
}
#endif
