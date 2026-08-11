using System;

namespace BallSort.UserSegment
{
    /// <summary>
    /// Mọi nơi đọc winDay/loseDay/dayPlaySeconds/loseStreakDay phải gọi <see cref="Ensure"/>
    /// trước, nếu không sẽ đọc phải số của ngày hôm trước.
    /// </summary>
    public static class SegmentDayRoll
    {
        /// <summary>Trả về true nếu vừa roll sang ngày mới — caller cần persist.</summary>
        public static bool Ensure(SegmentTrackingData data, DateTime nowUtc)
        {
            long todayLocalTicks = nowUtc.ToLocalTime().Date.Ticks;
            if (data.dailyDayLocalTicks == todayLocalTicks)
                return false;

            data.dailyDayLocalTicks = todayLocalTicks;
            data.winDay = 0;
            data.loseDay = 0;
            data.dayPlaySeconds = 0;
            data.loseStreakDay = 0;
            return true;
        }
    }
}
