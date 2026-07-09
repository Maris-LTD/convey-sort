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
        private readonly Dictionary<Holder, (double pivotCumDist, double holderCumDist)> _holderReceivingRanges = new();
        private System.IDisposable _holderSpawnedSubscription;

        private float _transitionProgress;
        private Vector3 _startPosition;
        private Quaternion _startRotation;

        public MovingSpline(MovementContext movementContext) : base(movementContext)
        {
        }

        private void UpdateTrackHolders()
        {
            _currentTrackHolders.Clear();
            _holderReceivingRanges.Clear();
            var holderService = _holderService;
            var board = _boardService;

            if (holderService is { Holders: not null } && _currentPath != null && _currentPath.SplineComputer != null)
            {
                foreach (var h in holderService.Holders)
                {
                    if (h is { Data: not null } && h.Data.linkedTrack == _currentTrackId)
                    {
                        Vector3 holderPos = new Vector3(h.Data.position.x, h.Data.position.y, h.Data.position.z);
                        var sample = _currentPath.SplineComputer.Project(holderPos);
                        _currentTrackHolders.TryAdd(h, sample.percent);

                        if (board != null)
                        {
                            Transform receivePivot = holderService.GetHolderPivot(h);
                            Vector3 pivotPos = receivePivot != null ? receivePivot.position : holderPos;

                            double pivotCumDist = board.GetCumulativeDistance(pivotPos);
                            double holderCumDist = board.GetCumulativeDistance(holderPos);

                            _holderReceivingRanges[h] = (pivotCumDist, holderCumDist);
                        }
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
            HashSet<int> visited = new HashSet<int>();

            while (!visited.Contains(currTrackId))
            {
                visited.Add(currTrackId);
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

            var currentPos = movementContext.movement.transform.position;
            _traveledDistance += Vector3.Distance(currentPos, _lastPosition);
            _lastPosition = currentPos;

            var board = _boardService;
            Transform target = movementContext.movement.TargetObject;
            if (target != null)
            {
                // Check if target is behind the mover along the path loop
                bool isTargetBehind = false;
                if (board != null)
                {
                    double totalLength = board.GetTotalPathLength();
                    if (totalLength > 0f)
                    {
                        double moverDist = board.GetCumulativeDistance(movementContext.movement.transform.position);
                        double targetDist = board.GetCumulativeDistance(target.position);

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

                int targetTrackId = GetTrackIdOfPosition(target.position);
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
                    float speed = (movementContext.movement.MovementData != null)
                        ? movementContext.movement.MovementData.lerpSpeed
                        : 5f;

                    _transitionProgress += Time.deltaTime * speed;
                    float t = Mathf.Clamp01(_transitionProgress);

                    lerpTargetPos.z += movementContext.movement.MovementData.onSplineOffset;
                    
                    movementContext.movement.transform.position = Vector3.Lerp(
                        _startPosition,
                        lerpTargetPos,
                        t
                    );

                    movementContext.movement.transform.rotation = Quaternion.Slerp(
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
                                UpdateTrackHolders();

                                // Snap to the start of the next path
                                var sampleNextStart = (board.V < 0f)
                                    ? nextPath.SplineComputer.Evaluate(1.0)
                                    : nextPath.SplineComputer.Evaluate(0.0);
                                
                                var targetPos = sampleNextStart.position;
                                targetPos.z += movementContext.movement.MovementData.onSplineOffset;

                                movementContext.movement.transform.position = targetPos;
                                movementContext.movement.transform.rotation = GetSampleRotation(sampleNextStart);

                                // Reset transition to continue lerping towards the target on the new track
                                _startPosition = movementContext.movement.transform.position;
                                _startRotation = movementContext.movement.transform.rotation;
                                _transitionProgress = 0f;
                            }
                        }
                    }
                }
                else
                {
                    var targetPos = target.position;
                    targetPos.z += movementContext.movement.MovementData.onSplineOffset;
                    
                    movementContext.movement.transform.position = targetPos;
                    movementContext.movement.transform.rotation = target.rotation;

                    if (!isSameTrack)
                    {
                        if (board != null)
                        {
                            var nextPath = board.GetPath(targetTrackId);
                            if (nextPath != null)
                            {
                                _currentTrackId = targetTrackId;
                                _currentPath = nextPath;
                                UpdateTrackHolders();
                            }
                        }
                    }
                }


                // Check entry crossing
                if (_traveledDistance >= _preventDistance)
                {
                    if (board != null)
                    {
                        double moverCumDist = board.GetCumulativeDistance(movementContext.movement.transform.position);

                        foreach (var h in _currentTrackHolders.Keys)
                        {
                            if (_holderReceivingRanges.TryGetValue(h, out var range))
                            {
                                double minDist = Mathf.Min((float)range.pivotCumDist, (float)range.holderCumDist);
                                double maxDist = Mathf.Max((float)range.pivotCumDist, (float)range.holderCumDist);

                                if (moverCumDist >= minDist && moverCumDist <= maxDist)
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