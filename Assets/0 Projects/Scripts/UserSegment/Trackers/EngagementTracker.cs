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

            SegmentDayRoll.Ensure(data, now);

            if (IsNewSession(data, now))
            {
                EnsureToday(data, now);
                data.sessionTotal++;
                data.sessionsByDays[^1]++;

                data.winSession = 0;
                data.loseSession = 0;
                data.sessionPlaySeconds = 0;
            }

            data.sessionStartTicks = now.Ticks;
        }

        public void OnSessionEnd()
        {
            var data = _store.Data;
            var now = DateTime.UtcNow;

            if (data.sessionStartTicks != 0)
            {
                var seconds = (long)(now - new DateTime(data.sessionStartTicks)).TotalSeconds;
                if (seconds > 0 && data.playTimes.Count > 0)
                    data.playTimes[^1] += seconds; // analytics chạy trục rrDay/UTC: cộng full, không cắt
                
                SegmentDayRoll.Ensure(data, now);

                long todaySeconds = SegmentDayRoll.SecondsSinceLocalMidnight(data.sessionStartTicks, now);
                if (todaySeconds > 0)
                {
                    // Play-time theo ngày local cho Daily Bonus (reset ở SegmentDayRoll).
                    data.dayPlaySeconds += todaySeconds;

                    // sessionStartTicks bị stamp lại ở mỗi lần resume, không cộng dồn ở đây thì
                    // play-time/session bị cắt về 0 sau mỗi lần user rời app một lát.
                    data.sessionPlaySeconds += todaySeconds;
                }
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
            // winDay/loseDay/dayPlaySeconds KHÔNG reset ở đây nữa: chúng theo ngày LOCAL
            // (SegmentDayRoll) để đồng bộ cổng claim của Daily Bonus, còn block này
            // theo rrDay/UTC cho analytics.
        }
    }
}
