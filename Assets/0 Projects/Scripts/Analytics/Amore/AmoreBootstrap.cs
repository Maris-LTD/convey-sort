using UnityEngine;

namespace BallSort.Analytics.Amore
{
    public static class AmoreBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            AmoreSession.TouchOpenApp();
            AmoreAdsCounters.Load();
            AmoreCoreBridge.Init(new AmoreGameDataSource());
        }
    }
}
