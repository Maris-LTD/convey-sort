namespace MNV.RewardFly
{
    public interface IRewardArrivalHandler
    {
        void OnRewardArrived(string rewardId);
        void OnAllArrived(string rewardId);
    }
}
