using System;
using System.Collections.Generic;
using BallSort.OutGame;
using MNV;
using UnityEngine;

namespace _0_Projects.Scripts.OutGame.DailyBonus
{
    [Serializable]
    public class DailyBonusRewardEntry
    {
        public ItemType itemType;
        public int amount;

        public RewardData ToReward() => new(itemType, amount);
    }

    public class DailyBonusConfig : MonoBehaviour
    {
        [Header("Config")] [SerializeField] private int startAtLevel = 15;

        [SerializeField] private int maxClaimDays = 15;

        [SerializeField] private DailyBonusThresholds d0Thresholds = DailyBonusThresholds.DefaultD0();
        [SerializeField] private DailyBonusThresholds d1PlusThresholds = DailyBonusThresholds.DefaultD1Plus();

        [SerializeField] private List<DailyBonusRewardEntry> fillerPool = new();

        [Header("Debug")]
        [SerializeField] private bool debugAlwaysShow;

        [Tooltip("Ép ra case exception (2 quà: unlimited life + booster/coin) để test, " +
                 "bỏ qua điều kiện lose-group và ngưỡng coin/booster.")]
        [SerializeField] private bool debugForceExceptionCase;

        public int StartAtLevel => startAtLevel;

        // = 0 thì HasClaimedAllDays luôn true -> popup không bao giờ hiện và chết âm thầm.
        public int MaxClaimDays => Mathf.Max(1, maxClaimDays);
        public bool DebugAlwaysShow => debugAlwaysShow;
        public bool DebugForceExceptionCase => debugForceExceptionCase;
        
        public DailyBonusThresholds GetThresholds(bool isD0)=> isD0? d0Thresholds : d1PlusThresholds;

        public List<RewardData> GetFillerPool()
        {
            List<RewardData> result = new(fillerPool.Count);
            foreach (var entry in fillerPool)
            {
                result.Add(entry.ToReward());
            }
            return result;
        }

    }
}