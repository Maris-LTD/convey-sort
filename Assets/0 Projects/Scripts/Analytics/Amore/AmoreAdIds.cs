namespace BallSort.Analytics.Amore
{
    public static class AmoreAdIds
    {
        public const string RewardFallback = "reward_fallback";

        public static string Reward(RewardPlacement placement) => placement switch
        {
            RewardPlacement.Victory => "x2_win_level",
            RewardPlacement.RefillLives => "more_life",
            RewardPlacement.PlayOnContinue => "revival",
            RewardPlacement.BoosterUndo => "buy_booster",
            RewardPlacement.BoosterShuffle => "buy_booster",
            RewardPlacement.BoosterAddSlot => "buy_booster",
            RewardPlacement.BoosterRemoveColor => "buy_booster",
            _ => "unknown",
        };

        public static string Inter(InterPlacement placement) => placement switch
        {
            InterPlacement.WinLevel => "next_level",
            InterPlacement.LoseLevel => "lose",
            InterPlacement.TryLevelAgain => "try_again",
            InterPlacement.ResumeLevel => "resume_level",
            InterPlacement.QuitLevel => "quit_level",
            _ => "next_level",
        };
    }
}
