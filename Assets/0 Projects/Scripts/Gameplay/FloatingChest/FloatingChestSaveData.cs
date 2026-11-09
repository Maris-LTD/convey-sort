using System;

namespace BallSort.Gameplay.FloatingChest
{
    [Serializable]
    public class FloatingChestSaveData
    {
        public string lastClaimDate = string.Empty;
        public int claimsToday;
        public long nextAvailableUtcTicks;
    }
}
