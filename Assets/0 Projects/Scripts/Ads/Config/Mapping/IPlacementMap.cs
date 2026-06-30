namespace BallSort
{
    public interface IPlacementMap
    {
        int RewardIndex(RewardPlacement placement);
        int InterIndex(InterPlacement placement);
    }
}
