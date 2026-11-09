using System;

namespace BallSort.Gameplay.FloatingChest
{
    public enum FloatingChestRewardType
    {
        Coin,
        AddSlot,
        RemoveColor,
        Live
    }

    [Serializable]
    public struct FloatingChestReward
    {
        public FloatingChestRewardType type;
        public int amount;

        public FloatingChestReward(FloatingChestRewardType type, int amount)
        {
            this.type = type;
            this.amount = amount;
        }
    }
}
