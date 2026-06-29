namespace BallSort.UserSegment
{
    public class BoosterUsageDimension : ISegmentDimension
    {
        private const string BoosterIgnorer = "Booster Ignorer";
        private const string BoosterHoarder = "Booster Hoarder";
        private const string ReactiveUser = "Reactive User";
        private const string OnlyRevive = "Only Revive";
        private const string StrategicUser = "Strategic User";
        private const string AggressiveUser = "Aggressive User";
        private const string BoosterDependent = "Booster Dependent";
        private const string Unknown = "Unknown";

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

            if (rate > 1d && inFirstRate > 0.7d)
                return BoosterDependent;

            if (rate > 0.5d && failRate < 0.2d)
                return AggressiveUser;

            if (rate > 0.2d && rate < 0.5d && failRate < 0.5d)
                return StrategicUser;

            if (afterFailRate > 0.7d)
                return ReactiveUser;

            if (reviveRate > 0.7d)
                return OnlyRevive;

            if (rate < 0.2d && inventoryRate > 5d)
                return BoosterHoarder;

            if (rate < 0.1d && inventoryRate > 2d)
                return BoosterIgnorer;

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
