using AdjustSdk;
using System.Collections.Generic;
using UnityEngine;

namespace MNV
{
    public static class AdjustManager
    {
        private static bool isInitialized;

        public static bool IsInitialized => isInitialized;

        public static void Initialize()
        {
            if (isInitialized)
                return;

#if UNITY_ANDROID
            string appToken = "xpphheg850xs";
#elif UNITY_IOS
        string appToken = "YOUR_IOS_TOKEN";
#else
        string appToken = string.Empty;
#endif

            var config = new AdjustConfig(appToken,
#if UNITY_EDITOR
                AdjustEnvironment.Sandbox
#else
            AdjustEnvironment.Production
#endif
            );

            Adjust.InitSdk(config);

            isInitialized = true;

            Debug.Log("Adjust Initialized");
        }

        public static void TrackEvent(string eventToken)
        {
            if (!isInitialized)
                return;

            Adjust.TrackEvent(
                new AdjustEvent(eventToken));
        }

        public static void TrackEvent(string eventToken, Dictionary<string, string> parameters = null)
        {
            if (!isInitialized)
                return;

            var adjustEvent = new AdjustEvent(eventToken);

            if (parameters != null)
            {
                foreach (var pair in parameters)
                {
                    adjustEvent.AddCallbackParameter(
                        pair.Key,
                        pair.Value);
                }
            }

            Adjust.TrackEvent(adjustEvent);
        }

        private static void TrackAdRevenue(MaxSdkBase.AdInfo adInfo)
        {
            AdjustAdRevenue adjustAdRevenue = new AdjustAdRevenue("applovin_max_sdk");

            adjustAdRevenue.SetRevenue(adInfo.Revenue, "USD");
            adjustAdRevenue.AdRevenueNetwork = adInfo.NetworkName;
            adjustAdRevenue.AdRevenueUnit = adInfo.AdUnitIdentifier;
            adjustAdRevenue.AdRevenuePlacement = adInfo.Placement;

            Adjust.TrackAdRevenue(adjustAdRevenue);
        }
    }

    public class AdjustEvents
    {
        public const string IAP = "rd5zy7";
    }
}