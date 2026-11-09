using Games.Modules.Ads;

namespace BallSort
{
    public class GamePlacementMap : IAdsPlacementCatalog
    {
        public bool TryGetInterColumn(string placement, out int column)
        {
            column = AdPlacementIds.TryInter(placement, out var inter) ? InterIndex(inter) : -1;
            return column >= 0;
        }

        public bool TryGetRewardColumn(string placement, out int column)
        {
            column = AdPlacementIds.TryReward(placement, out var reward) ? RewardIndex(reward) : -1;
            return column >= 0;
        }

        private static int RewardIndex(RewardPlacement placement) => placement switch
        {
            RewardPlacement.Victory => 0,
            RewardPlacement.PlayOnContinue => 1,
            RewardPlacement.BoosterUndo => 2,
            RewardPlacement.BoosterShuffle => 3,
            RewardPlacement.BoosterAddSlot => 4,
            RewardPlacement.BoosterRemoveColor => 5,
            RewardPlacement.RefillLives => 6,
            RewardPlacement.DailyRewardDouble => 7,
            RewardPlacement.HomeFloatingChest => 8,
            _ => -1
        };

        private static int InterIndex(InterPlacement placement) => placement switch
        {
            InterPlacement.WinLevel => 0,
            InterPlacement.LoseLevel => 1,
            InterPlacement.TryLevelAgain => 2,
            InterPlacement.ResumeLevel => 3,
            InterPlacement.QuitLevel => 4,
            _ => -1
        };
    }
}
