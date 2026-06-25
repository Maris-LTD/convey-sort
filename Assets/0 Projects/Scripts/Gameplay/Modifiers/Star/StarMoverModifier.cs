namespace BallSort.Gameplay
{
    public class StarMoverModifier : IMoverModifier, IExclusiveMoverModifier
    {
        public const string Key = "Star";

        public string ExclusiveKey => Key;

        public void Initialize(Mover mover) { }

        public bool ModifyCanClick(bool currentCanClick) => currentCanClick;

        public int ModifyColorId(int currentColorId) => currentColorId;

        public bool ModifyCanShuffle(bool canShuffle) => canShuffle;

        public void Dispose() { }
    }
}
