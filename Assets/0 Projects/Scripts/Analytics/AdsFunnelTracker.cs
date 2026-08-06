using UnityEngine;
using VCGames.LiveOps.Analytics;

namespace BallSort.Analytics
{
    /// <summary>
    /// Funnel ads CHUẨN: Shown/Finished/Failed/Clicked bám thẳng MaxSdkCallbacks (sự thật của MAX),
    /// không suy từ giá trị trả về của Show(). GameAdsManager làm Offered+Requested rồi gọi
    /// <see cref="BeginShow"/>; tracker khớp callback qua MỘT lượt _pending (chỉ 1 fullscreen 1 lúc).
    ///
    /// Impression đi riêng qua AdImpressionForwarder (OnAdRevenuePaid). Banner/App_Open không có funnel.
    /// </summary>
    public class AdsFunnelTracker : MonoBehaviour
    {
        public static AdsFunnelTracker Instance { get; private set; }

        private string _reqId;
        private string _format;
        private string _placement;
        private double _shownRealtime;
        private bool _rewardGranted;
        private bool _active;   // đang có 1 lượt show chờ callback

        /// <summary>Format/placement của lượt fullscreen GẦN NHẤT (hằng SDK + placement của game).
        /// Giữ lại cả sau khi lượt kết thúc: AdImpressionForwarder cần chúng để điền placement cho
        /// ad_impression, mà OnAdRevenuePaid có thể tới sau OnAdHidden.</summary>
        public string LastFormat => _format;

        public string LastPlacement => _placement;

        /// <summary>Đang thật sự có một fullscreen ad trên màn hình. Cờ này do MaxSdkCallbacks hạ
        /// (OnAdHidden/OnAdDisplayFailed) nên đúng cả khi callback onComplete của game không chạy —
        /// khác với cờ suy từ luồng game. ServiceRegister dùng để không bỏ sót flush level_fail.</summary>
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
        }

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

        /// <summary>
        /// Xoá format/placement của lượt vừa xong. ILRD (OnAdRevenuePaid) có thể tới SAU OnAdHidden
        /// nên phải giữ qua một nhịp — Update dọn ở frame kế tiếp. Không dọn thì impression lạ
        /// (banner, app_open, hoặc lượt không qua GameAdsManager) thừa hưởng placement của lượt
        /// fullscreen TRƯỚC ĐÓ và bị gán sai chỗ.
        /// </summary>
        private void ClearLast() => _clearLastAtFrame = Time.frameCount + 1;

        private int _clearLastAtFrame = -1;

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

        /// <summary>
        /// SDK không có hằng riêng cho lỗi lúc HIỂN THỊ, nên phải đọc ErrorInfo để tách được
        /// network/timeout thay vì dồn tất cả vào 'load_error' — dồn chung thì load_error mất nghĩa
        /// (trộn "chưa bao giờ load được" với "load xong nhưng hỏng lúc show").
        /// </summary>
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

            if (Instance == this) Instance = null;
        }
    }
}
