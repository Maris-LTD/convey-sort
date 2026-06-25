using System.Collections.Generic;
using BallSort.Gameplay.Events;
using BallSort.Gameplay.Services;
using UnityEngine;

namespace BallSort.Gameplay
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
        private readonly IGamePause _gamePause;

        private bool _isFreeBooster;

        private readonly IHolderService _holderService;
        public IHolderService HolderService => _holderService;

        public IBoosterInventory Inventory => _inventory;
        public bool IsPreUse => _state == State.PreUse;
        public ABaseBooster ActiveBooster => _active;

        public BoosterManager(IBoosterInventory inventory, IHolderService holderService, IGamePause gamePause = null)
        {
            _state = State.Idle;
            _inventory = inventory;
            _holderService = holderService;
            _gamePause = gamePause;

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
            GameplayEventBus.Subscribe<MoverPointerDownEvent>(OnMoverPointerDown);
            GameplayEventBus.Subscribe<HolderPointerDownEvent>(OnHolderPointerDown);
        }

        private void OnRequestUseBooster(RequestUseBoosterEvent evt)
        {
            _isFreeBooster = evt.isFreeBooster;
            UseBooster(evt.type, _isFreeBooster);
        }

        private void OnHolderPointerDown(HolderPointerDownEvent evt)
        {
            if (_state != State.PreUse || _active == null) return;
            if (_active.TargetKind != BoosterTargetKind.Holder) return;

            var target = new BoosterTarget(evt.Holder);
            if (_active.IsValidTarget(target))
            {
                ApplyActiveBooster(target, _isFreeBooster);
            }
        }

        private void OnMoverPointerDown(MoverPointerDownEvent evt)
        {
            if (_state != State.PreUse || _active == null) return;
            if (_active.TargetKind != BoosterTargetKind.Holder) return;

            var holder = evt.Mover.GetHolder?.Invoke();
            if (holder == null) return;

            var target = new BoosterTarget(holder);
            if (_active.IsValidTarget(target))
            {
                ApplyActiveBooster(target, _isFreeBooster);
            }
        }

        public void RegisterPreUseUI(BoosterType type, BoosterPreUseUI preUseUI)
        {
            _preUseUIs[type] = preUseUI;
            if (preUseUI != null)
            {
                preUseUI.Hide();
            }
        }

        public void UseBooster(BoosterType type, bool isFreeUse)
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

            _gamePause?.Pause();
            _active.OnEnterPreUse();

            if (_preUseUIs.TryGetValue(type, out var preUseUI) && preUseUI != null)
            {
                if (booster.TargetKind == BoosterTargetKind.None)
                {
                    preUseUI.Show(isFreeUse, CancelBooster, () => ApplyActiveBooster(BoosterTarget.None, isFreeUse));
                }
                else
                {
                    preUseUI.Show(isFreeUse, CancelBooster, null);
                }
            }
            else
            {
                Debug.LogWarning($"[BoosterManager] PreUse UI for booster {type} is not registered!");
                // Fallback to direct apply if UI is missing
                if (booster.TargetKind == BoosterTargetKind.None)
                {
                    ApplyActiveBooster(BoosterTarget.None, isFreeUse);
                }
            }
        }

        public void CancelBooster()
        {
            if (_state != State.PreUse || _active == null) return;

            var type = _active.BoosterType;
            Debug.Log($"[BoosterManager] Cancelled booster: {type}");

            _active.OnExitPreUse();
            _state = State.Idle;
            _active = null;

            if (_preUseUIs.TryGetValue(type, out var preUseUI) && preUseUI != null)
            {
                preUseUI.Hide(() => _gamePause?.Resume());
            }
        }

        public bool IsValidActiveTarget(BoosterTarget target)
        {
            return _state == State.PreUse && _active != null && _active.IsValidTarget(target);
        }

        public void ApplyActiveBooster(BoosterTarget target, bool isFreeBooster)
        {
            if (_state != State.PreUse || _active == null) return;

            var type = _active.BoosterType;

            if (_preUseUIs.TryGetValue(type, out var preUseUI) && preUseUI != null)
            {
                preUseUI.Hide(() => OnPreUseUIClosed(target, isFreeBooster));
            }
            else
            {
                OnPreUseUIClosed(target, isFreeBooster);
            }
        }

        private void OnPreUseUIClosed(BoosterTarget target, bool isFreeBooster)
        {
            if (_state != State.PreUse || _active == null) return;

            var type = _active.BoosterType;
            var result = _active.Apply(target, OnBoosterAnimationComplete);

            if (!result.success)
            {
                OnBoosterAnimationComplete();
                Debug.LogWarning($"[BoosterManager] Failed to apply booster {type}: {result.failMessage}");
            }
            else
            {
                GameplayEventBus.Publish(new BoosterConsumedEvent
                {
                    type = type,
                    isFreeBooster = isFreeBooster
                });
                Debug.Log($"[BoosterManager] Applied booster {type} successfully.");
            }
        }

        private void OnBoosterAnimationComplete()
        {
            if (_active != null)
            {
                _active.OnExitPreUse();
                _active = null;
            }

            _state = State.Idle;
            _gamePause?.Resume();
        }

        public void Dispose()
        {
            GameplayEventBus.Unsubscribe<RequestUseBoosterEvent>(OnRequestUseBooster);
            GameplayEventBus.Unsubscribe<MoverPointerDownEvent>(OnMoverPointerDown);
            GameplayEventBus.Unsubscribe<HolderPointerDownEvent>(OnHolderPointerDown);
        }
    }
}