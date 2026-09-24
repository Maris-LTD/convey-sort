using System.Text;
using Electron.Eject;
using Games.Core.Services;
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


        public static void Event(string eventName, params (string key, object value)[] parameters)
        {
            if (!Enabled) return;

            var sb = new StringBuilder(256);
            sb.Append("[Amore] ").Append(eventName).Append(' ');

            Append(sb, "level_display", Eject.GetService<IGameUserData>()?.Level ?? 0);
            Append(sb, "days_played", AmoreCoreLog.DayPlayed);
            Append(sb, "play_index", AmoreCoreLog.PlayIndex);
            sb.Append("| ");

            foreach (var p in parameters)
                Append(sb, p.key, p.value);

            if (!AmoreCoreLog.IsReady)
                sb.Append("‼AnalyticManager/bridge chưa sẵn sàng (event BỊ RƠI) ");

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
