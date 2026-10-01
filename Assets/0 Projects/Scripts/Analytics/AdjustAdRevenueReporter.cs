using Electron.Eject;
using Games.Modules.Ads;

namespace MNV
{
    public static class AdjustAdRevenueReporter
    {
        private static IAdsEvents adsEvents;

        public static void Enable()
        {
            if (adsEvents != null)
                return;

            adsEvents = Eject.GetService<IAdsEvents>();
            if (adsEvents != null)
                adsEvents.RevenuePaid += OnAdRevenuePaid;
        }

        public static void Disable()
        {
            if (adsEvents == null)
                return;

            adsEvents.RevenuePaid -= OnAdRevenuePaid;
            adsEvents = null;
        }

        private static void OnAdRevenuePaid(AdEventInfo adInfo)
        {
            AdjustManager.TrackAdRevenue(adInfo);
        }
    }
}
