using System.Collections.Generic;

namespace BallSort
{
    public class SegmentMatcher : ISegmentMatcher
    {
        public string Match(string userSegment, IEnumerable<string> configKeys)
        {
            var userTokens = Tokenize(userSegment);

            string best = null;
            int bestCount = -1;
            foreach (var key in configKeys)
            {
                var keyTokens = Tokenize(key);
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
