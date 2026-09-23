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
                string remoteValue = Config.GetString("LeaderboardSeasonConfig", DefaultSeasonSchedule);
                return string.IsNullOrEmpty(remoteValue) ? DefaultSeasonSchedule : remoteValue;
            }
        }

        public static int BotCount => Config.GetInt("LeaderboardBotCount", 29);

        public static int UnlockLevel => Config.GetInt("LeaderboardUnlockLevel", 30);

        private static IGameRemoteConfig Config => Eject.GetService<IGameRemoteConfig>();
    }
}
