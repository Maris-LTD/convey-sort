using System;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;

namespace Games.Modules.Ads
{
    public class GameAds : IGameAds, IAdsSwitch
    {
        [Inject] private readonly IEventBus _eventBus;

        private readonly IAdsBackend _backend;
        private readonly IAdsConfigService _config;
        private readonly IAdsPlacementCatalog _placements;
        private readonly IAdsEntitlement _entitlement;
        private readonly IAdsAnalytics _analytics;
        private readonly Dictionary<string, string> _pendingRewardOffers = new();

        public GameAds(IAdsBackend backend, IAdsConfigService config, IAdsPlacementCatalog placements,
            IAdsEntitlement entitlement, IAdsAnalytics analytics, bool enabledByDefault)
        {
            _backend = backend;
            _config = config;
            _placements = placements;
            _entitlement = entitlement;
            _analytics = analytics;
            IsAdsEnabled = enabledByDefault;
        }

        public bool IsAdsEnabled { get; set; }

        public void NotifyRewardOffered(string placement)
        {
            if (!IsAdsEnabled || !IsReward(placement))
                return;

            _pendingRewardOffers[placement] = _analytics.Offered(AdFormatKind.Rewarded, placement);
        }

        public bool TryShowInter(string placement, Action onComplete, Action onFail)
        {
            if (!IsAdsEnabled || _entitlement.IsAdsRemoved || !IsInter(placement))
            {
                onComplete?.Invoke();
                return false;
            }

            var allowed = _config.CanShowInter(placement, out var blockReason);
            if (!allowed && !blockReason.IsCap())
            {
                _analytics.Blocked(AdFormatKind.Interstitial, placement, blockReason);
                onFail?.Invoke();
                return false;
            }

            var requestId = _analytics.Offered(AdFormatKind.Interstitial, placement);
            _analytics.Requested(requestId, AdFormatKind.Interstitial, placement);

            var ready = _backend.IsInterstitialReady;
            if (ready && allowed)
            {
                _analytics.ShowStarted(requestId, AdFormatKind.Interstitial, placement);
                if (_backend.ShowInterstitial(placement,
                        completed => OnClosed(true, placement, completed, onComplete, onFail)))
                {
                    PublishImpression(true, placement, true);
                    _config.NotifyInterShown();
                    return true;
                }

                _analytics.ShowCancelled();
            }

            onFail?.Invoke();
            _analytics.Unavailable(requestId, AdFormatKind.Interstitial, placement, ready, allowed, blockReason);
            return false;
        }

        public bool TryShowReward(string placement, Action onComplete, Action onFail)
        {
            if (!IsReward(placement))
            {
                onFail?.Invoke();
                return false;
            }

            if (!IsAdsEnabled)
            {
                onComplete?.Invoke();
                return false;
            }

            var allowed = _config.CanShowReward(placement, out var blockReason);
            if (!allowed && !blockReason.IsCap())
            {
                _analytics.Blocked(AdFormatKind.Rewarded, placement, blockReason);
                _pendingRewardOffers.Remove(placement);
                onFail?.Invoke();
                return false;
            }

            if (_pendingRewardOffers.TryGetValue(placement, out var requestId))
                _pendingRewardOffers.Remove(placement);
            else
                requestId = _analytics.Offered(AdFormatKind.Rewarded, placement);

            _analytics.Requested(requestId, AdFormatKind.Rewarded, placement);

            var ready = _backend.IsRewardedReady;
            if (ready && allowed)
            {
                _analytics.ShowStarted(requestId, AdFormatKind.Rewarded, placement);
                if (_backend.ShowRewarded(placement,
                        completed => OnClosed(false, placement, completed, onComplete, onFail)))
                {
                    PublishImpression(false, placement, true);
                    _config.NotifyRewardShown();
                    return true;
                }

                _analytics.ShowCancelled();
            }

            onFail?.Invoke();
            _analytics.Unavailable(requestId, AdFormatKind.Rewarded, placement, ready, allowed, blockReason);
            return false;
        }

        public bool CanShowReward(string placement) =>
            IsAdsEnabled && IsReward(placement) && _config.CanShowReward(placement, out _) && _backend.IsRewardedReady;

        private void OnClosed(bool isInter, string placement, bool completed, Action onComplete, Action onFail)
        {
            if (completed)
            {
                onComplete?.Invoke();
                if (!isInter)
                    _eventBus?.Publish(new RewardAdCompletedEvent { Placement = placement });
            }

            PublishImpression(isInter, placement, false);

            if (!completed)
                onFail?.Invoke();
        }

        private void PublishImpression(bool isInter, string placement, bool isOpen)
        {
            _eventBus.Publish(new AdsImpressionEvent
            {
                IsInterstitial = isInter,
                IsOpen = isOpen,
                Placement = placement
            });
        }

        private bool IsInter(string placement) => _placements.TryGetInterColumn(placement, out _);

        private bool IsReward(string placement) => _placements.TryGetRewardColumn(placement, out _);
    }
}
