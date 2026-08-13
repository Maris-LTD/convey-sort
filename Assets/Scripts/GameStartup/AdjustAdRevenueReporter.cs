namespace MNV
{
    public static class AdjustAdRevenueReporter
    {
        private static bool isEnabled;

        public static void Enable()
        {
            if (isEnabled)
                return;

            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnAdRevenuePaid;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnAdRevenuePaid;
            MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += OnAdRevenuePaid;

            isEnabled = true;
        }

        public static void Disable()
        {
            if (!isEnabled)
                return;

            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent -= OnAdRevenuePaid;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent -= OnAdRevenuePaid;
            MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent -= OnAdRevenuePaid;

            isEnabled = false;
        }

        private static void OnAdRevenuePaid(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            AdjustManager.TrackAdRevenue(adInfo);
        }
    }
}
