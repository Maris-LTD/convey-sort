using System;

namespace Games.Modules.BattlePass
{
    public sealed class SeasonCalendar
    {
        private readonly IBattlePassClock _clock;

        public SeasonCalendar(IBattlePassClock clock)
        {
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public DateTime Now => _clock.Now;

        public BattlePassSeason Current => BattlePassSeason.At(_clock.Now);

        public int CurrentId => Current.Id;

        public TimeSpan Remaining
        {
            get
            {
                DateTime now = _clock.Now;
                return BattlePassSeason.At(now).RemainingAt(now);
            }
        }

        public bool IsCurrent(int seasonId) => seasonId == CurrentId;

        public bool IsPast(int seasonId) => BattlePassSeason.IsValidId(seasonId) && seasonId < CurrentId;

        public bool IsFuture(int seasonId) => BattlePassSeason.IsValidId(seasonId) && seasonId > CurrentId;

        public bool TryGetSeason(int seasonId, out BattlePassSeason season) =>
            BattlePassSeason.TryFromId(seasonId, out season, _clock.Now.Kind);
    }
}
