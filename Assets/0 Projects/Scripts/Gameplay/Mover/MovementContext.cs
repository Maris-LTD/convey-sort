using BallSort.Gameplay.Board;

namespace BallSort.Gameplay
{
    public class MovementContext
    {
        public MoverMovement movement;
        public IBoardService boardService;
        public IHolderService holderService;
        public Mover mover;
    }
}
