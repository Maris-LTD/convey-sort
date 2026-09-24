using System;
using System.Collections.Generic;
using Games.Core.Economy;
using UnityEngine;

namespace Games.Modules.MagicStreak
{
    [Serializable]
    public struct MagicStreakReward
    {
        public ItemType itemType;
        public int amount;

        public RewardData ToRewardData() => new(itemType, amount);
    }

    [Serializable]
    public class MagicStreakMilestone
    {
        [Min(1)] public int requiredProgress = 1;
        public List<MagicStreakReward> rewards = new();
    }

    [CreateAssetMenu(fileName = nameof(MagicStreakConfig), menuName = "Games/MagicStreak/" + nameof(MagicStreakConfig))]
    public class MagicStreakConfig : ScriptableObject
    {
        [SerializeField] private int triggerLevel = 20;
        [SerializeField] private int eventDurationHours = 72;
        [SerializeField] private int[] streakMultipliers = { 1, 5, 10, 25, 100 };
        [SerializeField] private List<MagicStreakMilestone> milestones = new();

        public int TriggerLevel => triggerLevel;
        public int EventDurationHours => eventDurationHours;
        public IReadOnlyList<int> StreakMultipliers => streakMultipliers;
        public int MaxStreak => Mathf.Max(1, streakMultipliers.Length);
        public IReadOnlyList<MagicStreakMilestone> Milestones => milestones;

        public int GetMultiplier(int streak)
        {
            if (streakMultipliers.Length == 0)
                return 1;

            int index = Mathf.Clamp(streak - 1, 0, streakMultipliers.Length - 1);
            return streakMultipliers[index];
        }
    }
}
