using BallSort.GameData;

namespace BallSort.GameFlow
{
    public interface ILevelTrackerManager
    {
        /// <param name="entry">Hằng EntryPoint.* của registry (map/replay/continue/...). Null -> map.</param>
        public void OnLevelStart(int level, LevelType levelType, string entry = null);
        public void OnLevelFailed(int level, LevelType levelType);
        public void OnLevelComplete(int level, LevelType levelType);
    }
}