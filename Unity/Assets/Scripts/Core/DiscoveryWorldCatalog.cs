using System;
using System.Collections.Generic;
using UnityEngine;

namespace EmirAli.Kesif
{
    [CreateAssetMenu(menuName = "Emir Ali/Discovery World Catalog")]
    public sealed class DiscoveryWorldCatalog : ScriptableObject
    {
        [SerializeField] private List<WorldIslandDefinition> islands =
            new List<WorldIslandDefinition>();

        public IReadOnlyList<WorldIslandDefinition> Islands => islands;

        public bool TryGetIsland(string id, out WorldIslandDefinition island)
        {
            island = islands.Find(x => x != null && x.id == id);
            return island != null;
        }

        private void OnValidate()
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var island in islands)
            {
                if (island == null) continue;
                if (string.IsNullOrWhiteSpace(island.id))
                    Debug.LogWarning("World island has no id.", this);
                else if (!ids.Add(island.id))
                    Debug.LogError("Duplicate world island id: " + island.id, this);
            }
        }
    }
}
