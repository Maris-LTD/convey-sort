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

        /// <summary>
        /// Công tắc tắt TOÀN BỘ ads (kill switch), hiện chưa có call site nào set. KHÔNG dùng cờ này
        /// cho entitlement remove_ads: quyền đó đi đường <c>_purchasedData.IsRemoveAdsPurchased()</c>,
        /// đọc lazy mỗi lần gọi nên không có race lúc boot. Set nó từ purchased-data sẽ tắt luôn
        /// rewarded — thứ người mua remove_ads vẫn được xem.
        /// </summary>
        public bool IsAdsEnabled
        {
            get => _isAdsEnabled;
            set => _isAdsEnabled = value;
        }

        // KHÔNG static: manager được new lại mỗi lần ServiceRegister.Register, static làm giá trị rò
        // qua scene reload và qua các phiên play khi tắt Domain Reload.
        private bool _isAdsEnabled = true;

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

            var pl = Snake(placement.ToString());
            var interAllowed = _adsConfigService.CanShowInter(placement, out var blockReason);

            // Chưa đủ điều kiện (thiếu config / chưa mở khoá / cờ tắt) = game VỐN không định show,
            // nên không bắn funnel gì cả. Bắn thì Fill rate tính thêm cả những lượt không ai mời.
            if (!interAllowed && !blockReason.IsCap())
            {
                Analytics.AnalyticsDebug.Log($"inter {pl} bị chặn ({blockReason}) -> không log funnel");
                onFail?.Invoke();
                return false;
            }

            // Interstitial KHÔNG có nút -> game tự khởi động, nên offered+requested cùng lúc là ĐÚNG
            // (docs: "Requested – user taps or game initiates playback"). Chỉ rewarded mới cần tách.
            // Shown/Finished/Clicked/DisplayFailed do AdsAnalyticsTracker bắn từ MaxSdkCallbacks.
            var reqId = LiveOpsAnalytics.Ads.Offered(AdFormat.Interstitial, pl);
            LiveOpsAnalytics.Ads.Requested(reqId, AdFormat.Interstitial, pl);

            var interReady = AdsManager.Instance.IsInterstitialReady;

            if (interReady && interAllowed)
            {
                Analytics.AdsAnalyticsTracker.Instance?.BeginShow(reqId, AdFormat.Interstitial, pl);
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
                Analytics.AdsAnalyticsTracker.Instance?.CancelShow(); // show không khởi động được
            }

            onFail?.Invoke();
            // Tới đây chỉ còn 2 khả năng: bị siết nhịp (capped) hoặc hết ad thật (no_fill).
            // Các lý do structural đã return từ trên nên không lẫn vào đây nữa.
            var interReason = interAllowed ? AdFailReason.NoFill : AdFailReason.Capped;
            Analytics.AnalyticsDebug.Log($"ad_failed interstitial placement={pl} reason={interReason} (ready={interReady} allowed={interAllowed} block={blockReason})");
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
            var rewardAllowed = _adsConfigService.CanShowReward(placement, out var blockReason);

            // Như interstitial: chưa đủ điều kiện thì không bắn funnel. Nút rewarded chỉ hiện khi
            // CanShowReward = true nên đường này hiếm, trừ khi config đổi giữa lúc popup đang mở.
            if (!rewardAllowed && !blockReason.IsCap())
            {
                Analytics.AnalyticsDebug.Log($"rewarded {pl} bị chặn ({blockReason}) -> không log funnel");
                _pendingRewardOffers.Remove(placement);
                onFail?.Invoke();
                return false;
            }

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

            if (rewardReady && rewardAllowed)
            {
                // Shown/Finished (kèm isRewardGranted THẬT, cả khi đóng sớm)/Clicked -> AdsAnalyticsTracker.
                Analytics.AdsAnalyticsTracker.Instance?.BeginShow(reqId, AdFormat.Rewarded, pl);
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
                Analytics.AdsAnalyticsTracker.Instance?.CancelShow();
            }

            onFail?.Invoke();
            // Cùng lý do như interstitial: cap của game != hết ad.
            var rewardReason = rewardAllowed ? AdFailReason.NoFill : AdFailReason.Capped;
            Analytics.AnalyticsDebug.Log($"ad_failed rewarded placement={pl} reason={rewardReason} (ready={rewardReady} allowed={rewardAllowed} block={blockReason})");
            LiveOpsAnalytics.Ads.Failed(reqId, AdFormat.Rewarded, pl, rewardReason);
            return false;
        }

        public bool CanShowReward(RewardPlacement placement) => _isAdsEnabled && _adsConfigService.CanShowReward(placement);

        // Phải khớp gate của TryShowInter (remove_ads chặn interstitial), không thì UI nào hỏi
        // CanShowInter sẽ tin là có ad rồi TryShowInter lại từ chối.
        public bool CanShowInter(InterPlacement placement) =>
            _isAdsEnabled && !_purchasedData.IsRemoveAdsPurchased() && _adsConfigService.CanShowInter(placement);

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
