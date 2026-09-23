namespace Games.Core.Services
{
    public readonly struct PlayerActivitySnapshot
    {
        public readonly int DaysSinceInstall;
        public readonly double SessionPlaySeconds;
        public readonly double DayPlaySeconds;
        public readonly int WinsThisSession;
        public readonly int WinsToday;
        public readonly int LossesThisSession;
        public readonly int LossesToday;
        public readonly int LoseStreakToday;

        public PlayerActivitySnapshot(int daysSinceInstall, double sessionPlaySeconds, double dayPlaySeconds,
            int winsThisSession, int winsToday, int lossesThisSession, int lossesToday, int loseStreakToday)
        {
            DaysSinceInstall = daysSinceInstall;
            SessionPlaySeconds = sessionPlaySeconds;
            DayPlaySeconds = dayPlaySeconds;
            WinsThisSession = winsThisSession;
            WinsToday = winsToday;
            LossesThisSession = lossesThisSession;
            LossesToday = lossesToday;
            LoseStreakToday = loseStreakToday;
        }
    }
}
