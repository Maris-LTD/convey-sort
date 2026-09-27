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
    public class LevelManagerAdapter : ILevelTrackerManager
    {
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameCoinData _gameCoinData;
        [Inject] private readonly IGameLiveData _gameLiveData;
        [Inject] private readonly IGameUserData _gameUserData;

        private bool _hasTrackedLevel;
        private int _trackedLevel;
        private bool _isFirstTry = true;
        
        public void OnLevelStart(int level, LevelType levelType, string entry = null)
        {
            if (TestSession.HasPendingLevel) return;
            TrackAttempt(level);
            _gameLiveData.UseLife();
            _eventBus.Publish(new LevelStartedEvent { Level = level, Difficulty = (int)levelType.ToDifficulty() });
            _eventBus.Publish(new TrackLevelStartedEvent { Level = level, Type = levelType, Entry = entry });
        }

        public void OnLevelFailed(int level, LevelType levelType)
        {
            if (TestSession.HasPendingLevel) return;
            _gameUserData.LevelResult(false, _isFirstTry);
            _eventBus.Publish(new LevelFailedEvent { Level = level });
            _eventBus.Publish(new TrackLevelFailedEvent { Level = level, Type = levelType });
        }

        public void OnLevelComplete(int level, LevelType levelType)
        {
            if (TestSession.HasPendingLevel)
            {
                Analytics.AnalyticsDebug.Log("OnLevelComplete BỎ QUA (HasPendingLevel = test/preview) -> không cộng reward, không log.");
                return;
            }
            // Save level result and progress to the next level
            _gameUserData.LevelResult(true, _isFirstTry);
            _gameLiveData.AddLife(1, source: VCGames.LiveOps.Analytics.Game.Source.LevelWin);
            _eventBus.Publish(new LevelCompletedEvent
            {
                Level = level, FirstTry = _isFirstTry, Difficulty = (int)levelType.ToDifficulty()
            });

            var winCoins = GameFlowConfig.WinCoin * GameFlowConfig.CoinMultiplier(levelType.ToDifficulty());
            _gameCoinData.AddCoin(winCoins, isEventCallLater: true, addToCache: true,
                source: VCGames.LiveOps.Analytics.Game.Source.LevelWin);
            _eventBus.Publish(new TrackLevelCompletedEvent { Level = level, Type = levelType });
        }

        private void TrackAttempt(int level)
        {
            if (_hasTrackedLevel && level == _trackedLevel)
            {
                _isFirstTry = false;
                return;
            }

            _hasTrackedLevel = true;
            _trackedLevel = level;
            _isFirstTry = true;
        }
    }
}