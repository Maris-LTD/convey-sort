using BallSort.Gameplay.Services;

namespace BallSort.Gameplay
{
    public interface IGameStatusService
    {
        public GameStatus CurrentStatus { get; }
        int GetReleasingHoldersCount();
    }
}