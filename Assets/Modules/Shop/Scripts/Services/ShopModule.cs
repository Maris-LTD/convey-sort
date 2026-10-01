using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.Shop
{
    public class ShopModule : ILiveOpsModule
    {
        [Inject] private readonly IModuleUiRegistry _ui;

        private GameObject _loseOffer;
        private GameObject _quitOffer;

        public void Install()
        {
            _loseOffer = Provide(ShopSlots.LoseOffer, ShopSlots.LoseOfferPrefab);
            _quitOffer = Provide(ShopSlots.QuitOffer, ShopSlots.QuitOfferPrefab);
        }

        public void Uninstall()
        {
            Withdraw(ShopSlots.LoseOffer, _loseOffer);
            Withdraw(ShopSlots.QuitOffer, _quitOffer);
            _loseOffer = null;
            _quitOffer = null;
        }

        private GameObject Provide(string slotId, string path)
        {
            GameObject prefab = Resources.Load<GameObject>(path);
            if (prefab != null)
                _ui.Provide(slotId, prefab);

            return prefab;
        }

        private void Withdraw(string slotId, GameObject prefab)
        {
            if (prefab != null)
                _ui?.Withdraw(slotId, prefab);
        }
    }
}
