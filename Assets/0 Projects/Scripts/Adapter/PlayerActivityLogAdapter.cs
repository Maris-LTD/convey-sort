using System;
using BallSort.UserSegment;
using Games.Core.Services;

namespace BallSort
{
    public class PlayerActivityLogAdapter : IPlayerActivityLog
    {
        private readonly ISegmentTrackingStore _store;

        public PlayerActivityLogAdapter(ISegmentTrackingStore store)
        {
            _store = store;
        }

        public int DaysSinceInstall => DaysSince(_store.Data, DateTime.UtcNow);

        public PlayerActivitySnapshot Capture()
        {
            SegmentTrackingData data = _store.Data;
            DateTime now = DateTime.UtcNow;

            if (SegmentDayRoll.Ensure(data, now))
                _store.MarkChanged();

            double pendingSeconds = SegmentDayRoll.SecondsSinceLocalMidnight(data.sessionStartTicks, now);

            return new PlayerActivitySnapshot(
                DaysSince(data, now),
                data.sessionPlaySeconds + pendingSeconds,
                data.dayPlaySeconds + pendingSeconds,
                data.winSession,
                data.winDay,
                data.loseSession,
                data.loseDay,
                data.loseStreakDay);
        }

        private static int DaysSince(SegmentTrackingData data, DateTime nowUtc)
        {
            long installTicks = data.installDayTicks > 0 ? data.installDayTicks : nowUtc.Date.Ticks;
            int days = (nowUtc.Date - new DateTime(installTicks)).Days;
            return days > 0 ? days : 0;
        }
    }
}
