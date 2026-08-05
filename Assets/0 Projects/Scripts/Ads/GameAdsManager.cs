using System;
using System.Text;
using BallSort.Gameplay.Events;
using Electron.Eject;
using MNV.Advertising;
using VCGames.LiveOps.Analytics;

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

        private static bool _isAdsEnabled = true;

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

            // Funnel: offered+requested tại thời điểm game định chiếu. Shown/Finished/Clicked/DisplayFailed
            // do AdsFunnelTracker bắn từ MaxSdkCallbacks (sự thật của MAX), không suy từ Show().
            var pl = Snake(placement.ToString());
            var reqId = LiveOpsAnalytics.Ads.Offered(AdFormat.Interstitial, pl);
            LiveOpsAnalytics.Ads.Requested(reqId, AdFormat.Interstitial, pl);

            if (AdsManager.Instance.IsInterstitialReady && _adsConfigService.CanShowInter(placement))
            {
                Analytics.AdsFunnelTracker.Instance?.BeginShow(reqId, AdFormat.Interstitial, pl);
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
                Analytics.AdsFunnelTracker.Instance?.CancelShow(); // show không khởi động được
            }

            onFail?.Invoke();
            LiveOpsAnalytics.Ads.Failed(reqId, AdFormat.Interstitial, pl, AdFailReason.NoFill);
            return false;
        }

        public bool TryShowReward(RewardPlacement placement, Action onComplete, Action onFail)
        {
            if (!_isAdsEnabled)
            {
                onComplete?.Invoke();
                return false;
            }

            var pl = Snake(placement.ToString());
            var reqId = LiveOpsAnalytics.Ads.Offered(AdFormat.Rewarded, pl);
            LiveOpsAnalytics.Ads.Requested(reqId, AdFormat.Rewarded, pl);

            if (AdsManager.Instance.IsRewardedReady && _adsConfigService.CanShowReward(placement))
            {
                // Shown/Finished (kèm isRewardGranted THẬT, cả khi đóng sớm)/Clicked -> AdsFunnelTracker.
                Analytics.AdsFunnelTracker.Instance?.BeginShow(reqId, AdFormat.Rewarded, pl);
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
                Analytics.AdsFunnelTracker.Instance?.CancelShow();
            }

            onFail?.Invoke();
            LiveOpsAnalytics.Ads.Failed(reqId, AdFormat.Rewarded, pl, AdFailReason.NoFill);
            return false;
        }

        public bool CanShowReward(RewardPlacement placement) => _isAdsEnabled && _adsConfigService.CanShowReward(placement);

        public bool CanShowInter(InterPlacement placement) => _isAdsEnabled && _adsConfigService.CanShowInter(placement);

        // Placement là enum OPEN của registry -> chuẩn hoá tên game về snake_case, ghi nguyên văn.
        private static string Snake(string pascal)
        {
            if (string.IsNullOrEmpty(pascal)) return pascal;
            var sb = new StringBuilder(pascal.Length + 8);
            for (var i = 0; i < pascal.Length; i++)
            {
                var c = pascal[i];
                if (char.IsUpper(c)) { if (i > 0) sb.Append('_'); sb.Append(char.ToLowerInvariant(c)); }
                else sb.Append(c);
            }
            return sb.ToString();
        }
    }
}
