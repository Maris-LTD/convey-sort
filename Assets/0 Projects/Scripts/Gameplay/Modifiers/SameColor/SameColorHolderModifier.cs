using BallSort.Gameplay.Modifiers;
using Electron.Eject;

namespace BallSort.Gameplay
{
    public class SameColorHolderModifier : IHolderModifier
    {
        [Inject] private readonly IColorReservationService _colorReservation;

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
            _colorReservation.RegisterColor(_requiredColor, holder);
        }

        public bool ModifyCanReceiveMover(Mover mover, bool currentCanReceive)
        {
            // ColorMatchId: camo ball mang màu ngụy trang trùng số với _requiredColor vẫn không thuộc
            // holder này — màu thật của nó chỉ lộ ra sau khi lột.
            return (mover.ColorMatchId == _requiredColor) && currentCanReceive;
        }

        public bool ModifyIsCompleted(bool currentIsCompleted)
        {
            return currentIsCompleted;
        }

        public bool ModifyCanShuffle(bool currentCanShuffle)
        {
            return currentCanShuffle;
        }

        public string GetHolderLayer(string currentLayer)
        {
            return currentLayer;
        }

        public void OnMoverReleased(int index) { }

        public void OnMoverReceived(int index, Mover mover) { }

        public void Dispose()
        {
            _colorReservation.UnregisterColor(_requiredColor);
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