using System.Collections.Generic;
using BallSort.Gameplay.Board;
using BallSort.Gameplay.Events;
using Electron.Eject;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class MovingSpline : AbaseMovement, IPausable
    {
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IBoardService _boardService;
        [Inject] private readonly IHolderService _holderService;
        private int _currentTrackId;
        private PathTrack _currentPath;
        private bool _isMoving;

        private float _preventDistance;
        private float _traveledDistance;
        private Vector3 _lastPosition;
        private readonly Dictionary<Holder, double> _currentTrackHolders = new();
        private readonly Dictionary<Holder, (double minDist, double maxDist)> _holderReceivingRanges = new();
        private readonly HashSet<int> _visitedTracks = new();
        private System.IDisposable _holderSpawnedSubscription;

        private float _transitionProgress;
        private Vector3 _startPosition;
        private Quaternion _startRotation;

        private double _lastMoverCumDist;
        private bool _hasLastCumDist;

        public MovingSpline(MovementContext movementContext) : base(movementContext)
        {
        }

        private void UpdateTrackHolders()
        {
            _currentTrackHolders.Clear();
            _holderReceivingRanges.Clear();
            var holderService = _holderService;

            if (holderService is { Holders: not null } && _currentPath != null && _currentPath.SplineComputer != null)
            {
                float trackLen = _currentPath.Length();
                foreach (var h in holderService.Holders)
                {
                    if (h is { Data: not null } && h.Data.linkedTrack == _currentTrackId)
                    {
                        Vector3 holderPos = new Vector3(h.Data.position.x, h.Data.position.y, h.Data.position.z);
                        var sample = _currentPath.SplineComputer.Project(holderPos);
                        _currentTrackHolders.TryAdd(h, sample.percent);

                        // Build the receive window ALONG the arc, not by projecting the receive pivot:
                        // the pivot is a straight-line offset (pos - moveDir) that mis-projects onto a
                        // different arm at bends/corners, inflating the window across the whole edge.
                        // Only the scalar width is taken from the pivot; the side is decided by flow direction.
                        Transform receivePivot = holderService.GetHolderPivot(h);
                        double receiveWidth = receivePivot != null
                            ? Vector3.Distance(holderPos, receivePivot.position)
                            : 1.0;

                        double holderCumDist = sample.percent * trackLen;
                        bool approachFromHigher = _boardService != null && !_boardService.IsForward;

                        double minDist = approachFromHigher ? holderCumDist : holderCumDist - receiveWidth;
                        double maxDist = approachFromHigher ? holderCumDist + receiveWidth : holderCumDist;

                        _holderReceivingRanges[h] = (minDist, maxDist);
                    }
                }
            }
        }

        private int GetTrackIdOfPosition(Vector3 position)
        {
            var board = _boardService;
            if (board == null) return _currentTrackId;

            int bestTrackId = _currentTrackId;
            float minDistance = float.MaxValue;

            int currTrackId = _currentTrackId;
            _visitedTracks.Clear();

            while (!_visitedTracks.Contains(currTrackId))
            {
                _visitedTracks.Add(currTrackId);
                var path = board.GetPath(currTrackId);
                if (path != null && path.SplineComputer != null)
                {
                    var sample = path.SplineComputer.Project(position);
                    float dist = Vector3.Distance(position, sample.position);
                    if (dist < minDistance)
                    {
                        minDistance = dist;
                        bestTrackId = currTrackId;
                    }
                }

                var nextPath = board.GetNextPath(currTrackId);
                if (nextPath == null) break;
                int nextTrackId = board.GetPathId(nextPath);
                if (nextTrackId == -1) break;
                currTrackId = nextTrackId;
            }

            return bestTrackId;
        }

        private Quaternion GetSampleRotation(Dreamteck.Splines.SplineSample sample)
        {
            var board = _boardService;
            float directionSign = board is { V: < 0f } ? -1f : 1f;

            Vector3 direction = sample.forward * directionSign;
            direction.z = 0f;
            direction.Normalize();
            if (direction.sqrMagnitude > 0.0001f)
            {
                return Quaternion.LookRotation(sample.up, direction);
            }
            return Quaternion.identity;
        }

        public override void Enter()
        {
            if (movementContext.mover == null)
            {
                Debug.LogError("MovingSpline cannot enter: mover is null in MovementContext.",
                    movementContext.movement);
                return;
            }

            if (_boardService == null)
            {
                Debug.LogError("MovingSpline cannot enter: boardService is null in MovementContext.",
                    movementContext.movement);
                return;
            }

            _currentTrackId = movementContext.mover.LinkedTrack;
            _currentPath = _boardService.GetPath(_currentTrackId);
            AttachToPath(_currentPath);

            _isMoving = true;

            _preventDistance = movementContext.movement.MovementData.preventDistance;
            _traveledDistance = 0f;
            _lastPosition = movementContext.movement.transform.position;

            _holderSpawnedSubscription =
                _eventBus.SubscribeAsDisposable<HolderSpawnedEvent>(HandleHolderSpawnedEvent);
            UpdateTrackHolders();

            _transitionProgress = 0;
            _startPosition = movementContext.movement.transform.position;
            _startRotation = movementContext.movement.transform.rotation;

            _hasLastCumDist = false;
        }

        public override void Exit()
        {
            _isMoving = false;
            _holderSpawnedSubscription?.Dispose();
            _holderSpawnedSubscription = null;
            _currentTrackHolders.Clear();
            _holderReceivingRanges.Clear();
        }

        private void HandleHolderSpawnedEvent(HolderSpawnedEvent evt)
        {
            if (evt.Holder is { Data: not null } && evt.Holder.Data.linkedTrack == _currentTrackId)
            {
                UpdateTrackHolders();
            }
        }

        public override void Update()
        {
            if (!_isMoving || _currentPath == null) return;

            var moverTransform = movementContext.movement.transform;
            var movementData = movementContext.movement.MovementData;

            var currentPos = moverTransform.position;
            _traveledDistance += Vector3.Distance(currentPos, _lastPosition);
            _lastPosition = currentPos;

            var board = _boardService;
            Transform target = movementContext.movement.TargetObject;
            if (target != null)
            {
                // The target is a slot point, so the board already tracks its arc position and the
                // track it sits on. Reading those avoids projecting onto every track to re-derive
                // what is already known.
                double targetSlotDist = 0.0;
                int targetSlotTrackId = -1;
                bool hasSlotInfo = board != null &&
                                   board.TryGetSlotInfo(target, out targetSlotDist, out targetSlotTrackId);

                // Check if target is behind the mover along the path loop
                bool isTargetBehind = false;
                if (board != null)
                {
                    double totalLength = board.GetTotalPathLength();
                    if (totalLength > 0f)
                    {
                        // The mover is re-parented onto _currentPath on every track switch, so its
                        // arc position comes from that single spline instead of a search over all.
                        if (!board.TryGetCumulativeDistanceOnTrack(_currentTrackId, currentPos,
                                out double moverDist))
                        {
                            moverDist = board.GetCumulativeDistance(currentPos);
                        }

                        double targetDist = hasSlotInfo
                            ? targetSlotDist
                            : board.GetCumulativeDistance(target.position);

                        double distanceForward;
                        if (board.V >= 0f)
                        {
                            distanceForward = (moverDist - targetDist) % totalLength;
                            if (distanceForward < 0) distanceForward += totalLength;
                        }
                        else
                        {
                            distanceForward = (targetDist - moverDist) % totalLength;
                            if (distanceForward < 0) distanceForward += totalLength;
                        }

                        if (distanceForward > 0.05f && distanceForward < totalLength * 0.5f)
                        {
                            isTargetBehind = true;
                        }
                    }
                }
                
                if (isTargetBehind)
                {
                    return;
                }

                int targetTrackId = hasSlotInfo
                    ? targetSlotTrackId
                    : GetTrackIdOfPosition(target.position);
                bool isSameTrack = (targetTrackId == _currentTrackId);

                if (_transitionProgress < 1f)
                {
                    Vector3 lerpTargetPos;
                    Quaternion lerpTargetRot;

                    if (isSameTrack)
                    {
                        lerpTargetPos = target.position;
                        lerpTargetRot = target.rotation;
                    }
                    else
                    {
                        var sampleCurrentEnd = (board != null && board.V < 0f)
                            ? _currentPath.SplineComputer.Evaluate(0.0)
                            : _currentPath.SplineComputer.Evaluate(1.0);
                        lerpTargetPos = sampleCurrentEnd.position;
                        lerpTargetRot = GetSampleRotation(sampleCurrentEnd);
                    }

                    // Follow target/end position and rotation
                    float speed = (movementData != null)
                        ? movementData.lerpSpeed
                        : 5f;

                    _transitionProgress += Time.deltaTime * speed;
                    float t = Mathf.Clamp01(_transitionProgress);

                    lerpTargetPos.z += movementData.onSplineOffset;

                    moverTransform.position = Vector3.Lerp(
                        _startPosition,
                        lerpTargetPos,
                        t
                    );

                    moverTransform.rotation = Quaternion.Slerp(
                        _startRotation,
                        lerpTargetRot,
                        t
                    );

                    // If we were lerping to the end of the track and we reached it:
                    if (t >= 1f && !isSameTrack)
                    {
                        if (board != null)
                        {
                            var nextPath = board.V < 0f
                                ? board.GetPrevPath(_currentTrackId)
                                : board.GetNextPath(_currentTrackId);
                            if (nextPath != null)
                            {
                                _currentTrackId = board.GetPathId(nextPath);
                                _currentPath = nextPath;
                                AttachToPath(_currentPath);
                                UpdateTrackHolders();
                                _hasLastCumDist = false;

                                // Snap to the start of the next path
                                var sampleNextStart = (board.V < 0f)
                                    ? nextPath.SplineComputer.Evaluate(1.0)
                                    : nextPath.SplineComputer.Evaluate(0.0);
                                
                                var targetPos = sampleNextStart.position;
                                targetPos.z += movementData.onSplineOffset;

                                moverTransform.position = targetPos;
                                moverTransform.rotation = GetSampleRotation(sampleNextStart);

                                // Reset transition to continue lerping towards the target on the new track
                                _startPosition = moverTransform.position;
                                _startRotation = moverTransform.rotation;
                                _transitionProgress = 0f;
                            }
                        }
                    }
                }
                else
                {
                    var targetPos = target.position;
                    targetPos.z += movementData.onSplineOffset;

                    moverTransform.position = targetPos;
                    moverTransform.rotation = target.rotation;

                    if (!isSameTrack)
                    {
                        if (board != null)
                        {
                            var nextPath = board.GetPath(targetTrackId);
                            if (nextPath != null)
                            {
                                _currentTrackId = targetTrackId;
                                _currentPath = nextPath;
                                AttachToPath(_currentPath);
                                UpdateTrackHolders();
                                _hasLastCumDist = false;
                            }
                        }
                    }
                }


                // Check entry crossing
                if (_traveledDistance >= _preventDistance)
                {
                    if (_currentPath != null && _currentPath.SplineComputer != null)
                    {
                        float trackLen = _currentPath.Length();
                        bool closed = _currentPath.IsClosed;
                        double moverCumDist = _currentPath.SplineComputer
                            .Project(moverTransform.position).percent * trackLen;

                        // Swept range [sweepLo, sweepHi]: the arc travelled this frame. On a closed
                        // track the percent wraps 1->0 at the seam, so unwrap the per-frame delta to
                        // the short arc in travel direction (may go <0 or >trackLen; overlap test
                        // below shifts the window by +/-trackLen to catch the wrap).
                        double sweepLo, sweepHi;
                        if (_hasLastCumDist)
                        {
                            double delta = moverCumDist - _lastMoverCumDist;

                            if (!closed && trackLen > 0f && System.Math.Abs(delta) > trackLen * 0.5)
                            {
                                // Broken track: a jump this large means the mover was teleported when
                                // the slot recirculated from the track end back to the start. Re-arm the
                                // prevent gate and restart the sweep so the start holder can't grab it
                                // until it actually travels into a receive window; don't count the
                                // teleport gap as travelled distance.
                                _traveledDistance = 0f;
                                _lastPosition = moverTransform.position;
                                _hasLastCumDist = false;
                                return;
                            }

                            if (closed && trackLen > 0f)
                            {
                                if (delta > trackLen * 0.5) delta -= trackLen;
                                else if (delta < -trackLen * 0.5) delta += trackLen;
                            }
                            double unwrappedCur = _lastMoverCumDist + delta;
                            sweepLo = System.Math.Min(_lastMoverCumDist, unwrappedCur);
                            sweepHi = System.Math.Max(_lastMoverCumDist, unwrappedCur);
                        }
                        else
                        {
                            sweepLo = sweepHi = moverCumDist;
                        }

                        _lastMoverCumDist = moverCumDist;
                        _hasLastCumDist = true;

                        foreach (var h in _currentTrackHolders.Keys)
                        {
                            if (_holderReceivingRanges.TryGetValue(h, out var range))
                            {
                                if (SweepOverlapsWindow(sweepLo, sweepHi, range.minDist, range.maxDist,
                                        trackLen, closed))
                                {
                                    if (h.CanReceiveMover(movementContext.mover, out int targetSlotIndex))
                                    {
                                        h.ReceiveMover(movementContext.mover, targetSlotIndex);
                                        movementContext.movement.StopMoving();
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        // Interval overlap on the track. When closed, the window is tested at -trackLen/0/+trackLen
        // so a window straddling the seam (minDist < 0 or maxDist > trackLen) still matches a sweep
        // measured on either side of the seam.
        private static bool SweepOverlapsWindow(double sweepLo, double sweepHi,
            double winMin, double winMax, double trackLen, bool closed)
        {
            if (!closed || trackLen <= 0f)
            {
                return sweepHi >= winMin && sweepLo <= winMax;
            }

            for (int k = -1; k <= 1; k++)
            {
                double off = k * trackLen;
                if (sweepHi >= winMin + off && sweepLo <= winMax + off)
                {
                    return true;
                }
            }
            return false;
        }

        // Once a mover leaves its holder and rides the spline it should belong to the track, not the holder,
        // so holder teardown/reparenting no longer drags it. Re-parented on enter and on every track switch.
        private void AttachToPath(PathTrack path)
        {
            if (path == null) return;
            var moverTransform = movementContext.movement.transform;
            if (moverTransform.parent != path.transform)
            {
                moverTransform.SetParent(path.transform, true);
                int inSplinesLayer = LayerMask.NameToLayer("InSplines");
                if (inSplinesLayer != -1)
                {
                    moverTransform.GetComponent<MoverView>().SetLayerRecursively(inSplinesLayer);
                }
            }
        }

        public void Pause()
        {
            _isMoving = false;
        }

        public void Resume()
        {
            _isMoving = true;
        }
    }
}