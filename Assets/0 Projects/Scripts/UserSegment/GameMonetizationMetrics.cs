using Electron.Eject;

namespace BallSort.UserSegment
{
    public class GameMonetizationMetrics : IMonetizationMetrics
    {
        [Inject] private readonly IGamePurchasedData _gameUserData;
        public double Ltv => _gameUserData.LTV;
        public double MaxPurchase => _gameUserData.MaxPurchase;
    }
}
