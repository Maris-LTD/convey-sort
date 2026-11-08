using System.Collections.Generic;
using Games.Core.Modules;
using Games.Modules.GameFlow;

namespace BallSort
{
    public class ModuleInstaller
    {
        private readonly List<ILiveOpsModule> _modules = new()
        {
            new Games.Modules.WelcomeBack.WelcomeBackModule(),
            new Games.Modules.MagicStreak.MagicStreakModule(),
            new Games.Modules.Journey.JourneyModule(),
            new Games.Modules.DailyBonus.DailyBonusModule(),
            new Games.Modules.DailyReward.DailyRewardModule(),
            new Games.Modules.DailyTasks.DailyTasksModule(debugTools: Global.AppBuildVariant.TestToolsEnabled),
            new Games.Modules.Leaderboard.LeaderboardModule(),
            new Games.Modules.Chest.ChestModule(),
            new Games.Modules.BattlePass.BattlePassModule(Global.AppBuildVariant.TestToolsEnabled),
        };

        public IReadOnlyList<ILiveOpsModule> Modules => _modules;

        public void Install()
        {
            for (int i = 0; i < _modules.Count; i++)
            {
                if (!LiveOpsModuleGate.IsEnabled(_modules[i])) continue;
                _modules[i].Install();
            }
        }

        public void Uninstall()
        {
            for (int i = _modules.Count - 1; i >= 0; i--)
            {
                if (!LiveOpsModuleGate.IsEnabled(_modules[i])) continue;
                _modules[i].Uninstall();
            }
        }
    }
}
