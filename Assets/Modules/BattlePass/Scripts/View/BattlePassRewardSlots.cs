using System.Collections.Generic;
using Games.Core.Economy;

namespace Games.Modules.BattlePass
{
    public static class BattlePassRewardSlots
    {
        public static readonly ItemType[] Types =
        {
            ItemType.Coin, ItemType.Live, ItemType.Booster1, ItemType.Booster2, ItemType.Booster3, ItemType.Booster4
        };

        public static bool TryFind(IReadOnlyList<RewardData> rewards, int slot, out RewardData reward)
        {
            if (rewards != null && slot >= 0 && slot < Types.Length)
            {
                for (int i = 0; i < rewards.Count; i++)
                {
                    if (rewards[i].itemType != Types[slot])
                        continue;

                    reward = rewards[i];
                    return true;
                }
            }

            reward = default;
            return false;
        }

        public static int CountTypes(IReadOnlyList<RewardData> rewards)
        {
            int count = 0;
            for (int slot = 0; slot < Types.Length; slot++)
            {
                if (TryFind(rewards, slot, out _))
                    count++;
            }

            return count;
        }
    }
}
