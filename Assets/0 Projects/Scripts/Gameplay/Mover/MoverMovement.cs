using System.Collections.Generic;
using UnityEngine;
using VcGame.Gameplay.Board;
using Dreamteck.Splines;

namespace VcGame.Gameplay
{
    public enum MovementType
    {
        InHolder,
        MovingSpline,
    }
    
    public class MoverMovement : MonoBehaviour
    {
        [SerializeField] private MoverMovementData movementData;
        public MoverMovementData MovementData => movementData;

        [SerializeField] private Transform targetObject;
        public Transform TargetObject
        {
            get => targetObject;
            set => targetObject = value;
        }

        public static event System.Action<MoverMovement> OnMoverArrival;

        private readonly Dictionary<MovementType, AbaseMovement> _movements = new ();
        private MovementType _currentMovementType;
        private MovementContext _movementContext;

        public MovementContext MovementContext
        {
            get
            {
                _movementContext ??= new MovementContext
                {
                    movement = this,
                    boardController = FindAnyObjectByType<BoardController>()
                };

                return _movementContext;
            }
        }

        public void StartMoving()
        {
            TransitionTo(MovementType.MovingSpline);
        }

        public void StopMoving()
        {
            TransitionTo(MovementType.InHolder);
            OnMoverArrival?.Invoke(this);
        }
        
        private void TransitionTo(MovementType movementType)
        {
            if (_movements.TryGetValue(_currentMovementType, out var movement1))
            {
                movement1.Exit();
            }
            if (!_movements.ContainsKey(movementType))
            {
                var movement = GetMovementInstances(movementType);
                _movements.Add(movementType, movement);
            }
            
            _currentMovementType = movementType;
            _movements[movementType].Enter();
        }

        private void Update()
        {
            if (_movements.TryGetValue(_currentMovementType, out var currentMovement))
            {
                currentMovement.Update();
            }
        }

        private AbaseMovement GetMovementInstances(MovementType movementType)
        {
            return movementType switch
            {
                MovementType.MovingSpline => new MovingSpline(MovementContext),
                MovementType.InHolder => new InHolder(MovementContext),
                _ => null
            };
        }

        public void Pause()
        {
            var current = _movements[_currentMovementType];
            if (current is IPausable pausable)
            {
                pausable.Pause();
            }
        }
        
        public void Resume()
        {
            var current = _movements[_currentMovementType];
            if (current is IPausable pausable)
            {
                pausable.Resume();
            }
        }

        #region  Testing

        [Header("Testing")]
        [SerializeField] private MovementType testingMovementType;
        [SerializeField] private Transform testTargetObject;
        
        [ContextMenu("Testing Move")]
        public void TestMovement()
        {
            TransitionTo(testingMovementType);
        }

        [ContextMenu("Testing Pause")]
        public void TestingPause()
        {
            Pause();   
        }

        [ContextMenu("Testing Resume")]
        public void TestingResume()
        {
            Resume();
        }

        [ContextMenu("Test Follow Target")]
        public void TestFollowTarget()
        {
            if (testTargetObject != null)
            {
                TargetObject = testTargetObject;
            }
            else
            {
                var go = GameObject.Find("SlotPoint");
                if (go != null)
                {
                    TargetObject = go.transform;
                }
                else
                {
                    Debug.LogWarning("No testTargetObject assigned and no GameObject named 'SlotPoint' found.");
                }
            }

            if (MovementContext.mover == null)
            {
                var dummyData = new VcGame.GameData.MoverData { colorId = 1 };
                MovementContext.mover = new Mover(dummyData);
            }

            StartMoving();
        }

        #endregion
    }

    public class MovementContext
    {
        public MoverMovement movement;
        public BoardController boardController;
        public Mover mover;
    }

    public interface IPausable
    {
        public void Pause();
        public void Resume();
    }
    
    public abstract class AbaseMovement
    {
        protected readonly MovementContext movementContext;

        protected AbaseMovement(MovementContext movementContext)
        {
            this.movementContext = movementContext;
        }
        
        public abstract void Enter();
        public abstract void Exit();
        public virtual void Update() {}
    }

    public class InHolder : AbaseMovement
    {
        public InHolder(MovementContext movementContext) : base(movementContext)
        {
        }

        public override void Enter()
        {
        }

        public override void Exit()
        {
            
        }
    }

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
            var holderManager = Object.FindFirstObjectByType<HolderManager>();
            if (holderManager != null && holderManager.Holders != null && _currentPath != null && _currentPath.SplineComputer != null)
            {
                foreach (var h in holderManager.Holders)
                {
                    if (h != null && h.Data != null && h.Data.linkedTrack == _currentTrackId)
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

            if (movementContext.boardController == null)
            {
                movementContext.boardController = Object.FindAnyObjectByType<BoardController>();
                if (movementContext.boardController == null)
                {
                    Debug.LogError("MovingSpline cannot enter: boardController is null in MovementContext.", movementContext.movement);
                    return;
                }
            }

            _currentTrackId = movementContext.mover.LinkedTrack;
            _currentPath = movementContext.boardController.GetPath(_currentTrackId);
            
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
                var board = movementContext.boardController;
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
                double newPercent = 0.0;
                
                var sample = _currentPath.SplineComputer.Project(target.position);
                newPercent = sample.percent;

                // Check track transitions
                var nextPath = movementContext.boardController.GetNextPath(_currentTrackId);
                if (nextPath != null)
                {
                    var sampleCurrentEnd = _currentPath.SplineComputer.Evaluate(1.0);
                    var sampleNextStart = nextPath.SplineComputer.Evaluate(0.0);
                    float distToCurrentEnd = Vector3.Distance(target.position, sampleCurrentEnd.position);
                    float distToNextStart = Vector3.Distance(target.position, sampleNextStart.position);

                    if (distToNextStart < distToCurrentEnd)
                    {
                        _currentTrackId = movementContext.boardController.GetPathId(nextPath);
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

                        bool crossed = false;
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
            else
            {
                // Fallback to original spline movement behavior
                float speed = (movementContext.movement.MovementData != null)
                    ? movementContext.movement.MovementData.speed
                    : 5f;

                float remainingDistance = speed * Time.deltaTime;

                while (remainingDistance > 0)
                {
                    float currentLength = _currentPath.Length();
                    if (currentLength <= 0f)
                    {
                        break;
                    }

                    double currentDistance = _currentPercent * currentLength;
                    double newDistance = currentDistance + remainingDistance;

                    // Check entry crossing
                    if (_preventEntryTimer <= 0f)
                    {
                        foreach (var pair in _currentTrackHolders)
                        {
                            var h = pair.Key;
                            double holderPercent = pair.Value;
                            double holderDist = holderPercent * currentLength;

                            double segmentEnd = newDistance;
                            if (newDistance >= currentLength)
                            {
                                segmentEnd = currentLength;
                            }

                            if (holderDist >= currentDistance && holderDist <= segmentEnd)
                            {
                                if (h.CanReceiveMover(movementContext.mover, out int targetSlotIndex))
                                {
                                    h.ReceiveMover(movementContext.mover, targetSlotIndex);
                                    movementContext.movement.StopMoving();
                                    return; // stop all spline updating
                                }
                            }
                        }
                    }

                    if (newDistance >= currentLength)
                    {
                        remainingDistance -= (currentLength - (float)currentDistance);

                        var nextPath = movementContext.boardController.GetNextPath(_currentTrackId);
                        if (nextPath == null)
                        {
                            _isMoving = false;
                            break;
                        }

                        _currentTrackId = movementContext.boardController.GetPathId(nextPath);
                        _currentPath = nextPath;
                        _currentPercent = 0.0;
                        UpdateTrackHolders();
                    }
                    else
                    {
                        _currentPercent = newDistance / currentLength;
                        remainingDistance = 0f;
                    }
                }

                float blendDuration = (movementContext.movement.MovementData != null && movementContext.movement.MovementData.getInDuration > 0f)
                    ? movementContext.movement.MovementData.getInDuration
                    : 0.3f;

                if (_blendTimer < blendDuration)
                {
                    _blendTimer += Time.deltaTime;
                }

                UpdatePosition();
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