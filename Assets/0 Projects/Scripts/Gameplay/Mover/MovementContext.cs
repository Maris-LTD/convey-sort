using VcGame.Gameplay.Board;

namespace VcGame.Gameplay
{
    public class MovementContext
    {
        public MoverMovement movement;
        public IBoardService boardService;
        public IHolderService holderService;
        public Mover mover;
    }
}
