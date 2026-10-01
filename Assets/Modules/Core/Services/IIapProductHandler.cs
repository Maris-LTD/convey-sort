namespace Games.Core.Services
{
    public interface IIapProductHandler
    {
        bool Handles(string productId);
        void OnPurchased(string productId);
    }
}
