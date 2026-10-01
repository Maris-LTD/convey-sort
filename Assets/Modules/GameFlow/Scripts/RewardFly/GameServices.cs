namespace Games.Modules.GameFlow
{
    public static class GameServices
    {
        private static IRewardTargetRegistry _rewardTargets;
        public static IRewardTargetRegistry RewardTargets
        {
            get => _rewardTargets ??= new RewardTargetRegistry();
            set => _rewardTargets = value;
        }

        public static IRewardFlyService RewardFly { get; set; }
    }
}