using AdjustSdk;
using Amobear.Core;
using UnityEngine;

namespace BallSort.Analytics.Amore
{
    /// <summary>
    /// Đẩy doanh thu ads (ILRD của MAX) sang Adjust qua event AdjustTrackCustomAdRevenue của
    /// Amobear Core. Trước đây `AdjustManager.TrackAdRevenue` là private và không có call-site nào
    /// nên doanh thu ads CHƯA BAO GIỜ về Adjust.
    ///
    /// File riêng, tự bootstrap -> không sửa file ads nào của game và không đụng hệ log LiveOps
    /// (AdsAnalyticsTracker vẫn subscribe cùng event một cách độc lập).
    /// </summary>
    public class AmoreAdjustRevenueForwarder : MonoBehaviour
    {
        private bool _subscribed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            var go = new GameObject("AmoreAdjustRevenueForwarder");
            DontDestroyOnLoad(go);
            go.AddComponent<AmoreAdjustRevenueForwarder>();
        }

        private void Start() => StartCoroutine(Subscribe());

        private System.Collections.IEnumerator Subscribe()
        {
            var waited = 0f;
            while (MNV.Advertising.AdsManager.Instance == null && waited < 60f)
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }
            if (MNV.Advertising.AdsManager.Instance == null) yield break;

            MNV.Advertising.AdsManager.Instance.OnAdRevenuePaid += OnRevenuePaid;
            _subscribed = true;
        }

        private void OnDestroy()
        {
            if (_subscribed && MNV.Advertising.AdsManager.Instance != null)
                MNV.Advertising.AdsManager.Instance.OnAdRevenuePaid -= OnRevenuePaid;
        }

        private void OnRevenuePaid(string adUnitId, MaxSdkBase.AdInfo info)
        {
            if (info == null || info.Revenue <= 0) return;   // MAX trả -1 khi chưa có giá

            var revenue = new AdjustAdRevenue("applovin_max_sdk");
            revenue.SetRevenue(info.Revenue, "USD");
            revenue.AdRevenueNetwork = info.NetworkName;
            revenue.AdRevenueUnit = info.AdUnitIdentifier;
            revenue.AdRevenuePlacement = info.Placement;

            AmoreDebug.Log($"AdjustTrackCustomAdRevenue rev={info.Revenue} network={info.NetworkName} unit={info.AdUnitIdentifier}");
            Server.Get<AdjustTrackCustomAdRevenue>().Dispatch(revenue);
        }
    }
}
