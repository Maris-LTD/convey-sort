using System.Collections.Generic;
using UnityEngine;
using VcGame.Gameplay.Board;
using VcGame.Gameplay.Events;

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



        private readonly Dictionary<MovementType, AbaseMovement> _movements = new ();
        private MovementType _currentMovementType;
        private MovementContext _movementContext;

        public MovementContext MovementContext => _movementContext ??= new MovementContext { movement = this };

        public void Initialize(Mover mover, IBoardService boardService, IHolderService holderService)
        {
            MovementContext.mover = mover;
            MovementContext.boardService = boardService;
            MovementContext.holderService = holderService;

            this.transform.localScale = movementData.inScale * Vector3.one;
        }

        public void StartMoving()
        {
            TransitionTo(MovementType.MovingSpline);
        }

        public void StopMoving()
        {
            TargetObject = null;
            TransitionTo(MovementType.InHolder);
            GameplayEventBus.Publish(new MoverArrivalEvent { Movement = this });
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
                if (movement != null)
                {
                    _movements.Add(movementType, movement);
                }
            }
            
            _currentMovementType = movementType;
            if (_movements.TryGetValue(movementType, out var activeMovement))
            {
                activeMovement.Enter();
            }
        }

        private void OnDisable()
        {
            if (_movements.TryGetValue(_currentMovementType, out var activeMovement))
            {
                activeMovement.Exit();
            }
            _currentMovementType = MovementType.InHolder;
            targetObject = null;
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
            if (_movements.TryGetValue(_currentMovementType, out var current) && current is IPausable pausable)
            {
                pausable.Pause();
            }
        }
        
        public void Resume()
        {
            if (_movements.TryGetValue(_currentMovementType, out var current) && current is IPausable pausable)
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
                var dummyData = new GameData.MoverData { colorId = 1 };
                MovementContext.mover = new Mover(dummyData);
            }

            StartMoving();
        }

        #endregion
    }
}