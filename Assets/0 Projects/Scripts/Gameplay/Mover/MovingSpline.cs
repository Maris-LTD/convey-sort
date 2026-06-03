using System.Collections.Generic;
using UnityEngine;
using VcGame.Gameplay.Board;
using VcGame.Gameplay.Events;

namespace VcGame.Gameplay
{
    public class MovingSpline : AbaseMovement, IPausable
    {
        private int _currentTrackId;
        private PathTrack _currentPath;
        private bool _isMoving;

        private float _preventEntryTimer;
        private readonly Dictionary<Holder, double> _currentTrackHolders = new();
        private System.IDisposable _holderSpawnedSubscription;

        public MovingSpline(MovementContext movementContext) : base(movementContext)
        {
        }

        private void UpdateTrackHolders()
        {
            _currentTrackHolders.Clear();
            var holderService = movementContext.holderService;
            if (holderService is { Holders: not null } && _currentPath != null && _currentPath.SplineComputer != null)
            {
                foreach (var h in holderService.Holders)
                {
                    if (h is { Data: not null } && h.Data.linkedTrack == _currentTrackId)
                    {
                        Vector3 holderPos = new Vector3(h.Data.position.x, h.Data.position.y, h.Data.position.z);
                        var sample = _currentPath.SplineComputer.Project(holderPos);
                        _currentTrackHolders.TryAdd(h, sample.percent);
                    }
                }
            }
        }

        public override void Enter()
        {
            if (movementContext.mover == null)
            {
                Debug.LogError("MovingSpline cannot enter: mover is null in MovementContext.",
                    movementContext.movement);
                return;
            }

            if (movementContext.boardService == null)
            {
                Debug.LogError("MovingSpline cannot enter: boardService is null in MovementContext.",
                    movementContext.movement);
                return;
            }

            _currentTrackId = movementContext.mover.LinkedTrack;
            _currentPath = movementContext.boardService.GetPath(_currentTrackId);
            
            _isMoving = true;

            _preventEntryTimer = movementContext.movement.MovementData.preventTime;

            _holderSpawnedSubscription = GameplayEventBus.SubscribeAsDisposable<HolderSpawnedEvent>(HandleHolderSpawnedEvent);
            UpdateTrackHolders();
        }

        public override void Exit()
        {
            _isMoving = false;
            _holderSpawnedSubscription?.Dispose();
            _holderSpawnedSubscription = null;
        }

        private void HandleHolderSpawnedEvent(HolderSpawnedEvent evt)
        {
            if (evt.Holder != null && evt.Holder.Data != null && evt.Holder.Data.linkedTrack == _currentTrackId)
            {
                UpdateTrackHolders();
            }
        }

        public override void Update()
        {
            if (!_isMoving || _currentPath == null) return;

            if (_preventEntryTimer > 0f)
            {
                _preventEntryTimer -= Time.deltaTime;
            }

            Transform target = movementContext.movement.TargetObject;
            if (target != null)
            {
                // Check if target is behind the mover along the path loop
                bool isTargetBehind = false;
                var board = movementContext.boardService;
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


                // Project mover's current position onto spline to get spline progress
                if (isTargetBehind)
                {
                    // Check track transitions
                    var nextPath = (board != null && board.V < 0f) 
                        ? board.GetPrevPath(_currentTrackId) 
                        : board?.GetNextPath(_currentTrackId);

                    if (nextPath != null)
                    {
                        var sampleCurrentEnd = (board != null && board.V < 0f)
                            ? _currentPath.SplineComputer.Evaluate(0.0)
                            : _currentPath.SplineComputer.Evaluate(1.0);
                        var sampleNextStart = (board != null && board.V < 0f)
                            ? nextPath.SplineComputer.Evaluate(1.0)
                            : nextPath.SplineComputer.Evaluate(0.0);
                        float distToCurrentEnd = Vector3.Distance(movementContext.movement.transform.position,
                            sampleCurrentEnd.position);
                        float distToNextStart = Vector3.Distance(movementContext.movement.transform.position,
                            sampleNextStart.position);

                        if (distToNextStart < distToCurrentEnd)
                        {
                            _currentTrackId = movementContext.boardService.GetPathId(nextPath);
                            _currentPath = nextPath;
                            UpdateTrackHolders();
                        }
                    }

                    return;
                }

                // Follow target object position and rotation
                float speed = (movementContext.movement.MovementData != null)
                    ? movementContext.movement.MovementData.lerpSpeed
                    : 5f;

                float t = Mathf.Clamp01(speed * Time.deltaTime);
                movementContext.movement.transform.position = Vector3.Lerp(
                    movementContext.movement.transform.position,
                    target.position,
                    t
                );
                movementContext.movement.transform.rotation = Quaternion.Slerp(
                    movementContext.movement.transform.rotation,
                    target.rotation,
                    t
                );


                // Check entry crossing
                if (_preventEntryTimer <= 0f)
                {
                    foreach (var pair in _currentTrackHolders)
                    {
                        var h = pair.Key;
                        Transform pivot = movementContext.holderService.GetHolderPivot(h);
                        Vector3 targetPos = pivot != null
                            ? pivot.position
                            : new Vector3(h.Data.position.x, h.Data.position.y, h.Data.position.z);

                        var p1 = movementContext.movement.transform.position;
                        var p2 = targetPos;

                        var d = (p1.x - p2.x) * (p1.x - p2.x) + (p1.y - p2.y) * (p1.y - p2.y);

                        float distance = Mathf.Sqrt(d);
                        if (distance <= 0.2f)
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