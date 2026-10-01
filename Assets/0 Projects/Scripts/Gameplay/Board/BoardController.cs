using System;
using System.Collections.Generic;
using BallSort.Common.Pooling;
using BallSort.GameData;
using BallSort.Gameplay.Events;
using BallSort.Gameplay.Services;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Services;
using MNV;
using UnityEngine;

namespace BallSort.Gameplay.Board
{
    public class BoardController : MonoBehaviour, IBoardService
    {
        [SerializeField] private PathTrack pathTrackPrefab;
        [SerializeField] private GameObject slotPointPrefab;
        [SerializeField] private MoverMovementData movementData;
        [SerializeField] private bool isForward = true;
        [SerializeField] private GameObject arrowPrefab;
        [SerializeField] private float arrowSegment = 2f;
        [SerializeField] private float arrowSpeed = 1.5f;
        [SerializeField] private Material trackSharedMaterial;
        [SerializeField] private Color warningColor;
        [SerializeField] private float warningTintDuration = 0.4f;
        [SerializeField] private int warningRemainingSlots = 2;

        private readonly BoardPathManager _pathManager = new();
        private readonly BoardSlotManager _slotManager = new();
        private readonly BoardArrowManager _arrowManager = new();
        private int _totalArrows;

        [Inject] private readonly ISpawner _spawner;
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IGameStatusService _gameStatusService;
        [Inject] private readonly IGameAudio _gameAudio;
        [Inject] private readonly IGameHaptic _gameHaptic;
        
        private float _v;
        private IDisposable _subscribeDisposable;
        private IDisposable _moversCountDisposable;
        private TrackWarningTinter _warningTinter;

        public float Segment { get; private set; }

        public float V
        {
            get => _v;
            set => _v = value;
        }

        public bool IsForward
        {
            get => isForward;
            set => isForward = value;
        }

        public void Initialize()
        {
            _warningTinter ??= new TrackWarningTinter(trackSharedMaterial, warningColor, warningTintDuration);
            _subscribeDisposable = _eventBus.SubscribeAsDisposable<AddSlotRuntimeEvent>(HandleAddSlotRuntimeEvent);
            _moversCountDisposable = _eventBus.SubscribeAsDisposable<MoversCountChangedEvent>(HandleMoversCountChanged);
        }

        public void Clear()
        {
            StopWarning();
            _subscribeDisposable.Dispose();
            _moversCountDisposable?.Dispose();
            _moversCountDisposable = null;
        }

        private void HandleAddSlotRuntimeEvent(AddSlotRuntimeEvent e)
        {
            AddSlotRuntime(e.number);
        }

        private void HandleMoversCountChanged(MoversCountChangedEvent e)
        {
            if (e.MaxCount <= 0)
            {
                StopWarning();
                return;
            }

            if (e.ActiveCount >= e.MaxCount - warningRemainingSlots) StartWarning();
            else StopWarning();
        }

        private int _currentCapacity;

        public void SetupPath(List<TrackData> tracksData, int totalSlots, float movingSpeed,
            float defaultOutOfDuration = 0f, int extraSlots = 0)
        {
            LevelMovementApplier.Apply(movementData, movingSpeed, defaultOutOfDuration);

            // Clear and setup path tracks
            _pathManager.SetupTracks(tracksData, pathTrackPrefab, transform);

            _currentCapacity = totalSlots;
            int totalPhysicalSlots = totalSlots + extraSlots;

            var totalLength = _pathManager.GetTotalPathLength();
            Segment = totalPhysicalSlots > 0 ? totalLength / totalPhysicalSlots : 0f;

            if (movementData != null && movementData.movingPointVelocity > 0f)
            {
                movementData.outOfHolderDuration = Segment / movementData.movingPointVelocity;
            }

            // Setup slot points for total physical slots
            _slotManager.SetupSlots(totalPhysicalSlots, Segment, slotPointPrefab, transform);

            if (_pathManager.PathTracks.Count > 0 && totalLength > 0f)
            {
                if (totalPhysicalSlots > 0)
                {
                    _slotManager.UpdateSlotPositions(_pathManager, isForward);
                }

                _totalArrows = (int)(totalLength / arrowSegment);
                _arrowManager.SetupArrows(_totalArrows, arrowPrefab, transform, totalLength);
                _arrowManager.UpdateArrowPositions(_pathManager, isForward);
            }
        }

        private void Update()
        {
            if (_gameStatusService.CurrentStatus != GameStatus.InGame) return;

            float totalLength = _pathManager.GetTotalPathLength();
            if (totalLength <= 0f) return;

            if (_slotManager.SlotPoints.Count > 0)
            {
                _v = movementData.movingPointVelocity * (isForward ? 1f : -1f);
                _slotManager.MoveSlots(_v, Time.deltaTime, totalLength);
                _slotManager.UpdateSlotPositions(_pathManager, isForward);
            }

            // Move and update arrow indicators
            _arrowManager.MoveArrows(arrowSpeed * (isForward ? 1f : -1f), Time.deltaTime, totalLength);
            _arrowManager.UpdateArrowPositions(_pathManager, isForward);
        }

        public void AddSlotRuntime(int slotToAdd = 1)
        {
            _currentCapacity += slotToAdd;
            float totalLength = _pathManager.GetTotalPathLength();

            if (_currentCapacity > _slotManager.SlotPoints.Count)
            {
                int slotsToSpawn = _currentCapacity - _slotManager.SlotPoints.Count;
                for (int i = 0; i < slotsToSpawn; i++)
                {
                    _slotManager.AddSlotRuntime(slotPointPrefab, transform, totalLength);
                }

                int totalPhysicalSlots = _slotManager.SlotPoints.Count;
                Segment = totalPhysicalSlots > 0 ? totalLength / totalPhysicalSlots : 0f;

                if (movementData != null && movementData.movingPointVelocity > 0f)
                {
                    movementData.outOfHolderDuration = Segment / movementData.movingPointVelocity;
                }

                if (_pathManager.PathTracks.Count > 0 && totalPhysicalSlots > 0 && totalLength > 0f)
                {
                    _slotManager.UpdateSlotPositions(_pathManager, isForward);
                }
            }

            _gameAudio.Play(SfxId.Add2);
            _gameHaptic.Play(HapticType.Success);
            _eventBus.Publish(new MaxSlotChangedEvent(){NewMaxCount = _currentCapacity});
        }

        public PathTrack GetPath(int pathId) => _pathManager.GetPath(pathId);

        public PathTrack GetNextPath(int pathId) => _pathManager.GetNextPath(pathId);

        public PathTrack GetPrevPath(int pathId) => _pathManager.GetPrevPath(pathId);

        public int GetPathId(PathTrack pathTrack) => _pathManager.GetPathId(pathTrack);

        public float GetTotalPathLength() => _pathManager.GetTotalPathLength();

        public IReadOnlyList<PathTrack> GetOrderedTracks() => _pathManager.GetOrderedTracks();

        public double GetCumulativeDistance(Vector3 pos) => _pathManager.GetCumulativeDistance(pos);

        public bool TryGetCumulativeDistanceOnTrack(int trackId, Vector3 position, out double cumulativeDistance) =>
            _pathManager.TryGetCumulativeDistanceOnTrack(trackId, position, out cumulativeDistance);

        public bool TryGetSlotInfo(Transform slotTransform, out double cumulativeDistance, out int trackId) =>
            _slotManager.TryGetSlotInfo(slotTransform, out cumulativeDistance, out trackId);

        public List<Transform> GetSlotPointTransforms() => _slotManager.GetSlotPointTransforms();

        public Vector3 GetMovementDirection(Vector3 position, int trackId) =>
            _pathManager.GetMovementDirection(position, trackId, isForward);

        private void OnDestroy()
        {
            StopWarning();
            _slotManager.Clear();
            _arrowManager.Clear();
            _pathManager.Clear();
        }

        private void OnDrawGizmos()
        {
            _slotManager.DrawGizmos();
        }

        public void StartWarning()
        {
            _warningTinter?.Start();
        }

        public void StopWarning()
        {
            _warningTinter?.Stop();
        }
    }
}