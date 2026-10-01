using System.Collections.Generic;
using Games.Core.Economy;
using UnityEngine;

namespace Games.Modules.MagicStreak
{
    public class MagicStreakRewardController
    {
        private readonly MagicStreakRewardConfig _config;
        private readonly MagicStreakSave _save = new();

        public MagicStreakRewardController(MagicStreakRewardConfig config)
        {
            _config = config;
        }

        public int GetNextClaimableMilestone()
        {
            int claimedCount = _save.ClaimedMilestones;
            if (claimedCount >= _config.GetTotalMilestones())
                return -1;
            return claimedCount;
        }

        public List<int> GetClaimableMilestones(int currentProgress)
        {
            var claimable = new List<int>();
            int claimedCount = _save.ClaimedMilestones;
            int accumulatedProgress = currentProgress;

            for (int i = claimedCount; i < _config.GetTotalMilestones(); i++)
            {
                int requiredProgress = _config.GetProgressForMilestone(i);
                if (accumulatedProgress >= requiredProgress)
                {
                    claimable.Add(i);
                    accumulatedProgress -= requiredProgress;
                }
                else
                {
                    break;
                }
            }

            return claimable;
        }

        public List<RewardData> ClaimAllAvailable(int currentProgress)
        {
            var claimable = GetClaimableMilestones(currentProgress);
            return claimable.Count == 0
                ? new List<RewardData>()
                : ClaimUpTo(claimable[^1], currentProgress);
        }

        public List<RewardData> ClaimUpTo(int targetIndex, int currentProgress)
        {
            var claimable = GetClaimableMilestones(currentProgress);
            if (!claimable.Contains(targetIndex))
                return new List<RewardData>();

            var allRewards = new List<RewardData>();
            int usedProgress = 0;

            foreach (int milestoneIdx in claimable)
            {
                if (milestoneIdx > targetIndex)
                    break;

                allRewards.AddRange(_config.GetRewardsForMilestone(milestoneIdx));
                usedProgress += _config.GetProgressForMilestone(milestoneIdx);
                _save.ClaimedMilestones = milestoneIdx + 1;
            }

            _save.Progress = Mathf.Max(0, currentProgress - usedProgress);
            _save.Save();

            return allRewards;
        }

        public void Reset()
        {
            _save.ClaimedMilestones = 0;
            _save.Progress = 0;
            _save.Save();
        }

        public int GetTotalMilestones() => _config.GetTotalMilestones();

        public int GetProgressForMilestone(int index) => _config.GetProgressForMilestone(index);

        public List<RewardData> GetRewardsForMilestone(int index) => _config.GetRewardsForMilestone(index);

        public bool IsClaimed(int index) => index < _save.ClaimedMilestones;

        public bool IsClaimable(int index, int currentProgress) =>
            GetClaimableMilestones(currentProgress).Contains(index);

        /// <summary>
        /// Fill (0..1) của đoạn tiến trình dẫn TỚI mốc towardIndex (thanh bar liên tục).
        /// - Đã vượt qua mốc đó (towardIndex &lt; claimed) → 1
        /// - Đang tiến tới mốc đó (mốc kế claimable) → currentProgress / required
        /// - Chưa tới → 0
        /// Dùng cho cell i (towardIndex = i + 1) — bar của cell i nối lên cell i + 1.
        /// </summary>
        public float GetSegmentFill(int towardIndex, int currentProgress)
        {
            int claimedCount = _save.ClaimedMilestones;
            var maxProgress = claimedCount;
            var current = currentProgress;
            for (var i = claimedCount; i < _config.GetTotalMilestones(); i++)
            {
                if (current >= _config.GetProgressForMilestone(i))
                {
                    maxProgress++;
                    current -= _config.GetProgressForMilestone(i);
                }
            }

            if (towardIndex < maxProgress)
                return 1f;

            if (towardIndex > maxProgress)
                return 0f;

            int required = _config.GetProgressForMilestone(towardIndex);
            return required > 0 ? Mathf.Clamp01((float)current / required) : 1f;
        }
    }

    public class MagicStreakRewardConfig
    {
        private readonly List<int> _requiredProgress = new();
        private readonly List<List<RewardData>> _rewards = new();

        public MagicStreakRewardConfig(IReadOnlyList<MagicStreakMilestone> milestones)
        {
            if (milestones == null)
                return;

            foreach (MagicStreakMilestone milestone in milestones)
            {
                var rewards = new List<RewardData>();
                if (milestone.rewards != null)
                {
                    foreach (MagicStreakReward reward in milestone.rewards)
                        rewards.Add(reward.ToRewardData());
                }

                _requiredProgress.Add(milestone.requiredProgress);
                _rewards.Add(rewards);
            }
        }

        public int GetTotalMilestones() => _requiredProgress.Count;

        public int GetProgressForMilestone(int index)
        {
            if (index < 0 || index >= _requiredProgress.Count)
                return 0;
            return _requiredProgress[index];
        }

        public List<RewardData> GetRewardsForMilestone(int index)
        {
            if (index < 0 || index >= _rewards.Count)
                return new List<RewardData>();
            return _rewards[index];
        }
    }
}
