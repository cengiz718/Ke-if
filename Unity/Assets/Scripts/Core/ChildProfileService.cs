using System;
using System.Collections.Generic;
using UnityEngine;

namespace EmirAli.Kesif
{
    // Coordinates child profiles, active-profile selection and each profile's offline progress.
    public sealed class ChildProfileService
    {
        private readonly ChildProfileRepository repository = new ChildProfileRepository();
        private readonly LocalProgressStore progressStore = new LocalProgressStore();
        private const string ActiveProfileKey = "emir-ali-active-profile";

        public List<ChildProfile> GetAll()
        {
            var source = repository.LoadAll();
            var result = new List<ChildProfile>();
            foreach (var profile in source)
            {
                if (profile == null) continue;
                ChildProfile progress = progressStore.Load(profile.profileId);
                if (progress != null)
                {
                    profile.totalStars = progress.totalStars;
                    profile.completedActivityIds = progress.completedActivityIds;
                    profile.lastActivityId = progress.lastActivityId;
                }
                if (profile.completedActivityIds == null)
                    profile.completedActivityIds = new List<string>();
                result.Add(profile);
            }
            return result;
        }

        public ChildProfile GetActiveOrCreate()
        {
            var profiles = GetAll();
            string activeId = PlayerPrefs.GetString(ActiveProfileKey, "");
            ChildProfile selected = profiles.Find(x => x.profileId == activeId);
            if (selected == null && profiles.Count > 0) selected = profiles[0];
            if (selected == null)
            {
                selected = new ChildProfile { profileId = Guid.NewGuid().ToString("N"), displayName = "Kaşif", age = 4 };
                profiles.Add(selected);
                repository.SaveAll(profiles);
            }

            ChildProfile progress = progressStore.Load(selected.profileId);
            if (progress != null)
            {
                selected.totalStars = progress.totalStars;
                selected.completedActivityIds = progress.completedActivityIds;
                selected.lastActivityId = progress.lastActivityId;
            }
            PlayerPrefs.SetString(ActiveProfileKey, selected.profileId);
            PlayerPrefs.Save();
            return selected;
        }

        public bool Create(string displayName, int age, out ChildProfile created)
        {
            created = null;
            if (string.IsNullOrWhiteSpace(displayName) || age < 3 || age > 7) return false;
            var profiles = GetAll();
            if (profiles.Count >= 8) return false;
            created = new ChildProfile
            {
                profileId = Guid.NewGuid().ToString("N"),
                displayName = displayName.Trim(),
                age = age
            };
            profiles.Add(created);
            if (!repository.SaveAll(profiles)) { created = null; return false; }
            if (!progressStore.Save(created))
            {
                profiles.Remove(created);
                repository.SaveAll(profiles);
                created = null;
                return false;
            }
            PlayerPrefs.SetString(ActiveProfileKey, created.profileId);
            PlayerPrefs.Save();
            return true;
        }

        public bool SetActive(string profileId)
        {
            var profiles = GetAll();
            if (!profiles.Exists(x => x.profileId == profileId)) return false;
            PlayerPrefs.SetString(ActiveProfileKey, profileId);
            PlayerPrefs.Save();
            return true;
        }

        public bool Save(ChildProfile profile)
        {
            if (profile == null) return false;
            var profiles = GetAll();
            int index = profiles.FindIndex(x => x.profileId == profile.profileId);
            if (index < 0) profiles.Add(profile);
            else profiles[index] = profile;
            // Per-profile progress is the source of truth; write it before the summary index.
            if (!progressStore.Save(profile)) return false;
            if (!repository.SaveAll(profiles))
                Debug.LogWarning("Profile summary index could not be updated; per-child progress was saved.");
            return true;
        }
    }
}