using System.Collections.Generic;

namespace Games.Modules.Ads
{
    // adsConfigs[0] = IAP user. adsConfigs[1..] = IAA milestones resolved by level.
    public class AdsConfigSelector : IAdsConfigSelector
    {
        public AdsConfig Select(IReadOnlyList<AdsConfig> segmentConfigs, bool isIap, int level)
        {
            if (segmentConfigs == null || segmentConfigs.Count == 0)
                return null;

            if (isIap)
                return segmentConfigs[0];

            AdsConfig selected = null;
            for (int i = 1; i < segmentConfigs.Count; i++)
            {
                var config = segmentConfigs[i];
                if (config.levelUnlock > level)
                    continue;

                if (selected == null || config.levelUnlock > selected.levelUnlock)
                    selected = config;
            }

            if (selected != null)
                return selected;

            return segmentConfigs.Count > 1 ? segmentConfigs[1] : segmentConfigs[0];
        }
    }
}
