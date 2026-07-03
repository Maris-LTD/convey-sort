using BallSort.Adapter;

namespace MNV
{
    public readonly struct SeasonConfig
    {
        public readonly int StartDayOfWeek; // 1 = Monday .. 7 = Sunday (ISO)
        public readonly int DurationDays;
        public readonly int StartHour;

        public SeasonConfig(int startDayOfWeek, int durationDays, int startHour)
        {
            StartDayOfWeek = startDayOfWeek;
            DurationDays = durationDays;
            StartHour = startHour;
        }

        public static SeasonConfig Load()
        {
            int day = 1, duration = 7, hour = 0;

            string[] parts = GameConfigAdapter.LeaderboardSeasonConfig.Split(',');

            if (parts.Length > 0) int.TryParse(parts[0], out day);
            if (parts.Length > 1) int.TryParse(parts[1], out duration);
            if (parts.Length > 2) int.TryParse(parts[2], out hour);

            if (day < 1 || day > 7) day = 1;
            if (duration < 1) duration = 7;

            return new SeasonConfig(day, duration, hour);
        }
    }
}
