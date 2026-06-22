using MNV;
using VcGame.GameFlow;
using VcGame.Global;

namespace VcGame.Adapter
{
    public class LevelManagerAdapter : ILevelTrackerManager
    {
        public void OnLevelStart(int level)
        {
            if (TestSession.HasPendingLevel) return;
            LevelManager.Instance.OnLevelStarted(level);
        }

        public void OnLevelFailed(int level)
        {
            if (TestSession.HasPendingLevel) return;
            LevelManager.Instance.OnLevelFailed(level);
        }

        public void OnLevelComplete(int level)
        {
            if (TestSession.HasPendingLevel) return;
            LevelManager.Instance.OnLevelCompleted(level);
            
            UserData.AddCoin(GameConfigAdapter.winCoin, true);
        }
    }
}