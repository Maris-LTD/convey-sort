using DG.Tweening;
using System.Collections.Generic;
using BallSort.Gameplay.Board;
using BallSort.Gameplay.Events;
using Electron.Eject;
using UnityEngine;
using BallSort.Utils;
using MNV;

namespace BallSort.Gameplay
{
    public class MoverContainer : MonoBehaviour
    {
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameAudio _gameAudio;
        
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
        private float _releaseSideSign = 1f;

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

            Vector3 exitOffsetDir = (movementData != null ? movementData.releaseBezierOffsetDirection : Vector3.right)
                                    * _releaseSideSign;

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
                AnimationCurve fwdCurve = movementData != null ? movementData.forwardCurve : AnimationCurve.Linear(0, 0, 1, 1);
                for (int s = 0; s < stepCount; s++)
                {
                    int next = curr - width;
                    float shiftStartTime = Mathf.Max(arriveTime, slotVacantTime[next]);
                    var targetPosition = holderView.GetSlot(next).position;

                    seq.Insert(shiftStartTime,
                        moverView.transform.DOMove(targetPosition, forwardDuration).SetEase(fwdCurve));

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

                var targetPos = holderView.TargetReleasePivot.position;
                targetPos.z += 0.3f;

                float exitHeight = movementData != null ? movementData.releaseBezierHeight : 0.5f;
                float exitOffset = movementData != null ? movementData.releaseBezierOffsetDistance : 0.3f;
                AnimationCurve exitCurve = movementData != null ? movementData.releaseExitCurve : AnimationCurve.Linear(0, 0, 1, 1);

                float exitBaseScale = movementData != null ? movementData.inScale : 1f;
                float exitScalePeak = movementData != null ? movementData.jumpScalePeak : 1.2f;
                AnimationCurve exitScaleCurve = movementData != null ? movementData.jumpScaleCurve : AnimationCurve.Constant(0, 1, 0);

                (Vector3 startPos, Vector3 midPoint) exitState = default;

                float exitT = 0f;
                var exitTween = DOTween.To(() => exitT, x => exitT = x, 1f, outDuration)
                    .OnStart(() =>
                    {
                        exitState.startPos = moverView.transform.position;
                        exitState.midPoint = (exitState.startPos + targetPos) / 2f;
                        exitState.midPoint += -Vector3.forward * exitHeight;
                        exitState.midPoint += exitOffsetDir * exitOffset;
                    })
                    .OnUpdate(() =>
                    {
                        float curvedT = exitCurve.Evaluate(exitT);
                        Vector3 pos = EvaluateQuadraticBezier(exitState.startPos, exitState.midPoint, targetPos, curvedT);
                        moverView.transform.position = pos;

                        float scale = Mathf.LerpUnclamped(exitBaseScale, exitScalePeak, exitScaleCurve.Evaluate(exitT));
                        moverView.transform.localScale = Vector3.one * scale;
                    })
                    .SetEase(Ease.Linear);

                seq.Insert(exitStartTime, exitTween);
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

        public void ReceiveMover(int index, MoverView moverView)
        {
                            
            _gameAudio.Play(SfxId.BallToPark);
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
                int layerId = LayerMask.NameToLayer(HolderLayers.Name(holderView.Holder));
                if (layerId != -1)
                {
                    moverView.SetLayerRecursively(layerId);
                }

                if (holderView.Holder.IsCompleted)
                {
                    holderView.HolderAnimator.PlayCompletedAnimation();
                }
            });
        }

        private Tween TweenMoverToHolder(int toIndex, MoverView moverView)
        {
            int targetIndex = toIndex % Width;
            var startPos = moverView.transform.position;
            var targetPosition = holderView.GetSlot(targetIndex).position;

            float duration = movementData != null ? movementData.toHolderDuration : 0.2f;
            float height = movementData != null ? movementData.bezierCurveHeight : 0.5f;
            float offset = movementData != null ? movementData.bezierOffsetDistance : 0.3f;
            Vector3 offsetDir = (movementData != null ? movementData.bezierOffsetDirection : Vector3.right)
                                * _releaseSideSign;
            AnimationCurve curve = movementData != null ? movementData.receiveToCurve : AnimationCurve.Linear(0, 0, 1, 1);

            float baseScale = movementData != null ? movementData.inScale : 1f;
            float scalePeak = movementData != null ? movementData.jumpScalePeak : 1.2f;
            AnimationCurve scaleCurve = movementData != null ? movementData.jumpScaleCurve : AnimationCurve.Constant(0, 1, 0);

            Vector3 midPoint = (startPos + targetPosition) / 2f;
            midPoint += -Vector3.forward * height;
            midPoint += offsetDir * offset;

            var seq = DOTween.Sequence();

            float t = 0f;
            seq.Insert(0, DOTween.To(() => t, x => t = x, 1f, duration)
                .OnUpdate(() =>
                {
                    float curvedT = curve.Evaluate(t);
                    Vector3 pos = EvaluateQuadraticBezier(startPos, midPoint, targetPosition, curvedT);
                    moverView.transform.position = pos;

                    float scale = Mathf.LerpUnclamped(baseScale, scalePeak, scaleCurve.Evaluate(t));
                    moverView.transform.localScale = Vector3.one * scale;
                })
                .SetEase(Ease.Linear));

            return seq;
        }

        private Tween TweenMoverBackward(int toIndex, MoverView moverView)
        {
            var targetPosition = holderView.GetSlot(toIndex).position;

            float duration = movementData != null ? movementData.backwardDuration : 0.3f;
            AnimationCurve curve = movementData != null ? movementData.backwardCurve : AnimationCurve.Linear(0, 0, 1, 1);

            return moverView.transform.DOMove(targetPosition, duration).SetEase(curve);
        }

        public void CacheReleaseSide()
        {
            var holder = holderView != null ? holderView.Holder : null;
            if (_boardService == null || holder == null) return;

            Vector3 forward = _boardService.GetMovementDirection(holderView.transform.position, holder.Data.linkedTrack);
            if (forward.sqrMagnitude < 1e-6f) return;

            // Board nằm trên mặt XY, trục nhìn là Z. Âm => holder bên trái chiều chạy, dương => bên phải.
            float signedAngle = Vector3.SignedAngle(holderView.transform.up, forward, Vector3.forward);
            _releaseSideSign = signedAngle < 0f ? -1f : 1f;

            // Holder luôn vuông góc spline: spline dọc (holder ngang) thì dấu theo up bị đảo.
            // So lớn/nhỏ thay vì so bằng vì trục spline không đúng tuyệt đối.
            if (Mathf.Abs(forward.y) > Mathf.Abs(forward.x))
                _releaseSideSign = -_releaseSideSign;
        }

        private Vector3 EvaluateQuadraticBezier(Vector3 p0, Vector3 p1, Vector3 p2, float t)
        {
            float mt = 1f - t;
            return mt * mt * p0 + 2f * mt * t * p1 + t * t * p2;
        }
    }
}