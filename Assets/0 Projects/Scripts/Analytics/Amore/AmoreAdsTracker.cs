using System;
using System.Collections.Generic;
using BallSort.Adapter;
using BallSort.Gameplay.Events;
using Games.Core.Events;
using UnityEngine;

namespace BallSort.Analytics.Amore
{
    public class AmoreAdsTracker : MonoBehaviour
    {
        private enum ShownFormat
        {
            None,
            Inter,
            Rewarded,
        }

        private readonly List<IDisposable> _subs = new();

        private ShownFormat _shownFormat;
        private float _displayStart;
        private float _interRevenue;
        private float _rewardRevenue;

        private static int _rewardCoinGranted;

        public static void ReportRewardCoin(int coin)
        {
            if (coin > 0) _rewardCoinGranted += coin;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (!AmoreCoreBridge.IsInitialized)
                return;

            var go = new GameObject("AmoreAdsTracker");
            DontDestroyOnLoad(go);
            go.AddComponent<AmoreAdsTracker>();
        }

        private void Start()
        {
            _subs.Add(EventBusAdapter.Instance.SubscribeAsDisposable<TrackAdsImpressionEvent>(OnAdsImpression));

            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += OnInterDisplayed;
            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnInterRevenue;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnRewardDisplayed;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnRewardRevenue;
        }

        private void OnDestroy()
        {
            foreach (var s in _subs) s.Dispose();
            _subs.Clear();

            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent -= OnInterDisplayed;
            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent -= OnInterRevenue;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent -= OnRewardDisplayed;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent -= OnRewardRevenue;
        }

        private void OnInterDisplayed(string adUnitId, MaxSdkBase.AdInfo info)
        {
            _shownFormat = ShownFormat.Inter;
            _displayStart = Time.realtimeSinceStartup;
            _interRevenue = RevenueOf(info);
        }

        private void OnRewardDisplayed(string adUnitId, MaxSdkBase.AdInfo info)
        {
            _shownFormat = ShownFormat.Rewarded;
            _displayStart = Time.realtimeSinceStartup;
            _rewardRevenue = RevenueOf(info);
        }

        private void OnInterRevenue(string adUnitId, MaxSdkBase.AdInfo info)
        {
            var revenue = RevenueOf(info);
            if (revenue > 0f) _interRevenue = revenue;
        }

        private void OnRewardRevenue(string adUnitId, MaxSdkBase.AdInfo info)
        {
            var revenue = RevenueOf(info);
            if (revenue > 0f) _rewardRevenue = revenue;
        }

        private static float RevenueOf(MaxSdkBase.AdInfo info) =>
            info != null && info.Revenue > 0 ? (float)info.Revenue : 0f;

        public static void LogRvOffer(RewardPlacement placement)
        {
            var adId = RewardAdId(placement);
            var pos = AmorePosition.Current;
            AmoreDebug.Event("AdsRvOffer", ("position", pos), ("ad_id", adId), ("placement_game", placement));
            AmoreCoreLog.AdsRvOffer(pos, adId);
        }

        /// <summary>AdsIntOffer — gọi từ `GameAdsManager.TryShowInter` lúc game quyết định offer inter.</summary>
        public static void LogIntOffer(InterPlacement placement)
        {
            var adId = InterAdId(placement);
            AmoreDebug.Event("AdsIntOffer", ("ad_id", adId), ("placement_game", placement));
            AmoreCoreLog.AdsIntOffer(adId);
        }

        private void OnAdsImpression(TrackAdsImpressionEvent e)
        {
            if (e.isOpen)
            {
                _rewardCoinGranted = 0;
                return;
            }

            var servedAsInter = e.isInter || _shownFormat == ShownFormat.Inter;
            var duration = DisplayDuration();

            if (servedAsInter)
            {
                var adId = e.isInter ? InterAdId(e.interPlacement) : "reward_fallback";
                var isFirst = AmoreAdsCounters.FirstIntView;
                AmoreAdsCounters.DailyIntView += 1;
                if (isFirst) AmoreAdsCounters.FirstIntView = false;

                AmoreDebug.Event("AdsIntComplete",
                    ("ad_id", adId), ("is_first", isFirst), ("amount", _interRevenue),
                    ("currency_code", "USD"), ("daily_int_views", AmoreAdsCounters.DailyIntView),
                    ("ad_duration", duration));
                AmoreCoreLog.AdsIntComplete(adId, isFirst, _interRevenue,
                    AmoreAdsCounters.DailyIntView, duration, 0);
            }
            else
            {
                var adId = RewardAdId(e.rewardPlacement);
                var pos = AmorePosition.Current;
                var isFirst = AmoreAdsCounters.FirstRvView;
                AmoreAdsCounters.DailyRvView += 1;
                if (isFirst) AmoreAdsCounters.FirstRvView = false;

                // Placement booster/continue/more_life không trả coin -> 0 (đúng doc).
                var coinRw = _rewardCoinGranted;

                AmoreDebug.Event("AdsRvComplete",
                    ("position", pos), ("ad_id", adId), ("detail", 0), ("coin", coinRw),
                    ("is_first", isFirst), ("amount", _rewardRevenue), ("currency_code", "USD"),
                    ("daily_rv_views", AmoreAdsCounters.DailyRvView), ("ad_duration", duration));
                AmoreCoreLog.AdsRvComplete(pos, adId, isFirst, _rewardRevenue,
                    AmoreAdsCounters.DailyRvView, duration, coinRw, 0);
            }

            AmoreAdsCounters.Flush();
            ResetImpression();
        }

        private int DisplayDuration()
        {
            if (_displayStart <= 0f) return 0;
            return (int)Mathf.Max(0f, Time.realtimeSinceStartup - _displayStart);
        }

        private void ResetImpression()
        {
            _shownFormat = ShownFormat.None;
            _displayStart = 0f;
            _interRevenue = 0f;
            _rewardRevenue = 0f;
            _rewardCoinGranted = 0;
        }

        // ── Map placement của ballsort -> ad_id của Amore ──────────────────────

        private static string RewardAdId(RewardPlacement p) => p switch
        {
            RewardPlacement.Victory => "x2_win_level",
            RewardPlacement.RefillLives => "more_life",
            RewardPlacement.PlayOnContinue => "revival",
            RewardPlacement.BoosterUndo => "buy_booster",
            RewardPlacement.BoosterShuffle => "buy_booster",
            RewardPlacement.BoosterAddSlot => "buy_booster",
            RewardPlacement.BoosterRemoveColor => "buy_booster",
            _ => "unknown",
        };

        private static string InterAdId(InterPlacement p) => p switch
        {
            InterPlacement.WinLevel => "next_level",
            InterPlacement.LoseLevel => "lose",
            InterPlacement.TryLevelAgain => "try_again",
            InterPlacement.ResumeLevel => "resume_level",
            InterPlacement.QuitLevel => "quit_level",
            _ => "next_level",
        };
    }
}
