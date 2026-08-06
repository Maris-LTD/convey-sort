using BallSort.GameData;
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
        
        public void OnLevelStart(int level, LevelType levelType, string entry = null)
        {
            if (TestSession.HasPendingLevel) return;
            LevelManager.Instance.OnLevelStarted(level);
            _eventBus.Publish(new TrackLevelStartedEvent { Level = level, Type = levelType, Entry = entry });
        }

        public void OnLevelFailed(int level, LevelType levelType)
        {
            if (TestSession.HasPendingLevel) return;
            LevelManager.Instance.OnLevelFailed(level);
            _eventBus.Publish(new TrackLevelFailedEvent { Level = level, Type = levelType });
        }

        public void OnLevelComplete(int level, LevelType levelType)
        {
            if (TestSession.HasPendingLevel)
            {
                Analytics.AnalyticsDebug.Log("OnLevelComplete BỎ QUA (HasPendingLevel = test/preview) -> không cộng reward, không log.");
                return;
            }
            LevelManager.Instance.OnLevelCompleted(level);

            var coinMultiplier = 1;
            if (levelType == LevelType.Hard)
            {
                coinMultiplier = GameConfigAdapter.HardMultiplier;
            }
            else if (levelType == LevelType.SuperHard)
            {
                coinMultiplier = GameConfigAdapter.SuperHardMultiplier;
            }
            
            var winCoins = GameConfigAdapter.WinCoin * coinMultiplier;
            _gameCoinData.AddCoin(winCoins, isEventCallLater: true, addToCache: true);
            Analytics.GameEconomyAnalytics.Earn(
                VCGames.LiveOps.Analytics.Game.ResourceType.Coin, winCoins,
                VCGames.LiveOps.Analytics.Game.Source.LevelWin);
            _eventBus.Publish(new TrackLevelCompletedEvent { Level = level, Type = levelType });
        }
    }
}