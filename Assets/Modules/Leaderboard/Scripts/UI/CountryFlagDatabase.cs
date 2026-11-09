using System;
using System.Collections.Generic;
using UnityEngine;

namespace Games.Modules.Leaderboard
{
    [CreateAssetMenu(fileName = "CountryFlagDatabase", menuName = "Leaderboard/CountryFlagDatabase")]
    public class CountryFlagDatabase : ScriptableObject
    {
        [Serializable]
        public struct FlagEntry
        {
            public string countryCode;
            public Sprite flagSprite;
        }

        [SerializeField] private List<FlagEntry> flags = new();

        private Dictionary<string, Sprite> lookup;

        private void BuildLookup()
        {
            if (lookup != null) return;
            lookup = new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < flags.Count; i++)
            {
                var entry = flags[i];
                if (!string.IsNullOrEmpty(entry.countryCode) && entry.flagSprite != null)
                {
                    lookup[entry.countryCode] = entry.flagSprite;
                }
            }
        }

        public Sprite GetFlag(string countryCode)
        {
            if (string.IsNullOrEmpty(countryCode)) return null;
            BuildLookup();
            lookup.TryGetValue(countryCode, out var sprite);
            return sprite;
        }

        public void SetFlags(List<FlagEntry> newFlags)
        {
            flags = newFlags;
            lookup = null;
        }
    }
}
