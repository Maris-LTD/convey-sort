using System.Text;
using Amobear.Core;
using UnityEngine;

namespace BallSort.Analytics.Amore
{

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
