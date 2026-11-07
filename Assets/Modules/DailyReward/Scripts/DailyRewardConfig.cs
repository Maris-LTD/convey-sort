using System;
using System.Collections.Generic;
using Games.Core.Economy;
using UnityEngine;

namespace Games.Modules.DailyReward
{
    [Serializable]
    public class DailyRewardEntry
    {
        public ItemType itemType;
        [Min(1)] public int amount = 1;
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
    }
}
