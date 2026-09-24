using System;
using System.Globalization;

namespace Games.Modules.BattlePass
{
    public readonly struct BattlePassSeason : IEquatable<BattlePassSeason>
    {
        public const int None = 0;

        private const int MinYear = 1;
        private const int MaxYear = 9999;

        public int Id { get; }
        public DateTime Start { get; }
        public DateTime EndExclusive { get; }

        private BattlePassSeason(int year, int month, DateTimeKind kind)
        {
            Id = year * 100 + month;
            Start = new DateTime(year, month, 1, 0, 0, 0, kind);
            EndExclusive = year == MaxYear && month == 12
                ? DateTime.SpecifyKind(DateTime.MaxValue, kind)
                : Start.AddMonths(1);
        }

        public int Year => Id / 100;
        public int Month => Id % 100;
        public TimeSpan Duration => EndExclusive - Start;
        public DateTime LastMoment => EndExclusive.AddTicks(-1);

        public static BattlePassSeason At(DateTime time) => new(time.Year, time.Month, time.Kind);

        public static bool IsValidId(int id)
        {
            int year = id / 100;
            int month = id % 100;
            return year >= MinYear && year <= MaxYear && month >= 1 && month <= 12;
        }

        public static bool TryFromId(int id, out BattlePassSeason season, DateTimeKind kind = DateTimeKind.Local)
        {
            season = default;
            if (!IsValidId(id))
                return false;

            season = new BattlePassSeason(id / 100, id % 100, kind);
            return true;
        }

        public bool Contains(DateTime time) => time >= Start && time < EndExclusive;

        public bool HasEndedAt(DateTime time) => time >= EndExclusive;

        public TimeSpan RemainingAt(DateTime now)
        {
            if (now >= EndExclusive)
                return TimeSpan.Zero;

            return EndExclusive - now;
        }

        public bool TryGetNext(out BattlePassSeason next)
        {
            next = default;
            if (Year == MaxYear && Month == 12)
                return false;

            next = At(EndExclusive);
            return true;
        }

        public bool TryGetPrevious(out BattlePassSeason previous)
        {
            previous = default;
            if (Year == MinYear && Month == 1)
                return false;

            previous = At(Start.AddTicks(-1));
            return true;
        }

        public bool Equals(BattlePassSeason other) => Id == other.Id;

        public override bool Equals(object obj) => obj is BattlePassSeason other && Equals(other);

        public override int GetHashCode() => Id;

        public override string ToString() => Id.ToString(CultureInfo.InvariantCulture);
    }
}
