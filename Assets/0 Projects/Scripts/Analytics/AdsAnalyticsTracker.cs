using System.Collections;
using BallSort.Global;
using MNV.Advertising;
using UnityEngine;
using VCGames.LiveOps.Analytics;

namespace BallSort.Analytics
{
    /// <summary>
    /// Toàn bộ log ads nằm ở đây:
    /// - Funnel (Shown/Finished/Failed/Clicked) bám thẳng MaxSdkCallbacks (sự thật của MAX), không
    ///   suy từ giá trị trả về của Show(). GameAdsManager làm Offered+Requested rồi gọi
    ///   <see cref="BeginShow"/>; tracker khớp callback qua MỘT lượt _active (chỉ 1 fullscreen 1 lúc).
    /// - Impression/revenue từ AdsManager.OnAdRevenuePaid (init async nên phải chờ). SDK tự khớp
    ///   impression với lượt funnel theo format+adUnitId -> không rơi vào antipattern
    ///   "offered+impression only".
    /// </summary>
    public class AdsAnalyticsTracker : MonoBehaviour
    {
        public static AdsAnalyticsTracker Instance { get; private set; }

        private const float MaxWaitSeconds = 60f;

        private string _reqId;
        private string _format;
        private string _placement;
        private double _shownRealtime;
        private bool _rewardGranted;
        private bool _active;   // đang có 1 lượt show chờ callback
        private bool _revenueSubscribed;
        private int _clearLastAtFrame = -1;


        public bool IsShowing => _active;

        public void Init()
        {
            Instance = this;

            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnDisplayed;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnHidden;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent += OnClicked;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnDisplayFailed;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnReceivedReward;

            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += OnDisplayed;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += OnHidden;
            MaxSdkCallbacks.Interstitial.OnAdClickedEvent += OnClicked;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += OnDisplayFailed;

            StartCoroutine(WaitAndSubscribeRevenue());
        }

        // ------------------------------------------------------------------ funnel

        /// <summary>GameAdsManager gọi NGAY TRƯỚC khi MAX show (sau Offered+Requested).</summary>
        public void BeginShow(string requestId, string adFormat, string placement)
        {
            _reqId = requestId;
            _format = adFormat;
            _placement = placement;
            _rewardGranted = false;
            _active = true;
            _clearLastAtFrame = -1;   // huỷ lệnh dọn còn treo của lượt trước
        }

        /// <summary>Show không khởi động được -> huỷ lượt chờ (GameAdsManager tự bắn ad_failed).</summary>
        public void CancelShow()
        {
            _active = false;
            ClearLast();
        }


        private void ClearLast() => _clearLastAtFrame = Time.frameCount + 1;

        private void LateUpdate()
        {
            if (_clearLastAtFrame < 0 || Time.frameCount < _clearLastAtFrame) return;
            _clearLastAtFrame = -1;
            _format = null;
            _placement = null;
        }

        private void OnDisplayed(string adUnitId, MaxSdkBase.AdInfo info)
        {
            if (!_active) return;
            _shownRealtime = Time.realtimeSinceStartupAsDouble;
            AnalyticsDebug.Log($"ad_shown {_format} placement={_placement} network={info.NetworkName}");
            LiveOpsAnalytics.Ads.Shown(_reqId, _format, _placement, info.NetworkName, info.AdUnitIdentifier);
        }

        private void OnReceivedReward(string adUnitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo info)
        {
            if (_active) _rewardGranted = true;
        }

        private void OnClicked(string adUnitId, MaxSdkBase.AdInfo info)
        {
            if (!_active) return;
            AnalyticsDebug.Log($"ad_click {_format} placement={_placement}");
            LiveOpsAnalytics.Ads.Clicked(_format, _placement, info.NetworkName, _reqId);
        }

        private void OnHidden(string adUnitId, MaxSdkBase.AdInfo info)
        {
            if (!_active) return;
            var watchedMs = (long)((Time.realtimeSinceStartupAsDouble - _shownRealtime) * 1000.0);
            bool isReward = _format == AdFormat.Rewarded;
            bool completed = !isReward || _rewardGranted; // inter: coi như xem xong; reward: xong khi có thưởng
            AnalyticsDebug.Log($"ad_finished {_format} placement={_placement} watchedMs={watchedMs} rewardGranted={_rewardGranted}");
            LiveOpsAnalytics.Ads.Finished(_reqId, _format, _placement, completed, watchedMs, isReward && _rewardGranted);
            _active = false;
            ClearLast();
        }

        private void OnDisplayFailed(string adUnitId, MaxSdkBase.ErrorInfo error, MaxSdkBase.AdInfo info)
        {
            if (!_active) return;
            var reason = MapDisplayError(error);
            AnalyticsDebug.Log($"ad_failed (display) {_format} placement={_placement} reason={reason} code={error?.Code}");
            LiveOpsAnalytics.Ads.Failed(_reqId, _format, _placement, reason);
            _active = false;
            ClearLast();
        }


        private static string MapDisplayError(MaxSdkBase.ErrorInfo error)
        {
            if (error == null) return AdFailReason.LoadError;

            return error.Code switch
            {
                MaxSdkBase.ErrorCode.NoFill => AdFailReason.NoFill,
                MaxSdkBase.ErrorCode.NetworkError => AdFailReason.Network,
                MaxSdkBase.ErrorCode.NetworkTimeout => AdFailReason.Timeout,
                _ => AdFailReason.LoadError,
            };
        }

        // ------------------------------------------------------- impression / revenue

        private IEnumerator WaitAndSubscribeRevenue()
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
            _revenueSubscribed = true;
        }

        private void OnRevenue(string adUnitId, MaxSdkBase.AdInfo info)
        {
            if (info == null) return;

            var format = MapFormat(info.AdFormat);
            if (format == null)
            {

                GameLogger.LogError($"[Analytics] ad_format lạ từ MAX: '{info.AdFormat}' — chưa map sang hằng SDK. " +
                                    "Hàng ad_impression này sẽ về 'unknown' và không nối được ad_request_id.");
                format = info.AdFormat;
            }

            var placement = ResolvePlacement(format, info.Placement);

            AnalyticsDebug.Log($"ad_impression format={format} (max='{info.AdFormat}') network={info.NetworkName} rev={info.Revenue} placement={placement}");
            LiveOpsAnalytics.Ads.Impression(new AdImpression
            {
                Format = format,
                AdUnitId = info.AdUnitIdentifier,
                Network = info.NetworkName,
                Placement = placement,
                RevenueUsd = info.Revenue,
                RevenuePrecision = info.RevenuePrecision,
                WaterfallName = info.WaterfallInfo != null ? info.WaterfallInfo.Name : null,
                CreativeId = info.CreativeIdentifier,
            });
        }


        private static string MapFormat(string maxFormat)
        {
            var k = Normalize(maxFormat);
            if (k.Length == 0) return null;

            // REWARDEDINTER phải xét TRƯỚC REWARDED và INTER (nó chứa cả hai).
            if (k.Contains("REWARDEDINTER")) return AdFormat.RewardedInterstitial;
            if (k.Contains("REWARDED")) return AdFormat.Rewarded;
            if (k.Contains("INTER")) return AdFormat.Interstitial;
            if (k.Contains("APPOPEN")) return AdFormat.AppOpen;
            if (k.Contains("NATIVE")) return AdFormat.Native;
            if (k.Contains("BANNER") || k.Contains("LEADER")) return AdFormat.Banner;

            // MREC không có hằng tương ứng trong SDK -> để null, đừng map bừa sang Banner.
            return null;
        }

        private static string Normalize(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            var sb = new System.Text.StringBuilder(s.Length);
            foreach (var c in s)
            {
                if (char.IsLetter(c)) sb.Append(char.ToUpperInvariant(c));
            }
            return sb.ToString();
        }

        private string ResolvePlacement(string format, string maxPlacement)
        {

            if (!string.IsNullOrEmpty(_placement) && format == _format)
                return _placement;

            if (!string.IsNullOrEmpty(maxPlacement)) return maxPlacement;

            if (IsFullscreen(format))
            {
                GameLogger.LogWarning(
                    $"[Analytics] ad_impression format='{format}' không khớp lượt funnel nào và MAX cũng " +
                    $"không trả placement (funnel: format='{_format}' placement='{_placement}') " +
                    $"-> tạm ghi placement='{format}'. Kiểm tra thứ tự BeginShow vs OnAdRevenuePaid.");
            }

            return string.IsNullOrEmpty(format) ? "unknown" : format;
        }

        private static bool IsFullscreen(string format)
        {
            return format == AdFormat.Rewarded
                   || format == AdFormat.Interstitial
                   || format == AdFormat.RewardedInterstitial;
        }

        private void OnDestroy()
        {
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent -= OnDisplayed;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent -= OnHidden;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent -= OnClicked;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent -= OnDisplayFailed;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent -= OnReceivedReward;

            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent -= OnDisplayed;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent -= OnHidden;
            MaxSdkCallbacks.Interstitial.OnAdClickedEvent -= OnClicked;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent -= OnDisplayFailed;

            if (_revenueSubscribed && AdsManager.Instance != null)
                AdsManager.Instance.OnAdRevenuePaid -= OnRevenue;

            if (Instance == this) Instance = null;
        }
    }
}
