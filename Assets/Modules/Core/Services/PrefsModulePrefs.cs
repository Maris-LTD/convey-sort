using System.Collections.Generic;
using UnityEngine;

namespace Games.Core.Services
{
    public class PrefsModulePrefs : IModulePrefs
    {
        private const string KeyPrefix = "module.";

        private readonly IReadOnlyList<LegacyPrefsKeyRule> _legacyRules;

        public PrefsModulePrefs(IReadOnlyList<LegacyPrefsKeyRule> legacyRules = null)
        {
            _legacyRules = legacyRules ?? new LegacyPrefsKeyRule[0];
        }

        public static string KeyOf(string moduleId, string key) => KeyPrefix + moduleId + "." + key;

        public int GetInt(string moduleId, string key, int fallback = 0)
        {
            string newKey = KeyOf(moduleId, key);
            if (PlayerPrefs.HasKey(newKey))
                return PlayerPrefs.GetInt(newKey, fallback);

            if (!TryFindLegacy(moduleId, key, out var legacyKey))
                return fallback;

            int value = PlayerPrefs.GetInt(legacyKey, fallback);
            PlayerPrefs.SetInt(newKey, value);
            return value;
        }

        public void SetInt(string moduleId, string key, int value)
        {
            PlayerPrefs.SetInt(KeyOf(moduleId, key), value);
        }

        public string GetString(string moduleId, string key, string fallback = null)
        {
            string newKey = KeyOf(moduleId, key);
            if (PlayerPrefs.HasKey(newKey))
                return PlayerPrefs.GetString(newKey, fallback);

            if (!TryFindLegacy(moduleId, key, out var legacyKey))
                return fallback;

            string value = PlayerPrefs.GetString(legacyKey, fallback);
            PlayerPrefs.SetString(newKey, value);
            return value;
        }

        public void SetString(string moduleId, string key, string value)
        {
            PlayerPrefs.SetString(KeyOf(moduleId, key), value);
        }

        public bool Has(string moduleId, string key)
        {
            return PlayerPrefs.HasKey(KeyOf(moduleId, key)) || TryFindLegacy(moduleId, key, out _);
        }

        public void Delete(string moduleId, string key)
        {
            PlayerPrefs.DeleteKey(KeyOf(moduleId, key));
            if (TryFindLegacy(moduleId, key, out var legacyKey))
                PlayerPrefs.DeleteKey(legacyKey);
        }

        public void Flush()
        {
            PlayerPrefs.Save();
        }

        private bool TryFindLegacy(string moduleId, string key, out string legacyKey)
        {
            for (int i = 0; i < _legacyRules.Count; i++)
            {
                if (_legacyRules[i].TryMap(moduleId, key, out var candidate) && PlayerPrefs.HasKey(candidate))
                {
                    legacyKey = candidate;
                    return true;
                }
            }

            legacyKey = null;
            return false;
        }
    }
}
