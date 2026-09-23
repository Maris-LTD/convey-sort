using System.Collections.Generic;
using Games.Core.Economy;
using MNV;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace _0_Projects.Scripts.OutGame.DailyBonus
{
    public class DailyBonusFiller
    {
        public const int SlotCount = 8;

        /// <summary>
        /// 8 slot thua. Spec §4: các slot không trùng nhau và không trùng quà chính, nếu không
        /// thì ô thắng và một ô thua hiện đúng cùng một món.
        /// Bốc theo weight nhưng KHÔNG hoàn lại: mức nào weight cao thì dễ lọt vào 8 ô hơn,
        /// mà 8 ô vẫn đảm bảo khác nhau.
        /// </summary>
        public List<RewardData> Build(DailyBonusConfig config, IReadOnlyList<RewardData> mainGifts,
            int count = SlotCount)
        {
            List<DailyBonusPoolEntry> pool = config.GetFillerPool();

            List<DailyBonusPoolEntry> candidates = new(pool.Count);
            int totalWeight = 0;

            foreach (DailyBonusPoolEntry entry in pool)
            {
                // Bỏ quà chính, và bỏ dòng config bị khai trùng (cùng itemType + amount).
                if (MatchesAny(entry.Reward, mainGifts) || ContainsReward(candidates, entry.Reward))
                    continue;

                candidates.Add(entry);
                totalWeight += entry.Weight;
            }

            List<RewardData> slots = new(count);
            while (slots.Count < count && candidates.Count > 0)
            {
                int index = PickWeighted(candidates, totalWeight);
                slots.Add(candidates[index].Reward);
                totalWeight -= candidates[index].Weight;
                candidates.RemoveAt(index);
            }

            if (slots.Count == count || slots.Count == 0)
                return slots;

            // Không đủ món để mỗi slot một loại -> phải lặp, vì RevealSequence cần đúng số phần tử.
            Debug.LogWarning($"[DailyBonus] fillerPool chỉ còn {slots.Count} quà khác quà chính " +
                             $"cho {count} slot -> phải lặp lại. Nên thêm dòng vào fillerPool.");

            for (int i = 0; slots.Count < count; i++)
                slots.Add(slots[i]);

            return slots;
        }

        private static int PickWeighted(List<DailyBonusPoolEntry> candidates, int totalWeight)
        {
            if (totalWeight <= 0)
                return Random.Range(0, candidates.Count);

            int roll = Random.Range(0, totalWeight);
            for (int i = 0; i < candidates.Count; i++)
            {
                roll -= candidates[i].Weight;
                if (roll < 0)
                    return i;
            }

            return candidates.Count - 1;
        }

        private static bool ContainsReward(List<DailyBonusPoolEntry> entries, RewardData reward)
        {
            foreach (DailyBonusPoolEntry entry in entries)
            {
                if (entry.Reward.itemType == reward.itemType && entry.Reward.amount == reward.amount)
                    return true;
            }

            return false;
        }

        private static bool MatchesAny(RewardData entry, IReadOnlyList<RewardData> rewards)
        {
            if (rewards == null)
                return false;

            foreach (RewardData reward in rewards)
            {
                if (reward.itemType == entry.itemType && reward.amount == entry.amount)
                    return true;
            }

            return false;
        }
    }
}