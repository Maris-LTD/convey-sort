using System.Collections.Generic;

namespace BallSort
{
    public interface IAdsConfigSelector
    {
        AdsConfig Select(IReadOnlyList<AdsConfig> segmentConfigs, bool isIap, int level);
    }
}
