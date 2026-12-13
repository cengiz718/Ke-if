using System;
using System.IO;
using UnityEngine;

namespace EmirAli.Kesif
{
    // Versioned, per-child local progress with an atomic temp-file replacement.
    public sealed class LocalProgressStore
    {
        [Serializable]
        private sealed class ProfileEnvelope
        {
            public int schemaVersion = 1;
            public ChildProfile profile;
        }

        private string PathFor(string profileId)
        {
            string safeId = string.IsNullOrWhiteSpace(profileId) ? "default" : profileId;
            foreach (char c in safeId)
                if (!(char.IsLetterOrDigit(c) || c == '-' || c == '_'))
                    throw new ArgumentException("Invalid profile id.");
            return Path.Combine(Application.persistentDataPath, "profiles", safeId + ".json");
        }

        public bool Save(ChildProfile profile)
        {
            if (profile == null || string.IsNullOrWhiteSpace(profile.profileId)) return false;
            string path = null;
            try
            {
                path = PathFor(profile.profileId);
                string directory = Path.GetDirectoryName(path);
                if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
                string temporary = path + ".tmp";
                string json = JsonUtility.ToJson(new ProfileEnvelope { profile = profile }, true);
                File.WriteAllText(temporary, json);
                if (File.Exists(path))
                {
                    string backup = path + ".bak";
                    if (File.Exists(backup)) File.Delete(backup);
                    File.Move(path, backup);
                }
                File.Move(temporary, path);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError("Offline progress save failed: " + exception.Message);
                try
                {
                    if (path != null && !File.Exists(path) && File.Exists(path + ".bak"))
                        File.Move(path + ".bak", path);
                    if (path != null && File.Exists(path + ".tmp")) File.Delete(path + ".tmp");
                }
                catch { }
                return false;
            }
        }

        public ChildProfile Load(string profileId)
        {
            try
            {
                string path = PathFor(profileId);
                ChildProfile profile = Read(path);
                if (profile != null) return profile;
                return Read(path + ".bak");
            }
            catch (Exception exception)
            {
                Debug.LogError("Offline progress load failed: " + exception.Message);
                return null;
            }
        }

        private static ChildProfile Read(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                string json = File.ReadAllText(path);
                ProfileEnvelope envelope = JsonUtility.FromJson<ProfileEnvelope>(json);
                if (envelope != null && envelope.schemaVersion == 1 && envelope.profile != null)
                {
                    if (envelope.profile.completedActivityIds == null)
                        envelope.profile.completedActivityIds = new System.Collections.Generic.List<string>();
                    return envelope.profile;
                }

                // Migrate the earliest prototype format, which stored ChildProfile directly.
                ChildProfile legacy = JsonUtility.FromJson<ChildProfile>(json);
                if (legacy == null || string.IsNullOrWhiteSpace(legacy.profileId)) return null;
                if (legacy.completedActivityIds == null)
                    legacy.completedActivityIds = new System.Collections.Generic.List<string>();
                return legacy;
            }
            catch { return null; }
        }
    }
}