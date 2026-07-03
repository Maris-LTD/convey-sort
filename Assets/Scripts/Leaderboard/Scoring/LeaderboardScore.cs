namespace MNV
{
    public static class LeaderboardScore
    {
        private static readonly ISeasonProvider provider = new WeeklySeasonProvider();
        private static readonly IScoreCalculator calculator = new DefaultScoreCalculator();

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
            UserData.Data.leaderboardScore += calculator.GetPoints(firstTryWin);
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
