using System;
using Electron.Eject;
using MNV.Advertising;

namespace BallSort
{
    public class GameAdsManager : IGameAdsService
    {
        [Inject] private readonly IGamePurchasedData _purchasedData;

        public bool TryShowInter(Action onComplete, Action onFail)
        {
            if (AdsManager.Instance.IsInitialized && CanShowInter())
            {
                AdsManager.Instance.ShowInterstitial(onComplete);
                return true;
            }

            onFail();
            return false;
        }

        private bool CanShowInter()
        {
            return !_purchasedData.IsRemoveAdsPurchased();
        }

        public bool TryShowReward(Action onComplete, Action onFail)
        {
            if (AdsManager.Instance.IsRewardedReady && CanShowReward())
            {
                AdsManager.Instance.ShowRewarded(onComplete);
                return true;
            }

            onFail();
            return false;
        }

        public bool CanShowReward()
        {
            return true;
        }
    }
}