namespace BallSort.Gameplay
{
    public class LockMoverModifier : IMoverModifier
    {
        private Mover _mover;

        public int LockColorId { get; }

        public LockMoverModifier(string mechanicData)
        {
            if (int.TryParse(mechanicData, out int colorId))
            {
                LockColorId = colorId;
            }
            else
            {
                LockColorId = -1;
            }
        }

        public void Initialize(Mover mover)
        {
            _mover = mover;
        }

        public bool ModifyCanClick(bool currentCanClick)
        {
            return currentCanClick;
        }

        public int ModifyColorId(int currentColorId)
        {
            return currentColorId;
        }

        public bool ModifyCanShuffle(bool canShuffle)
        {
            return canShuffle;
        }

        public void Dispose()
        {
            _mover = null;
        }
    }
}