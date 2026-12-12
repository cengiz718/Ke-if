using System;
using System.IO;
using UnityEngine;

namespace EmirAli.Kesif
{
    // Starter local JSON persistence. Replace with SQLite repository for production.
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
            return Path.Combine(Application.persistentDataPath,
                "profiles", profileId + ".json");
        }

        public bool Save(ChildProfile profile)
        {
            if (profile == null || string.IsNullOrWhiteSpace(profile.profileId))
                return false;

            try
            {
                string path = PathFor(profile.profileId);
                string directory = Path.GetDirectoryName(path);
                if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
                string temporary = path + ".tmp";
                string json = JsonUtility.ToJson(new ProfileEnvelope { profile = profile }, true);
                File.WriteAllText(temporary, json);
                if (File.Exists(path)) File.Delete(path);
                File.Move(temporary, path);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError("Offline progress save failed: " + exception.Message);
                return false;
            }
        }

        public ChildProfile Load(string profileId)
        {
            if (string.IsNullOrWhiteSpace(profileId)) return null;
            try
            {
                string path = PathFor(profileId);
                if (!File.Exists(path)) return null;
                ProfileEnvelope envelope = JsonUtility.FromJson<ProfileEnvelope>(
                    File.ReadAllText(path));
                return envelope != null && envelope.schemaVersion == 1
                    ? envelope.profile : null;
            }
            catch (Exception exception)
            {
                Debug.LogError("Offline progress load failed: " + exception.Message);
                return null;
            }
        }
    }
}
