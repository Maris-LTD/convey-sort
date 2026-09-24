namespace Games.Modules.Ads
{
    public readonly struct AdsInitResult
    {
        public static readonly AdsInitResult Failed = new(false, false, "Unknown", "N/A");

        public bool Initialized { get; }
        public bool TrackingResolved { get; }
        public string Geography { get; }
        public string TrackingStatus { get; }

        public AdsInitResult(bool initialized, bool trackingResolved, string geography, string trackingStatus)
        {
            Initialized = initialized;
            TrackingResolved = trackingResolved;
            Geography = geography;
            TrackingStatus = trackingStatus;
        }
    }
}
