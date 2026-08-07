using System.Text;
using Amobear.Core;
using UnityEngine;

namespace BallSort.Analytics.Amore
{
    /// <summary>
    /// Echo log cho hệ Amore, prefix [Amore] để phân biệt rõ với [Analytics] của hệ LiveOps.
    ///
    /// KHÔNG bọc #if: bug IAP verify chỉ lộ ở build Android thật, nên phải xem log được ở đó
    /// (adb logcat -s Unity). Mặc định bật ở Editor + Development Build, tắt ở release —
    /// muốn bật ở release thì set AmoreDebug.Enabled = true (hoặc dùng scripting define AMORE_LOG).
    /// </summary>
    public static class AmoreDebug
    {
#if AMORE_LOG
        public static bool Enabled = true;
#else
        public static bool Enabled = Application.isEditor || Debug.isDebugBuild;
#endif

        public static void Log(string message)
        {
            if (!Enabled) return;
            Debug.Log($"[Amore] {message}");
        }

        /// <summary>
        /// Log 1 event kèm ĐẦY ĐỦ param đúng tên trong sheet Event: ParamDefault (từ ctx) trước,
        /// rồi param riêng của event. Dùng để đối chiếu 1-1 với file spec khi test.
        /// </summary>
        public static void Event(string eventName, AnalyticContext ctx, params (string key, object value)[] parameters)
        {
            if (!Enabled) return;

            var sb = new StringBuilder(256);
            sb.Append("[Amore] ").Append(eventName).Append(' ');

            if (ctx != null)
            {
                Append(sb, "level_id", ctx.LevelId);
                Append(sb, "level_display", ctx.LevelDisplay);
                Append(sb, "time_since_install", (long)ctx.TimeSinceInstall);
                Append(sb, "time_since_open_app", (long)ctx.TimeSinceOpenApp);
                Append(sb, "days_played", ctx.DaysPlayed);
                Append(sb, "is_online", ctx.IsOnline);
                sb.Append("| ");
            }

            foreach (var p in parameters)
                Append(sb, p.key, p.value);

            if (AnalyticManager.Instance == null)
                sb.Append("‼AnalyticManager.Instance=null (event BỊ RƠI) ");

            Debug.Log(sb.ToString());
        }

        // bool -> 1/0 cho khớp kiểu "int (enum)" của sheet; null -> "-" để thấy rõ chỗ thiếu data.
        private static void Append(StringBuilder sb, string key, object value)
        {
            sb.Append(key).Append('=');
            sb.Append(value switch
            {
                null => "-",
                bool b => b ? "1" : "0",
                int[] arr => string.Join("/", arr),
                float f => f.ToString("0.######"),
                double d => d.ToString("0.######"),
                _ => value.ToString(),
            });
            sb.Append(' ');
        }
    }
}
