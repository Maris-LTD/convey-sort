namespace VcGame.Gameplay
{
    public class SameColorHolderModifier : IHolderModifier
    {
        private Holder _holder;
        private readonly int _requiredColor;

        public int RequiredColor => _requiredColor; 
        
        public SameColorHolderModifier(string data)
        {
            _requiredColor = int.Parse(data);
        }
        
        public void Initialize(Holder holder)
        {
            _holder = holder;
        }

        public bool ModifyCanReceiveMover(Mover mover, bool currentCanReceive)
        {
            return (mover.ColorId == _requiredColor ) &&  currentCanReceive;
        }

        public bool ModifyIsCompleted(bool currentIsCompleted)
        {
            return currentIsCompleted;
        }

        public void OnMoverReleased(int index) { }

        public void OnMoverReceived(int index, Mover mover) { }

        public void Dispose()
        {
            _holder = null;
        }

        public bool OverrideInitialMovers(System.Collections.Generic.List<GameData.MoverData> rawMovers, System.Collections.Generic.List<Mover> targetMovers, System.Func<GameData.MoverData, Mover> instantiator)
        {
            return false;
        }

        public bool ModifyCanClickMover(Mover mover, bool currentCanClick)
        {
            return currentCanClick;
        }
    }
}