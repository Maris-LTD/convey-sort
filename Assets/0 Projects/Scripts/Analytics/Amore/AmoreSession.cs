using System;
using UnityEngine;

namespace BallSort.Analytics.Amore
{
    /// <summary>
    /// Số liệu phiên/cài đặt cho ParamDefault của Amore: time_since_install, time_since_open_app,
    /// days_played. Lưu bằng PlayerPrefs KEY RIÊNG của Amore để không đụng dữ liệu nào của game
    /// hay của hệ log LiveOps.
    ///
    /// days_played đếm SỐ NGÀY KHÁC NHAU user có mở game (day 1 + day 3 chơi => 2), chỉ cập nhật
    /// lúc mở app (đúng note trong file yêu cầu).
    /// </summary>
    public static class AmoreSession
    {
        private const string KeyFirstOpen = "AMORE_FIRST_OPEN_TICKS";
        private const string KeyLastOpen = "AMORE_LAST_OPEN_TICKS";
        private const string KeyDaysPlayed = "AMORE_DAYS_PLAYED";
        private const string KeyLastDay = "AMORE_LAST_DAY";   // yyyyMMdd của lần mở gần nhất

        public static DateTime FirstOpenUtc { get; private set; }
        public static DateTime LastOpenUtc { get; private set; }
        public static int DaysPlayed { get; private set; }

        private static bool _initialized;

        /// <summary>
        /// Các tracker Amore đều bootstrap ở AfterSceneLoad nên KHÔNG đảm bảo thứ tự — tracker nào
        /// bắn event trước cũng phải thấy mốc thời gian đúng, không phải DateTime.MinValue.
        /// </summary>
        public static void EnsureInitialized()
        {
            if (!_initialized) TouchOpenApp();
        }

        /// <summary>Gọi 1 lần lúc mở app (trước khi bắn event Amore đầu tiên).</summary>
        public static void TouchOpenApp()
        {
            _initialized = true;
            var now = DateTime.UtcNow;

            var firstTicks = LoadLong(KeyFirstOpen);
            if (firstTicks <= 0)
            {
                firstTicks = now.Ticks;
                SaveLong(KeyFirstOpen, firstTicks);
            }
            FirstOpenUtc = new DateTime(firstTicks, DateTimeKind.Utc);

            // Lần mở app hiện tại (time_since_open_app tính từ mốc này).
            LastOpenUtc = now;
            SaveLong(KeyLastOpen, now.Ticks);

            // days_played: chỉ tăng khi sang NGÀY MỚI.
            var today = int.Parse(now.ToString("yyyyMMdd"));
            var lastDay = PlayerPrefs.GetInt(KeyLastDay, 0);
            DaysPlayed = PlayerPrefs.GetInt(KeyDaysPlayed, 0);
            if (today != lastDay)
            {
                DaysPlayed += 1;
                PlayerPrefs.SetInt(KeyDaysPlayed, DaysPlayed);
                PlayerPrefs.SetInt(KeyLastDay, today);
                PlayerPrefs.Save();
            }
        }

        private static long LoadLong(string key)
        {
            var s = PlayerPrefs.GetString(key, "0");
            return long.TryParse(s, out var v) ? v : 0;
        }

        private static void SaveLong(string key, long value)
        {
            PlayerPrefs.SetString(key, value.ToString());
            PlayerPrefs.Save();
        }
    }
}
