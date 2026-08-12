using System;
using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay.Events;
using Electron.Eject;

namespace BallSort.Gameplay
{
    public class Holder
    {
        [Inject] private readonly IEventBus _eventBus;
        public HolderData Data { get; private set; }
        public bool IsContinue { get; set; }
        
        private readonly List<Mover> _movers = new();
        private readonly List<IHolderModifier> _modifiers = new();
        private readonly HolderState _holderState;
        private readonly HolderEmptiness _holderEmptiness = new();
        private readonly HolderCompletion _holderChecker = new();
        private readonly CamouflagePeelService _camouflagePeel = new();
        private readonly HolderMonoColor _holderMonoColor = new();
        private readonly MoverReceptionValidator _receptionValidator = new();
        private readonly IHolderShuffle _holderShuffle;
        private readonly IMoverFactory _moverFactory;

        private readonly MoverClickabilityCalculator _clickabilityCalculator;
        private readonly HolderReleaseHandler _releaseHandler;

        public bool IsHolderFocus { get; set; }
        public List<Mover> Movers => _movers;
        public IReadOnlyList<IHolderModifier> Modifiers => _modifiers;

        public int Width => Data is { width: > 0 } ? Data.width : 2;
        public int Height => Data is { height: > 0 } ? Data.height : 4;

        public event Action<int, float> OnMoverReleased;
        public event Action<int, Mover> OnMoverReceived;
        public event Action<int, Mover> OnMoverRemoved;
        public event Action<Action> OnMoverRepositionedRequested;
        public event Action<Action> OnMoverCompactRequested;
        public event Action OnLayerChanged;

        private Func<int> _allowedReleaseCountProvider;

        public void SetAllowedReleaseCountProvider(Func<int> provider) => _allowedReleaseCountProvider = provider;
        public int GetAllowedReleaseCount() => _allowedReleaseCountProvider?.Invoke() ?? int.MaxValue;
        public void RaiseLayerChanged() => OnLayerChanged?.Invoke();


        public Holder(HolderData data, MoverMovementData movementData, IGameStatusService gameStatusService,
                      IHolderShuffle holderShuffle = null, IMoverFactory moverFactory = null)
        {
            Data = data;
            _holderShuffle = holderShuffle ?? new HolderShuffleService();
            _moverFactory = moverFactory ?? new MoverFactory(gameStatusService);

            _holderState = new HolderState();
            _clickabilityCalculator = new MoverClickabilityCalculator();
            _releaseHandler = new HolderReleaseHandler(this, movementData, _holderState, gameStatusService, (idx, del) => OnMoverReleased?.Invoke(idx, del));

            _holderState.OnReleaseCompleted += () =>
            {
                UpdateClickableMovers();
                _eventBus.Publish(new HolderReleaseCompletedEvent() { Holder = this });
            };

            _holderState.OnReceiveCompleted += () =>
            {
                if (!IsCompleted) return;

                if (ResolveCamouflagePeel() && !IsCompleted) return;

                int completedColor = _movers.Count > 0 && _movers[0] != null ? _movers[0].ColorId : -1;
                _eventBus.Publish(new HolderCompletedEvent()
                {
                    Holder = this,
                    CompletedColor = completedColor
                });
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
                    UnregisterMover(m);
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
            // Level có thể được author sẵn một park đầy camo ball cùng màu giả: phải lột ngay lúc vào
            // màn, nếu không park đó bị coi là đã hoàn thành và người chơi thắng luôn.
            if (IsCompleted) ResolveCamouflagePeel();
            UpdateClickableMovers();
        }

        // Park đầy camo ball cùng màu giả là "hoàn thành giả": lột ngụy trang để lộ màu thật rồi để
        // IsCompleted tự đánh giá lại. Trả về true khi lần completed này phải bị nuốt.
        private bool ResolveCamouflagePeel()
        {
            if (!_camouflagePeel.TryPeel(_movers, out bool countsAsCompletion)) return false;

            UpdateClickableMovers();
            return !countsAsCompletion;
        }

        // Mở rộng số slot: chèn slot trống ở đầu list => mover hiện có dồn xuống các index lớn (đáy holder)
        public void GrowSlots(int slotCount)
        {
            if (slotCount <= 0) return;
            for (int i = 0; i < slotCount; i++) _movers.Insert(0, null);
            if (Data != null) Data.height = (_movers.Count + Width - 1) / Width;
            UpdateClickableMovers();
        }

        public void RequestReposition(Action onComplete = null)
        {
            if (OnMoverRepositionedRequested != null) OnMoverRepositionedRequested.Invoke(onComplete);
            else onComplete?.Invoke();
        }

        // Same reposition pass as RequestReposition but without the sideways detour: movers drop straight down.
        public void RequestCompact(Action onComplete = null)
        {
            if (OnMoverCompactRequested != null) OnMoverCompactRequested.Invoke(onComplete);
            else onComplete?.Invoke();
        }

        private void ExecuteMovement(IHolderShuffle strategy, Action onComplete = null)
        {
            strategy.Execute(_movers, Width, () =>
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

        // Còn ít nhất hai khối tráo được. Park mà toàn bộ các hàng thuộc cùng một cụm Chained => false.
        public bool CanShuffleRows => _holderShuffle.CanExecute(_movers, Width);

        public bool ShuffleMoversByRow(Action onComplete = null)
        {
            bool defaultResult = true;

            foreach (var modifier in _modifiers)
            {
                defaultResult = modifier.ModifyCanShuffle(defaultResult);
            }

            if (defaultResult)
            {
                ExecuteMovement(_holderShuffle, onComplete);
            }

            return defaultResult;
        }
        
        public void UpdateClickableMovers()
        {
            _clickabilityCalculator.UpdateClickableMovers(this);
        }

        public void RegisterMover(Mover mover)
        {
            if (mover != null)
            {
                mover.GetHolder = () => this;
                mover.OnClicked -= _releaseHandler.HandleRelease;
                mover.OnClicked += _releaseHandler.HandleRelease;
            }
        }

        public void UnregisterMover(Mover mover)
        {
            if (mover != null)
            {
                mover.OnClicked -= _releaseHandler.HandleRelease;
            }
        }

        private Mover GetMoverInstance(MoverData moverData)
        {
            var mover = _moverFactory.CreateMover(moverData);
            if (mover != null)
            {
                RegisterMover(mover);
            }
            return mover;
        }

        // Releasing logic delegated to HolderReleaseHandler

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
            return _receptionValidator.CanReceive(mover, _movers, _modifiers, this, out targetSlotIndex);
        }

        public void ReceiveMover(Mover mover, int slotIndex)
        {
            if (slotIndex >= 0 && slotIndex < _movers.Count)
            {
                _movers[slotIndex] = mover;
                mover.LinkedTrack = Data.linkedTrack;
                RegisterMover(mover);

                _holderState.RecordReceive();
                OnMoverReceived?.Invoke(slotIndex, mover);
                _eventBus.Publish(new MoverArrivedInHolderEvent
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
            List<int> vacatedSlots = null;
            for (int i = 0; i < _movers.Count; i++)
            {
                var mover = _movers[i];
                // Camo ball không tương tác với Remove Color: lớp ngụy trang che luôn màu thật.
                if (mover != null && mover.TrueColorId == colorId &&
                    !CamouflageMoverModifier.IsCamouflagedMover(mover))
                {
                    UnregisterMover(mover);
                    _movers[i] = null;
                    removedAny = true;
                    (vacatedSlots ??= new List<int>()).Add(i);

                    _eventBus.Publish(new MoverRemovedFromGameEvent { Mover = mover });
                    OnMoverRemoved?.Invoke(i, mover);
                    mover.Dispose();
                }
            }

            if (removedAny)
            {
                foreach (int index in vacatedSlots)
                {
                    foreach (var mod in _modifiers)
                    {
                        mod.OnMoverReleased(index);
                    }
                }

                UpdateClickableMovers();
                _eventBus.Publish(new HolderReleaseCompletedEvent { Holder = this });
            }
            return removedAny;
        }

        public bool IsCompleted => _holderChecker.IsCompleted(_movers, _modifiers, IsContinue);

        public bool IsEmpty => _holderEmptiness.IsEmpty(_movers);
        public bool IsSingleColor => _holderMonoColor.IsSingleColor(_movers);
        public bool IsReleasing => _holderState.IsReleasing;
        public bool IsReceiving => _holderState.IsReceiving;
        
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