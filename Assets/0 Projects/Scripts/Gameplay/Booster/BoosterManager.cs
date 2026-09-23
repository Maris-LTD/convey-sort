using System.Collections.Generic;
using BallSort.Gameplay.Events;
using BallSort.Gameplay.Services;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;
using Games.Core.Services;

namespace BallSort.Gameplay
{
    public class BoosterManager : MonoBehaviour, IBoosterContext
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

        private Dictionary<BoosterType, ABaseBooster> _boosters;
        
        [Inject] private readonly IBoosterInventory _inventory;
        [Inject] private readonly IGamePause _gamePause;
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IHolderService _holderService;
        [Inject] private readonly IGameToast _toast;

        private bool _isFreeBooster;
        private RectTransform _sourceRect;

        public IHolderService HolderService => _holderService;

        public IBoosterInventory Inventory => _inventory;
        public bool IsPreUse => _state == State.PreUse;
        public ABaseBooster ActiveBooster => _active;

        public void Initialize()
        {
            if (_boosters != null) return;

            _inventory.InitialBoosterData();
            
            _state = State.Idle;
        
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

            _eventBus.Subscribe<RequestUseBoosterEvent>(OnRequestUseBooster);
            _eventBus.Subscribe<MoverPointerDownEvent>(OnMoverPointerDown);
            _eventBus.Subscribe<HolderPointerDownEvent>(OnHolderPointerDown);
        }

        private void OnRequestUseBooster(RequestUseBoosterEvent evt)
        {
            _isFreeBooster = evt.isFreeBooster;
            _sourceRect = evt.sourceRect;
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
                _toast.Show("Cannot use booster in current state!");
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

            if (_inventory.GetQuantity(type) <= 0 && !_isFreeBooster)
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
                    preUseUI.Show(isFreeUse, CancelBooster);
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

        
            _state = State.Applying;

            var type = _active.BoosterType;

            _state = State.Applying;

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
            if (_state != State.Applying || _active == null) return;

            var type = _active.BoosterType;
            var targetWithSource = new BoosterTarget(target.target, _sourceRect);
            var result = _active.Apply(targetWithSource, OnBoosterAnimationComplete);

            if (!result.success)
            {
                OnBoosterAnimationComplete();
                _toast.Show(result.failMessage);
                Debug.LogWarning($"[BoosterManager] Failed to apply booster {type}: {result.failMessage}");
            }
            else
            {
                _eventBus.Publish(new BoosterConsumedEvent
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

        private void OnDestroy()
        {
            if (_eventBus == null) return;

            _eventBus.Unsubscribe<RequestUseBoosterEvent>(OnRequestUseBooster);
            _eventBus.Unsubscribe<MoverPointerDownEvent>(OnMoverPointerDown);
            _eventBus.Unsubscribe<HolderPointerDownEvent>(OnHolderPointerDown);
        }
    }
}