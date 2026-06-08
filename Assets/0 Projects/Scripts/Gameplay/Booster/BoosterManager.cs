using System.Collections.Generic;
using UnityEngine;
using VcGame.Gameplay.Events;

namespace VcGame.Gameplay
{
    public class BoosterManager : IBoosterContext, System.IDisposable
    {
        private enum State
        {
            Idle,
            PreUse,
            Applying
        }

        private State _state;
        private ABaseBooster _active;
        private readonly Dictionary<BoosterType, BoosterPreUseUI> _preUseUIs = new();

        private readonly Dictionary<BoosterType, ABaseBooster> _boosters;
        private readonly IBoosterInventory _inventory;

        public IBoosterInventory Inventory => _inventory;
        public bool IsPreUse => _state == State.PreUse;
        public ABaseBooster ActiveBooster => _active;

        public BoosterManager(IBoosterInventory inventory)
        {
            _state = State.Idle;
            _inventory = inventory;
            
            _boosters = new Dictionary<BoosterType, ABaseBooster>
            {
                { BoosterType.Undo, new UndoBooster() },
                { BoosterType.Shuffle, new ShuffleBooster() },
                { BoosterType.AddSlot, new AddSlotBooster() },
                { BoosterType.RemoveColor, new RemoveColorBooster() }
            };

            foreach (var kvp in _boosters)
            {
                kvp.Value.Initialize(this);
            }

            // Subscribe to Use Request Event from views
            GameplayEventBus.Subscribe<RequestUseBoosterEvent>(OnRequestUseBooster);
        }

        private void OnRequestUseBooster(RequestUseBoosterEvent evt)
        {
            UseBooster(evt.type);
        }

        public void RegisterPreUseUI(BoosterType type, BoosterPreUseUI preUseUI)
        {
            _preUseUIs[type] = preUseUI;
            if (preUseUI != null)
            {
                preUseUI.Hide();
            }
        }

        public void UseBooster(BoosterType type)
        {
            if (_state != State.Idle)
            {
                Debug.LogWarning($"[BoosterManager] Cannot use booster in current state: {_state}");
                return;
            }

            if (!_boosters.TryGetValue(type, out var booster))
            {
                Debug.LogError($"[BoosterManager] Booster type {type} not found!");
                return;
            }

            if (_inventory == null)
            {
                Debug.LogError("[BoosterManager] Inventory is null!");
                return;
            }

            if (!_inventory.IsUnlocked(type))
            {
                Debug.LogWarning($"[BoosterManager] Booster {type} is locked!");
                return;
            }

            if (_inventory.GetQuantity(type) <= 0)
            {
                Debug.LogWarning($"[BoosterManager] Booster {type} has 0 quantity!");
                return;
            }

            _active = booster;
            _state = State.PreUse;

            if (_preUseUIs.TryGetValue(type, out var preUseUI) && preUseUI != null)
            {
                if (booster.TargetKind == BoosterTargetKind.None)
                {
                    preUseUI.Show(CancelBooster, () => ApplyActiveBooster(BoosterTarget.None));
                }
                else
                {
                    preUseUI.Show(CancelBooster, null);
                }
            }
            else
            {
                Debug.LogWarning($"[BoosterManager] PreUse UI for booster {type} is not registered!");
                // Fallback to direct apply if UI is missing
                if (booster.TargetKind == BoosterTargetKind.None)
                {
                    ApplyActiveBooster(BoosterTarget.None);
                }
            }
        }

        public void CancelBooster()
        {
            if (_state != State.PreUse || _active == null) return;

            var type = _active.BoosterType;
            Debug.Log($"[BoosterManager] Cancelled booster: {type}");
            
            _state = State.Idle;
            _active = null;

            if (_preUseUIs.TryGetValue(type, out var preUseUI) && preUseUI != null)
            {
                preUseUI.Hide();
            }
        }

        public bool IsValidActiveTarget(BoosterTarget target)
        {
            return _state == State.PreUse && _active != null && _active.IsValidTarget(target);
        }

        public void ApplyActiveBooster(BoosterTarget target)
        {
            if (_state != State.PreUse || _active == null) return;

            var type = _active.BoosterType;
            var result = _active.Apply(target);

            if (result.success)
            {
                if (_inventory is DefaultBoosterInventory defaultInventory)
                {
                    defaultInventory.Consume(type);
                }
                GameplayEventBus.Publish(new BoosterConsumedEvent { type = type });
                Debug.Log($"[BoosterManager] Applied booster {type} successfully.");
            }
            else
            {
                Debug.LogWarning($"[BoosterManager] Failed to apply booster {type}: {result.failMessage}");
            }

            _state = State.Idle;
            _active = null;

            if (_preUseUIs.TryGetValue(type, out var preUseUI) && preUseUI != null)
            {
                preUseUI.Hide();
            }
        }

        public void Dispose()
        {
            GameplayEventBus.Unsubscribe<RequestUseBoosterEvent>(OnRequestUseBooster);
        }
    }
}