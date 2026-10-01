namespace Games.Modules.Ads
{
    public interface IAdsAnalytics
    {
        string Offered(AdFormatKind format, string placement);
        void Requested(string requestId, AdFormatKind format, string placement);
        void Blocked(AdFormatKind format, string placement, AdsBlockReason reason);
        void ShowStarted(string requestId, AdFormatKind format, string placement);
        void ShowCancelled();
        void Unavailable(string requestId, AdFormatKind format, string placement, bool ready, bool allowed, AdsBlockReason reason);
    }
}
