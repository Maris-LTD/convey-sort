using System;

namespace BallSort.UserSegment
{
    public class EngagementTracker
    {
        private const double SessionMergeMinutes = 5d;

        private readonly ISegmentTrackingStore _store;

        public EngagementTracker(ISegmentTrackingStore store)
        {
            _store = store;
        }

        public void OnSessionStart()
        {
            var data = _store.Data;
            var now = DateTime.UtcNow;

            if (data.installDayTicks == 0)
                data.installDayTicks = now.Date.Ticks;

            if (IsNewSession(data, now))
            {
                EnsureToday(data, now);
                data.sessionTotal++;
                data.sessionsByDays[^1]++;

                data.winSession = 0;
                data.loseSession = 0;
            }

            data.sessionStartTicks = now.Ticks;
        }

        public void OnSessionEnd()
        {
            var data = _store.Data;
            var now = DateTime.UtcNow;

            if (data.sessionStartTicks != 0 && data.playTimes.Count > 0)
            {
                var seconds = (long)(now - new DateTime(data.sessionStartTicks)).TotalSeconds;
                if (seconds > 0)
                    data.playTimes[^1] += seconds;
            }

            data.lastPauseTicks = now.Ticks;
            data.sessionStartTicks = 0;
        }

        public void OnMatchStart()
        {
            _store.Data.matchPlayNum++;
        }

        private static bool IsNewSession(SegmentTrackingData data, DateTime now)
        {
            if (data.lastPauseTicks == 0)
                return true;

            return (now - new DateTime(data.lastPauseTicks)).TotalMinutes >= SessionMergeMinutes;
        }

        private static void EnsureToday(SegmentTrackingData data, DateTime now)
        {
            int rrDay = (now.Date - new DateTime(data.installDayTicks)).Days;

            if (data.loginDays.Count > 0 && data.loginDays[^1] == rrDay)
                return;

            data.loginDays.Add(rrDay);
            data.sessionsByDays.Add(0);
            data.playTimes.Add(0);
            data.dayTotal++;
            
            data.winDay = 0;
            data.loseDay = 0;
        }
    }
}
