using System;
using UnityEngine;

namespace EmirAli.Kesif
{
    [Serializable]
    public sealed class ActivityDefinition
    {
        public string id;
        public string moduleId;
        public string title;
        [TextArea] public string learningObjective;
        [TextArea] public string instruction;
        public int ageMin = 3;
        public int ageMax = 7;
        public int difficulty = 1;
        public bool offline = true;
        public string gameType;
        public string[] assetIds = Array.Empty<string>();

        public bool IsSuitableForAge(int age)
        {
            return age >= ageMin && age <= ageMax;
        }

        public bool IsPlayableOffline()
        {
            return offline && !string.IsNullOrWhiteSpace(id)
                   && !string.IsNullOrWhiteSpace(moduleId);
        }
    }
}
