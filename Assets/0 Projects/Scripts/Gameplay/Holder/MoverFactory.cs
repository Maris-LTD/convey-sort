using BallSort.GameData;

namespace BallSort.Gameplay
{
    public class MoverFactory : IMoverFactory
    {
        private readonly IGameStatusService _gameStatusService;

        public MoverFactory(IGameStatusService gameStatusService)
        {
            _gameStatusService = gameStatusService;
        }

        public Mover CreateMover(MoverData data)
        {
            if (data == null || data.colorId == -1)
            {
                return null;
            }

            var mover = new Mover(data, _gameStatusService)
            {
                GetHolder = () => null  // Holder will set this after creation
            };

            ModifierFactory.AttachMoverModifiers(mover);

            return mover;
        }
    }
}
