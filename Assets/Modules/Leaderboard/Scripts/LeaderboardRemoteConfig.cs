using Electron.Eject;
using Games.Core.Services;

namespace Games.Modules.Leaderboard
{
    public static class LeaderboardRemoteConfig
    {
        private const string DefaultSeasonSchedule = "1,7,0";

        public static string SeasonSchedule
        {
            get
            {
                string remoteValue = Config != null ? Config.GetString("LeaderboardSeasonConfig", DefaultSeasonSchedule) : DefaultSeasonSchedule;
                return string.IsNullOrEmpty(remoteValue) ? DefaultSeasonSchedule : remoteValue;
            }
        }

        public static int BotCount => Config != null ? Config.GetInt("LeaderboardBotCount", 29) : 29;

        public static int UnlockLevel => Config != null ? Config.GetInt("LeaderboardUnlockLevel", 30) : 30;

        private static IGameRemoteConfig Config => Eject.GetService<IGameRemoteConfig>();
    }
}
