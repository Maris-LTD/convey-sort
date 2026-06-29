namespace BallSort.UserSegment
{
    public class MotivationDimension : ISegmentDimension
    {
        private const string Relaxer = "Relaxer";
        private const string CorePuzzleLove = "Core Puzzle Love";
        private const string Farmer = "Farmer";
        private const string Competitor = "Competitor";
        private const string Socializer = "Socializer";
        private const string Unknown = "Unknown";

        public string Resolve(SegmentTrackingData data)
        {
            double eventRate = Ratio(data.eventJoinNum, data.eventDisplay);
            double matchRate = Ratio(data.matchPlayNum, data.sessionTotal);
            double clanRate = Ratio(data.clanVisitNum, data.sessionTotal);
            double claimRate = Ratio(data.eventClaimGiftNum, data.eventJoinNum);
            double leaderRate = Ratio(data.leaderBoardVisitNum, data.sessionTotal);
            double rivalRate = Ratio(data.rivalEventJoinNum, data.rivalEventDisplayNum);

            if (eventRate > 0.8d && claimRate > 0.8d && matchRate > 8d)
                return Farmer;

            if (leaderRate > 0.9d || rivalRate > 0.8d)
                return Competitor;

            if (clanRate > 0.7d && data.clanHelp > 0.5d && data.clanRequest > 0.5d)
                return Socializer;

            if (eventRate < 0.3d && matchRate > 8d)
                return CorePuzzleLove;

            if (eventRate < 0.1d && clanRate < 0.1d)
                return Relaxer;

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
