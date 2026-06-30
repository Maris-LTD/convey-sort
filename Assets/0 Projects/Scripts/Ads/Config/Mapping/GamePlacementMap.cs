namespace BallSort
{
    public class GamePlacementMap : IPlacementMap
    {
        public int RewardIndex(RewardPlacement placement) => placement switch
        {
            RewardPlacement.Victory => 0,
            RewardPlacement.PlayOnContinue => 1,
            RewardPlacement.BoosterUndo => 2,
            RewardPlacement.BoosterShuffle => 3,
            RewardPlacement.BoosterAddSlot => 4,
            RewardPlacement.BoosterRemoveColor => 5,
            RewardPlacement.RefillLives => 6,
            _ => -1
        };

        public int InterIndex(InterPlacement placement) => placement switch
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
