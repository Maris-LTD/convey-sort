using System;

namespace BallSort
{
    public interface IGameAdsService
    {
        bool TryShowInter(Action onComplete, Action onFail);
        bool TryShowReward(Action onComplete, Action onFail);
        bool CanShowReward();
    }
}