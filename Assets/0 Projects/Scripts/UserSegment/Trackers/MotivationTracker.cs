namespace BallSort.UserSegment
{
    public class MotivationTracker
    {
        private readonly ISegmentTrackingStore _store;

        public MotivationTracker(ISegmentTrackingStore store)
        {
            _store = store;
        }

        public void OnEventDisplay() => _store.Data.eventDisplay++;

        public void OnEventJoined() => _store.Data.eventJoinNum++;

        public void OnEventClaimGift() => _store.Data.eventClaimGiftNum++;

        public void OnLeaderboardVisit() => _store.Data.leaderBoardVisitNum++;

        public void OnRivalEventDisplay()
        {
            _store.Data.rivalEventDisplayNum++;
            _store.Data.eventDisplay++;
        }

        public void OnRivalEventJoin()
        {
            _store.Data.rivalEventJoinNum++;
            _store.Data.eventJoinNum++;
        }
    }
}
