using System;
using System.Collections.Generic;
using VcGame.GameData;
using VcGame.Gameplay.Events;

namespace VcGame.Gameplay
{
    public class Holder
    {
        public HolderData Data { get; private set; }
        public bool IsContinue { get; set; }

        private readonly List<Mover> _movers = new();
        private readonly MoverMovementData _movementData;
        private readonly List<IHolderModifier> _modifiers = new();
        private readonly HolderState _holderState;
        private readonly HolderEmptiness _holderEmptiness = new();
        private readonly HolderCompletion _holderChecker = new();
        private readonly MoverReceptionValidator _receptionValidator = new();
        private readonly IHolderShuffle _holderShuffle;
        private readonly IMoverFactory _moverFactory;
        
        public List<Mover> Movers => _movers;
        public IReadOnlyList<IHolderModifier> Modifiers => _modifiers;

        public event Action<int, float> OnMoverReleased;
        public event Action<int, Mover> OnMoverReceived;
        public event Action<int, Mover> OnMoverRemoved;
        public Func<int> GetAllowedReleaseCount;
        public event Action<Action> OnMoverRepositionedRequested;
        
        
        public Holder(HolderData data, MoverMovementData movementData, IGameStatusService gameStatusService,
                      IHolderShuffle holderShuffle = null, IMoverFactory moverFactory = null)
        {
            _movementData = movementData;
            Data = data;
            _holderShuffle = holderShuffle ?? new HolderShuffleService();
            _moverFactory = moverFactory ?? new MoverFactory(gameStatusService);
            
            _holderState = new HolderState();
            _holderState.OnReleaseCompleted += () =>
            {
                UpdateClickableMovers();
                GameplayEventBus.Publish(new HolderReleaseCompletedEvent(){Holder = this});
            };

            _holderState.OnReceiveCompleted += () =>
            {
                if (IsCompleted)
                {
                    int completedColor = _movers.Count > 0 && _movers[0] != null ? _movers[0].ColorId : -1;
                    GameplayEventBus.Publish(new HolderCompletedEvent()
                    {
                        Holder =  this,
                        CompletedColor =  completedColor
                    });
                }
            };
            
            ModifierFactory.AttachHolderModifiers(this);

            bool overridden = false;
            foreach (var mod in _modifiers)
            {
                if (mod.OverrideInitialMovers(data.movers, _movers, GetMoverInstance))
                {
                    overridden = true;
                    break;
                }
            }

            if (!overridden)
            {
                foreach (var moverData in data.movers)
                {
                    var mover = GetMoverInstance(moverData);
                    _movers.Add(mover);
                    //Slot trong co gia tri la null
                    if (mover == null) continue;

                    mover.LinkedTrack = data.linkedTrack;
                }
            }
        }

        public void AddModifier(IHolderModifier modifier)
        {
            _modifiers.Add(modifier);
            modifier.Initialize(this);
        }

        public void Dispose()
        {
            foreach (var m in _movers)
            {
                if (m != null)
                {
                    m.OnClicked -= OnMoverClickedDirectly;
                    m.Dispose();
                }
            }
            _movers.Clear();
            foreach (var mod in _modifiers)
            {
                mod.Dispose();
            }
            _modifiers.Clear();
            _holderState.Reset();
        }

        public void StartLevel()
        {
            UpdateClickableMovers();
        }

        private void ExecuteMovement(IHolderShuffle strategy, Action onComplete = null)
        {
            strategy.Execute(_movers, () =>
            {
                UpdateClickableMovers();
                if (OnMoverRepositionedRequested != null)
                {
                    OnMoverRepositionedRequested.Invoke(onComplete);
                }
                else
                {
                    onComplete?.Invoke();
                }
            });
        }

        public void ShuffleMoversByRow(Action onComplete = null)
        {
            ExecuteMovement(_holderShuffle, onComplete);
        }
        
        public void UpdateClickableMovers()
        {
            // First, disable interaction on all movers in the holder.
            foreach (var mover in _movers)
            {
                if (mover != null)
                {
                    mover.SetClickable(false);
                }
            }

            if (IsCompleted)
            {
                return;
            }
            
            var colorId = -1;
            for (int i = 0; i < _movers.Count; i++)
            {
                var t = _movers[i];
                if (t == null) continue;

                int cId = t.ColorId;
                if (cId == -1)
                {
                    break;
                }

                if (colorId == -1)
                {
                    colorId = cId;
                }
                else if (colorId != cId)
                {
                    break;
                }

                // Check if blocked by the mover in front of it in the same row
                if (i >= 2)
                {
                    var frontMover = _movers[i - 2];
                    if (frontMover is { CanClick: false })
                    {
                        // The mover in front is blocking us, so we cannot be clickable
                        continue;
                    }
                }

                t.SetClickable(true);
            }
        }

        private Mover GetMoverInstance(MoverData moverData)
        {
            var mover = _moverFactory.CreateMover(moverData);
            if (mover != null)
            {
                mover.GetHolder = () => this;
                mover.OnClicked += OnMoverClickedDirectly;
            }
            return mover;
        }

        private void OnMoverClickedDirectly(Mover mover)
        {
            if (_holderState.IsReceiving)
            {
                return;
            }

            if (_holderState.IsReleasing)
            {
                return;
            }

            int clickedIndex = _movers.IndexOf(mover);
            if (clickedIndex < 0) return;

            int colorId = mover.ColorId;

            List<int> indicesToRelease = new List<int>();

            for (int i = 0; i < _movers.Count; i++)
            {
                var m = _movers[i];
                if (m == null)
                {
                    continue;
                }

                if (m.ColorId == colorId)
                {
                    if (m.CanClick)
                    {
                        indicesToRelease.Add(i);
                    }
                }
                else
                {
                    break;
                }
            }

            int allowedToRelease = GetAllowedReleaseCount?.Invoke() ?? int.MaxValue;

            if (allowedToRelease <= 0)
            {
                return;
            }

            if (indicesToRelease.Count > allowedToRelease)
            {
                indicesToRelease = indicesToRelease.GetRange(0, allowedToRelease);
            }

            // Release matching movers with staggered delays
            float delay = 0f;
            float staggerTime = _movementData.delay;

            foreach (var index in indicesToRelease)
            {
                var m = _movers[index];
                if (m != null)
                {
                    m.OnClicked -= OnMoverClickedDirectly;
                    m.SetClickable(false);
                    _movers[index] = null;

                    OnMoverReleased?.Invoke(index, delay);
                    GameplayEventBus.Publish(new MoverReleasedFromHolderEvent
                        { Holder = this, SlotIndex = index, Mover = m, Delay = delay });
                    _holderState.RecordRelease();
                    delay += staggerTime;

                    foreach (var mod in _modifiers)
                    {
                        mod.OnMoverReleased(index);
                    }
                }
            }

            // Recalculate clickability for remaining movers
            UpdateClickableMovers();
        }

        public bool CanReceiveMover(Mover mover, out int targetSlotIndex)
        {
            if (_holderState.IsReleasing)
            {
                targetSlotIndex = -1;
                return false;
            }
            return CanReceiveMoverByLogic(mover, out targetSlotIndex);
        }

        public bool CanReceiveMoverByLogic(Mover mover, out int targetSlotIndex)
        {
            return _receptionValidator.CanReceive(mover, _movers, _modifiers, out targetSlotIndex);
        }

        public void ReceiveMover(Mover mover, int slotIndex)
        {
            if (slotIndex >= 0 && slotIndex < _movers.Count)
            {
                _movers[slotIndex] = mover;
                mover.LinkedTrack = Data.linkedTrack;
                mover.GetHolder = () => this;
                mover.OnClicked += OnMoverClickedDirectly;

                _holderState.RecordReceive();
                OnMoverReceived?.Invoke(slotIndex, mover);
                GameplayEventBus.Publish(new MoverArrivedInHolderEvent
                    { Holder = this, SlotIndex = slotIndex, Mover = mover });
                UpdateClickableMovers();

                foreach (var mod in _modifiers)
                {
                    mod.OnMoverReceived(slotIndex, mover);
                }
            }
            else
            {
                UnityEngine.Debug.LogError($"[Holder {GetHashCode()}] ReceiveMover index out of bounds! slotIndex {slotIndex}, movers count {_movers.Count}");
            }
        }

        public bool RemoveMoversByColor(int colorId)
        {
            bool removedAny = false;
            for (int i = 0; i < _movers.Count; i++)
            {
                var mover = _movers[i];
                if (mover != null && mover.ColorId == colorId)
                {
                    mover.OnClicked -= OnMoverClickedDirectly;
                    _movers[i] = null;
                    removedAny = true;

                    GameplayEventBus.Publish(new MoverRemovedFromGameEvent { Mover = mover });
                    OnMoverRemoved?.Invoke(i, mover);
                    mover.Dispose();
                }
            }

            if (removedAny)
            {
                UpdateClickableMovers();
            }
            return removedAny;
        }

        public bool IsCompleted => _holderChecker.IsCompleted(_movers, _modifiers, IsContinue);

        public bool IsEmpty => _holderEmptiness.IsEmpty(_movers);
        
        public void CompleteRelease()
        {
            _holderState.CompleteRelease();
        }

        public void CompleteReceive()
        {
            _holderState.CompleteReceive();
        }

    }
}