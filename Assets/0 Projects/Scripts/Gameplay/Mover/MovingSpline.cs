using System.Collections.Generic;
using UnityEngine;
using VcGame.Gameplay.Board;

namespace VcGame.Gameplay
{
    public class MovingSpline : AbaseMovement, IPausable
    {
        private int _currentTrackId;
        private PathTrack _currentPath;
        private double _currentPercent;
        private bool _isMoving;

        private Vector3 _startPosition;
        private Quaternion _startRotation;
        private float _blendTimer;

        private float _preventEntryTimer;
        private readonly Dictionary<Holder, double> _currentTrackHolders = new();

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
                Debug.LogError("MovingSpline cannot enter: mover is null in MovementContext.", movementContext.movement);
                return;
            }

            if (movementContext.boardService == null)
            {
                Debug.LogError("MovingSpline cannot enter: boardService is null in MovementContext.", movementContext.movement);
                return;
            }

            _currentTrackId = movementContext.mover.LinkedTrack;
            _currentPath = movementContext.boardService.GetPath(_currentTrackId);
            
            Transform target = movementContext.movement.TargetObject;
            if (target != null && _currentPath != null && _currentPath.SplineComputer != null)
            {
                var sample = _currentPath.SplineComputer.Project(target.position);
                _currentPercent = sample.percent;
            }
            else if (_currentPath != null && _currentPath.SplineComputer != null)
            {
                var sample = _currentPath.SplineComputer.Project(movementContext.movement.transform.position);
                _currentPercent = sample.percent;
            }
            else
            {
                _currentPercent = 0.0;
            }

            _isMoving = true;

            _startPosition = movementContext.movement.transform.position;
            _startRotation = movementContext.movement.transform.rotation;
            _blendTimer = 0f;
            _preventEntryTimer = 0.2f;

            UpdateTrackHolders();
            if (target == null)
            {
                UpdatePosition();
            }
        }

        public override void Exit()
        {
            _isMoving = false;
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
                        
                        double distanceForward = (moverDist - targetDist) % totalLength;
                        if (distanceForward < 0) distanceForward += totalLength;
                        
                        if (distanceForward > 0.05f && distanceForward < totalLength * 0.5f)
                        {
                            isTargetBehind = true;
                        }
                    }
                }

                if (!isTargetBehind)
                {
                    // Follow target object position and rotation
                    float speed = (movementContext.movement.MovementData != null)
                        ? movementContext.movement.MovementData.speed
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
                }

                // Project target onto spline to get spline progress
                double prevPercent = _currentPercent;

                var sample = _currentPath.SplineComputer.Project(target.position);
                var newPercent = sample.percent;

                // Check track transitions
                var nextPath = movementContext.boardService.GetNextPath(_currentTrackId);
                if (nextPath != null)
                {
                    var sampleCurrentEnd = _currentPath.SplineComputer.Evaluate(1.0);
                    var sampleNextStart = nextPath.SplineComputer.Evaluate(0.0);
                    float distToCurrentEnd = Vector3.Distance(target.position, sampleCurrentEnd.position);
                    float distToNextStart = Vector3.Distance(target.position, sampleNextStart.position);

                    if (distToNextStart < distToCurrentEnd)
                    {
                        _currentTrackId = movementContext.boardService.GetPathId(nextPath);
                        _currentPath = nextPath;
                        UpdateTrackHolders();
                        var projectSample = _currentPath.SplineComputer.Project(target.position);
                        newPercent = projectSample.percent;
                        prevPercent = 0.0;
                    }
                }

                // Check entry crossing
                if (_preventEntryTimer <= 0f)
                {
                    double currentLength = _currentPath.Length();
                    double currentDistance = prevPercent * currentLength;
                    double newDistance = newPercent * currentLength;

                    foreach (var pair in _currentTrackHolders)
                    {
                        var h = pair.Key;
                        double holderPercent = pair.Value;
                        double holderDist = holderPercent * currentLength;

                        bool crossed;
                        if (newDistance >= currentDistance)
                        {
                            crossed = (holderDist >= currentDistance && holderDist <= newDistance);
                        }
                        else
                        {
                            crossed = (holderDist >= currentDistance || holderDist <= newDistance);
                        }

                        if (crossed)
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

                _currentPercent = newPercent;
            }
        }

        private void UpdatePosition()
        {
            if (_currentPath != null && _currentPath.SplineComputer != null)
            {
                var sample = _currentPath.SplineComputer.Evaluate(_currentPercent);
                Vector3 targetPosition = sample.position;
                
                Vector3 direction = sample.forward;
                direction.z = 0f;

                float blendDuration = (movementContext.movement.MovementData != null && movementContext.movement.MovementData.getInDuration > 0f)
                    ? movementContext.movement.MovementData.getInDuration
                    : 0.3f;

                if (blendDuration > 0f && _blendTimer < blendDuration)
                {
                    float t = Mathf.Clamp01(_blendTimer / blendDuration);
                    t = Mathf.SmoothStep(0f, 1f, t);
                    
                    movementContext.movement.transform.position = Vector3.Lerp(_startPosition, targetPosition, t);
                    if (direction.sqrMagnitude > 0.0001f)
                    {
                        Vector3 startRight = _startRotation * Vector3.right;
                        movementContext.movement.transform.right = Vector3.Slerp(startRight, direction, t);
                    }
                    Vector3 startForward = _startRotation * Vector3.forward;
                    movementContext.movement.transform.forward = Vector3.Slerp(startForward, -sample.up, t);
                }
                else
                {
                    movementContext.movement.transform.position = targetPosition;
                    if (direction.sqrMagnitude > 0.0001f)
                    {
                        movementContext.movement.transform.right = direction;
                    }
                    movementContext.movement.transform.forward = -sample.up;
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
