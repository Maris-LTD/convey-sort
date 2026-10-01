using Electron.Eject;

namespace Games.Modules.Leaderboard
{
    public static class LeaderboardScore
    {
        // Static class can't use [Inject] field weaving; resolve the registered provider when
        // available (Home scene), fall back to a stateless instance for the gameplay scene.
        private static readonly ISeasonProvider fallbackProvider = new WeeklySeasonProvider();
        private static readonly IScoreCalculator calculator = new DefaultScoreCalculator();
        private static readonly LeaderboardSave save = new();

        private static ISeasonProvider provider => Eject.GetService<ISeasonProvider>() ?? fallbackProvider;

        public static int Current
        {
            get
            {
                EnsureSeason();
                return save.Score;
            }
        }

        public static void AddWin(bool firstTryWin)
        {
            EnsureSeason();
            save.Score += calculator.GetPoints(firstTryWin, System.DateTime.UtcNow);
            save.Save();
        }

        public static void EnsureSeason()
        {
            var data = save;
            long current = provider.GetCurrentSeason().Id;

            if (data.SeasonId == 0)
            {
                data.SeasonId = current;
                data.Save();
                return;
            }

            if (data.SeasonId != current)
            {
                data.LastEndedSeasonId = data.SeasonId;
                data.LastEndedScore = data.Score;
                data.Score = 0;
                data.SeasonId = current;
                data.Save();
            }
        }
    }
}
