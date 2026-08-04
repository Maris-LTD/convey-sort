namespace BallSort.LevelBalance
{
    // Token dạng: random-holder(2-4)-layer(1-3). Chuỗi mẫu trên remote còn để nguyên chữ "min-max",
    // lúc đó rơi về giá trị mặc định thay vì bỏ luôn strategy.
    public static class RandomLayerToken
    {
        public const int DefaultMinHolder = 2;
        public const int DefaultMaxHolder = 4;
        public const int DefaultMinLayer = 1;
        public const int DefaultMaxLayer = 4;

        private const string Prefix = "random";
        private const string HolderTag = "holder(";
        private const string LayerTag = "layer(";

        public static bool IsRandom(string token)
        {
            return !string.IsNullOrEmpty(token) && token.StartsWith(Prefix);
        }

        public static LevelBalanceEntry Parse(string token)
        {
            ReadRange(token, HolderTag, DefaultMinHolder, DefaultMaxHolder, out int minHolder, out int maxHolder);
            ReadRange(token, LayerTag, DefaultMinLayer, DefaultMaxLayer, out int minLayer, out int maxLayer);
            return LevelBalanceEntry.Random(minHolder, maxHolder, minLayer, maxLayer);
        }

        private static void ReadRange(string token, string tag, int defaultMin, int defaultMax,
            out int min, out int max)
        {
            min = defaultMin;
            max = defaultMax;

            int start = token.IndexOf(tag, System.StringComparison.Ordinal);
            if (start < 0) return;

            start += tag.Length;
            int end = token.IndexOf(')', start);
            if (end < 0) return;

            var parts = token.Substring(start, end - start).Split('-');
            if (parts.Length != 2) return;

            if (int.TryParse(parts[0], out int parsedMin)) min = parsedMin;
            if (int.TryParse(parts[1], out int parsedMax)) max = parsedMax;
        }
    }
}
