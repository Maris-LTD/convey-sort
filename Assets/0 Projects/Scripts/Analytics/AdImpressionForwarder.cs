using System.Collections;
using BallSort.Global;
using MNV.Advertising;
using UnityEngine;
using VCGames.LiveOps.Analytics;

namespace BallSort.Analytics
{
    /// <summary>
    /// Chờ AdsManager (init async) rồi subscribe OnAdRevenuePaid và bắn ad_impression qua SDK.
    /// SDK tự khớp impression này với lượt funnel (Shown/Finished) theo format+adUnitId, nên
    /// KHÔNG rơi vào antipattern "offered+impression only".
    /// </summary>
    public class AdImpressionForwarder : MonoBehaviour
    {
        private const float MaxWaitSeconds = 60f;
        private bool _subscribed;

        public void Init() => StartCoroutine(WaitAndSubscribe());

        private IEnumerator WaitAndSubscribe()
        {
            var waited = 0f;
            while (AdsManager.Instance == null)
            {
                if (waited >= MaxWaitSeconds)
                {
                    GameLogger.LogWarning("[Analytics] AdsManager chưa sẵn sàng sau 60s; bỏ theo dõi ad impression/revenue.");
                    yield break;
                }
                waited += Time.unscaledDeltaTime;
                yield return null;
            }

            AdsManager.Instance.OnAdRevenuePaid += OnRevenue;
            _subscribed = true;
        }

        private void OnRevenue(string adUnitId, MaxSdkBase.AdInfo info)
        {
            if (info == null) return;

            AnalyticsDebug.Log($"ad_impression format={info.AdFormat} network={info.NetworkName} rev={info.Revenue} placement={info.Placement}");
            LiveOpsAnalytics.Ads.Impression(new AdImpression
            {
                Format = info.AdFormat,
                AdUnitId = info.AdUnitIdentifier,
                Network = info.NetworkName,
                Placement = info.Placement,
                RevenueUsd = info.Revenue,
                RevenuePrecision = info.RevenuePrecision,
                WaterfallName = info.WaterfallInfo != null ? info.WaterfallInfo.Name : null,
                CreativeId = info.CreativeIdentifier,
            });
        }

        private void OnDestroy()
        {
            if (_subscribed && AdsManager.Instance != null)
                AdsManager.Instance.OnAdRevenuePaid -= OnRevenue;
        }
    }
}
