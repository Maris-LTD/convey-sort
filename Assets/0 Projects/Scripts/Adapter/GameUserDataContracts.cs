using BallSort.Gameplay;
using Games.Core.Services;
using MNV;

namespace BallSort
{
    public interface IGamePurchasedData
    {
        bool IsRemoveAdsPurchased();
        double LTV { get; }
        double MaxPurchase { get; }
    }

    public interface IBallSortBoosterData : IGameBoosterData
    {
        BoosterData GetBoosterData(BoosterType boosterType);
        int GetBoosterAmount(BoosterType boosterType);
        void AddQuantity(BoosterType boosterType, int quantity, string source = null, bool addToCache = false);
        void SpendBooster(BoosterType boosterType, int quantity, string sink = null);
    }
}
