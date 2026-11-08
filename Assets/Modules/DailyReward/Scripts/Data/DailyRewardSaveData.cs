using System;

namespace Games.Modules.DailyReward
{
    [Serializable]
    public class DailyRewardSaveData
    {
        public int claimedDays;
        public long lastClaimUtcTicks;
        public long cycleStartUtcTicks;
        public long lastAutoShowUtcTicks;
    }
}
