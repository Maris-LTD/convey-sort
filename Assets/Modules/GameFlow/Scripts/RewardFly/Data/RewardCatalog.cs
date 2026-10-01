using System.Collections.Generic;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    [CreateAssetMenu(menuName = "RewardFly/Reward Catalog", fileName = "RewardCatalog")]
    public class RewardCatalog : ScriptableObject
    {
        [SerializeField] private List<RewardDefinition> definitions = new();

        private Dictionary<string, RewardDefinition> _map;

        public IReadOnlyList<RewardDefinition> Definitions => definitions;

        public RewardDefinition Get(string id)
        {
            _map ??= Build();
            return _map.TryGetValue(id, out var def) ? def : null;
        }

        private Dictionary<string, RewardDefinition> Build()
        {
            var map = new Dictionary<string, RewardDefinition>();
            foreach (var def in definitions)
            {
                if (def != null && !string.IsNullOrEmpty(def.Id))
                    map[def.Id] = def;
            }
            return map;
        }
    }
}
