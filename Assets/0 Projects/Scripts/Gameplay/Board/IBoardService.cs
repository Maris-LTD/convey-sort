using System.Collections.Generic;
using BallSort.GameData;
using UnityEngine;

namespace BallSort.Gameplay.Board
{
    public interface IBoardService
    {
        float V { get; set; }
        bool IsForward { get; set; }
        float Segment { get; }
        void SetupPath(List<TrackData> tracksData, int totalSlots, float movingSpeed,
            float defaultOutOfDuration = 0f, int extraSlots = 0);
        PathTrack GetPath(int pathId);
        PathTrack GetNextPath(int pathId);
        PathTrack GetPrevPath(int pathId);
        int GetPathId(PathTrack pathTrack);
        float GetTotalPathLength();

        /// <summary>Tracks in flow order. Used to measure arc distance along the whole loop.</summary>
        IReadOnlyList<PathTrack> GetOrderedTracks();
        double GetCumulativeDistance(Vector3 pos);
        bool TryGetCumulativeDistanceOnTrack(int trackId, Vector3 position, out double cumulativeDistance);
        bool TryGetSlotInfo(Transform slotTransform, out double cumulativeDistance, out int trackId);
        List<Transform> GetSlotPointTransforms();
        Vector3 GetMovementDirection(Vector3 position, int trackId);
        void AddSlotRuntime(int slotToAdd = 1);
    }
}
