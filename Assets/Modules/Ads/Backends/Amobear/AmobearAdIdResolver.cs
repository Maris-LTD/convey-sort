using System;
using System.Collections.Generic;
using Amobear.Core;

namespace Games.Modules.Ads.Amobear
{
    internal sealed class AmobearAdIdResolver
    {
        private readonly IAmobearAdPlacements _placements;
        private readonly Dictionary<string, InterAdsID> _inter = new();
        private readonly Dictionary<string, RewardAdsID> _reward = new();
        private readonly Dictionary<string, AdsPos> _positions = new();

        public AmobearAdIdResolver(IAmobearAdPlacements placements)
        {
            _placements = placements;
        }

        public bool TryResolveInter(string placement, out InterAdsID adId)
        {
            adId = default;
            return _placements.TryGetInterAdId(placement, out var raw) && TryParse(_inter, raw, out adId);
        }

        public bool TryResolveReward(string placement, out AdContext context)
        {
            context = default;
            if (!_placements.TryGetRewardAdId(placement, out var rawId, out var rawPosition))
                return false;

            if (!TryParse(_reward, rawId, out var adId) || !TryParse(_positions, rawPosition, out var position))
                return false;

            context = new AdContext(position, adId);
            return true;
        }

        private static bool TryParse<T>(Dictionary<string, T> cache, string raw, out T value) where T : struct, Enum
        {
            value = default;
            if (string.IsNullOrEmpty(raw))
                return false;

            if (cache.TryGetValue(raw, out value))
                return true;

            if (!Enum.TryParse(raw, out value))
                return false;

            cache[raw] = value;
            return true;
        }
    }
}
