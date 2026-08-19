using System;
using System.Collections.Generic;
using BallSort.Adapter;
using BallSort.Gameplay.Events;
using UnityEngine;

namespace BallSort.Analytics.Amore
{
    public class AmoreAdsTracker : MonoBehaviour
    {
        private readonly List<IDisposable> _subs = new();

        private float _showRealtime;
        private float _revenue;           // USD từ ILRD của lượt hiện tại
        private bool _subscribedRevenue;

        private static int _rewardCoinGranted;

        public static void ReportRewardCoin(int coin)
        {
            if (coin > 0) _rewardCoinGranted += coin;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            var go = new GameObject("AmoreAdsTracker");
            DontDestroyOnLoad(go);
            go.AddComponent<AmoreAdsTracker>();
        }

        private void Start()
        {
            _subs.Add(EventBusAdapter.Instance.SubscribeAsDisposable<TrackAdsImpressionEvent>(OnAdsImpression));
            StartCoroutine(SubscribeRevenue());
        }

        private System.Collections.IEnumerator SubscribeRevenue()
        {
            var waited = 0f;
            while (MNV.Advertising.AdsManager.Instance == null && waited < 60f)
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }
            if (MNV.Advertising.AdsManager.Instance == null) yield break;

            MNV.Advertising.AdsManager.Instance.OnAdRevenuePaid += OnRevenuePaid;
            _subscribedRevenue = true;
        }

        private void OnDestroy()
        {
            foreach (var s in _subs) s.Dispose();
            _subs.Clear();
            if (_subscribedRevenue && MNV.Advertising.AdsManager.Instance != null)
                MNV.Advertising.AdsManager.Instance.OnAdRevenuePaid -= OnRevenuePaid;
        }

        private void OnRevenuePaid(string adUnitId, MaxSdkBase.AdInfo info)
        {
            if (info != null && info.Revenue > 0) _revenue = (float)info.Revenue;
        }


        public static void LogRvOffer(RewardPlacement placement)
        {
            var adId = RewardAdId(placement);
            var pos = RewardPosition();
            AmoreDebug.Event("AdsRvOffer", ("position", pos), ("ad_id", adId), ("placement_game", placement));
            AmoreCoreLog.AdsRvOffer(pos, adId);
        }

        /// <summary>AdsIntOffer — gọi từ `GameAdsManager.TryShowInter` lúc game quyết định offer inter.</summary>
        public static void LogIntOffer()
        {
            var adId = InterAdId();
            AmoreDebug.Event("AdsIntOffer", ("ad_id", adId));
            AmoreCoreLog.AdsIntOffer(adId);
        }

        private void OnAdsImpression(TrackAdsImpressionEvent e)
        {
            // isOpen=true chỉ dùng để mốc thời gian + reset doanh thu; *Offer đã log ở GameAdsManager.
            if (e.isOpen)
            {
                _showRealtime = Time.realtimeSinceStartup;
                _revenue = 0f;
                _rewardCoinGranted = 0;
                return;
            }

            // ── Complete ───────────────────────────────────────────────────────
            var duration = (int)Mathf.Max(0f, Time.realtimeSinceStartup - _showRealtime);

            if (e.isInter)
            {
                var adId = InterAdId();
                var isFirst = AmoreAdsCounters.FirstIntView;
                AmoreAdsCounters.DailyIntView += 1;
                if (isFirst) AmoreAdsCounters.FirstIntView = false;

                AmoreDebug.Event("AdsIntComplete",
                    ("ad_id", adId), ("is_first", isFirst), ("amount", _revenue),
                    ("currency_code", "USD"), ("daily_int_views", AmoreAdsCounters.DailyIntView),
                    ("ad_duration", duration));
                AmoreCoreLog.AdsIntComplete(adId, isFirst, _revenue,
                    AmoreAdsCounters.DailyIntView, duration, 0);
                AmoreAdsCounters.Flush();
            }
            else
            {
                var adId = RewardAdId(e.rewardPlacement);
                var pos = RewardPosition();
                var isFirst = AmoreAdsCounters.FirstRvView;
                AmoreAdsCounters.DailyRvView += 1;
                if (isFirst) AmoreAdsCounters.FirstRvView = false;

                // Placement booster/continue/more_life không trả coin -> 0 (đúng doc).
                var coinRw = _rewardCoinGranted;

                AmoreDebug.Event("AdsRvComplete",
                    ("position", pos), ("ad_id", adId), ("detail", 0), ("coin", coinRw),
                    ("is_first", isFirst), ("amount", _revenue), ("currency_code", "USD"),
                    ("daily_rv_views", AmoreAdsCounters.DailyRvView), ("ad_duration", duration));
                AmoreCoreLog.AdsRvComplete(pos, adId, isFirst, _revenue,
                    AmoreAdsCounters.DailyRvView, duration, coinRw, 0);
                AmoreAdsCounters.Flush();
            }
        }

        // ── Map placement của ballsort -> ad_id / position của Amore ───────────

        private static string RewardAdId(RewardPlacement p) => p switch
        {
            RewardPlacement.Victory => "x2_win_level",
            RewardPlacement.RefillLives => "more_life",
            RewardPlacement.PlayOnContinue => "continue",
            RewardPlacement.BoosterUndo => "booster_undo",
            RewardPlacement.BoosterShuffle => "booster_shuffle",
            RewardPlacement.BoosterAddSlot => "booster_add_slot",
            RewardPlacement.BoosterRemoveColor => "booster_remove_color",
            _ => "unknown",
        };


        private static string RewardPosition() => AmorePosition.Current;

        private static string InterAdId() => "next_level";
    }
}
