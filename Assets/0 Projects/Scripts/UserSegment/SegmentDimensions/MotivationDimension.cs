namespace BallSort.UserSegment
{
    public class MotivationDimension : ISegmentDimension
    {
        private const string Prefix = "Mo_";
        
        private const string Relaxer = Prefix + "Relaxer";
        private const string CorePuzzleLove = Prefix + "Core Puzzle Love";
        private const string Farmer = Prefix + "Farmer";
        private const string Competitor = Prefix + "Competitor";
        private const string Socializer = Prefix + "Socializer";
        private const string Unknown = Prefix + "Unknown";

        private readonly Thresholds _t;

        public MotivationDimension(ISegmentConfig config)
        {
            _t = new Thresholds(config);
        }

        public string Resolve(SegmentTrackingData data)
        {
            double eventRate = Ratio(data.eventJoinNum, data.eventDisplay);
            double matchRate = Ratio(data.matchPlayNum, data.sessionTotal);
            double clanRate = Ratio(data.clanVisitNum, data.sessionTotal);
            double claimRate = Ratio(data.eventClaimGiftNum, data.eventJoinNum);
            double leaderRate = Ratio(data.leaderBoardVisitNum, data.sessionTotal);
            double rivalRate = Ratio(data.rivalEventJoinNum, data.rivalEventDisplayNum);

            if (eventRate > _t.farmerEventRate && claimRate > _t.farmerClaimRate && matchRate > _t.farmerMatchRate)
                return Farmer;

            if (leaderRate > _t.competitorLeaderRate || rivalRate > _t.competitorRivalRate)
                return Competitor;

            if (clanRate > _t.socializerClanRate && data.clanHelp > _t.socializerClanHelp && data.clanRequest > _t.socializerClanRequest)
                return Socializer;

            if (eventRate < _t.corePuzzleEventRate && matchRate > _t.corePuzzleMatchRate)
                return CorePuzzleLove;

            if (eventRate < _t.relaxerEventRate && clanRate < _t.relaxerClanRate)
                return Relaxer;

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
            public readonly float farmerEventRate;
            public readonly float farmerClaimRate;
            public readonly float farmerMatchRate;
            public readonly float competitorLeaderRate;
            public readonly float competitorRivalRate;
            public readonly float socializerClanRate;
            public readonly float socializerClanHelp;
            public readonly float socializerClanRequest;
            public readonly float corePuzzleEventRate;
            public readonly float corePuzzleMatchRate;
            public readonly float relaxerEventRate;
            public readonly float relaxerClanRate;

            public Thresholds(ISegmentConfig c)
            {
                farmerEventRate = c.Get("motivation.farmerEventRate", 0.8f);
                farmerClaimRate = c.Get("motivation.farmerClaimRate", 0.8f);
                farmerMatchRate = c.Get("motivation.farmerMatchRate", 8f);
                competitorLeaderRate = c.Get("motivation.competitorLeaderRate", 0.9f);
                competitorRivalRate = c.Get("motivation.competitorRivalRate", 0.8f);
                socializerClanRate = c.Get("motivation.socializerClanRate", 0.7f);
                socializerClanHelp = c.Get("motivation.socializerClanHelp", 0.5f);
                socializerClanRequest = c.Get("motivation.socializerClanRequest", 0.5f);
                corePuzzleEventRate = c.Get("motivation.corePuzzleEventRate", 0.3f);
                corePuzzleMatchRate = c.Get("motivation.corePuzzleMatchRate", 8f);
                relaxerEventRate = c.Get("motivation.relaxerEventRate", 0.1f);
                relaxerClanRate = c.Get("motivation.relaxerClanRate", 0.1f);
            }
        }
    }
}
