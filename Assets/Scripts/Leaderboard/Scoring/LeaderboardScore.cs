using Electron.Eject;

namespace MNV
{
    public static class LeaderboardScore
    {
        // Static class can't use [Inject] field weaving; resolve the registered provider when
        // available (Home scene), fall back to a stateless instance for the gameplay scene.
        private static readonly ISeasonProvider fallbackProvider = new WeeklySeasonProvider();
        private static readonly IScoreCalculator calculator = new DefaultScoreCalculator();

        private static ISeasonProvider provider => Eject.GetService<ISeasonProvider>() ?? fallbackProvider;

        public static int Current
        {
            get
            {
                EnsureSeason();
                return UserData.Data.leaderboardScore;
            }
        }

        public static void AddWin(bool firstTryWin)
        {
            EnsureSeason();
            UserData.Data.leaderboardScore += calculator.GetPoints(firstTryWin, System.DateTime.UtcNow);
            UserData.Save();
        }

        public static void EnsureSeason()
        {
            var data = UserData.Data;
            long current = provider.GetCurrentSeason().Id;

            if (data.leaderboardSeasonId == 0)
            {
                data.leaderboardSeasonId = current;
                UserData.Save();
                return;
            }

            if (data.leaderboardSeasonId != current)
            {
                data.lastEndedSeasonId = data.leaderboardSeasonId;
                data.lastEndedScore = data.leaderboardScore;
                data.leaderboardScore = 0;
                data.leaderboardSeasonId = current;
                UserData.Save();
            }
        }
    }
}
