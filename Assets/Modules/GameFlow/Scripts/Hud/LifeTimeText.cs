using System;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public static class LifeTimeText
    {
        public static string Format(TimeSpan t)
        {
            if (t < TimeSpan.Zero)
                t = TimeSpan.Zero;

            if (t.Days > 0)
                return $"{t.Days}d{t.Hours:00}h";

            if (t.Hours > 0)
                return $"{t.Hours}h{t.Minutes:00}m";

            return $"{t.Minutes:D2}:{t.Seconds:D2}";
        }

        /// <summary>
        /// Dạng thời lượng cho reward (không phải đếm ngược): bỏ luôn phần bằng 0 — "3d" chứ không
        /// phải "3d00h", "2h" chứ không phải "2h00m".
        /// </summary>
        public static string FromMinutes(int minutes)
        {
            minutes = Mathf.Max(0, minutes);

            int days = minutes / 1440;
            int hours = minutes % 1440 / 60;
            int mins = minutes % 60;

            if (days > 0)
                return hours > 0 ? $"{days}d{hours:00}h" : $"{days}d";

            if (hours > 0)
                return mins > 0 ? $"{hours}h{mins:00}m" : $"{hours}h";

            return $"{mins}m";
        }
    }
}
