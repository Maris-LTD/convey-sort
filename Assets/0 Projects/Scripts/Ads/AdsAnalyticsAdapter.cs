using Games.Modules.Ads;

namespace BallSort
{
    public class AdsAnalyticsAdapter : IAdsAnalytics
    {
        public string Offered(AdFormatKind format, string placement) => string.Empty;

        public void Requested(string requestId, AdFormatKind format, string placement) { }

        public void Blocked(AdFormatKind format, string placement, AdsBlockReason reason) { }

        public void ShowStarted(string requestId, AdFormatKind format, string placement) { }

        public void ShowCancelled() { }

        public void Unavailable(string requestId, AdFormatKind format, string placement, bool ready, bool allowed,
            AdsBlockReason reason) { }
    }
}
