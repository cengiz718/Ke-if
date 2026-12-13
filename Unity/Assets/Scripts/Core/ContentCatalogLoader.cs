using System;
using System.Collections.Generic;
using UnityEngine;

namespace EmirAli.Kesif
{
    [Serializable]
    public sealed class ActivityFile
    {
        public int schemaVersion;
        public string moduleId;
        public string moduleName;
        public List<ActivityDefinition> activities = new List<ActivityDefinition>();
    }

    [Serializable]
    public sealed class ContentModuleList
    {
        public int schemaVersion;
        public string app;
        public List<ContentModule> modules = new List<ContentModule>();
    }

    [Serializable]
    public sealed class ContentModule
    {
        public string id;
        public string title;
        public string description;
        public bool offline;
        public int[] ageRange;
    }

    // Loads the bundled catalogue only. No network request is made at startup.
    public sealed class ContentCatalogLoader
    {
        public ContentModuleList LoadModules()
        {
            TextAsset asset = Resources.Load<TextAsset>("Content/modules");
            if (asset == null) return new ContentModuleList();
            try { return JsonUtility.FromJson<ContentModuleList>(asset.text) ?? new ContentModuleList(); }
            catch (Exception e)
            {
                Debug.LogError("Module catalogue invalid: " + e.Message);
                return new ContentModuleList();
            }
        }

        public ActivityFile LoadModule(string moduleId)
        {
            if (string.IsNullOrWhiteSpace(moduleId)) return null;
            TextAsset asset = Resources.Load<TextAsset>("Content/Activities/" + moduleId);
            if (asset == null) return null;
            try
            {
                ActivityFile file = JsonUtility.FromJson<ActivityFile>(asset.text);
                return file != null && file.moduleId == moduleId ? file : null;
            }
            catch (Exception e)
            {
                Debug.LogError("Activity catalogue invalid for " + moduleId + ": " + e.Message);
                return null;
            }
        }
    }
}