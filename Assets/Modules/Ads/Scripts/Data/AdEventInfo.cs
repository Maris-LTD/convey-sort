namespace Games.Modules.Ads
{
    public sealed class AdEventInfo
    {
        public AdFormatKind Format { get; }
        public string MediationSource { get; }
        public string AdUnitId { get; }
        public string Network { get; }
        public string Placement { get; }
        public double Revenue { get; }
        public string RevenuePrecision { get; }
        public string WaterfallName { get; }
        public string CreativeId { get; }

        public AdEventInfo(AdFormatKind format, string mediationSource, string adUnitId, string network,
            string placement, double revenue, string revenuePrecision, string waterfallName, string creativeId)
        {
            Format = format;
            MediationSource = mediationSource;
            AdUnitId = adUnitId;
            Network = network;
            Placement = placement;
            Revenue = revenue;
            RevenuePrecision = revenuePrecision;
            WaterfallName = waterfallName;
            CreativeId = creativeId;
        }
    }
}
