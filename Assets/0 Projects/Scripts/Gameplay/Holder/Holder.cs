using System;
using System.Collections.Generic;
using UnityEngine;
using VcGame.GameData;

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

                mover.OnMoverClicked += OnMoverClicked;
            }
        }

        public void Dispose()
        {
            foreach (var mover in _movers)
            {
                if (mover != null)
                {
                    mover.OnMoverClicked -= OnMoverClicked;
                }
            }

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

            // Then, enable interaction on the head of each lane (Lane 0: even, Lane 1: odd).
            // int head0 = FindHeadIndex(0);
            // if (head0 >= 0 && head0 < _movers.Count)
            // {
            //     _movers[head0].SetClickable(true);
            // }
            //
            // int head1 = FindHeadIndex(1);
            // if (head1 >= 0 && head1 < _movers.Count)
            // {
            //     _movers[head1].SetClickable(true);
            // }


            //enable interaction of all same color mover 
            int colorId = -1;
            for (int i = 0; i < _movers.Count; i++)
            {
                if (_movers[i] == null)
                {
                    continue;
                }

                if (colorId == -1)
                {
                    colorId = _movers[i].Data.colorId;
                }
                else if (colorId != _movers[i].Data.colorId)
                {
                    break;
                }
                
                _movers[i].SetClickable(true);
            }
        }

        private int FindHeadIndex(int lane)
        {
            for (int i = lane; i < _movers.Count; i += 2)
            {
                if (_movers[i] != null)
                {
                    return i;
                }
            }

            return -1;
        }

        private Mover GetMoverInstance(MoverData moverData)
        {
            if (moverData == null)
            {
                return null;
            }

            return new Mover(moverData);
        }

        private void OnMoverClicked(Mover mover)
        {
            if (ReceiveCount > 0)
            {
                return;
            }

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
                    m.OnMoverClicked -= OnMoverClicked;
                    _movers[index] = null;

                    OnMoverReleased?.Invoke(index, delay);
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
                return false;
            }

            if (ReleaseCount > 0)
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
                mover.OnMoverClicked += OnMoverClicked;

                ReceiveCount++;

                OnMoverReceived?.Invoke(slotIndex, mover);
                UpdateClickableMovers();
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
            foreach (var m in _movers)
            {
                if (m == null) return false;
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

        public int ReleaseCount { get; set; }
        public int ReceiveCount { get; set; }
    }
}