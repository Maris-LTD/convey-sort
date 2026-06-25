namespace BallSort.Gameplay
{
    public class StarHolderModifier : IHolderModifier, IExclusiveHolderModifier
    {
        public string ExclusiveKey => StarMoverModifier.Key;

        public void Initialize(Holder holder) { }

        public bool ModifyCanReceiveMover(Mover mover, bool currentCanReceive) => currentCanReceive;

        public bool ModifyIsCompleted(bool currentIsCompleted) => currentIsCompleted;

        public bool ModifyCanShuffle(bool currentCanShuffle) => currentCanShuffle;

        public string GetHolderLayer(string currentLayer) => currentLayer;

        public void OnMoverReleased(int index) { }

        public void OnMoverReceived(int index, Mover mover) { }

        public void Dispose() { }

        public bool OverrideInitialMovers(System.Collections.Generic.List<GameData.MoverData> rawMovers, System.Collections.Generic.List<Mover> targetMovers, System.Func<GameData.MoverData, Mover> instantiator)
        {
            return false;
        }

        public bool ModifyCanClickMover(Mover mover, bool currentCanClick) => currentCanClick;
    }
}
