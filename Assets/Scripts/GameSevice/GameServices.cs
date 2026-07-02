using MNV.RewardFly;

namespace MNV
{
    public static class GameServices
    {
        public static IUIEffectService UIEffect { get; set; }

        private static IRewardTargetRegistry _rewardTargets;
        public static IRewardTargetRegistry RewardTargets
        {
            get => _rewardTargets ??= new RewardTargetRegistry();
            set => _rewardTargets = value;
        }

        public static IRewardFlyService RewardFly { get; set; }
    }
}