using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace EmirAli.Kesif
{
    [Serializable]
    public sealed class ProfileIndex
    {
        public int schemaVersion = 1;
        public List<ChildProfile> profiles = new List<ChildProfile>();
    }

    // Local-first profile repository. No network dependency.
    public sealed class ChildProfileRepository
    {
        private readonly string indexPath =
            Path.Combine(Application.persistentDataPath, "profiles", "index.json");

        public IReadOnlyList<ChildProfile> LoadAll()
        {
            try
            {
                if (!File.Exists(indexPath)) return new List<ChildProfile>();
                var index = JsonUtility.FromJson<ProfileIndex>(File.ReadAllText(indexPath));
                return index != null && index.schemaVersion == 1 && index.profiles != null
                    ? index.profiles : new List<ChildProfile>();
            }
            catch (Exception e)
            {
                Debug.LogError("Profile index could not be read: " + e.Message);
                return new List<ChildProfile>();
            }
        }

        public bool SaveAll(List<ChildProfile> profiles)
        {
            if (profiles == null) return false;
            try
            {
                var directory = Path.GetDirectoryName(indexPath);
                if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
                var temp = indexPath + ".tmp";
                File.WriteAllText(temp, JsonUtility.ToJson(
                    new ProfileIndex { profiles = profiles }, true));
                if (File.Exists(indexPath)) File.Delete(indexPath);
                File.Move(temp, indexPath);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError("Profile index could not be saved: " + e.Message);
                return false;
            }
        }
    }
}
