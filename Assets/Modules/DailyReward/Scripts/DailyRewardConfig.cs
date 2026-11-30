using System;
using System.Collections.Generic;
using Games.Core.Economy;
using UnityEngine;

namespace Games.Modules.DailyReward
{
    [Serializable]
    public class DailyRewardBundleItem
    {
        public ItemType itemType;
        [Min(1)] public int amount = 1;
    }

    [Serializable]
    public class DailyRewardEntry
    {
        public ItemType itemType;
        [Min(1)] public int amount = 1;
        public Sprite icon;
        public string rewardName;
        public List<DailyRewardBundleItem> extraRewards = new();
    }

    [CreateAssetMenu(fileName = nameof(DailyRewardConfig), menuName = "Games/DailyReward/" + nameof(DailyRewardConfig))]
    public class DailyRewardConfig : ScriptableObject
    {
        [Header("Cycle")]
        [SerializeField, Min(1)] private int cycleDays = 7;
        [SerializeField, Min(1)] private int startAtLevel = 1;

        [Header("Rewards (index = day in cycle)")]
        [SerializeField] private List<DailyRewardEntry> rewards = new();

        public int CycleDays => Mathf.Max(1, cycleDays);
        public int StartAtLevel => Mathf.Max(0, startAtLevel);
        public IReadOnlyList<DailyRewardEntry> Rewards => rewards;

        public void SetCycleConfig(int days, int unlockLevel)
        {
            cycleDays = Mathf.Max(1, days);
            startAtLevel = Mathf.Max(0, unlockLevel);
        }

        public void SetRewards(IEnumerable<DailyRewardEntry> entries)
        {
            rewards = entries != null ? new List<DailyRewardEntry>(entries) : new List<DailyRewardEntry>();
        }
    }
}
