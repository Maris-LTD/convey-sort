using System;

namespace Games.Modules.Leaderboard
{
    public class WeeklySeasonProvider : ISeasonProvider
    {
        public SeasonInfo GetCurrentSeason()
        {
            return Build(DateTime.UtcNow);
        }

        public SeasonInfo GetSeasonById(long id)
        {
            SeasonConfig config = SeasonConfig.Load();
            DateTime start = new DateTime(id, DateTimeKind.Utc);
            DateTime end = start.AddDays(config.DurationDays).AddSeconds(-1);
            return new SeasonInfo(id, start, end);
        }

        private static SeasonInfo Build(DateTime now)
        {
            SeasonConfig config = SeasonConfig.Load();

            int isoDow = (int)now.DayOfWeek == 0 ? 7 : (int)now.DayOfWeek;
            int offsetDays = (isoDow - config.StartDayOfWeek + 7) % 7;

            DateTime start = new DateTime(
                now.Year, now.Month, now.Day,
                config.StartHour, 0, 0,
                DateTimeKind.Utc).AddDays(-offsetDays);

            if (now < start)
                start = start.AddDays(-config.DurationDays);

            DateTime end = start.AddDays(config.DurationDays).AddSeconds(-1);

            return new SeasonInfo(start.Ticks, start, end);
        }
    }
}
