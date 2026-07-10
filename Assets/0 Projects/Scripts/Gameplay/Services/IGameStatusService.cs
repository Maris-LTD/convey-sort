using BallSort.Gameplay.Services;

namespace BallSort.Gameplay
{
    public interface IGameStatusService
    {
        public GameStatus CurrentStatus { get; }
        bool IsInputLocked { get; set; }
        int GetReleasingHoldersCount();
        void SetGameLose();
        void SetUp();
        void Clear();
    }
}