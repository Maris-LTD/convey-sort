namespace BallSort.UserSegment
{
    public class MonetizationDimension : ISegmentDimension
    {
        private const string FreeSilent = "Free Silent";
        private const string AdWatcher = "Ad Watcher";
        private const string PotentialBuyer = "Potential Buyer";
        private const string Minnow = "Minnow";
        private const string Dolphin = "Dolphin";
        private const string Whale = "Whale";
        private const string Unknown = "Unknown";

        private readonly IMonetizationMetrics _metrics;

        public MonetizationDimension(IMonetizationMetrics metrics)
        {
            _metrics = metrics;
        }

        public string Resolve(SegmentTrackingData data)
        {
            double ltv = _metrics.Ltv;
            double max = _metrics.MaxPurchase;
            double rwRate = Ratio(data.rewardVideoOpen, data.matchPlayNum);

            if (ltv > 0d)
            {
                if (ltv > 100d)
                    return Whale;
                if (max < 7d && rwRate > 1d)
                    return Minnow;
                if (max < 10d && ltv < 100d)
                    return Dolphin;
                return Unknown;
            }

            if (rwRate > 5d)
                return PotentialBuyer;
            if (rwRate > 1d && rwRate < 4d)
                return AdWatcher;

            if (data.intertitialOpen > 0 && Ratio(data.intertitialClose, data.intertitialOpen) < 0.7d)
                return FreeSilent;

            return Unknown;
        }

        private static double Ratio(double numerator, double denominator)
        {
            if (denominator <= 0d)
                return 0d;

            return numerator / denominator;
        }
    }
}
