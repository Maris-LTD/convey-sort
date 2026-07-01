namespace BallSort.UserSegment
{
    public class BoosterUsageDimension : ISegmentDimension
    {
        private const string Prefix = "B_";
        
        private const string BoosterIgnorer = Prefix + "Booster Ignorer";
        private const string BoosterHoarder = Prefix + "Booster Hoarder";
        private const string ReactiveUser = Prefix + "Reactive User";
        private const string OnlyRevive = Prefix + "Only Revive";
        private const string StrategicUser = Prefix + "Strategic User";
        private const string AggressiveUser = Prefix + "Aggressive User";
        private const string BoosterDependent = Prefix + "Booster Dependent";
        private const string Unknown = Prefix + "Unknown";

        private readonly Thresholds _t;

        public BoosterUsageDimension(ISegmentConfig config)
        {
            _t = new Thresholds(config);
        }

        public string Resolve(SegmentTrackingData data)
        {
            if (data.matchPlayNum == 0)
                return Unknown;

            int totalUse = data.boosterUse + data.reviveBoosterUse + data.rwReviveBoosterUse;

            double rate = Ratio(totalUse, data.matchPlayNum);
            double failRate = Ratio(data.failNum, data.matchPlayNum);
            double inventoryRate = Ratio(data.boosterInventoryValue, data.matchPlayNum);
            double afterFailRate = Ratio(data.boosterUseAfterFail, totalUse);
            double reviveRate = Ratio(data.reviveBoosterUse + data.rwReviveBoosterUse, totalUse);
            double inFirstRate = Ratio(data.boosterUseInFirst, totalUse);

            if (rate > _t.dependentRate && inFirstRate > _t.dependentInFirst)
                return BoosterDependent;

            if (rate > _t.aggressiveRate && failRate < _t.aggressiveFailRate)
                return AggressiveUser;

            if (rate > _t.strategicRateMin && rate < _t.strategicRateMax && failRate < _t.strategicFailRate)
                return StrategicUser;

            if (afterFailRate > _t.reactiveAfterFail)
                return ReactiveUser;

            if (reviveRate > _t.onlyReviveRate)
                return OnlyRevive;

            if (rate < _t.hoarderRateMax && inventoryRate > _t.hoarderInventory)
                return BoosterHoarder;

            if (rate < _t.ignorerRateMax && inventoryRate > _t.ignorerInventory)
                return BoosterIgnorer;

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
            public readonly float dependentRate;
            public readonly float dependentInFirst;
            public readonly float aggressiveRate;
            public readonly float aggressiveFailRate;
            public readonly float strategicRateMin;
            public readonly float strategicRateMax;
            public readonly float strategicFailRate;
            public readonly float reactiveAfterFail;
            public readonly float onlyReviveRate;
            public readonly float hoarderRateMax;
            public readonly float hoarderInventory;
            public readonly float ignorerRateMax;
            public readonly float ignorerInventory;

            public Thresholds(ISegmentConfig c)
            {
                dependentRate = c.Get("booster.dependentRate", 1f);
                dependentInFirst = c.Get("booster.dependentInFirst", 0.7f);
                aggressiveRate = c.Get("booster.aggressiveRate", 0.5f);
                aggressiveFailRate = c.Get("booster.aggressiveFailRate", 0.2f);
                strategicRateMin = c.Get("booster.strategicRateMin", 0.2f);
                strategicRateMax = c.Get("booster.strategicRateMax", 0.5f);
                strategicFailRate = c.Get("booster.strategicFailRate", 0.5f);
                reactiveAfterFail = c.Get("booster.reactiveAfterFail", 0.7f);
                onlyReviveRate = c.Get("booster.onlyReviveRate", 0.7f);
                hoarderRateMax = c.Get("booster.hoarderRateMax", 0.2f);
                hoarderInventory = c.Get("booster.hoarderInventory", 5f);
                ignorerRateMax = c.Get("booster.ignorerRateMax", 0.1f);
                ignorerInventory = c.Get("booster.ignorerInventory", 2f);
            }
        }
    }
}
