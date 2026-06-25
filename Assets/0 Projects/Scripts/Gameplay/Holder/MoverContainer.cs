using DG.Tweening;
using System.Collections.Generic;
using BallSort.Gameplay.Board;
using BallSort.Gameplay.Events;
using Electron.Eject;
using UnityEngine;
using BallSort.Utils;

namespace BallSort.Gameplay
{
    public class MoverContainer : MonoBehaviour
    {
        [Inject] private readonly IEventBus _eventBus;
        [SerializeField] private HolderView holderView;
        [SerializeField] private MoverMovementData movementData;

        private IBoardService _boardService;
        private IGameplayRegistry _registry;
        private IGameStatusService _statusService;

        public void Initialize(IBoardService boardService, IGameplayRegistry registry)
        {
            _boardService = boardService;
            _registry = registry;
        }

        private class ReleaseRequest
        {
            public int index;
            public MoverView moverView;
        }

        private readonly List<ReleaseRequest> _currentBatch = new();
        private bool _batchScheduled;

        private int Width => holderView != null && holderView.Holder != null ? holderView.Holder.Width : 2;

        public void ReleaseMover(int index, MoverView moverView, float delay = 0f)
        {
            _currentBatch.Add(new ReleaseRequest { index = index, moverView = moverView });

            if (!_batchScheduled)
            {
                _batchScheduled = true;
                StartCoroutine(ProcessBatchCoroutine());
            }
        }

        private System.Collections.IEnumerator ProcessBatchCoroutine()
        {
            yield return new WaitForEndOfFrame();
            ProcessBatch();
            _currentBatch.Clear();
            _batchScheduled = false;
        }

        private void ProcessBatch()
        {
            if (_currentBatch.Count == 0) return;

            // Sort the batch by starting index (ascending)
            _currentBatch.Sort((a, b) => a.index.CompareTo(b.index));

            float forwardDuration = movementData != null ? movementData.forwardDuration : 0.3f;
            float outDuration = movementData != null ? movementData.outOfHolderDuration : 0.3f;

            int totalSlots = holderView.Holder != null ? holderView.Holder.Movers.Count : 8;
            float[] slotVacantTime = new float[totalSlots];
            for (int p = 0; p < totalSlots; p++)
            {
                bool inBatch = false;
                foreach (var req in _currentBatch)
                {
                    if (req.index == p)
                    {
                        inBatch = true;
                        break;
                    }
                }

                if (inBatch)
                {
                    slotVacantTime[p] = -1f;
                }
                else if (holderView.GetMoverView(p) != null)
                {
                    slotVacantTime[p] = float.MaxValue;
                }
                else
                {
                    slotVacantTime[p] = 0f;
                }
            }

            float nextExitAllowedTime = 0f;

            foreach (var req in _currentBatch)
            {
                var seq = DOTween.Sequence();
                int index = req.index;
                var moverView = req.moverView;

                int width = Width;
                int stepCount = index / width;
                int curr = index;
                float arriveTime = 0f;

                // 1. Shift forward step by step
                for (int s = 0; s < stepCount; s++)
                {
                    int next = curr - width;
                    float shiftStartTime = Mathf.Max(arriveTime, slotVacantTime[next]);
                    var targetPosition = holderView.GetSlot(next).position;

                    seq.Insert(shiftStartTime,
                        moverView.transform.DOMove(targetPosition, forwardDuration).SetEase(Ease.Linear));

                    // Update vacant time for the slot we just left
                    slotVacantTime[curr] = shiftStartTime;

                    arriveTime = shiftStartTime + forwardDuration;
                    curr = next;
                }

                // 2. Exit from Slot 0/1 to outside
                float exitStartTime = Mathf.Max(arriveTime, nextExitAllowedTime);

                seq.InsertCallback(exitStartTime, () =>
                {
                    var board = _boardService;
                    if (board != null)
                    {
                        var slots = board.GetSlotPointTransforms();
                        if (slots is { Count: > 0 })
                        {
                            Transform reservedSlot = null;
                            float minVal = float.MaxValue;
                            foreach (var slot in slots)
                            {
                                if (slot == null) continue;
                                float d = Vector3.Distance(holderView.ReleasePivot.position, slot.position);
                                if (d < minVal)
                                {
                                    minVal = d;
                                    reservedSlot = slot;
                                }
                            }

                            if (reservedSlot != null)
                            {
                                AssignSlotPointCascading(moverView.movement, reservedSlot, slots);
                            }
                        }
                    }
                });

                var targetPos = holderView.transform.position;
                targetPos.z += 0.3f;
                
                seq.Insert(exitStartTime,
                    moverView.transform.DOJumpCustom(targetPos , -Vector3.forward,
                        movementData.jumpPower, 1, outDuration).SetEase(Ease.Linear));
                seq.Insert(exitStartTime, moverView.transform.DOScale(movementData.outScale, outDuration).SetEase(Ease.Linear));
                seq.OnComplete(() =>
                {
                    moverView.movement.StartMoving();
                    if (holderView.Holder != null)
                    {
                        holderView.Holder.CompleteRelease();
                    }
                    _eventBus.Publish<MoverViewReleasedEvent>(new ()
                    {
                        Holder =  holderView.Holder
                    });
                });

                // Update vacant time for the exit slot
                slotVacantTime[curr] = exitStartTime;

                // The next exit can only start after this one fully completes
                nextExitAllowedTime = exitStartTime + outDuration;
            }
        }

        private MoverMovement GetMoverAssignedToSlot(Transform slotPoint)
        {
            if (_registry != null)
            {
                return _registry.GetMoverMovementBySlot(slotPoint);
            }

            return null;
        }

        private void AssignSlotPointCascading(MoverMovement mover, Transform slotPoint, List<Transform> allSlots)
        {
            if (slotPoint == null) return;

            MoverMovement occupiedMover = GetMoverAssignedToSlot(slotPoint);

            mover.TargetObject = slotPoint;

            if (occupiedMover != null && occupiedMover != mover)
            {
                int index = allSlots.IndexOf(slotPoint);
                if (index != -1)
                {
                    int nextIndex;
                    if (_boardService is { V: < 0f })
                    {
                        nextIndex = index + 1;
                        if (nextIndex == allSlots.Count)
                        {
                            nextIndex = 0;
                        }
                    }
                    else
                    {
                        nextIndex = index - 1;
                        if (nextIndex == -1)
                        {
                            nextIndex = allSlots.Count - 1;
                        }
                    }

                    Transform prevSlot = allSlots[nextIndex];

                    AssignSlotPointCascading(occupiedMover, prevSlot, allSlots);
                }
            }
        }

        private string GetHolderLayer(Holder holder)
        {
            if (holder == null) return "InHolder";
            string layer = "InHolder";
            foreach (var mod in holder.Modifiers)
            {
                layer = mod.GetHolderLayer(layer);
            }
            return layer;
        }

        public void ReceiveMover(int index, MoverView moverView)
        {
            var seq = DOTween.Sequence();
            seq.Append(TweenMoverToHolder(index, moverView));
            if (index >= Width)
            {
                seq.Append(TweenMoverBackward(index, moverView));
            }

            seq.OnComplete(() =>
            {
                holderView.Holder.CompleteReceive();
                _eventBus.Publish<MoverViewArrivedInHolderEvent>(new ());
                moverView.movement.StopMoving();
                string holderLayer = GetHolderLayer(holderView.Holder);
                int layerId = LayerMask.NameToLayer(holderLayer);
                if (layerId != -1)
                {
                    moverView.SetLayerRecursively(layerId);
                }
            });
        }

        private Tween TweenMoverToHolder(int toIndex, MoverView moverView)
        {
            int targetIndex = toIndex % Width;

            var targetPosition = holderView.GetSlot(targetIndex).position;

            float duration = movementData != null ? movementData.toHolderDuration : 0.2f;

            var seq = DOTween.Sequence();
            seq.Insert(0, moverView.transform.DOScale(movementData.inScale, duration).SetEase(Ease.Linear));
            seq.Insert(0, moverView.transform
                .DOJumpCustom(targetPosition, -Vector3.forward, movementData.jumpPower, 1, duration)
                .SetEase(Ease.Linear));
            
            return seq;
        }

        private Tween TweenMoverBackward(int toIndex, MoverView moverView)
        {
            var targetPosition = holderView.GetSlot(toIndex).position;

            float duration = movementData != null ? movementData.backwardDuration : 0.3f;
            return moverView.transform.DOMove(targetPosition, duration).SetEase(Ease.Linear);
        }
    }
}