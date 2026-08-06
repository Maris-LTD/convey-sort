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

            var format = MapFormat(info.AdFormat);
            if (format == null)
            {
                // Vẫn GỬI chuỗi thô: bỏ event = mất doanh thu thật khỏi data (cùng triết lý với SDK,
                // xem AdsAnalytics.Require). Nhưng ad_format là enum ĐÓNG nên server sẽ gom về
                // 'unknown' -> log error để lộ ra ngay chứ không im lặng.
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

        // MAX trả chuỗi native ("REWARDED"/"INTER"/"rewarded_inter"…) — KHÔNG khớp hằng SDK
        // ("rewarded"/"interstitial"). Gửi thẳng chuỗi MAX thì: (1) ad_format là enum đóng nên về
        // 'unknown', (2) SDK MatchImpression(format, adUnitId) đứt -> không nối được ad_request_id.
        // Chuẩn hoá phòng xa vì casing/dấu gạch của MAX đổi theo version lẫn platform.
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

        // placement của registry là "chỗ trong game", KHÁC placement của MAX (thường rỗng vì game
        // không gọi MaxSdk.Set*AdPlacement). Mà placement là field REQUIRED của ad_impression:
        // để rỗng là consumer quarantine cả hàng -> mất doanh thu khỏi mọi báo cáo.
        private static string ResolvePlacement(string format, string maxPlacement)
        {
            // Fullscreen: lấy placement của game từ lượt funnel gần nhất, khớp theo format để
            // impression rewarded không ăn placement của interstitial.
            var funnel = AdsFunnelTracker.Instance;
            if (funnel != null && !string.IsNullOrEmpty(funnel.LastPlacement) && format == funnel.LastFormat)
                return funnel.LastPlacement;

            if (!string.IsNullOrEmpty(maxPlacement)) return maxPlacement;

            // Fullscreen thì PHẢI khớp được funnel. Rơi xuống đây nghĩa là ILRD tới trước khi
            // BeginShow kịp chạy (hoặc lượt show không đi qua GameAdsManager) -> placement bị ghi
            // bằng format, revenue vào đúng format nhưng sai chỗ. Lộ ra thay vì ghi lặng lẽ.
            if (IsFullscreen(format))
            {
                GameLogger.LogWarning(
                    $"[Analytics] ad_impression format='{format}' không khớp lượt funnel nào và MAX cũng " +
                    $"không trả placement (funnel: format='{AdsFunnelTracker.Instance?.LastFormat}' " +
                    $"placement='{AdsFunnelTracker.Instance?.LastPlacement}') -> tạm ghi placement='{format}'. " +
                    "Kiểm tra thứ tự BeginShow vs OnAdRevenuePaid.");
            }

            // banner/app_open không có funnel -> dùng chính format làm nhãn. placement là enum MỞ
            // nên ghi nguyên văn, vẫn hơn để rỗng và bị quarantine.
            return string.IsNullOrEmpty(format) ? "unknown" : format;
        }

        // banner/app_open/native/mrec không đi qua funnel nên fallback là BÌNH THƯỜNG với chúng —
        // warning ở đó chỉ thành spam mỗi lần banner refresh.
        private static bool IsFullscreen(string format)
        {
            return format == AdFormat.Rewarded
                   || format == AdFormat.Interstitial
                   || format == AdFormat.RewardedInterstitial;
        }

        private void OnDestroy()
        {
            if (_subscribed && AdsManager.Instance != null)
                AdsManager.Instance.OnAdRevenuePaid -= OnRevenue;
        }
    }
}
