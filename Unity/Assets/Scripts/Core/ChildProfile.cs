using System;
using System.Collections.Generic;

namespace EmirAli.Kesif
{
    [Serializable]
    public sealed class ChildProfile
    {
        public string profileId = Guid.NewGuid().ToString("N");
        public string displayName = "Kaşif";
        public int age = 4;
        public int totalStars;
        public List<string> completedActivityIds = new List<string>();
        public string lastActivityId;

        public void RecordCompletion(string activityId, int stars)
        {
            if (string.IsNullOrWhiteSpace(activityId)) return;
            if (completedActivityIds == null) completedActivityIds = new List<string>();
            // Award stars only once per activity, even if the child replays it.
            if (completedActivityIds.Contains(activityId))
            {
                lastActivityId = activityId;
                return;
            }
            completedActivityIds.Add(activityId);
            totalStars += Math.Max(0, Math.Min(3, stars));
            lastActivityId = activityId;
        }
    }
}
