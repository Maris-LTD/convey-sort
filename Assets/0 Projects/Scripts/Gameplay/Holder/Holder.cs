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

        private readonly List<Mover> _movers = new();
        private readonly MoverMovementData _movementData;

        public List<Mover> Movers => _movers;

        public event Action<int, float> OnMoverReleased;
        public event Action<int, Mover> OnMoverReceived;
        public Func<int> GetAllowedReleaseCount;

        public Holder(HolderData data, MoverMovementData movementData)
        {
            _movementData = movementData;
            Data = data;
            ReleaseCount = 0;
            ReceiveCount = 0;
            foreach (var moverData in data.movers)
            {
                var mover = GetMoverInstance(moverData);
                _movers.Add(mover);
                //Slot trong co gia tri la null
                if (mover == null) continue;

                mover.LinkedTrack = data.linkedTrack;
            }

            GameplayEventBus.Subscribe<MoverClickedEvent>(OnMoverClicked);
        }

        public void Dispose()
        {
            GameplayEventBus.Unsubscribe<MoverClickedEvent>(OnMoverClicked);
            _movers.Clear();
        }

        public void StartLevel()
        {
            UpdateClickableMovers();
        }

        private void UpdateClickableMovers()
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
            foreach (var t in _movers.Where(t => t != null))
            {
                if (colorId == -1)
                {
                    colorId = t.Data.colorId;
                }
                else if (colorId != t.Data.colorId)
                {
                    break;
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

            return new Mover(moverData);
        }

        private void OnMoverClicked(MoverClickedEvent evt)
        {
            if (ReceiveCount > 0)
            {
                return;
            }

            var mover = evt.Mover;
            int clickedIndex = _movers.IndexOf(mover);
            if (clickedIndex < 0) return;

            int colorId = mover.Data.colorId;

            List<int> indicesToRelease = new List<int>();

            for (int i = 0; i < _movers.Count; i++)
            {
                var m = _movers[i];
                if (m == null)
                {
                    continue;
                }

                if (m.Data.colorId == colorId)
                {
                    indicesToRelease.Add(i);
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
                        { Holder = this, SlotIndex = index, Delay = delay });
                    ReleaseCount++;
                    delay += staggerTime;
                }
            }

            // Recalculate clickability for remaining movers
            UpdateClickableMovers();
        }

        public bool CanReceiveMover(Mover mover, out int targetSlotIndex)
        {
            targetSlotIndex = -1;

            // Log the current list of movers in this holder
            string moversState = "";
            for (int i = 0; i < _movers.Count; i++)
            {
                moversState += $"[{i}]: {( _movers[i] != null ? _movers[i].Data.colorId.ToString() : "null" )} ";
            }
            UnityEngine.Debug.Log($"[Holder {GetHashCode()}] CanReceiveMover checking for incoming color {mover.Data.colorId}. Current movers: {moversState}");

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
            if (firstMover != null && firstMover.Data.colorId != mover.Data.colorId)
            {
                UnityEngine.Debug.LogWarning($"[Holder {GetHashCode()}] Blocked! Color mismatch. firstMover color: {firstMover.Data.colorId}, incoming color: {mover.Data.colorId}");
                return false;
            }

            if (ReleaseCount > 0)
            {
                UnityEngine.Debug.LogWarning($"[Holder {GetHashCode()}] Blocked! ReleaseCount is {ReleaseCount}");
                return false;
            }

            // 3. Find the last empty slot (largest index that is null)
            targetSlotIndex = FindLargestEmptyIndex();
            UnityEngine.Debug.Log($"[Holder {GetHashCode()}] CanReceiveMover allowed. Target slot index: {targetSlotIndex}");
            return targetSlotIndex != -1;
        }

        public void ReceiveMover(Mover mover, int slotIndex)
        {
            UnityEngine.Debug.Log($"[Holder {GetHashCode()}] ReceiveMover called for slot {slotIndex}, mover color {mover.Data.colorId}, movers count {_movers.Count}");
            if (slotIndex >= 0 && slotIndex < _movers.Count)
            {
                _movers[slotIndex] = mover;
                mover.LinkedTrack = Data.linkedTrack;

                ReceiveCount++;

                OnMoverReceived?.Invoke(slotIndex, mover);
                GameplayEventBus.Publish(new MoverArrivedInHolderEvent
                    { Holder = this, SlotIndex = slotIndex, Mover = mover });
                UpdateClickableMovers();
            }
            else
            {
                UnityEngine.Debug.LogError($"[Holder {GetHashCode()}] ReceiveMover index out of bounds! slotIndex {slotIndex}, movers count {_movers.Count}");
            }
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
            if (_movers.Count == 0) return false;
            if (_movers.Any(m => m == null))
            {
                return false;
            }

            int firstColor = _movers[0].Data.colorId;
            foreach (var m in _movers)
            {
                if (m.Data.colorId != firstColor) return false;
            }

            return true;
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
                    GameplayEventBus.Publish(new HolderCompletedEvent { Holder = this });
                }
            }
        }
    }
}