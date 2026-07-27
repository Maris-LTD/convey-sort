using System;

namespace BallSort.OutGame
{
    [Serializable]
    public class DailyBonusSaveData
    {
        public int lastClaimDayIndex = -1; // -1 : chua claim
        public long lastClaimUtcTicks;
        //  public int totalClaimed;

        public bool HasClaimedToday(int todayDayIndex) => lastClaimDayIndex == todayDayIndex;

        public void MarkClaimed(int todayDayIndex, long nowUtcTicks)
        {
            lastClaimDayIndex = todayDayIndex;
            lastClaimUtcTicks = nowUtcTicks; 
            // totalClaimed++;
        }
    }
}