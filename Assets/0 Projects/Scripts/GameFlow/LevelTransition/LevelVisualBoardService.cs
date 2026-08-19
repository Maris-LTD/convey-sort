using System.Collections.Generic;
using BallSort.GameData;
using BallSort.Gameplay.Board;
using UnityEngine;

namespace BallSort.GameFlow.LevelTransition
{
    // A read-only IBoardService used only to render a static preview of a level (the next-level "visual").
    // Backed by a BoardPathManager for the rail + movement-direction queries HolderView.Bind needs; the
    // gameplay-only members (slot points, runtime slot growth) are intentionally inert.
    public class LevelVisualBoardService : IBoardService
    {
        private readonly BoardPathManager _pathManager = new();
        private float _segment;

        public float V { get; set; }
        public bool IsForward { get; set; } = true;
        public float Segment => _segment;

        public void BuildRail(List<TrackData> tracksData, PathTrack pathTrackPrefab, Transform parent,
            int totalSlots, bool isForward)
        {
            IsForward = isForward;
            _pathManager.SetupTracks(tracksData, pathTrackPrefab, parent);

            var totalLength = _pathManager.GetTotalPathLength();
            _segment = totalSlots > 0 ? totalLength / totalSlots : 0f;
        }

        public void Clear() => _pathManager.Clear();

        public Vector3 GetMovementDirection(Vector3 position, int trackId)
            => _pathManager.GetMovementDirection(position, trackId, IsForward);

        public PathTrack GetPath(int pathId) => _pathManager.GetPath(pathId);
        public PathTrack GetNextPath(int pathId) => _pathManager.GetNextPath(pathId);
        public PathTrack GetPrevPath(int pathId) => _pathManager.GetPrevPath(pathId);
        public int GetPathId(PathTrack pathTrack) => _pathManager.GetPathId(pathTrack);
        public float GetTotalPathLength() => _pathManager.GetTotalPathLength();
        public IReadOnlyList<PathTrack> GetOrderedTracks() => _pathManager.GetOrderedTracks();
        public double GetCumulativeDistance(Vector3 pos) => _pathManager.GetCumulativeDistance(pos);

        public bool TryGetCumulativeDistanceOnTrack(int trackId, Vector3 position, out double cumulativeDistance) =>
            _pathManager.TryGetCumulativeDistanceOnTrack(trackId, position, out cumulativeDistance);

        // No slot points on a preview board.
        public bool TryGetSlotInfo(Transform slotTransform, out double cumulativeDistance, out int trackId)
        {
            cumulativeDistance = 0.0;
            trackId = -1;
            return false;
        }

        public List<Transform> GetSlotPointTransforms() => new();
        public void SetupPath(List<TrackData> tracksData, int totalSlots, float movingSpeed,
            float defaultOutOfDuration = 0f, int extraSlots = 0) { }
        public void AddSlotRuntime(int slotToAdd = 1) { }
    }
}
