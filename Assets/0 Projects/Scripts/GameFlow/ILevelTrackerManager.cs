using BallSort.GameData;

namespace BallSort.GameFlow
{
    public interface ILevelTrackerManager
    {
        public void OnLevelStart(int level, LevelType levelType);
        public void OnLevelFailed(int level, LevelType levelType);
        public void OnLevelComplete(int level, LevelType levelType);
    }
}