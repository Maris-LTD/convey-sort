using Games.Core.Ui;
using Games.Modules.GameFlow;
using Games.Modules.Shop;
using UnityEngine;

namespace BallSort
{
    public static class GameSlotContents
    {
        private const string Root = "UI/Slots/";

        public static void Provide(IModuleUiRegistry ui)
        {
            Provide(ui, GameFlowSlots.InGameSettingsTools, "InGameSettingsTestButton");
            Provide(ui, ShopSlots.ShopCoinHud, "ShopPageCoin");
            Provide(ui, ShopSlots.MiniShopCoinHud, "MiniShopCoin");
            Provide(ui, "home.offer_rail", "FloatingChestButton");
        }

        private static void Provide(IModuleUiRegistry ui, string slotId, string prefabName)
        {
            GameObject prefab = Resources.Load<GameObject>(Root + prefabName);
            if (prefab != null)
                ui.Provide(slotId, prefab);
        }
    }
}
