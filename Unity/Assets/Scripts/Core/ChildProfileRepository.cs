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

    // Local-first profile metadata repository. The active profile is stored separately.
    public sealed class ChildProfileRepository
    {
        private string IndexPath =>
            Path.Combine(Application.persistentDataPath, "profiles", "index.json");

        public IReadOnlyList<ChildProfile> LoadAll()
        {
            try
            {
                ProfileIndex index = Read(IndexPath);
                if (index == null) index = Read(IndexPath + ".bak");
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
            string indexPath = IndexPath;
            string temporary = indexPath + ".tmp";
            string backup = indexPath + ".bak";
            try
            {
                string directory = Path.GetDirectoryName(indexPath);
                if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
                File.WriteAllText(temporary, JsonUtility.ToJson(
                    new ProfileIndex { profiles = profiles }, true));

                if (File.Exists(indexPath))
                {
                    if (File.Exists(backup)) File.Delete(backup);
                    File.Move(indexPath, backup);
                }
                File.Move(temporary, indexPath);
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError("Profile index could not be saved: " + e.Message);
                try
                {
                    if (!File.Exists(indexPath) && File.Exists(backup)) File.Move(backup, indexPath);
                    if (File.Exists(temporary)) File.Delete(temporary);
                }
                catch { }
                return false;
            }
        }

        private static ProfileIndex Read(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                return JsonUtility.FromJson<ProfileIndex>(File.ReadAllText(path));
            }
            catch { return null; }
        }
    }
}