using Electron.Eject;
using Games.Core.Services;
using MNV;

namespace BallSort
{
    public class ShopEntryAdapter : IShopEntry
    {
        [Inject] private readonly IGamePopup _popup;

        public void ShowCoinShop()
        {
            _popup.Show<MiniShopPopup>();
        }
    }
}
