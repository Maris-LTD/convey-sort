using System;
using System.Collections;
using System.Collections.Generic;
using BallSort.GameData;
using BallSort.GameFlow;
using BallSort.Gameplay.Events;
using BallSort.Global;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;
using Games.Modules.GameFlow;

namespace BallSort.Adapter
{
    public class GameplayHostAdapter : IGameplayHost
    {
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly ILevelTrackerManager _levelTracker;
        [Inject] private readonly ILevelMusic _levelMusic;

        public bool OutGameEnabled => AppBuildVariant.OutGameEnabled;
        public bool HasPendingTestLevel => TestSession.HasPendingLevel;
        public int QuickSpamLevel => GameConfigAdapter.QuickSpamLevel;

        public void NotifyPlayerAt(int level) => LevelLoader.NotifyPlayerAt(level);

        public IEnumerator EnsureLevelReady(int level, Action onReady) => LevelLoader.EnsureReady(level, onReady);

        public void OnPlayFromHome() => AmoreCoreEvents.GameLoadingFromHome();

        public void OnLevelStarted(int level, string entry)
        {
            _eventBus.Publish(new PlayLevelEvent { LevelIndex = level });
            _levelTracker.OnLevelStart(level, LevelLoader.LoadLevelType(level), entry);
            _levelMusic.PlayLvMusic(LevelLoader.LoadLevelType(level));
        }

        public void OnLevelWon(int level)
        {
            _levelTracker?.OnLevelComplete(level, LevelLoader.LoadLevelType(level));
        }

        public void OnLevelQuit(int level)
        {
            _eventBus.Publish(new TrackLevelQuitEvent { Level = level, Type = LevelLoader.LoadLevelType(level) });
        }

        public IDisposable SubscribeLevelResults(Action onWon, Action<List<string>> onLost, Action onRetry)
        {
            return new SubscriptionGroup(
                _eventBus.SubscribeAsDisposable<GameWonEvent>(_ => onWon?.Invoke()),
                _eventBus.SubscribeAsDisposable<GameLostEvent>(evt => onLost?.Invoke(evt.ReasonIds)),
                _eventBus.SubscribeAsDisposable<GameRetryEvent>(_ => onRetry?.Invoke()));
        }

        private sealed class SubscriptionGroup : IDisposable
        {
            private IDisposable[] _subscriptions;

            public SubscriptionGroup(params IDisposable[] subscriptions)
            {
                _subscriptions = subscriptions;
            }

            public void Dispose()
            {
                if (_subscriptions == null)
                    return;

                foreach (IDisposable subscription in _subscriptions)
                    subscription?.Dispose();

                _subscriptions = null;
            }
        }
    }
}
