using UnityEngine;

namespace Games.Modules.MagicStreak
{
    public static class MagicStreakSettings
    {
        private const string ConfigPath = "MagicStreak/MagicStreakConfig";

        private static MagicStreakConfig _config;

        public static MagicStreakConfig Config
        {
            get
            {
                if (_config == null)
                    _config = LoadConfig();

                return _config;
            }
        }

        private static MagicStreakConfig LoadConfig()
        {
            MagicStreakConfig config = Resources.Load<MagicStreakConfig>(ConfigPath);
            return config != null ? config : ScriptableObject.CreateInstance<MagicStreakConfig>();
        }
    }
}
