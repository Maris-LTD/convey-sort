namespace Games.Core.Services
{
    public interface IGamePurchaseHistory
    {
        bool HasPurchased(string productId);
        bool HasPurchasedMatching(string productIdPart);
    }
}
