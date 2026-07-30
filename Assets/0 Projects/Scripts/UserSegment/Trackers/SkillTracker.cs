namespace BallSort.UserSegment
{
    public class SkillTracker
    {
        private readonly ISegmentTrackingStore _store;

        public SkillTracker(ISegmentTrackingStore store)
        {
            _store = store;
        }

        public void OnLevelStart()
        {
            var data = _store.Data;
            if (data.lastTryAgainNum > 0)
                data.tryAgainNum++;
        }

        public void OnLevelFail()
        {
            var data = _store.Data;
            data.failNum++;
            data.lastTryAgainNum++;

            data.loseSession++;
            data.loseDay++;
        }

        public void OnLevelComplete()
        {
            var data = _store.Data;
            if (data.lastTryAgainNum == 0)
                data.firstTryWinNum++;

            data.lastTryAgainNum = 0;
            data.winSession++;
            data.winDay++;
        }
    }
}
