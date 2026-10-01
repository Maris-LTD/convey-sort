namespace Games.Modules.GameFlow
{
    public interface IRewardArrivalHandler
    {
        void OnRewardArrived(string rewardId);
        void OnAllArrived(string rewardId);
    }
}
