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
            if (!completedActivityIds.Contains(activityId))
                completedActivityIds.Add(activityId);
            totalStars += Math.Max(0, Math.Min(3, stars));
            lastActivityId = activityId;
        }
    }
}
