using BallSort.GameFlow;
using Electron.Eject;
using LoaGame = VCGames.LiveOps.Analytics.Game;

namespace BallSort.Analytics.Amore
{
    /// <summary>
    /// `position` của sheet Event = user ĐANG Ở ĐÂU, không phải loại popup nào. Suy từ container
    /// (mini_shop/starter_pack/...) là sai: MiniShopPopup và các offer popup mở được ở CẢ home lẫn
    /// in-game, nên gần như mọi event đều ra "home". Nguồn sự thật là IGameContextService.IsInGame.
    /// </summary>
    public static class AmorePosition
    {
        public const string Home = "home";
        public const string InGame = "in_game";
        public const string Shop = "shop";

        public static bool IsInGame => Eject.GetService<IGameContextService>()?.IsInGame ?? false;

        /// <summary>Dùng cho IapOpen / AdsRvOffer / AdsRvComplete — doc chỉ cho home | in_game.</summary>
        public static string Current => IsInGame ? InGame : Home;

        /// <summary>
        /// IapSuccess có thêm giá trị `shop` (doc: shop / home / in_game): đang chơi thì in_game,
        /// mua từ ShopPage thì shop, còn lại là home.
        /// </summary>
        public static string ForPurchase(string purchaseWhere)
        {
            if (IsInGame) return InGame;
            return purchaseWhere == LoaGame.PurchaseWhere.Shop ? Shop : Home;
        }
    }
}
