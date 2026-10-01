using System;

namespace Games.Modules.Leaderboard
{
    public readonly struct SeasonInfo
    {
        public readonly long Id;
        public readonly DateTime StartUtc;
        public readonly DateTime EndUtc;

        public SeasonInfo(long id, DateTime startUtc, DateTime endUtc)
        {
            Id = id;
            StartUtc = startUtc;
            EndUtc = endUtc;
        }

        public TimeSpan TimeLeft => EndUtc - DateTime.UtcNow;
        public bool IsActive => DateTime.UtcNow >= StartUtc && DateTime.UtcNow <= EndUtc;
    }
}
