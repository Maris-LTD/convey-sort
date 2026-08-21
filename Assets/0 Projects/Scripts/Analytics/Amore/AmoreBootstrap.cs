using UnityEngine;

namespace BallSort.Analytics.Amore
{
    public static class AmoreBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            if (!Global.AppBuildVariant.TrackingEnabled)
                return;

            AmoreSession.TouchOpenApp();
            AmoreAdsCounters.Load();
            AmoreCoreBridge.Init(new AmoreGameDataSource());
        }
    }
}
