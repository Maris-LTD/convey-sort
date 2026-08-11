using System.Collections.Generic;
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
        /// </summary>
        public List<RewardData> Build(DailyBonusConfig config, IReadOnlyList<RewardData> mainGifts,
            int count = SlotCount)
        {
            List<RewardData> pool = config.GetFillerPool();
            List<RewardData> slots = new(pool.Count);

            foreach (RewardData entry in pool)
            {
                if (MatchesAny(entry, mainGifts) || MatchesAny(entry, slots))
                    continue;

                slots.Add(entry);
            }

            Shuffle(slots);

            if (slots.Count > count)
            {
                slots.RemoveRange(count, slots.Count - count);
                return slots;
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

        private static void Shuffle(List<RewardData> pool)
        {
            for (int i = pool.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }
        }
    }
}
