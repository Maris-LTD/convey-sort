namespace BallSort.GameFlow
{
    public interface ILevelTrackerManager
    {
        public void OnLevelStart(int level);
        public void OnLevelFailed(int level);
        public void OnLevelComplete(int level);
    }
}