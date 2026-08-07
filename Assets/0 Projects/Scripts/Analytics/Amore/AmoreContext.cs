using System;
using Amobear.Core;
using MNV;

namespace BallSort.Analytics.Amore
{
    /// <summary>
    /// ParamDefault gửi kèm MỌI event Amore (level_id, level_display, time_since_install,
    /// time_since_open_app, days_played, is_online).
    ///
    /// Core mới bỏ hệ IAmobearDataBridge — DLL không tự đọc dữ liệu game nữa, mỗi lời gọi phải
    /// truyền AnalyticContext vào. Lớp này thay chỗ AmobearCoreBridge cũ; phải ở Assembly-CSharp
    /// để đọc được MNV.UserData.
    /// </summary>
    public static class AmoreContext
    {
        public static AnalyticContext Current
        {
            get
            {
                AmoreSession.EnsureInitialized();
                var now = DateTime.UtcNow;
                return new AnalyticContext
                {
                    LevelId = UserData.Level,        // UserDataModel.level là 1-based
                    LevelDisplay = UserData.Level,
                    TimeSinceInstall = Seconds(now - AmoreSession.FirstOpenUtc),
                    TimeSinceOpenApp = Seconds(now - AmoreSession.LastOpenUtc),
                    DaysPlayed = AmoreSession.DaysPlayed,
                    IsOnline = AnalyticUtils.CheckOnline(),
                };
            }
        }

        private static double Seconds(TimeSpan span) => span.TotalSeconds > 0 ? span.TotalSeconds : 0;
    }
}
