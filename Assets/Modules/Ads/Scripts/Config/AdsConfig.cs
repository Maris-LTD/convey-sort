using System;
using System.Collections.Generic;

namespace Games.Modules.Ads
{
    public class AdsConfig
    {
        public int levelUnlock;
        public RewardAdsConfig reward = new();
        public InterAdsConfig inter = new();
    }

    public class RewardAdsConfig
    {
        public int levelUnlock;
        public int limitInLevel;
        public bool[] flags = Array.Empty<bool>();
    }

    public class InterAdsConfig
    {
        public float intervalInSeconds;
        public int intervalInLevel;
        public int levelUnlock;
        public Dictionary<int, float> specialFirstWaitBySessions;
        public bool[] flags = Array.Empty<bool>();
    }
}
