using BallSort.Global;
using Electron.Eject;
using Games.Modules.Ads;
using UnityEngine;
using VCGames.LiveOps.Analytics;

namespace BallSort.Analytics
{
    /// <summary>
    /// Toàn bộ log ads nằm ở đây:
    /// - Funnel (Shown/Finished/Failed/Clicked) bám IAdsEvents của backend (sự thật của SDK), không
    ///   suy từ giá trị trả về của Show(). AdsAnalyticsAdapter làm Offered+Requested rồi gọi
    ///   <see cref="BeginShow"/>; tracker khớp callback qua MỘT lượt _active (chỉ 1 fullscreen 1 lúc).
    /// - Impression/revenue từ IAdsEvents.RevenuePaid. SDK tự khớp
    ///   impression với lượt funnel theo format+adUnitId -> không rơi vào antipattern
    ///   "offered+impression only".
    /// </summary>
    public class AdsAnalyticsTracker : MonoBehaviour
    {
        public static AdsAnalyticsTracker Instance { get; private set; }

        [Inject] private readonly IAdsEvents _adsEvents;

        private string _reqId;
        private string _format;
        private string _placement;
        private double _shownRealtime;
        private bool _rewardGranted;
        private bool _active;   // đang có 1 lượt show chờ callback
        private int _clearLastAtFrame = -1;


        public bool IsShowing => _active;

        public void Init()
        {
            Instance = this;

            _adsEvents.Displayed += OnDisplayed;
            _adsEvents.Hidden += OnHidden;
            _adsEvents.Clicked += OnClicked;
            _adsEvents.DisplayFailed += OnDisplayFailed;
            _adsEvents.RewardEarned += OnReceivedReward;
            _adsEvents.RevenuePaid += OnRevenue;
        }

        // ------------------------------------------------------------------ funnel

        /// <summary>AdsAnalyticsAdapter gọi NGAY TRƯỚC khi MAX show (sau Offered+Requested).</summary>
        public void BeginShow(string requestId, string adFormat, string placement)
        {
            _reqId = requestId;
            _format = adFormat;
            _placement = placement;
            _rewardGranted = false;
            _active = true;
            _clearLastAtFrame = -1;   // huỷ lệnh dọn còn treo của lượt trước
        }

        /// <summary>Show không khởi động được -> huỷ lượt chờ (AdsAnalyticsAdapter tự bắn ad_failed).</summary>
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

        private void OnDisplayed(AdEventInfo info)
        {
            if (!_active || !IsFullscreen(info.Format)) return;
            _shownRealtime = Time.realtimeSinceStartupAsDouble;
            AnalyticsDebug.Log($"ad_shown {_format} placement={_placement} network={info.Network}");
            LiveOpsAnalytics.Ads.Shown(_reqId, _format, _placement, info.Network, info.AdUnitId);
        }

        private void OnReceivedReward(AdFormatKind format)
        {
            if (_active) _rewardGranted = true;
        }

        private void OnClicked(AdEventInfo info)
        {
            if (!_active || !IsFullscreen(info.Format)) return;
            AnalyticsDebug.Log($"ad_click {_format} placement={_placement}");
            LiveOpsAnalytics.Ads.Clicked(_format, _placement, info.Network, _reqId);
        }

        private void OnHidden(AdEventInfo info)
        {
            if (!_active || !IsFullscreen(info.Format)) return;
            var watchedMs = (long)((Time.realtimeSinceStartupAsDouble - _shownRealtime) * 1000.0);
            bool isReward = _format == AdFormat.Rewarded;
            bool completed = !isReward || _rewardGranted; // inter: coi như xem xong; reward: xong khi có thưởng
            AnalyticsDebug.Log($"ad_finished {_format} placement={_placement} watchedMs={watchedMs} rewardGranted={_rewardGranted}");
            LiveOpsAnalytics.Ads.Finished(_reqId, _format, _placement, completed, watchedMs, isReward && _rewardGranted);
            _active = false;
            ClearLast();
        }

        private void OnDisplayFailed(AdFormatKind format, AdDisplayError error)
        {
            if (!_active || !IsFullscreen(format)) return;
            var reason = MapDisplayError(error);
            AnalyticsDebug.Log($"ad_failed (display) {_format} placement={_placement} reason={reason} error={error}");
            LiveOpsAnalytics.Ads.Failed(_reqId, _format, _placement, reason);
            _active = false;
            ClearLast();
        }


        private static string MapDisplayError(AdDisplayError error)
        {
            return error switch
            {
                AdDisplayError.NoFill => AdFailReason.NoFill,
                AdDisplayError.Network => AdFailReason.Network,
                AdDisplayError.Timeout => AdFailReason.Timeout,
                _ => AdFailReason.LoadError,
            };
        }

        // ------------------------------------------------------- impression / revenue

        private void OnRevenue(AdEventInfo info)
        {
            var format = MapFormat(info.Format);
            var placement = ResolvePlacement(format, info.Placement);

            AnalyticsDebug.Log($"ad_impression format={format} network={info.Network} rev={info.Revenue} placement={placement}");
            LiveOpsAnalytics.Ads.Impression(new AdImpression
            {
                Format = format,
                AdUnitId = info.AdUnitId,
                Network = info.Network,
                Placement = placement,
                RevenueUsd = info.Revenue,
                RevenuePrecision = info.RevenuePrecision,
                WaterfallName = info.WaterfallName,
                CreativeId = info.CreativeId,
            });
        }


        private static string MapFormat(AdFormatKind format)
        {
            return format switch
            {
                AdFormatKind.Interstitial => AdFormat.Interstitial,
                AdFormatKind.Rewarded => AdFormat.Rewarded,
                _ => AdFormat.Banner,
            };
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

        private static bool IsFullscreen(AdFormatKind format)
        {
            return format == AdFormatKind.Interstitial || format == AdFormatKind.Rewarded;
        }

        private static bool IsFullscreen(string format)
        {
            return format == AdFormat.Rewarded
                   || format == AdFormat.Interstitial
                   || format == AdFormat.RewardedInterstitial;
        }

        private void OnDestroy()
        {
            if (_adsEvents != null)
            {
                _adsEvents.Displayed -= OnDisplayed;
                _adsEvents.Hidden -= OnHidden;
                _adsEvents.Clicked -= OnClicked;
                _adsEvents.DisplayFailed -= OnDisplayFailed;
                _adsEvents.RewardEarned -= OnReceivedReward;
                _adsEvents.RevenuePaid -= OnRevenue;
            }

            if (Instance == this) Instance = null;
        }
    }
}
