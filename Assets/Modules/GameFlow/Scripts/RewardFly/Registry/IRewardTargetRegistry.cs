namespace Games.Modules.GameFlow
{
    public interface IRewardTargetRegistry
    {
        void Register(RewardTargetId id, RewardTargetAnchor anchor);
        void Unregister(RewardTargetId id, RewardTargetAnchor anchor);
        bool TryGet(RewardTargetId id, out RewardTargetAnchor anchor);
    }
}
