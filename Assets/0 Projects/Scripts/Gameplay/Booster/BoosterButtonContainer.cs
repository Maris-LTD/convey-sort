using System;
using System.Collections.Generic;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;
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

        [Inject] private readonly IGamePopup _gamePopup;
        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IRequestBus _requestBus;
        [Inject] private readonly IBoosterInventory _inventory;
        [Inject] private readonly BoosterManager _boosterManager;
        
        private bool _isHandlerRegistered;

        private void Awake()
        {
            ApplyButtonAvailability();
            EnsureRequestHandlerRegistered();
        }

        private void OnDestroy()
        {
            if (_isHandlerRegistered && _requestBus != null)
            {
                _requestBus.UnregisterHandler<GetBoosterButtonRectRequest, BoosterButtonRectResponse>(HandleGetBoosterButtonRect);
                _isHandlerRegistered = false;
            }
        }

        public void Initialize()
        {
            EnsureRequestHandlerRegistered();
            if (buttonMappings == null) return;

            ApplyButtonAvailability();

            foreach (var buttonMapping in buttonMappings)
            {
                if (buttonMapping == null || !BoosterAvailability.IsEnabled(buttonMapping.type))
                {
                    continue;
                }

                var button = buttonMapping.buttonView;
                if (button != null && configData != null)
                {
                    var data = configData.GetConfig(buttonMapping.type);
                    int quantity = _inventory?.GetDisplayQuantity(buttonMapping.type) ?? 0;
                    int levelUnlock = _inventory?.GetUnlockLevel(buttonMapping.type) ?? 0;
                    int currentLevel = _gameUserData?.Level ?? 0;
                    bool isUnlocked = levelUnlock <= currentLevel;
                    bool isFree = levelUnlock == currentLevel;
                    
                    button.Initialize(buttonMapping.type, data, levelUnlock, quantity, isUnlocked, isFree);
                }

                if (_boosterManager != null && _gamePopup != null)
                {
                    _boosterManager.RegisterPreUseUI(buttonMapping.type, GetBoosterPreUseUI(buttonMapping.type));
                }
            }
        }

        private void EnsureRequestHandlerRegistered()
        {
            if (_isHandlerRegistered || _requestBus == null)
            {
                return;
            }

            _requestBus.RegisterHandler<GetBoosterButtonRectRequest, BoosterButtonRectResponse>(HandleGetBoosterButtonRect);
            _isHandlerRegistered = true;
        }

        private void ApplyButtonAvailability()
        {
            if (buttonMappings == null) return;

            foreach (var buttonMapping in buttonMappings)
            {
                if (buttonMapping?.buttonView == null)
                {
                    continue;
                }

                bool isEnabled = BoosterAvailability.IsEnabled(buttonMapping.type);
                buttonMapping.buttonView.gameObject.SetActive(isEnabled);
            }
        }

        private BoosterPreUseUI GetBoosterPreUseUI(BoosterType type)
        {
            return type switch
            {
                BoosterType.AddSlot => _gamePopup.Get<AddSlotBoosterPreUI>(),
                BoosterType.RemoveColor  => _gamePopup.Get<RemoveColorBoosterPreUI>(),
                BoosterType.Shuffle => _gamePopup.Get<ShuffleBoosterPreUI>(),
                BoosterType.Undo => _gamePopup.Get<UndoBoosterPreUI>(),
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };
        }

        private BoosterButtonRectResponse HandleGetBoosterButtonRect(GetBoosterButtonRectRequest request)
        {
            if (!BoosterAvailability.IsEnabled(request.BoosterType) || buttonMappings == null)
            {
                return new BoosterButtonRectResponse { Found = false };
            }

            foreach (var mapping in buttonMappings)
            {
                if (mapping != null
                    && mapping.type == request.BoosterType
                    && mapping.buttonView != null
                    && mapping.buttonView.gameObject.activeSelf)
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