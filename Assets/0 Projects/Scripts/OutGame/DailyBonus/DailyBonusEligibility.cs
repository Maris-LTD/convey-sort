using System;
using BallSort.OutGame;
using BallSort.UserSegment;

namespace _0_Projects.Scripts.OutGame.DailyBonus
{
    public readonly struct DailyBonusEligibilityResult
    {
        public readonly bool Eligible;
        public readonly bool IsException;

        public DailyBonusEligibilityResult(bool eligible, bool isException)
        {
            Eligible = eligible;
            IsException = isException;
        }
    }

    public class DailyBonusEligibility
    {
        public readonly ISegmentTrackingStore _store;

        private DateTime NowUtc => DateTime.UtcNow;

        public DailyBonusEligibility(ISegmentTrackingStore store)
        {
            _store = store;
        }

        public DailyBonusEligibilityResult Check(DailyBonusConfig config)
        {
            var data = _store.Data;
            var now = NowUtc;

            bool isD0 = GetRrDay(data, now) == 0;
            DailyBonusThresholds t = config.GetThresholds(isD0);

            double playSessionMin = GetSessionSeconds(data, now) / 60d;
            double playDayMin = GetDaySeconds(data, now) / 60d;

            bool winGroup = playSessionMin >= t.playSessionMinutes || data.winSession >= t.winSession ||
                            playDayMin >= t.playDayMinutes || data.winDay >= t.winDay;

            bool loseGroup = data.lastTryAgainNum > t.loseStreakSameLevel || data.loseSession > t.loseSession ||
                             data.loseDay > t.loseDay;

            return new DailyBonusEligibilityResult(winGroup || loseGroup, loseGroup);
        }

        private static int GetRrDay(SegmentTrackingData data, DateTime now)
        {
            long installTicks = data.installDayTicks > 0 ? data.installDayTicks : now.Date.Ticks;

            return (now.Date - new DateTime(installTicks)).Days;
        }

        private static double GetSessionSeconds(SegmentTrackingData data, DateTime now)
        {
            if (data.sessionStartTicks <= 0)
                return 0;

            double sec = (now - new DateTime(data.sessionStartTicks)).TotalSeconds;
            return sec > 0 ? sec : 0;
        }

        private static double GetDaySeconds(SegmentTrackingData data, DateTime now)
        {
            // dayPlaySeconds reset theo nửa đêm LOCAL (đồng bộ cổng claim), cộng phần session
            // đang chạy chưa flush. KHÔNG dùng playTimes[^1] nữa vì bucket đó theo rrDay/UTC.
            return data.dayPlaySeconds + GetSessionSeconds(data, now);
        }
    }
}