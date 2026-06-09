using System;
using System.Collections.Generic;
using System.Linq;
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
        private readonly IGameStatusService _gameStatusService;

        public List<Mover> Movers => _movers;
        public IReadOnlyList<IHolderModifier> Modifiers => _modifiers;

        public event Action<int, float> OnMoverReleased;
        public event Action<int, Mover> OnMoverReceived;
        public event Action<int, Mover> OnMoverRemoved;
        public Func<int> GetAllowedReleaseCount;
        public event Action<Action> OnMoverRepositionedRequested;
        
        
        public Holder(HolderData data, MoverMovementData movementData, IGameStatusService gameStatusService)
        {
            _movementData = movementData;
            _gameStatusService = gameStatusService;
            Data = data;
            ReleaseCount = 0;
            ReceiveCount = 0;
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

            GameplayEventBus.Subscribe<MoverClickedEvent>(OnMoverClicked);
        }

        public void AddModifier(IHolderModifier modifier)
        {
            _modifiers.Add(modifier);
            modifier.Initialize(this);
        }

        public void Dispose()
        {
            GameplayEventBus.Unsubscribe<MoverClickedEvent>(OnMoverClicked);
            foreach (var m in _movers)
            {
                m?.Dispose();
            }
            _movers.Clear();
            foreach (var mod in _modifiers)
            {
                mod.Dispose();
            }
            _modifiers.Clear();
        }

        public void StartLevel()
        {
            UpdateClickableMovers();
        }

        public void ShuffleMoversByRow(Action onComplete = null)
        {
            const int rowSize = 2;

            // Chia _movers thành các rows
            List<List<Mover>> rows = new();
            for (int i = 0; i < _movers.Count; i += rowSize)
            {
                var row = new List<Mover>();
                for (int j = 0; j < rowSize && i + j < _movers.Count; j++)
                {
                    row.Add(_movers[i + j]);
                }
                rows.Add(row);
            }

            // Tìm indices của non-empty rows
            List<int> nonEmptyIndices = new();
            for (int i = 0; i < rows.Count; i++)
            {
                bool hasMovers = rows[i].Any(m => m != null);
                if (hasMovers)
                {
                    nonEmptyIndices.Add(i);
                }
            }

            // Shuffle indices của non-empty rows đến khi tất cả thay đổi vị trí
            List<int> originalIndices = new(nonEmptyIndices);
            bool allChanged = false;

            while (!allChanged)
            {
                // Fisher-Yates shuffle trên indices
                for (int i = 0; i < nonEmptyIndices.Count; i++)
                {
                    int rand = UnityEngine.Random.Range(i, nonEmptyIndices.Count);
                    (nonEmptyIndices[i], nonEmptyIndices[rand]) = (nonEmptyIndices[rand], nonEmptyIndices[i]);
                }

                // Check: tất cả indices phải khác position gốc
                allChanged = true;
                for (int i = 0; i < nonEmptyIndices.Count; i++)
                {
                    if (nonEmptyIndices[i] == originalIndices[i])
                    {
                        allChanged = false;
                        break;
                    }
                }
            }

            // Rebuild rows với order mới
            List<List<Mover>> newRows = new(rows);
            for (int i = 0; i < nonEmptyIndices.Count; i++)
            {
                newRows[nonEmptyIndices[i]] = rows[originalIndices[i]];
            }

            // Flatten thành _movers
            _movers.Clear();
            foreach (var row in newRows)
            {
                foreach (var mover in row)
                {
                    _movers.Add(mover);
                }
            }

            UpdateClickableMovers();
            if (OnMoverRepositionedRequested != null)
            {
                OnMoverRepositionedRequested.Invoke(onComplete);
            }
            else
            {
                onComplete?.Invoke();
            }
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

            if (IsCompleted())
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
            if (moverData == null || moverData.colorId == -1)
            {
                return null;
            }

            var mover = new Mover(moverData, _gameStatusService)
            {
                GetHolder = () => this
            };
            ModifierFactory.AttachMoverModifiers(mover);
            return mover;
        }

        private void OnMoverClicked(MoverClickedEvent evt)
        {
            if (ReceiveCount > 0)
            {
                return;
            }

            if (ReleaseCount > 0)
            {
                return;
            }

            var mover = evt.Mover;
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
                    m.SetClickable(false);
                    _movers[index] = null;

                    OnMoverReleased?.Invoke(index, delay);
                    GameplayEventBus.Publish(new MoverReleasedFromHolderEvent
                        { Holder = this, SlotIndex = index, Mover = m, Delay = delay });
                    ReleaseCount++;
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
            if (ReleaseCount > 0)
            {
                targetSlotIndex = -1;
                return false;
            }
            return CanReceiveMoverByLogic(mover, out targetSlotIndex);
        }

        public bool CanReceiveMoverByLogic(Mover mover, out int targetSlotIndex)
        {
            targetSlotIndex = -1;

            // 1. Find the first non-null mover in the holder to check color match.
            Mover firstMover = null;
            foreach (var m in _movers)
            {
                if (m != null)
                {
                    firstMover = m;
                    break;
                }
            }

            // 2. If the holder is not empty, check if color matches.
            bool defaultResult = !(firstMover != null && firstMover.ColorId != mover.ColorId);
            
            // Apply modifiers
            bool finalResult = defaultResult;
            foreach (var mod in _modifiers)
            {
                finalResult = mod.ModifyCanReceiveMover(mover, finalResult);
            }

            if (!finalResult)
            {
                return false;
            }

            // 3. Find the last empty slot (largest index that is null)
            targetSlotIndex = FindLargestEmptyIndex();
            return targetSlotIndex != -1;
        }

        public void ReceiveMover(Mover mover, int slotIndex)
        {
            if (slotIndex >= 0 && slotIndex < _movers.Count)
            {
                _movers[slotIndex] = mover;
                mover.LinkedTrack = Data.linkedTrack;

                ReceiveCount++;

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

        private int FindLargestEmptyIndex()
        {
            for (int i = _movers.Count - 1; i >= 0; i--)
            {
                if (_movers[i] == null)
                {
                    return i;
                }
            }

            return -1;
        }

        public bool IsCompleted()
        {
            if (IsContinue) return false;
            if (_movers.Count == 0) return false;
            
            bool defaultResult = true;
            if (_movers.Any(m => m == null))
            {
                defaultResult = false;
            }
            else
            {
                int firstColor = _movers[0].ColorId;
                foreach (var m in _movers)
                {
                    if (m.ColorId != firstColor)
                    {
                        defaultResult = false;
                        break;
                    }
                }
            }

            bool finalResult = defaultResult;
            foreach (var mod in _modifiers)
            {
                finalResult = mod.ModifyIsCompleted(finalResult);
            }
            return finalResult;
        }

        public bool IsEmpty()
        {
            foreach (var m in _movers)
            {
                if (m != null) return false;
            }

            return true;
        }

        private int _releaseCount;

        public int ReleaseCount
        {
            get => _releaseCount;
            set
            {
                int prev = _releaseCount;
                _releaseCount = value;
                if (prev > 0 && _releaseCount == 0)
                {
                    UpdateClickableMovers();
                    GameplayEventBus.Publish(new HolderReleaseCompletedEvent { Holder = this });
                }
            }
        }

        private int _receiveCount;

        public int ReceiveCount
        {
            get => _receiveCount;
            set
            {
                _receiveCount = value;
                if (_receiveCount == 0 && IsCompleted())
                {
                    int completedColor = _movers.Count > 0 && _movers[0] != null ? _movers[0].ColorId : -1;
                    GameplayEventBus.Publish(new HolderCompletedEvent { Holder = this, CompletedColor = completedColor });
                }
            }
        }
    }
}