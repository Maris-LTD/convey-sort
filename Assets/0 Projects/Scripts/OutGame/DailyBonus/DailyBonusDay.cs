using System;
using BallSort.UserSegment;

namespace _0_Projects.Scripts.OutGame.DailyBonus
{
    public static class DailyBonusDay
    {
        public static int GetRrDay(SegmentTrackingData data, DateTime nowUtc)
        {
            long installTicks = data.installDayTicks > 0 ? data.installDayTicks : nowUtc.Date.Ticks;

            // rrDay âm (đồng hồ kéo lùi) sẽ trùng lastClaimDayIndex mặc định (-1) -> khoá luôn user.
            int rrDay = (nowUtc.Date - new DateTime(installTicks)).Days;
            return rrDay > 0 ? rrDay : 0;
        }
    }
}