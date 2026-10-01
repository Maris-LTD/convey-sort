using System;
using System.Collections.Generic;
using System.Globalization;
using Games.Core.Utils;

namespace BallSort.UserSegment
{
    public class SegmentConfig : ISegmentConfig
    {
        private static readonly char[] Separators = { ';', '\n', '\r' };

        private readonly Dictionary<string, float> _map = new();

        public SegmentConfig(string raw)
        {
            if (string.IsNullOrEmpty(raw))
                return;
            var decode = GzipStringHelper.Decompress(raw);
            var pairs = decode.Split(Separators, StringSplitOptions.RemoveEmptyEntries);
            foreach (var pair in pairs)
            {
                int eq = pair.IndexOf('=');
                if (eq <= 0)
                    continue;

                var key = pair.Substring(0, eq).Trim();
                if (float.TryParse(pair.Substring(eq + 1).Trim(),
                        NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
                    _map[key] = value;
            }
        }

        public float Get(string key, float fallback)
        {
            return _map.GetValueOrDefault(key, fallback);
        }
    }
}
