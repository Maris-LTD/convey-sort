namespace Games.Core.Services
{
    public readonly struct LegacyPrefsKeyRule
    {
        public readonly string ModuleId;
        public readonly string KeyPrefix;
        public readonly string LegacyPrefix;

        public LegacyPrefsKeyRule(string moduleId, string keyPrefix, string legacyPrefix)
        {
            ModuleId = moduleId;
            KeyPrefix = keyPrefix;
            LegacyPrefix = legacyPrefix;
        }

        public bool TryMap(string moduleId, string key, out string legacyKey)
        {
            if (moduleId == ModuleId && key.StartsWith(KeyPrefix, System.StringComparison.Ordinal))
            {
                legacyKey = LegacyPrefix + key.Substring(KeyPrefix.Length);
                return true;
            }

            legacyKey = null;
            return false;
        }
    }
}
