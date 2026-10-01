using System;

namespace Games.Core.Services
{
    public interface IGameAds
    {
        bool CanShowReward(string placement);
        void NotifyRewardOffered(string placement);
        bool TryShowReward(string placement, Action onComplete, Action onFail);
        bool TryShowInter(string placement, Action onComplete, Action onFail);
    }
}
