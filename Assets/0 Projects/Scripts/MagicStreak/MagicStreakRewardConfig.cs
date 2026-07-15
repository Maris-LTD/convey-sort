using System.Collections.Generic;
using MNV;

namespace BallSort.MagicStreak
{
    public class MagicStreakRewardItem
    {
        public int requiredProgress;
        public List<RewardData> rewards = new();
    }

    public class MagicStreakRewardConfig
    {
        private readonly List<MagicStreakRewardItem> _milestones;

        public MagicStreakRewardConfig(List<MagicStreakRewardItem> milestones)
        {
            _milestones = milestones ?? new List<MagicStreakRewardItem>();
        }

        public int GetTotalMilestones() => _milestones.Count;

        public int GetProgressForMilestone(int index)
        {
            if (index < 0 || index >= _milestones.Count)
                return 0;
            return _milestones[index].requiredProgress;
        }

        public List<RewardData> GetRewardsForMilestone(int index)
        {
            if (index < 0 || index >= _milestones.Count)
                return new List<RewardData>();
            return _milestones[index].rewards;
        }
    }
}
