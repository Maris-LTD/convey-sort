namespace BallSort.Journey
{
    public interface IJourneyController
    {
        JourneyRewardData RewardData { get; }
        JourneyRewardData RewardDataLoop { get; }
        RewardJourney GetRewardJourney(int index);
    }
}
