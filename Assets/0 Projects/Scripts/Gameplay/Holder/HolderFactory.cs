using BallSort.GameData;

namespace BallSort.Gameplay
{
      public class HolderFactory : IHolderFactory
      {
          private readonly IGameStatusService _gameStatusService;

          public HolderFactory(IGameStatusService gameStatusService)
          {
              _gameStatusService = gameStatusService;
          }

          public Holder CreateHolder(HolderData data, MoverMovementData movementData)
          {
              var movementStrategy = new HolderShuffleService();
              var moverFactory = new MoverFactory(_gameStatusService);
              return new Holder(data, movementData, _gameStatusService, movementStrategy, moverFactory);
          }
      }
}
