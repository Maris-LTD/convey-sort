using System;

namespace BallSort.OutGame
{
    [Serializable]
    public class DailyBonusSaveData
    {
        public int lastClaimDayIndex = -1; // -1 : chua claim
        public long lastClaimUtcTicks;
        public int totalClaimed;          // so ngay da nhan, cap boi DailyBonusConfig.MaxClaimDays

        public bool HasClaimedToday(int todayDayIndex) => lastClaimDayIndex == todayDayIndex;

        public bool HasClaimedAllDays(int maxClaimDays) => totalClaimed >= maxClaimDays;

        public void MarkClaimed(int todayDayIndex, long nowUtcTicks)
        {
            lastClaimDayIndex = todayDayIndex;
            lastClaimUtcTicks = nowUtcTicks;
            totalClaimed++;
        }
    }
}