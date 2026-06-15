using VcGame.Gameplay.Services;

namespace VcGame.Gameplay
{
    public interface IGameStatusService
    {
        public GameStatus CurrentStatus { get; }
        int GetReleasingHoldersCount();
    }
}