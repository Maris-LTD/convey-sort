using System.Collections.Generic;
using MNV;
using UnityEngine;

namespace BallSort.MagicStreak
{
    public class MagicStreakRewardController
    {
        private readonly MagicStreakRewardConfig _config;

        public MagicStreakRewardController(MagicStreakRewardConfig config)
        {
            _config = config;
        }

        public int GetNextClaimableMilestone()
        {
            int claimedCount = UserData.Data.magicStreakClaimedMilestones;
            if (claimedCount >= _config.GetTotalMilestones())
                return -1;
            return claimedCount;
        }

        public List<int> GetClaimableMilestones(int currentProgress)
        {
            var claimable = new List<int>();
            int claimedCount = UserData.Data.magicStreakClaimedMilestones;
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
                : ClaimUpTo(claimable[claimable.Count - 1], currentProgress);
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
                UserData.Data.magicStreakClaimedMilestones = milestoneIdx + 1;
            }

            UserData.Data.magicStreakProgress = Mathf.Max(0, currentProgress - usedProgress);
            UserData.Save();

            return allRewards;
        }

        public void Reset()
        {
            UserData.Data.magicStreakClaimedMilestones = 0;
            UserData.Data.magicStreakProgress = 0;
            UserData.Save();
        }

        public int GetTotalMilestones() => _config.GetTotalMilestones();

        public int GetProgressForMilestone(int index) => _config.GetProgressForMilestone(index);

        public List<RewardData> GetRewardsForMilestone(int index) => _config.GetRewardsForMilestone(index);

        public bool IsClaimed(int index) => index < UserData.Data.magicStreakClaimedMilestones;

        public bool IsClaimable(int index, int currentProgress) =>
            GetClaimableMilestones(currentProgress).Contains(index);

        /// <summary>
        /// Fill (0..1) của đoạn tiến trình dẫn TỚI mốc towardIndex (thanh bar liên tục).
        /// - Đã vượt qua mốc đó (towardIndex &lt; claimed) → 1
        /// - Đang tiến tới mốc đó (mốc kế claimable) → currentProgress / required
        /// - Chưa tới → 0
        /// Dùng cho: fake cell (towardIndex = 0), cell i (towardIndex = i + 1).
        /// </summary>
        public float GetSegmentFill(int towardIndex, int currentProgress)
        {
            int claimedCount = UserData.Data.magicStreakClaimedMilestones;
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
}
