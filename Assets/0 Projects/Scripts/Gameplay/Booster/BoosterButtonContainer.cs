using System;
using System.Collections.Generic;
using BallSort.Gameplay.Events;
using MNV;
using UnityEngine;

namespace BallSort.Gameplay
{
    [Serializable]
    public class ButtonMapping
    {
        public BoosterType type;
        public BoosterButtonView buttonView;
    }
    
    public class BoosterButtonContainer : MonoBehaviour
    {
        [SerializeField] private BoosterConfigData configData;
        [SerializeField] private List<ButtonMapping> buttonMappings;

        private void Awake()
        {
            GameplayRequestBus.RegisterHandler<GetBoosterButtonRectRequest, BoosterButtonRectResponse>(HandleGetBoosterButtonRect);
        }

        private void OnDestroy()
        {
            GameplayRequestBus.UnregisterHandler<GetBoosterButtonRectRequest, BoosterButtonRectResponse>(HandleGetBoosterButtonRect);
        }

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
                    int levelUnlock = inventory?.GetUnlockLevel(buttonMapping.type) ?? 0;
                    bool isUnlocked = levelUnlock <= UserData.Level;
                    bool isFree = levelUnlock == UserData.Level;
                    
                    button.Initialize(buttonMapping.type, data, levelUnlock, quantity, isUnlocked, isFree, gameStatusService);
                }

                if (boosterManager != null)
                {
                    boosterManager.RegisterPreUseUI(buttonMapping.type, GetBoosterPreUseUI(buttonMapping.type));
                }
            }
        }

        private BoosterPreUseUI GetBoosterPreUseUI(BoosterType type)
        {
            return type switch
            {
                BoosterType.AddSlot => PopupManager.Instance.Get<AddSlotBoosterPreUI>(),
                BoosterType.RemoveColor  => PopupManager.Instance.Get<RemoveColorBoosterPreUI>(),
                BoosterType.Shuffle => PopupManager.Instance.Get<ShuffleBoosterPreUI>(),
                BoosterType.Undo => PopupManager.Instance.Get<UndoBoosterPreUI>(),
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };
        }

        private BoosterButtonRectResponse HandleGetBoosterButtonRect(GetBoosterButtonRectRequest request)
        {
            foreach (var mapping in buttonMappings)
            {
                if (mapping.type == request.BoosterType && mapping.buttonView != null)
                {
                    var rectTransform = mapping.buttonView.GetComponent<RectTransform>();
                    if (rectTransform != null)
                    {
                        var corners = new Vector3[4];
                        rectTransform.GetWorldCorners(corners);
                        var worldCenter = (corners[0] + corners[2]) / 2f;

                        return new BoosterButtonRectResponse
                        {
                            WorldPosition = worldCenter,
                            SizeDelta = rectTransform.sizeDelta,
                            Found = true
                        };
                    }
                }
            }

            return new BoosterButtonRectResponse { Found = false };
        }
    }
}