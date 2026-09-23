using System.Collections.Generic;

namespace Games.Modules.Journey
{
    /// Item journey được recycle liên tục nên mọi ToString()/string interpolation trong SetUp là
    /// GC alloc mỗi lần spawn. Tập giá trị thực tế hữu hạn (level, amount lấy từ ScriptableObject)
    /// nên cache lại dùng mãi.
    ///
    /// Vượt trần thì xoá sạch rồi build lại: giữ được working set của vùng đang cuộn mà không để
    /// dictionary phình vô hạn khi user cuộn qua hết 10000 item ở loop mode.
    public static class JourneyTextCache
    {
        private const int MAX_ENTRIES = 512;

        private static readonly Dictionary<int, string> Numbers = new();
        private static readonly Dictionary<int, string> Amounts = new();
        private static readonly Dictionary<int, string> Durations = new();
        private static readonly Dictionary<long, string> LevelRanges = new();

        public static string Number(int value)
        {
            if (Numbers.TryGetValue(value, out string cached)) return cached;

            if (Numbers.Count >= MAX_ENTRIES) Numbers.Clear();

            string built = value.ToString();
            Numbers[value] = built;
            return built;
        }

        /// Reward thường: "x50"
        public static string Amount(int value)
        {
            if (Amounts.TryGetValue(value, out string cached)) return cached;

            if (Amounts.Count >= MAX_ENTRIES) Amounts.Clear();

            string built = $"x{value}";
            Amounts[value] = built;
            return built;
        }

        /// Reward Live: dưới 60 phút hiện "30m", còn lại quy ra giờ "2h".
        public static string Duration(int minutes)
        {
            if (Durations.TryGetValue(minutes, out string cached)) return cached;

            if (Durations.Count >= MAX_ENTRIES) Durations.Clear();

            string built = minutes < 60 ? $"{minutes}m" : $"{minutes / 60}h";
            Durations[minutes] = built;
            return built;
        }

        /// Header chapter: "Level 1 - 10"
        public static string LevelRange(int start, int end)
        {
            long key = ((long)start << 32) | (uint)end;
            if (LevelRanges.TryGetValue(key, out string cached)) return cached;

            if (LevelRanges.Count >= MAX_ENTRIES) LevelRanges.Clear();

            string built = $"Level {start} - {end}";
            LevelRanges[key] = built;
            return built;
        }
    }
}
