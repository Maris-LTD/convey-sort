using BallSort.GameFlow;
using BallSort.Gameplay.Events;
using BallSort.Global;
using Electron.Eject;
using MNV;

namespace BallSort.Adapter
{
    public class LevelManagerAdapter : ILevelTrackerManager
    {
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameCoinData _gameCoinData;
        
        public void OnLevelStart(int level)
        {
            if (TestSession.HasPendingLevel) return;
            LevelManager.Instance.OnLevelStarted(level);
            _eventBus.Publish<TrackLevelStartedEvent>(new());
        }

        public void OnLevelFailed(int level)
        {
            if (TestSession.HasPendingLevel) return;
            LevelManager.Instance.OnLevelFailed(level);
            _eventBus.Publish<TrackLevelFailedEvent>(new());
        }

        public void OnLevelComplete(int level)
        {
            if (TestSession.HasPendingLevel) return;
            LevelManager.Instance.OnLevelCompleted(level);
            
            _gameCoinData.AddCoin(GameConfigAdapter.WinCoin, isEventCallLater: true, addToCache: true);
            _eventBus.Publish<TrackLevelCompletedEvent>(new());
        }
    }
}