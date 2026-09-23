using BallSort.Gameplay;
using Games.Core.Services;
using MNV;

namespace BallSort
{
    // Coin che bằng DisplayCoin được vì UI đọc qua adapter; booster/life thì UI (UILife,
    // BoosterButtonView) đọc thẳng state nên cách duy nhất để giữ chúng "chưa tới" là HOÃN
    // cộng thật cho tới khi item bay tới đích. FlushPending phải luôn được gọi (fly xong,
    // fly timeout, pause app) nếu không quà treo trong RAM và mất khi kill app.
    public interface IGameRewardCache
    {
        bool HasPending { get; }
        void FlushPending();
    }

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
