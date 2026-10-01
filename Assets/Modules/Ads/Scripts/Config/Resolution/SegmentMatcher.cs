using System.Collections.Generic;

namespace Games.Modules.Ads
{
    public class SegmentMatcher : ISegmentMatcher
    {
        private readonly Dictionary<string, HashSet<string>> _keyTokenCache = new();
        private string _cachedUserSegment;
        private HashSet<string> _cachedUserTokens;

        public string Match(string userSegment, IEnumerable<string> configKeys)
        {
            var userTokens = GetUserTokens(userSegment);

            string best = null;
            int bestCount = -1;
            foreach (var key in configKeys)
            {
                var keyTokens = GetKeyTokens(key);
                if (!IsSubset(keyTokens, userTokens))
                    continue;

                if (keyTokens.Count > bestCount)
                {
                    bestCount = keyTokens.Count;
                    best = key;
                }
            }

            return best;
        }

        private HashSet<string> GetUserTokens(string segment)
        {
            if (!string.Equals(segment, _cachedUserSegment))
            {
                _cachedUserSegment = segment;
                _cachedUserTokens = Tokenize(segment);
            }

            return _cachedUserTokens;
        }

        private HashSet<string> GetKeyTokens(string key)
        {
            if (!_keyTokenCache.TryGetValue(key, out var tokens))
            {
                tokens = Tokenize(key);
                _keyTokenCache[key] = tokens;
            }

            return tokens;
        }

        private static HashSet<string> Tokenize(string segment)
        {
            var set = new HashSet<string>();
            if (string.IsNullOrEmpty(segment))
                return set;

            foreach (var token in segment.Split(','))
            {
                var trimmed = token.Trim();
                if (trimmed.Length > 0)
                    set.Add(trimmed);
            }

            return set;
        }

        private static bool IsSubset(HashSet<string> configTokens, HashSet<string> userTokens)
        {
            foreach (var token in configTokens)
                if (!userTokens.Contains(token))
                    return false;

            return true;
        }
    }
}
