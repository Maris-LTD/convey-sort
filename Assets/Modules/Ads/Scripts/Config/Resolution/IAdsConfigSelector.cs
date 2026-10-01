using System.Collections.Generic;

namespace Games.Modules.Ads
{
    public interface IAdsConfigSelector
    {
        AdsConfig Select(IReadOnlyList<AdsConfig> segmentConfigs, bool isIap, int level);
    }
}
