using Games.Core.Ui;

namespace Games.Core.Services
{
    public interface IRewardFly
    {
        void Fly(RewardFlyOrder order);
        void RegisterTarget(string targetId, IRewardFlyTarget target);
        void UnregisterTarget(string targetId, IRewardFlyTarget target);
    }
}
