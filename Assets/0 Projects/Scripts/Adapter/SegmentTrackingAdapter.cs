using System;
using System.Collections.Generic;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Singletons;

namespace BallSort.UserSegment
{
    public class SegmentTrackingAdapter : PersistentMonoBehaviourSingleton<SegmentTrackingAdapter>
    {
        [Inject] private readonly SegmentHook _hook;
        [Inject] private readonly IEventBus _eventBus;
        
        private List<IDisposable>  _subscriptions = new();
        private bool _adShowing;
        private bool _sessionActive;

        private void Start()
        {
            Bind();
            TrackSessionStart();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            UnBind();
        }


        private void OnApplicationPause(bool pauseStatus)
        {
            if (_adShowing) return; // ad fullscreen gây pause/resume giả, bỏ qua

            if (pauseStatus) // pause = true => session ended
            {
                TrackSessionEnd();
            }
            else
            {
                TrackSessionStart();
            }
        }

        private void Bind()
        {
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelStartedEvent>(OnPlayLevel));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelCompletedEvent>(OnGameWon));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLevelFailedEvent>(OnGameLost));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<ContinueGameEvent>(OnLevelContinue));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<BoosterConsumedEvent>(OnBoosterConsumed));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackAdsImpressionEvent>(TrackAdsImpression));
            _subscriptions.Add(_eventBus.SubscribeAsDisposable<TrackLeaderBoardOpened>(TrackLeaderboardVisit));
        }

        private void UnBind()
        {
            foreach (var subscription in _subscriptions)
            {
                subscription.Dispose();
            }
            _subscriptions.Clear();
            _subscriptions = null;
        }


        private void TrackSessionStart()
        {
            if (_sessionActive)
                return;

            _sessionActive = true;
            _hook.OnSessionStart();
        }

        private void TrackSessionEnd()
        {
            if (!_sessionActive)
                return;

            _sessionActive = false;
            _hook.OnSessionEnd();
        }

        private void OnLevelContinue(ContinueGameEvent evt) => _hook.OnLevelContinue(evt.isReward);

        private void TrackInterImpression(InterPlacement placement, bool isOpen)
            => _hook.OnInterImpression(placement, isOpen);

        private void TrackRewardImpression(RewardPlacement placement, bool isOpen)
            => _hook.OnRewardImpression(placement, isOpen);

        private void TrackAdsImpression(TrackAdsImpressionEvent evt)
        {
            _adShowing = evt.isOpen;

            if (evt.isInter)
            {
                TrackInterImpression(evt.interPlacement, evt.isOpen);
            }
            else
            {
                TrackRewardImpression(evt.rewardPlacement, evt.isOpen);
            }
        }

        private void TrackLeaderboardVisit(TrackLeaderBoardOpened evt) => _hook.OnLeaderboardVisit();

        private void OnPlayLevel(TrackLevelStartedEvent evt) => _hook.OnLevelStart();

        private void OnGameWon(TrackLevelCompletedEvent evt) => _hook.OnLevelComplete();

        private void OnGameLost(TrackLevelFailedEvent evt) => _hook.OnLevelFail();

        private void OnBoosterConsumed(BoosterConsumedEvent evt) => _hook.OnBoosterUsed(evt.isFreeBooster);
    }
}
