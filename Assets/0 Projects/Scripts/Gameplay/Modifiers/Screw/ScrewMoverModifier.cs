namespace BallSort.Gameplay
{
    public class ScrewMoverModifier : IMoverModifier
    {
        public void Initialize(Mover mover) { }

        public bool ModifyCanClick(bool currentCanClick) => false;

        public int ModifyColorId(int currentColorId) => currentColorId;

        public bool ModifyCanShuffle(bool canShuffle) => false;

        public void Dispose() { }
    }
}
