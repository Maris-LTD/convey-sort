using BallSort.GameData;
using BallSort.GameFlow;
using BallSort.Gameplay.Events;
using BallSort.Tutorial;
using Electron.Eject;
using Games.Core.Events;
using Games.Modules.GameFlow;

namespace BallSort
{
    public class LevelSessionAdapter : ILevelSession
    {
        [Inject] private readonly ILevelFlowService _levelFlow;
        [Inject] private readonly IGameNavigationService _navigation;
        [Inject] private readonly ILevelTrackerManager _levelTracker;

        public bool IsTutorialEnabled => TutorialManager.IsTutorialEnabled;

        public LevelDifficulty GetDifficulty(int level)
        {
            return LevelLoader.LoadLevelType(level).ToDifficulty();
        }

        public void NextLevel()
        {
            _levelFlow?.CheckNextLevel();
        }

        public void QuitToHome()
        {
            _navigation.QuitToHome();
        }

        public void RetryLevel()
        {
            _navigation.RetryLevel();
        }

        public void ContinueLevel(bool byReward)
        {
            GameEventBus.Publish(new ContinueGameEvent { isReward = byReward });
        }

        public void ReportLevelFailed(int level)
        {
            _levelTracker.OnLevelFailed(level, LevelLoader.LoadLevelType(level));
        }
    }

    public static class LevelDifficultyExtensions
    {
        public static LevelDifficulty ToDifficulty(this LevelType levelType) => levelType switch
        {
            LevelType.Hard => LevelDifficulty.Hard,
            LevelType.SuperHard => LevelDifficulty.SuperHard,
            _ => LevelDifficulty.Normal
        };
    }
}
