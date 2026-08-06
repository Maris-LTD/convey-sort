using System;
using System.Collections.Generic;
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

        // reqId của lượt ad_offered đã bắn lúc NÚT HIỆN RA, chờ user bấm để thành ad_requested.
        // KHÔNG dedup: mỗi lần nút hiện ra là một lần "được mời" thật, và đó chính là mẫu số của
        // Reward CTR. Lần offer sau ghi đè lần trước (user mở popup 5 lần rồi mới xem = 5 offered,
        // 1 requested — đúng tỉ lệ).
        private readonly Dictionary<RewardPlacement, string> _pendingRewardOffers = new();

        /// <summary>
        /// Gọi khi nút "xem ads" HIỆN RA (chưa cần ai bấm) — đúng định nghĩa ad_offered của docs.
        /// Trước đây Offered bị gọi chung với Requested lúc show nên tỉ lệ luôn 1:1 và mất Reward CTR.
        /// </summary>
        public void NotifyRewardOffered(RewardPlacement placement)
        {
            if (!_isAdsEnabled) return;

            var pl = Snake(placement.ToString());
            var reqId = LiveOpsAnalytics.Ads.Offered(AdFormat.Rewarded, pl);
            _pendingRewardOffers[placement] = reqId;
            Analytics.AnalyticsDebug.Log($"ad_offered rewarded placement={pl} reqId={reqId}");
        }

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

            // Interstitial KHÔNG có nút -> game tự khởi động, nên offered+requested cùng lúc là ĐÚNG
            // (docs: "Requested – user taps or game initiates playback"). Chỉ rewarded mới cần tách.
            // Shown/Finished/Clicked/DisplayFailed do AdsFunnelTracker bắn từ MaxSdkCallbacks.
            var pl = Snake(placement.ToString());
            var reqId = LiveOpsAnalytics.Ads.Offered(AdFormat.Interstitial, pl);
            LiveOpsAnalytics.Ads.Requested(reqId, AdFormat.Interstitial, pl);

            var interReady = AdsManager.Instance.IsInterstitialReady;
            var interAllowed = _adsConfigService.CanShowInter(placement);

            if (interReady && interAllowed)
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
            // Tách 2 nhánh: frequency cap của GAME chặn = 'capped', còn thật sự không có ad = 'no_fill'.
            // Gộp chung làm Fill rate sai (cap tính thành no_fill).
            var interReason = interAllowed ? AdFailReason.NoFill : AdFailReason.Capped;
            Analytics.AnalyticsDebug.Log($"ad_failed interstitial placement={pl} reason={interReason} (ready={interReady} allowed={interAllowed})");
            LiveOpsAnalytics.Ads.Failed(reqId, AdFormat.Interstitial, pl, interReason);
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

            // Dùng reqId của lượt offer lúc nút hiện ra (NotifyRewardOffered) để nối đúng
            // offered -> requested. Call-site nào chưa notify thì bắn Offered bù tại đây, chấp nhận
            // 1:1 cho riêng chỗ đó thay vì mất hẳn bước offered.
            if (_pendingRewardOffers.TryGetValue(placement, out var reqId))
                _pendingRewardOffers.Remove(placement);
            else
                reqId = LiveOpsAnalytics.Ads.Offered(AdFormat.Rewarded, pl);

            LiveOpsAnalytics.Ads.Requested(reqId, AdFormat.Rewarded, pl);
            Analytics.AnalyticsDebug.Log($"ad_requested rewarded placement={pl} reqId={reqId}");

            var rewardReady = AdsManager.Instance.IsRewardedReady;
            var rewardAllowed = _adsConfigService.CanShowReward(placement);

            if (rewardReady && rewardAllowed)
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
            // Cùng lý do như interstitial: cap của game != hết ad.
            var rewardReason = rewardAllowed ? AdFailReason.NoFill : AdFailReason.Capped;
            Analytics.AnalyticsDebug.Log($"ad_failed rewarded placement={pl} reason={rewardReason} (ready={rewardReady} allowed={rewardAllowed})");
            LiveOpsAnalytics.Ads.Failed(reqId, AdFormat.Rewarded, pl, rewardReason);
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
