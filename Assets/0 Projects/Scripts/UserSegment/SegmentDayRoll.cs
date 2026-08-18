using System;

namespace BallSort.UserSegment
{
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
            
            data.winSession = 0;
            data.loseSession = 0;
            data.sessionPlaySeconds = 0;
            return true;
        }

        /// <summary>Ticks (UTC) của mốc 00:00 theo NGÀY LỊCH LOCAL chứa <paramref name="nowUtc"/>.</summary>
        public static long LocalMidnightUtcTicks(DateTime nowUtc)
        {
            return DateTime.SpecifyKind(nowUtc, DateTimeKind.Utc).ToLocalTime().Date.ToUniversalTime().Ticks;
        }
        
        public static long SecondsSinceLocalMidnight(long startUtcTicks, DateTime nowUtc)
        {
            if (startUtcTicks <= 0)
                return 0;

            long midnightTicks = LocalMidnightUtcTicks(nowUtc);
            long fromTicks = startUtcTicks > midnightTicks ? startUtcTicks : midnightTicks;

            long seconds = (nowUtc.Ticks - fromTicks) / TimeSpan.TicksPerSecond;
            return seconds > 0 ? seconds : 0;
        }
    }
}