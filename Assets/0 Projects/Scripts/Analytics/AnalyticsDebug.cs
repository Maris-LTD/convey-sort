using UnityEngine;
using VCGames.LiveOps.Analytics;

namespace BallSort.Analytics
{
    /// <summary>
    /// Echo log NGAY tại chỗ game bắn event (trước khi vào SDK) để QA thấy tức thì trong Console —
    /// không phải chờ SDK gom batch (~15s) hay phụ thuộc verbose nội bộ của SDK.
    /// Kèm cờ IsInitialized để biết SDK đã init chưa (nếu chưa, Track là no-op im lặng).
    ///
    /// Chỉ chạy ở Editor/Dev build. Tắt bằng <see cref="Enabled"/> = false.
    /// </summary>
    public static class AnalyticsDebug
    {
        public static bool Enabled = true;

        public static void Log(string message)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (!Enabled) return;
            Debug.Log($"[Analytics] {message}   (sdkInit={LiveOpsAnalytics.IsInitialized})");
#endif
        }
    }
}