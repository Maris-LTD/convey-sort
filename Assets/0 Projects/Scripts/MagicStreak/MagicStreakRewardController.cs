using System.Collections.Generic;
using Games.Core.Economy;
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
        /// Dùng cho cell i (towardIndex = i + 1) — bar của cell i nối lên cell i + 1.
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

    public class MagicStreakRewardConfigFactory
    {
        public MagicStreakRewardConfig Create()
        {
            var milestones = new List<MagicStreakRewardItem>
            {
#if UNITY_EDITOR
                // Mốc 1-5
                M(5, RewardData.Live(30)),
                M(50, RewardData.Coin(100)),
                M(50, RewardData.Live(30)),
                M(50, RewardData.Coin(200)),
                M(50, RewardData.Live(60)),

                // Mốc 6-10
                M(50, RewardData.Booster1(1)),
                M(50, RewardData.Coin(300)),
                M(50, RewardData.Live(60)),
                M(50, RewardData.Coin(400)),
                M(50, RewardData.Live(120)),

                // Mốc 11-15
                M(50, RewardData.Booster2(2)),
                M(50, RewardData.Live(120)),
                M(50, RewardData.Booster3(2)),
                M(50, RewardData.Coin(2000)),
                M(50, RewardData.Live(180)),

                // Mốc 16-20
                M(50, RewardData.Coin(500)),
                M(50, RewardData.Booster4(1)),
                M(50, RewardData.Coin(600)),
                M(50, RewardData.Live(360)),
                M(50, RewardData.Coin(10000)),
#else
                // Mốc 1-5
                M(5,  RewardData.Live(30)),
                M(200,  RewardData.Coin(100)),
                M(300,  RewardData.Live(30)),
                M(300,  RewardData.Coin(200)),
                M(500,  RewardData.Live(60)),

                // Mốc 6-10
                M(500,  RewardData.Booster1(1)),
                M(600,  RewardData.Coin(300)),
                M(600, RewardData.Live(60)),
                M(800,  RewardData.Coin(400)),
                M(500, RewardData.Live(120)),

                // Mốc 11-15
                M(600, RewardData.Booster2(2)),
                M(600, RewardData.Live(120)),
                M(800, RewardData.Booster3(2)),
                M(1000, RewardData.Coin(2000)),
                M(600,  RewardData.Live(180)),

                // Mốc 16-20
                M(600, RewardData.Coin(500)),
                M(800, RewardData.Booster4(1)),
                M(800, RewardData.Coin(600)),
                M(1000, RewardData.Live(360)),
                M(1200, RewardData.Coin(10000)),
#endif
            };

            return new MagicStreakRewardConfig(milestones);
        }

        private static MagicStreakRewardItem M(int requiredProgress, params RewardData[] rewards) =>
            new()
            {
                requiredProgress = requiredProgress,
                rewards = new List<RewardData>(rewards)
            };
    }
}