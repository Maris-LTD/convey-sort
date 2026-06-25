namespace BallSort.Gameplay.Services
{
    /// <summary>
    /// Interface for pausing and resuming the game.
    /// </summary>
    public interface IGamePause
    {
        void Pause();
        void Resume();
    }
}
