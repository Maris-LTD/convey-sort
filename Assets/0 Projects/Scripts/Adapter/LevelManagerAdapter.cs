using MNV;
using VcGame.GameFlow;

namespace VcGame.Adapter
{
    public class LevelManagerAdapter : ILevelTrackerManager
    {
        public void OnLevelStart(int level)
        {
            LevelManager.Instance.OnLevelStarted(level);
        }

        public void OnLevelFailed(int level)
        {
            LevelManager.Instance.OnLevelFailed(level);
        }

        public void OnLevelComplete(int level)
        {
            LevelManager.Instance.OnLevelCompleted(level);
        }
    }
}