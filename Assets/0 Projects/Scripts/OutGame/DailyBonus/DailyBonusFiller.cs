using System.Collections.Generic;
using BallSort.Gameplay;
using fbg;
using MNV;
using Unity.VisualScripting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace _0_Projects.Scripts.OutGame.DailyBonus
{
    public class DailyBonusFiller
    {
        public const int SlotCount = 8;

        public List<RewardData> Build(DailyBonusConfig config, int count = SlotCount)
        {
            List<RewardData> pool = config.GetFillerPool();
            Shuffle(pool);
            if (pool.Count > count)
            {
                pool.RemoveRange(count, pool.Count - count);
            }
            else if (pool.Count < count)
            {
                Debug.LogWarning($"[DailyBonus] : chi co {pool.Count} qua.");
            }

            return pool;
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