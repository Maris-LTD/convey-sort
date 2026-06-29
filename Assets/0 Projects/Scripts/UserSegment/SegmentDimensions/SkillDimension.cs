using MNV;

namespace BallSort.UserSegment
{
    public class SkillDimension : ISegmentDimension
    {
        private const string Relaxer = "Relaxer";
        private const string Blocked = "Blocked";
        private const string Achiever = "Achiever";
        private const string Strategist = "Strategist";
        private const string Pro = "Pro";
        private const string Chicken = "Chicken";
        private const string Unknown = "Unknown";

        private const double StrategistMinSessionSeconds = 900d;

        public string Resolve(SegmentTrackingData data)
        {
            if (data.matchPlayNum == 0)
                return Unknown;

            int level = UserData.Level;

            double failRate = Ratio(data.failNum, data.matchPlayNum);
            double avgTryAgain = Ratio(data.tryAgainNum, level - data.firstTryWinNum);
            double avgMatchPlay = Ratio(data.matchPlayNum, data.sessionTotal);
            double firstTryRate = Ratio(data.firstTryWinNum, level);
            double avgSession = Ratio(SumPlayTimes(data), data.sessionTotal);

            if (firstTryRate > 0.8d && failRate < 0.3d)
                return Pro;

            if (avgMatchPlay > 6d && avgTryAgain > 3d && firstTryRate > 0.6d)
                return Achiever;

            if (avgTryAgain < 3d && failRate < 0.4d && avgSession > StrategistMinSessionSeconds)
                return Strategist;

            if (data.lastTryAgainNum > 5)
                return Blocked;

            if (failRate > 0.7d && avgMatchPlay > 6d)
                return Chicken;

            if (failRate < 0.5d && avgTryAgain < 2d)
                return Relaxer;

            return Unknown;
        }

        private static double Ratio(double numerator, double denominator)
        {
            if (denominator <= 0d)
                return 0d;

            return numerator / denominator;
        }

        private static long SumPlayTimes(SegmentTrackingData data)
        {
            long sum = 0;
            var list = data.playTimes;
            for (int i = 0; i < list.Count; i++)
                sum += list[i];

            return sum;
        }
    }
}
