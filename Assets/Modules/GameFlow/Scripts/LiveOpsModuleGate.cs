using System.Collections.Generic;
using Games.Core.Modules;

namespace Games.Modules.GameFlow
{
    public static class LiveOpsModuleGate
    {
        private static readonly HashSet<string> _disabledKeys = new()
        {
            "WelcomeBackModule",
            "MagicStreakModule",
            "JourneyModule",
            "DailyBonusModule",
            "ChestModule",
            "BattlePassModule",
        };

        public static IReadOnlyCollection<string> DisabledKeys => _disabledKeys;

        public static bool IsEnabled(string key) => !_disabledKeys.Contains(key);

        public static bool IsEnabled(ILiveOpsModule module) => IsEnabled(module.GetType().Name);
    }
}
