using System;
using System.Collections.Generic;
using Games.Core.Economy;

namespace Games.Modules.BattlePass
{
    public static class RewardMerger
    {
        public static List<RewardData> Merge(IEnumerable<RewardData> rewards)
        {
            var merged = new List<RewardData>();
            if (rewards == null)
                return merged;

            foreach (RewardData reward in rewards)
            {
                if (reward.amount <= 0)
                    continue;

                int index = IndexOf(merged, reward.itemType);
                if (index < 0)
                {
                    merged.Add(reward);
                    continue;
                }

                int total = (int)Math.Min((long)merged[index].amount + reward.amount, int.MaxValue);
                merged[index] = new RewardData(reward.itemType, total);
            }

            return merged;
        }

        private static int IndexOf(List<RewardData> rewards, ItemType itemType)
        {
            for (int i = 0; i < rewards.Count; i++)
            {
                if (rewards[i].itemType == itemType)
                    return i;
            }

            return -1;
        }
    }
}
