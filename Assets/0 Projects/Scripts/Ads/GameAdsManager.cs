using System;
using BallSort.Gameplay.Events;
using Electron.Eject;
using MNV.Advertising;

namespace BallSort
{
    public class GameAdsManager : IGameAdsService
    {
        [Inject] private readonly IGamePurchasedData _purchasedData;
        [Inject] private readonly IAdsConfigService _adsConfigService;
        [Inject] private readonly IEventBus _eventBus;

        public bool IsAdsEnabled
        {
            get => _isAdsEnabled;
            set => _isAdsEnabled = value;
        }

        private static bool _isAdsEnabled = false;

        public bool TryShowInter(InterPlacement placement, Action onComplete, Action onFail)
        {
            if (!_isAdsEnabled)
            {
                onComplete?.Invoke();
                return false;
            }

            if (_purchasedData.IsRemoveAdsPurchased())
            {
                onComplete?.Invoke();
                return false;
            }

            if (AdsManager.Instance.IsInterstitialReady && _adsConfigService.CanShowInter(placement))
            {
                if (AdsManager.Instance.ShowInterstitial(() =>
                    {
                        onComplete?.Invoke();
                        _eventBus.Publish(new TrackAdsImpressionEvent()
                        {
                            interPlacement = placement,
                            isInter =  true,
                            isOpen =  false
                        });
                    }))
                {
                    _eventBus.Publish(new TrackAdsImpressionEvent()
                    {
                        interPlacement = placement,
                        isInter =  true,
                        isOpen =  true
                    });
                    
                    _adsConfigService.NotifyInterShown();
                    return true;
                }
            }

            onFail?.Invoke();
            return false;
        }

        public bool TryShowReward(RewardPlacement placement, Action onComplete, Action onFail)
        {
            if (!_isAdsEnabled)
            {
                onComplete?.Invoke();
                return false;
            }

            if (AdsManager.Instance.IsRewardedReady && _adsConfigService.CanShowReward(placement))
            {
                if (AdsManager.Instance.ShowRewarded(() =>
                    {
                        onComplete?.Invoke();
                        _eventBus.Publish(new TrackAdsImpressionEvent()
                        {
                            rewardPlacement = placement,
                            isInter =  false,
                            isOpen =  false
                        });
                    }))
                {
                    _eventBus.Publish(new TrackAdsImpressionEvent()
                    {
                        rewardPlacement = placement,
                        isInter =  false,
                        isOpen =  true
                    });
                    
                    _adsConfigService.NotifyRewardShown();
                    return true;
                }
            }

            onFail?.Invoke();
            return false;
        }

        public bool CanShowReward(RewardPlacement placement) => _isAdsEnabled && _adsConfigService.CanShowReward(placement);

        public bool CanShowInter(InterPlacement placement) => _isAdsEnabled && _adsConfigService.CanShowInter(placement);
    }
}
