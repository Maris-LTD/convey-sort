using DG.Tweening;
using System.Collections.Generic;
using BallSort.Gameplay.Board;
using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;
using UnityEngine;
using MNV;

namespace BallSort.Gameplay
{
    public class MoverContainer : MonoBehaviour
    {
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameAudio _gameAudio;
        [Inject] private readonly IGameHaptic _haptic;

        [SerializeField] private HolderView holderView;
        [SerializeField] private MoverMovementData movementData;

        private IBoardService _boardService;
        private IGameplayRegistry _registry;
        private IGameStatusService _statusService;
        private LongMoverSeamDetector _seamDetector;
        private float _lastExitAbsoluteTime = 0f;
        private float[] _slotVacantAbsoluteTime;

        public void Initialize(IBoardService boardService, IGameplayRegistry registry)
        {
            _boardService = boardService;
            _registry = registry;
            _seamDetector = new LongMoverSeamDetector(boardService);
            _lastExitAbsoluteTime = 0f;
            _slotVacantAbsoluteTime = null;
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

            // Reorder so each Long pair's follower immediately follows its leader: the whole pair exits as
            // one unit with no other mover interleaved between its two halves.
            var ordered = BuildLongAwareOrder();

            float forwardDuration = movementData != null ? movementData.forwardDuration : 0.3f;
            float outDuration = movementData != null ? movementData.outOfHolderDuration : 0.3f;

            int totalSlots = holderView.Holder != null ? holderView.Holder.Movers.Count : 8;
            if (_slotVacantAbsoluteTime == null || _slotVacantAbsoluteTime.Length != totalSlots)
            {
                _slotVacantAbsoluteTime = new float[totalSlots];
            }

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
                    slotVacantTime[p] = Mathf.Max(0f, _slotVacantAbsoluteTime[p] - Time.time);
                }
            }

            // Calculate exact release cumulative distance and total path length
            double targetCumDist = 0.0;
            double releaseCumDist = 0.0;
            float totalLength = 0f;

            if (_boardService != null && holderView != null && holderView.TargetReleasePivot != null)
            {
                totalLength = _boardService.GetTotalPathLength();
                targetCumDist = _boardService.GetCumulativeDistance(holderView.TargetReleasePivot.position);
                releaseCumDist = targetCumDist - _boardService.Segment;
                if (releaseCumDist < 0) releaseCumDist += totalLength;
            }

            float baseTimeOffset = 0f;
            if (Time.time < _lastExitAbsoluteTime)
            {
                baseTimeOffset = _lastExitAbsoluteTime - Time.time;
            }
            else
            {
                // Align first mover of the batch with the oncoming slot
                if (_boardService != null && totalLength > 0f)
                {
                    var slots = _boardService.GetSlotPointTransforms();
                    float absV = Mathf.Abs(_boardService.V);

                    if (slots != null && slots.Count > 0 && absV > 0.0001f)
                    {
                        double minDelayDist = double.MaxValue;
                        Transform oncomingSlot = null;

                        foreach (var slot in slots)
                        {
                            if (slot == null) continue;
                            double slotCumDist;
                            if (_boardService.TryGetSlotInfo(slot, out double cachedDist, out _))
                            {
                                slotCumDist = cachedDist;
                            }
                            else
                            {
                                slotCumDist = _boardService.GetCumulativeDistance(slot.position);
                            }

                            double distToRelease;
                            if (_boardService.V >= 0f)
                            {
                                distToRelease = (releaseCumDist - slotCumDist) % totalLength;
                            }
                            else
                            {
                                distToRelease = (slotCumDist - releaseCumDist) % totalLength;
                            }

                            if (distToRelease < 0)
                            {
                                distToRelease += totalLength;
                            }

                            if (distToRelease < minDelayDist)
                            {
                                minDelayDist = distToRelease;
                                oncomingSlot = slot;
                            }
                        }

                        if (oncomingSlot != null)
                        {
                            float calculatedDelay = (float)(minDelayDist / absV);
                            baseTimeOffset = calculatedDelay;
                        }
                    }
                }
            }

            float nextExitAllowedTime = baseTimeOffset;
            Mover pendingFollower = null; // set when a pair's leader is scheduled; its follower trails it
            float pendingLeaderExit = 0f;
            float pendingLeaderStepDuration = 0f;

            Vector3 exitOffsetDir = (movementData != null ? movementData.releaseBezierOffsetDirection : Vector3.right)
                                    * _releaseSideSign;

            foreach (var req in ordered)
            {
                var seq = DOTween.Sequence();
                int index = req.index;
                var moverView = req.moverView;
                if (moverView != null)
                {
                    seq.OnUpdate(moverView.OnPositionUpdated);
                }

                int width = Width;
                int stepCount = index / width;
                int curr = index;
                float arriveTime = 0f;

                var mover = moverView != null ? moverView.Mover : null;
                bool isTrailingFollower = pendingFollower != null && mover == pendingFollower;

                // Tổng thời gian trượt lên là hằng số cho mọi dòng: mover ở xa đi nhanh hơn thay vì tốn nhiều
                // thời gian hơn. Follower cặp Long mượn nhịp bước của leader để cặp không bị co giãn khi trượt.
                float stepDuration = isTrailingFollower && pendingLeaderStepDuration > 0f
                    ? pendingLeaderStepDuration
                    : forwardDuration / Mathf.Max(1, stepCount);

                // 1. Shift forward step by step
                AnimationCurve fwdCurve =
                    movementData != null ? movementData.forwardCurve : AnimationCurve.Linear(0, 0, 1, 1);
                for (int s = 0; s < stepCount; s++)
                {
                    int next = curr - width;
                    float shiftStartTime = Mathf.Max(arriveTime, slotVacantTime[next]);
                    var targetPosition = holderView.GetSlot(next).position;

                    seq.Insert(shiftStartTime,
                        moverView.transform.DOMove(targetPosition, stepDuration).SetEase(fwdCurve));

                    // Update vacant time for the slot we just left
                    slotVacantTime[curr] = shiftStartTime;
                    _slotVacantAbsoluteTime[curr] = Time.time + shiftStartTime;

                    arriveTime = shiftStartTime + stepDuration;
                    curr = next;
                }

                // 2. Exit from Slot 0/1 to outside. A Long follower trails its leader by one shift step so the
                // pair slides out together as one capsule instead of two separate, serialized exits.
                float exitStartTime = isTrailingFollower
                    ? Mathf.Max(arriveTime, pendingLeaderExit + stepDuration)
                    : Mathf.Max(arriveTime, nextExitAllowedTime);

                seq.InsertCallback(exitStartTime, () =>
                {
                    var board = _boardService;
                    if (board == null) return;

                    var slots = board.GetSlotPointTransforms();
                    if (slots is not { Count: > 0 }) return;

                    var reservedSlot = ResolveReservedSlot(moverView, slots, releaseCumDist, totalLength);
                    if (reservedSlot != null)
                    {
                        AssignSlotPointCascading(moverView.movement, reservedSlot, slots);
                    }
                });

                var targetPos = holderView.TargetReleasePivot.position;
                targetPos.z += 0.3f;

                float exitHeight = movementData != null ? movementData.releaseBezierHeight : 0.5f;
                float exitOffset = movementData != null ? movementData.releaseBezierOffsetDistance : 0.3f;
                AnimationCurve exitCurve = movementData != null
                    ? movementData.releaseExitCurve
                    : AnimationCurve.Linear(0, 0, 1, 1);

                float exitBaseScale = movementData != null ? movementData.inScale : 1f;
                float exitScalePeak = movementData != null ? movementData.jumpScalePeak : 1.2f;
                AnimationCurve exitScaleCurve =
                    movementData != null ? movementData.jumpScaleCurve : AnimationCurve.Constant(0, 1, 0);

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
                        Vector3 pos =
                            EvaluateQuadraticBezier(exitState.startPos, exitState.midPoint, targetPos, curvedT);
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

                    _eventBus.Publish<MoverViewReleasedEvent>(new()
                    {
                        Holder = holderView.Holder
                    });
                });

                // Update vacant time for the exit slot
                slotVacantTime[curr] = exitStartTime;
                _slotVacantAbsoluteTime[curr] = Time.time + exitStartTime;

                // A Long pair's leader defers the "next exit" gate to its follower, so the two halves exit
                // back-to-back as one unit; everything else advances the gate normally.
                var longMod = LongMoverReception.GetModifier(mover);
                if (!isTrailingFollower && longMod != null && longMod.IsLeader
                    && longMod.Group != null && ContainsMover(longMod.Group.Follower))
                {
                    pendingFollower = longMod.Group.Follower;
                    pendingLeaderExit = exitStartTime;
                    pendingLeaderStepDuration = stepDuration;
                }
                else
                {
                    // The next exit can only start after this one fully completes.
                    nextExitAllowedTime = exitStartTime + outDuration;
                    pendingFollower = null;
                    pendingLeaderStepDuration = 0f;
                }
            }

            _lastExitAbsoluteTime = Time.time + nextExitAllowedTime;
        }

        // Places each Long pair's follower directly after its leader (pairs stay contiguous); everything else
        // keeps its index order. Operates on the already index-sorted batch.
        private List<ReleaseRequest> BuildLongAwareOrder()
        {
            var ordered = new List<ReleaseRequest>(_currentBatch.Count);
            var placed = new HashSet<ReleaseRequest>();

            foreach (var req in _currentBatch)
            {
                if (!placed.Add(req)) continue;
                ordered.Add(req);

                var mod = LongMoverReception.GetModifier(req.moverView != null ? req.moverView.Mover : null);
                if (mod == null || !mod.IsLeader || mod.Group == null) continue;

                var followerReq = FindRequest(mod.Group.Follower);
                if (followerReq != null && placed.Add(followerReq)) ordered.Add(followerReq);
            }

            return ordered;
        }

        private ReleaseRequest FindRequest(Mover mover)
        {
            if (mover == null) return null;
            foreach (var req in _currentBatch)
            {
                if (req.moverView != null && req.moverView.Mover == mover) return req;
            }

            return null;
        }

        private bool ContainsMover(Mover mover) => FindRequest(mover) != null;

        // The point a freshly-exited mover claims. Normally the one nearest the release pivot, but a Long
        // follower claims the point directly BEHIND its leader (the upstream neighbour of the leader's point),
        // so the capsule stays contiguous instead of the follower being cascaded to the back of the batch.
        private Transform ResolveReservedSlot(MoverView moverView, List<Transform> slots, double releaseCumDist, double totalLength)
        {
            var longMod = LongMoverReception.GetModifier(moverView != null ? moverView.Mover : null);
            if (longMod != null && !longMod.IsLeader && longMod.Group != null && longMod.Group.Leader != null)
            {
                var leaderView = _registry != null ? _registry.GetMoverView(longMod.Group.Leader) : null;
                var leaderSlot = leaderView != null && leaderView.movement != null
                    ? leaderView.movement.TargetObject
                    : null;

                int leaderIdx = leaderSlot != null ? slots.IndexOf(leaderSlot) : -1;
                if (leaderIdx != -1)
                {
                    // Same "backward" direction the cascade uses to push older occupants upstream.
                    int backIdx = _boardService is { V: < 0f } ? leaderIdx + 1 : leaderIdx - 1;
                    if (backIdx < 0) backIdx = slots.Count - 1;
                    else if (backIdx >= slots.Count) backIdx = 0;
                    return slots[backIdx];
                }
            }

            return NearestSlotToReleaseCumDist(slots, releaseCumDist, totalLength);
        }

        private Transform NearestSlotToReleaseCumDist(List<Transform> slots, double releaseCumDist, double totalLength)
        {
            Transform reservedSlot = null;
            double minDist = double.MaxValue;

            foreach (var slot in slots)
            {
                if (slot == null) continue;

                double slotCumDist;
                if (_boardService != null && _boardService.TryGetSlotInfo(slot, out double cachedDist, out _))
                {
                    slotCumDist = cachedDist;
                }
                else
                {
                    slotCumDist = _boardService != null ? _boardService.GetCumulativeDistance(slot.position) : 0.0;
                }

                double diff = System.Math.Abs(slotCumDist - releaseCumDist);
                double d = System.Math.Min(diff, totalLength - diff);

                if (d < minDist)
                {
                    minDist = d;
                    reservedSlot = slot;
                }
            }

            return reservedSlot;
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

            if (occupiedMover != null && occupiedMover != mover)
            {
                int index = allSlots.IndexOf(slotPoint);
                if (index != -1)
                {
                    int behindIndex;
                    if (_boardService is { V: < 0f })
                    {
                        behindIndex = index + 1;
                        if (behindIndex >= allSlots.Count) behindIndex = 0;
                    }
                    else
                    {
                        behindIndex = index - 1;
                        if (behindIndex < 0) behindIndex = allSlots.Count - 1;
                    }

                    // Keep a Long pair contiguous: a mover that is not a pair member (and not a follower being
                    // placed behind its own leader) must never take a follower's point — it would end up sitting
                    // between the follower and its leader in front. Send it one slot further back instead of
                    // displacing the follower.
                    var incomingMover = mover.MovementContext?.mover;
                    var incomingLong = LongMoverReception.GetModifier(incomingMover);
                    bool incomingIsFollower = incomingLong != null && !incomingLong.IsLeader;

                    var occupantLong = LongMoverReception.GetModifier(occupiedMover.MovementContext?.mover);
                    bool occupantIsFollower =
                        occupantLong != null && !occupantLong.IsLeader && occupantLong.Group != null;

                    if (occupantIsFollower && !incomingIsFollower && !occupantLong.Group.Contains(incomingMover))
                    {
                        AssignSlotPointCascading(mover, allSlots[behindIndex], allSlots);
                        return;
                    }

                    mover.TargetObject = slotPoint;
                    AssignSlotPointCascading(occupiedMover, allSlots[behindIndex], allSlots);
                    return;
                }
            }

            mover.TargetObject = slotPoint;
        }

        public void ReceiveMover(int index, MoverView moverView)
        {
            _gameAudio.Play(SfxId.BallToPark,0.5f);
            _haptic.Play(HapticType.Selection);
            var seq = DOTween.Sequence();
            if (moverView != null)
            {
                seq.OnUpdate(moverView.OnPositionUpdated);
            }
            seq.Append(TweenMoverToHolder(index, moverView));
            if (index >= Width)
            {
                seq.Append(TweenMoverBackward(index, moverView));
            }

            seq.OnComplete(() =>
            {
                holderView.Holder.CompleteReceive();
                _eventBus.Publish<MoverViewArrivedInHolderEvent>(new());
                moverView.movement.StopMoving();
                int layerId = LayerMask.NameToLayer(HolderLayers.Name(holderView.Holder));
                if (layerId != -1)
                {
                    moverView.SetLayerRecursively(layerId);
                }
            });
        }

        private Tween TweenMoverToHolder(int toIndex, MoverView moverView)
        {
            int targetIndex = toIndex % Width;
            // var startPos = moverView.transform.position;
            var startPos = targetIndex == 0 ? holderView.ReceivePivot0.position : holderView.ReceivePivot1.position;
            var targetPosition = holderView.GetSlot(targetIndex).position;

            float duration = movementData != null ? movementData.toHolderDuration : 0.2f;
            float height = movementData != null ? movementData.bezierCurveHeight : 0.5f;
            float offset = movementData != null ? movementData.bezierOffsetDistance : 0.3f;
            Vector3 offsetDir = (movementData != null ? movementData.bezierOffsetDirection : Vector3.right)
                                * _releaseSideSign;
            AnimationCurve curve =
                movementData != null ? movementData.receiveToCurve : AnimationCurve.Linear(0, 0, 1, 1);

            float baseScale = movementData != null ? movementData.inScale : 1f;
            float scalePeak = movementData != null ? movementData.jumpScalePeak : 1.2f;
            AnimationCurve scaleCurve =
                movementData != null ? movementData.jumpScaleCurve : AnimationCurve.Constant(0, 1, 0);

            Vector3 midPoint = (startPos + targetPosition) / 2f;
            midPoint += -Vector3.forward * height;
            midPoint += offsetDir * offset;

            var seq = DOTween.Sequence();

            var tweenDuration = Vector3.Distance(startPos, moverView.transform.position) /
                                movementData.movingPointVelocity;

            var longMod = LongMoverReception.GetModifier(moverView.Mover);
            bool straddling = _seamDetector != null && _seamDetector.IsStraddlingSeam(longMod, _registry);

            Tween approach = null;
            float bezierStart = tweenDuration;

            if (straddling)
            {
                if (longMod.IsLeader)
                {
                    bezierStart = Mathf.Max(tweenDuration, LongMoverSeamCatchUp.Duration);
                }
                else
                {
                    approach = LongMoverSeamCatchUp.CreateArcMove(moverView.transform, _boardService, startPos,
                        LongMoverSeamCatchUp.Duration, longMod.GroupId);
                    if (approach != null)
                    {
                        bezierStart = LongMoverSeamCatchUp.Duration + LongMoverSeamCatchUp.FollowerEnterLag;
                    }
                }
            }

            approach ??= moverView.transform.DOMove(startPos, tweenDuration).SetEase(Ease.Linear);

            float t = 0f;
            seq.Insert(0, approach);
            seq.Insert(bezierStart, DOTween.To(() => t, x => t = x, 1f, duration)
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
            AnimationCurve curve =
                movementData != null ? movementData.backwardCurve : AnimationCurve.Linear(0, 0, 1, 1);

            return moverView.transform.DOMove(targetPosition, duration).SetEase(curve);
        }

        public void CacheReleaseSide()
        {
            var holder = holderView != null ? holderView.Holder : null;
            if (_boardService == null || holder == null) return;

            Vector3 forward =
                _boardService.GetMovementDirection(holderView.transform.position, holder.Data.linkedTrack);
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