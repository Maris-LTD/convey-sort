using BallSort;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;
using Games.Core.Singletons;

namespace MNV
{
    public class LevelManager : MonoSingleton<LevelManager>
    {
        [Inject] readonly IGameLiveData _gameLiveData;
        
        private LevelDataTracker _levelDataTracker;

        public void OnLevelStarted(int level)
        {
            if (_levelDataTracker == null || level != _levelDataTracker.levelIndex)
            {
                _levelDataTracker = new LevelDataTracker(){levelIndex = level};            
            }
            else
            {
                _levelDataTracker.isFirstTry = false;
            }

            _gameLiveData.UseLife();
        }
        
        public void OnLevelCompleted(int level)
        {
            // Save level result and progress to the next level
            UserData.LevelResult(true, _levelDataTracker.isFirstTry);
            UserData.AddLife(1, source: VCGames.LiveOps.Analytics.Game.Source.LevelWin);
            GameEventBus.Publish(new LevelCompletedEvent { Level = level, FirstTry = _levelDataTracker.isFirstTry });
        }

        public void OnLevelFailed(int level)
        {
            UserData.LevelResult(false, _levelDataTracker.isFirstTry);
            GameEventBus.Publish(new LevelFailedEvent { Level = level });
        }
    }
}