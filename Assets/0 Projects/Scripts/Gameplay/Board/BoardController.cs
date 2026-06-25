using System;
using System.Collections.Generic;
using BallSort.Common.Pooling;
using BallSort.GameData;
using BallSort.Gameplay.Events;
using BallSort.Gameplay.Services;
using UnityEngine;

namespace BallSort.Gameplay.Board
{
    public class BoardController : MonoBehaviour, IBoardService
    {
        [SerializeField] private PathTrack pathTrackPrefab;
        [SerializeField] private GameObject slotPointPrefab;
        [SerializeField] private MoverMovementData movementData;
        [SerializeField] private bool isForward = true;

        private readonly BoardPathManager _pathManager = new();
        private readonly BoardSlotManager _slotManager = new();

        private ISpawner _spawner;
        private GameStatusService _gameStatusService;
        private float _v;
        private IDisposable _subscribeDisposable;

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

        public void Initialize(ISpawner spawner, GameStatusService gameStatusService)
        {
            _spawner = spawner;
            _gameStatusService = gameStatusService;
            _subscribeDisposable =
                GameplayEventBus.SubscribeAsDisposable<AddSlotRuntimeEvent>(HandleAddSlotRuntimeEvent);
        }

        public void Clear()
        {
            _subscribeDisposable.Dispose();
        }

        private void HandleAddSlotRuntimeEvent(AddSlotRuntimeEvent e)
        {
            AddSlotRuntime(e.number);
        }

        public void SetupPath(List<TrackData> tracksData, int totalSlots)
        {
            // Clear and setup path tracks
            _pathManager.SetupTracks(tracksData, _spawner, pathTrackPrefab, transform);

            var totalLength = _pathManager.GetTotalPathLength();
            Segment = totalSlots > 0 ? totalLength / totalSlots : 0f;

            if (movementData != null && movementData.movingPointVelocity > 0f)
            {
                movementData.outOfHolderDuration = Segment / movementData.movingPointVelocity;
            }

            // Setup slot points
            _slotManager.SetupSlots(totalSlots, Segment, _spawner, slotPointPrefab, transform);

            if (_pathManager.PathTracks.Count > 0 && totalSlots > 0 && totalLength > 0f)
            {
                _slotManager.UpdateSlotPositions(totalLength, isForward, _pathManager.GetOrderedTracks());
            }
        }

        private void Update()
        {
            if (_gameStatusService.CurrentStatus != GameStatus.InGame) return;
            if (_slotManager.SlotPoints.Count == 0) return;

            var orderedTracks = _pathManager.GetOrderedTracks();
            if (orderedTracks.Count == 0) return;

            float totalLength = _pathManager.GetTotalPathLength();
            if (totalLength <= 0f) return;

            _v = movementData.movingPointVelocity * (isForward ? 1f : -1f);

            _slotManager.MoveSlots(_v, Time.deltaTime, totalLength);
            _slotManager.UpdateSlotPositions(totalLength, isForward, orderedTracks);
        }

        public void AddSlotRuntime(int slotToAdd = 1)
        {
            float totalLength = _pathManager.GetTotalPathLength();

            for (int i = 0; i < slotToAdd; i++)
            {
                _slotManager.AddSlotRuntime(_spawner, slotPointPrefab, transform, totalLength);
            }

            // Recalculate Segment and update outOfHolderDuration
            int totalSlots = _slotManager.SlotPoints.Count;
            Segment = totalSlots > 0 ? totalLength / totalSlots : 0f;

            if (movementData != null && movementData.movingPointVelocity > 0f)
            {
                movementData.outOfHolderDuration = Segment / movementData.movingPointVelocity;
            }

            if (_pathManager.PathTracks.Count > 0 && totalSlots > 0 && totalLength > 0f)
            {
                _slotManager.UpdateSlotPositions(totalLength, isForward, _pathManager.GetOrderedTracks());
            }
            
            GameplayEventBus.Publish(new MaxSlotChangedEvent(){NewMaxCount = totalSlots});
        }

        public PathTrack GetPath(int pathId) => _pathManager.GetPath(pathId);

        public PathTrack GetNextPath(int pathId) => _pathManager.GetNextPath(pathId);

        public PathTrack GetPrevPath(int pathId) => _pathManager.GetPrevPath(pathId);

        public int GetPathId(PathTrack pathTrack) => _pathManager.GetPathId(pathTrack);

        public float GetTotalPathLength() => _pathManager.GetTotalPathLength();

        public double GetCumulativeDistance(Vector3 pos) => _pathManager.GetCumulativeDistance(pos);

        public List<Transform> GetSlotPointTransforms() => _slotManager.GetSlotPointTransforms();

        public Vector3 GetMovementDirection(Vector3 position, int trackId) =>
            _pathManager.GetMovementDirection(position, trackId, isForward);

        private void OnDestroy()
        {
            _slotManager.Clear(_spawner);
            _pathManager.Clear(_spawner);
        }

        private void OnDrawGizmos()
        {
            _slotManager.DrawGizmos();
        }
    }
}