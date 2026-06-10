using System;
using System.Collections.Generic;
using UnityEngine;

namespace VcGame.Gameplay
{
    [Serializable]
    public class ButtonMapping
    {
        public BoosterType type;
        public BoosterButtonView buttonView;
        public BoosterPreUseUI preUseUI;
    }
    
    public class BoosterButtonContainer : MonoBehaviour
    {
        [SerializeField] private BoosterConfigData configData;
        [SerializeField] private List<ButtonMapping> buttonMappings;

        public void Initialize(BoosterManager boosterManager, IBoosterInventory inventory, IGameStatusService gameStatusService)
        {
            if (buttonMappings == null || configData == null) return;

            foreach (var buttonMapping in buttonMappings)
            {
                var button = buttonMapping.buttonView;
                if (button != null)
                {
                    var data = configData.GetConfig(buttonMapping.type);
                    int quantity = inventory?.GetQuantity(buttonMapping.type) ?? 0;
                    bool isUnlocked = inventory != null && inventory.IsUnlocked(buttonMapping.type);
                    
                    button.Initialize(buttonMapping.type, data, quantity, isUnlocked, gameStatusService);
                }

                if (buttonMapping.preUseUI != null && boosterManager != null)
                {
                    boosterManager.RegisterPreUseUI(buttonMapping.type, buttonMapping.preUseUI);
                }
            }
        }
    }
}