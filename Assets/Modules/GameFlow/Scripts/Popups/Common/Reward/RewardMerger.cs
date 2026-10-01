using System;
using System.Collections.Generic;
using Games.Core.Economy;

namespace Games.Modules.GameFlow
{
    public static class RewardMerger
    {
        /// <summary>
        /// Gộp các reward cùng <see cref="ItemType"/> thành một (200 coin + 300 coin = 500 coin),
        /// giữ thứ tự lần xuất hiện đầu tiên của mỗi loại.
        /// </summary>
        public static RewardData[] Merge(IReadOnlyList<RewardData> rewards)
        {
            if (rewards == null || rewards.Count == 0)
                return Array.Empty<RewardData>();

            var merged = new List<RewardData>(rewards.Count);

            for (int i = 0; i < rewards.Count; i++)
            {
                RewardData reward = rewards[i];
                int index = IndexOfType(merged, reward.itemType);

                if (index < 0)
                {
                    merged.Add(reward);
                    continue;
                }

                // RewardData là struct nên phải ghi đè lại phần tử, không sửa được tại chỗ.
                RewardData existing = merged[index];
                existing.amount += reward.amount;
                merged[index] = existing;
            }

            return merged.ToArray();
        }

        // Danh sách reward luôn rất ngắn (<= vài phần tử) nên quét thẳng, khỏi dựng Dictionary.
        private static int IndexOfType(List<RewardData> merged, ItemType itemType)
        {
            for (int i = 0; i < merged.Count; i++)
            {
                if (merged[i].itemType == itemType)
                    return i;
            }

            return -1;
        }
    }
}
