namespace Games.Core.Services
{
    public interface IGamePurchaseHistory
    {
        bool HasPurchased(string productId);
        bool HasPurchasedMatching(string productIdPart);
        float HighestPurchasePrice { get; }
        bool TryGetLastPurchase(out string productId, out float price);
    }
}
