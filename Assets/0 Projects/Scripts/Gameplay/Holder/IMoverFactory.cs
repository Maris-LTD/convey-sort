using BallSort.GameData;

namespace BallSort.Gameplay
{
    public interface IMoverFactory
    {
        /// Creates a new Mover instance with modifiers attached
        Mover CreateMover(MoverData data);
    }
}
