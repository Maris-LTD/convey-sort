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

            if (SegmentDayRoll.Ensure(data, now))
                _store.MarkChanged();

            bool isD0 = DailyBonusDay.GetRrDay(data, now) == 0;
            DailyBonusThresholds t = config.GetThresholds(isD0);

            double playSessionMin = GetSessionSeconds(data, now) / 60d;
            double playDayMin = GetDaySeconds(data, now) / 60d;

            bool winGroup = playSessionMin >= t.playSessionMinutes || data.winSession >= t.winSession ||
                            playDayMin >= t.playDayMinutes || data.winDay >= t.winDay;

            // loseStreakDay chứ KHÔNG phải lastTryAgainNum: cái sau là counter lifetime, chỉ reset
            // khi user thắng -> tắt app lúc đang thua streak >= 4 là mọi ngày sau popup bắn ngay.
            bool loseGroup = data.loseStreakDay > t.loseStreakSameLevel || data.loseSession > t.loseSession ||
                             data.loseDay > t.loseDay;

            return new DailyBonusEligibilityResult(winGroup || loseGroup, loseGroup);
        }

        private static double GetPendingSeconds(SegmentTrackingData data, DateTime now)
        {
            return SegmentDayRoll.SecondsSinceLocalMidnight(data.sessionStartTicks, now);
        }

        private static double GetSessionSeconds(SegmentTrackingData data, DateTime now)
        {
            // Một mình sessionStartTicks chỉ đo được thời gian foreground liên tục.
            return data.sessionPlaySeconds + GetPendingSeconds(data, now);
        }

        private static double GetDaySeconds(SegmentTrackingData data, DateTime now)
        {
            return data.dayPlaySeconds + GetPendingSeconds(data, now);
        }
    }
}