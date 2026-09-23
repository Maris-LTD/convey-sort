using System;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Services;

namespace BallSort
{
    public class GameAdsAdapter : IGameAds
    {
        [Inject] private readonly IGameAdsService _ads;

        private readonly Dictionary<string, RewardPlacement> _rewardPlacements = new();
        private readonly Dictionary<string, InterPlacement> _interPlacements = new();

        public bool CanShowReward(string placement)
        {
            return TryReward(placement, out RewardPlacement reward) && _ads.CanShowReward(reward);
        }

        public void NotifyRewardOffered(string placement)
        {
            if (TryReward(placement, out RewardPlacement reward))
                _ads.NotifyRewardOffered(reward);
        }

        public bool TryShowReward(string placement, Action onComplete, Action onFail)
        {
            if (TryReward(placement, out RewardPlacement reward))
                return _ads.TryShowReward(reward, onComplete, onFail);

            onFail?.Invoke();
            return false;
        }

        public bool TryShowInter(string placement, Action onComplete, Action onFail)
        {
            if (TryInter(placement, out InterPlacement inter))
                return _ads.TryShowInter(inter, onComplete, onFail);

            onComplete?.Invoke();
            return false;
        }

        private bool TryReward(string placement, out RewardPlacement reward)
        {
            return Resolve(_rewardPlacements, placement, out reward);
        }

        private bool TryInter(string placement, out InterPlacement inter)
        {
            return Resolve(_interPlacements, placement, out inter);
        }

        private static bool Resolve<T>(Dictionary<string, T> cache, string placement, out T value) where T : struct
        {
            if (string.IsNullOrEmpty(placement))
            {
                value = default;
                return false;
            }

            if (cache.TryGetValue(placement, out value))
                return true;

            if (!Enum.TryParse(placement, out value))
                return false;

            cache[placement] = value;
            return true;
        }
    }
}
