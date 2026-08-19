using System;

namespace BallSort.UserSegment
{
    public class SegmentHook
    {
        private readonly ISegmentTrackingStore _store;
        private readonly EngagementTracker _engagement;
        private readonly SkillTracker _skill;
        private readonly MonetizationTracker _monetization;
        private readonly MotivationTracker _motivation;
        private readonly BoosterUsageTracker _boosterUsage;

        public SegmentHook(ISegmentTrackingStore store)
        {
            _store = store;
            _engagement = new EngagementTracker(store);
            _skill = new SkillTracker(store);
            _monetization = new MonetizationTracker(store);
            _motivation = new MotivationTracker(store);
            _boosterUsage = new BoosterUsageTracker(store);
        }

        public void OnSessionStart()
        {
            _engagement.OnSessionStart();
            _store.MarkChanged();
        }

        public void OnSessionEnd()
        {
            _engagement.OnSessionEnd();
            _store.MarkChanged();
        }

        public void OnLevelStart()
        {
            EnsureDay();
            _engagement.OnMatchStart();
            _skill.OnLevelStart();
            _monetization.OnLevelStart();
            _boosterUsage.OnLevelStart();
            _store.MarkChanged();
        }

        public void OnLevelComplete()
        {
            EnsureDay();
            _skill.OnLevelComplete();
            _store.MarkChanged();
        }

        public void OnLevelFail()
        {
            EnsureDay();
            _skill.OnLevelFail();
            _store.MarkChanged();
        }
        
        private void EnsureDay() => SegmentDayRoll.Ensure(_store.Data, DateTime.UtcNow);

        public void OnLevelContinue(bool isReward)
        {
            _boosterUsage.OnLevelContinue(isReward);
            _store.MarkChanged();
        }

        public void OnInterImpression(InterPlacement placement, bool isOpen)
        {
            _monetization.OnInterImpression(isOpen);
            _store.MarkChanged();
        }

        public void OnRewardImpression(RewardPlacement placement, bool isOpen)
        {
            _monetization.OnRewardImpression(placement, isOpen);
            _store.MarkChanged();
        }

        public void OnBoosterUsed(bool isReward)
        {
            _boosterUsage.OnBoosterUsed(isReward);
            _store.MarkChanged();
        }

        public void OnEventDisplay()
        {
            _motivation.OnEventDisplay();
            _store.MarkChanged();
        }

        public void OnEventJoined()
        {
            _motivation.OnEventJoined();
            _store.MarkChanged();
        }

        public void OnEventClaimGift()
        {
            _motivation.OnEventClaimGift();
            _store.MarkChanged();
        }

        public void OnLeaderboardVisit()
        {
            _motivation.OnLeaderboardVisit();
            _store.MarkChanged();
        }

        public void OnRivalEventDisplay()
        {
            _motivation.OnRivalEventDisplay();
            _store.MarkChanged();
        }

        public void OnRivalEventJoin()
        {
            _motivation.OnRivalEventJoin();
            _store.MarkChanged();
        }
    }
}
