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

            // Tracker chỉ roll ngày ở đầu session -> chơi vắt qua nửa đêm sẽ đọc phải số hôm qua.
            if (SegmentDayRoll.Ensure(data, now))
                _store.MarkChanged();

            bool isD0 = GetRrDay(data, now) == 0;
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

        private static int GetRrDay(SegmentTrackingData data, DateTime now)
        {
            long installTicks = data.installDayTicks > 0 ? data.installDayTicks : now.Date.Ticks;

            // rrDay âm (đồng hồ kéo lùi) sẽ trùng lastClaimDayIndex mặc định (-1) -> khoá luôn user.
            int rrDay = (now.Date - new DateTime(installTicks)).Days;
            return rrDay > 0 ? rrDay : 0;
        }

        private static double GetPendingSeconds(SegmentTrackingData data, DateTime now)
        {
            if (data.sessionStartTicks <= 0)
                return 0;

            double sec = (now - new DateTime(data.sessionStartTicks)).TotalSeconds;
            return sec > 0 ? sec : 0;
        }

        private static double GetSessionSeconds(SegmentTrackingData data, DateTime now)
        {
            // Một mình sessionStartTicks chỉ đo được thời gian foreground liên tục.
            return data.sessionPlaySeconds + GetPendingSeconds(data, now);
        }

        private static double GetDaySeconds(SegmentTrackingData data, DateTime now)
        {
            // dayPlaySeconds reset theo nửa đêm LOCAL (đồng bộ cổng claim) và đã chứa mọi phần đã
            // flush của hôm nay. KHÔNG dùng playTimes[^1] vì bucket đó theo rrDay/UTC.
            return data.dayPlaySeconds + GetPendingSeconds(data, now);
        }
    }
}