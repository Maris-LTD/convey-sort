using Electron.Eject;
using Games.Core.Services;

namespace Games.Modules.Shop
{
    public class ShopEntry : IShopEntry
    {
        [Inject] private readonly IGamePopup _popup;

        public void ShowCoinShop()
        {
            _popup.Show<MiniShopPopup>();
        }
    }
}
