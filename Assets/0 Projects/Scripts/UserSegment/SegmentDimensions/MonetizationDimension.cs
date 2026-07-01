namespace BallSort.UserSegment
{
    public class MonetizationDimension : ISegmentDimension
    {
        private const string Prefix = "M_";
        
        private const string FreeSilent = Prefix + "Free Silent";
        private const string AdWatcher = Prefix + "Ad Watcher";
        private const string PotentialBuyer = Prefix + "Potential Buyer";
        private const string Minnow = Prefix + "Minnow";
        private const string Dolphin = Prefix + "Dolphin";
        private const string Whale = Prefix + "Whale";
        private const string Unknown = Prefix + "Unknown";

        private readonly IMonetizationMetrics _metrics;
        private readonly Thresholds _t;

        public MonetizationDimension(IMonetizationMetrics metrics, ISegmentConfig config)
        {
            _metrics = metrics;
            _t = new Thresholds(config);
        }

        public string Resolve(SegmentTrackingData data)
        {
            double ltv = _metrics.Ltv;
            double max = _metrics.MaxPurchase;
            double rwRate = Ratio(data.rewardVideoOpen, data.matchPlayNum);

            if (ltv > 0d)
            {
                if (ltv > _t.whaleLtv)
                    return Whale;
                if (max < _t.minnowMaxPurchase && rwRate > _t.minnowRwRate)
                    return Minnow;
                if (max < _t.dolphinMaxPurchase && ltv < _t.whaleLtv)
                    return Dolphin;
                return Unknown;
            }

            if (rwRate > _t.potentialRwRate)
                return PotentialBuyer;
            if (rwRate > _t.adWatcherRwMin && rwRate < _t.adWatcherRwMax)
                return AdWatcher;

            if (data.intertitialOpen > 0 && Ratio(data.intertitialClose, data.intertitialOpen) < _t.freeSilentCloseRate)
                return FreeSilent;

            return Unknown;
        }

        private static double Ratio(double numerator, double denominator)
        {
            if (denominator <= 0d)
                return 0d;

            return numerator / denominator;
        }

        private readonly struct Thresholds
        {
            public readonly float whaleLtv;
            public readonly float minnowMaxPurchase;
            public readonly float minnowRwRate;
            public readonly float dolphinMaxPurchase;
            public readonly float potentialRwRate;
            public readonly float adWatcherRwMin;
            public readonly float adWatcherRwMax;
            public readonly float freeSilentCloseRate;

            public Thresholds(ISegmentConfig c)
            {
                whaleLtv = c.Get("monetization.whaleLtv", 100f);
                minnowMaxPurchase = c.Get("monetization.minnowMaxPurchase", 7f);
                minnowRwRate = c.Get("monetization.minnowRwRate", 1f);
                dolphinMaxPurchase = c.Get("monetization.dolphinMaxPurchase", 10f);
                potentialRwRate = c.Get("monetization.potentialRwRate", 5f);
                adWatcherRwMin = c.Get("monetization.adWatcherRwMin", 1f);
                adWatcherRwMax = c.Get("monetization.adWatcherRwMax", 4f);
                freeSilentCloseRate = c.Get("monetization.freeSilentCloseRate", 0.7f);
            }
        }
    }
}
