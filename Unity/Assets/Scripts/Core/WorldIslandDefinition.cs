using System;
using UnityEngine;

namespace EmirAli.Kesif
{
    [Serializable]
    public sealed class WorldIslandDefinition
    {
        public string id;
        public string title;
        [TextArea] public string description;
        public string sceneName;
        public int sortOrder;
        public bool unlockedByDefault;
        public Sprite icon;
    }
}
