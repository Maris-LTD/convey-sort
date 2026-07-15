using System.Collections.Generic;
using MNV;

namespace BallSort.MagicStreak
{
    public class MagicStreakRewardConfigFactory
    {
        public MagicStreakRewardConfig Create()
        {
            var milestones = new List<MagicStreakRewardItem>
            {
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
                M(1200, RewardData.Coin(1000)),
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
