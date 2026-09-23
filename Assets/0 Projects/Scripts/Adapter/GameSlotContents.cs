using Games.Core.Ui;
using Games.Modules.GameFlow;
using UnityEngine;

namespace BallSort
{
    public static class GameSlotContents
    {
        private const string Root = "UI/Slots/";

        public static void Provide(IModuleUiRegistry ui)
        {
            Provide(ui, GameFlowSlots.LoseOffer, "LoseGameShop_LosePopup");
            Provide(ui, GameFlowSlots.QuitOffer, "LoseGameShop_QuitPopup");
            Provide(ui, GameFlowSlots.InGameSettingsTools, "InGameSettingsTestButton");
        }

        private static void Provide(IModuleUiRegistry ui, string slotId, string prefabName)
        {
            GameObject prefab = Resources.Load<GameObject>(Root + prefabName);
            if (prefab != null)
                ui.Provide(slotId, prefab);
        }
    }
}
