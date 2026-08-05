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

            RollDailyBonusLocalDay(data, now);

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

            if (data.sessionStartTicks != 0)
            {
                var seconds = (long)(now - new DateTime(data.sessionStartTicks)).TotalSeconds;
                if (seconds > 0)
                {
                    if (data.playTimes.Count > 0)
                        data.playTimes[^1] += seconds;

                    // Play-time theo ngày local cho Daily Bonus (reset ở RollDailyBonusLocalDay).
                    data.dayPlaySeconds += seconds;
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
            // (RollDailyBonusLocalDay) để đồng bộ cổng claim của Daily Bonus, còn block này
            // theo rrDay/UTC cho analytics.
        }

        /// <summary>
        /// Reset các bộ đếm "trong ngày" của Daily Bonus (winDay/loseDay/dayPlaySeconds) theo
        /// mốc nửa đêm LOCAL, khớp với cổng claim (<see cref="BallSort.OutGame.DailyBonusSaveData"/>
        /// cũng dùng local date). Tách khỏi rrDay/UTC — rrDay chỉ dùng cho analytics & phân loại D0/D1.
        /// Cadence reset = đầu session (giống EnsureToday cũ), chỉ khác mốc là local thay vì UTC.
        /// </summary>
        private static void RollDailyBonusLocalDay(SegmentTrackingData data, DateTime nowUtc)
        {
            long todayLocalTicks = nowUtc.ToLocalTime().Date.Ticks;
            if (data.dailyDayLocalTicks == todayLocalTicks)
                return;

            data.dailyDayLocalTicks = todayLocalTicks;
            data.winDay = 0;
            data.loseDay = 0;
            data.dayPlaySeconds = 0;
        }
    }
}
