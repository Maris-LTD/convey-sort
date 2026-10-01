using Electron.Eject;
using Games.Core.Services;

namespace BallSort.UserSegment
{
    public class SkillDimension : ISegmentDimension
    {
        private const string Prefix = "S_";
        
        private const string Relaxer = Prefix + "Relaxer";
        private const string Blocked = Prefix + "Blocked";
        private const string Achiever = Prefix + "Achiever";
        private const string Strategist = Prefix + "Strategist";
        private const string Pro = Prefix + "Pro";
        private const string Chicken = Prefix + "Chicken";
        private const string Unknown = Prefix + "Unknown";

        private readonly Thresholds _t;

        [Inject] private readonly IGameUserData _userData;

        public SkillDimension(ISegmentConfig config)
        {
            _t = new Thresholds(config);
        }

        public string Resolve(SegmentTrackingData data)
        {
            if (data.matchPlayNum == 0)
                return Unknown;

            int level = _userData?.Level ?? 0;

            double failRate = Ratio(data.failNum, data.matchPlayNum);
            double avgTryAgain = Ratio(data.tryAgainNum, level - data.firstTryWinNum);
            double avgMatchPlay = Ratio(data.matchPlayNum, data.sessionTotal);
            double firstTryRate = Ratio(data.firstTryWinNum, level);
            double avgSession = Ratio(SumPlayTimes(data), data.sessionTotal);

            if (firstTryRate > _t.proFirstTry && failRate < _t.proFailRate)
                return Pro;

            if (avgMatchPlay > _t.achieverMatchPlay && avgTryAgain > _t.achieverTryAgain && firstTryRate > _t.achieverFirstTry)
                return Achiever;

            if (avgTryAgain < _t.strategistTryAgain && failRate < _t.strategistFailRate && avgSession > _t.strategistMinSession)
                return Strategist;

            if (data.lastTryAgainNum > _t.blockedLastTryAgain)
                return Blocked;

            if (failRate > _t.chickenFailRate && avgMatchPlay > _t.chickenMatchPlay)
                return Chicken;

            if (failRate < _t.relaxerFailRate && avgTryAgain < _t.relaxerTryAgain)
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

        private readonly struct Thresholds
        {
            public readonly float proFirstTry;
            public readonly float proFailRate;
            public readonly float achieverMatchPlay;
            public readonly float achieverTryAgain;
            public readonly float achieverFirstTry;
            public readonly float strategistTryAgain;
            public readonly float strategistFailRate;
            public readonly float strategistMinSession;
            public readonly float blockedLastTryAgain;
            public readonly float chickenFailRate;
            public readonly float chickenMatchPlay;
            public readonly float relaxerFailRate;
            public readonly float relaxerTryAgain;

            public Thresholds(ISegmentConfig c)
            {
                proFirstTry = c.Get("skill.proFirstTry", 0.8f);
                proFailRate = c.Get("skill.proFailRate", 0.3f);
                achieverMatchPlay = c.Get("skill.achieverMatchPlay", 6f);
                achieverTryAgain = c.Get("skill.achieverTryAgain", 3f);
                achieverFirstTry = c.Get("skill.achieverFirstTry", 0.6f);
                strategistTryAgain = c.Get("skill.strategistTryAgain", 3f);
                strategistFailRate = c.Get("skill.strategistFailRate", 0.4f);
                strategistMinSession = c.Get("skill.strategistMinSession", 900f);
                blockedLastTryAgain = c.Get("skill.blockedLastTryAgain", 5f);
                chickenFailRate = c.Get("skill.chickenFailRate", 0.7f);
                chickenMatchPlay = c.Get("skill.chickenMatchPlay", 6f);
                relaxerFailRate = c.Get("skill.relaxerFailRate", 0.5f);
                relaxerTryAgain = c.Get("skill.relaxerTryAgain", 2f);
            }
        }
    }
}
