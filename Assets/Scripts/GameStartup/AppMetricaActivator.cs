using Io.AppMetrica;
using UnityEngine;

public static class AppMetricaActivator
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Activate()
    {
        if (!BallSort.Global.AppBuildVariant.TrackingEnabled)
            return;

#if UNITY_ANDROID
        string apiKey = "99eabdfd-2fdd-4975-96b7-4a34db75d43f";
#elif UNITY_IOS
        string apiKey = "5934b9e7-3a54-4988-a19c-f299852425f5";
#else
        string apiKey = "99eabdfd-2fdd-4975-96b7-4a34db75d43f";
#endif

        AppMetrica.Activate(new AppMetricaConfig(apiKey)
        {
            FirstActivationAsUpdate = !IsFirstLaunch(),
        });
    }

    private static bool IsFirstLaunch()
    {
        // Implement logic to detect whether the app is opening for the first time.
        // For example, you can check for files (settings, databases, and so on),
        // which the app creates on its first launch.
        return true;
    }
}