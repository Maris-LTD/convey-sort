using System.Collections.Generic;
using BallSort.Common.Pooling;
using BallSort.GameData;
using Electron.Eject;
using UnityEngine;

namespace BallSort.Gameplay.Board
{
    public class BoardPathManager
    {
        [Inject] private readonly ISpawner _spawner;
        
        private readonly Dictionary<int, PathTrack> _pathTracks = new();
        private readonly PathLengthTable _lengths = new();

        public IReadOnlyDictionary<int, PathTrack> PathTracks => _pathTracks;

        // Returns the live internal list instead of a copy: this is queried every frame from
        // BoardController.Update and from GetCumulativeDistance, so it must not allocate.
        // Callers only read it.
        public List<PathTrack> GetOrderedTracks()
        {
            return _lengths.Tracks;
        }

        public void Clear()
        {
            foreach (var pair in _pathTracks)
            {
                if (pair.Value != null)
                {
                    if (_spawner != null)
                    {
                        _spawner.Return(pair.Value.gameObject);
                    }
                    else
                    {
                        Object.Destroy(pair.Value.gameObject);
                    }
                }
            }
            _pathTracks.Clear();
            _lengths.Clear();
        }

        public void SetupTracks(List<TrackData> tracksData, PathTrack pathTrackPrefab, Transform parent)
        {
            Clear();

            foreach (var track in tracksData)
            {
                if (track == null) continue;

                if (_pathTracks.ContainsKey(track.trackId))
                {
                    Debug.Log($"{track.trackId} already exists");
                    continue;
                }

                PathTrack pathObj;
                if (_spawner != null)
                {
                    var go = _spawner.Spawn(pathTrackPrefab.gameObject, parent.position, parent.rotation, parent);
                    pathObj = go.GetComponent<PathTrack>();
                }
                else
                {
                    pathObj = Object.Instantiate(pathTrackPrefab, parent);
                }

                pathObj.Setup(track.nodes, track.isClosed);
                _pathTracks.Add(track.trackId, pathObj);
                _lengths.Add(track.trackId, pathObj);
            }
        }

        public float GetTotalPathLength() => _lengths.TotalLength;

        public bool TryGetTrackAtDistance(double distance, out PathTrack track, out int trackId,
            out double percent) => _lengths.TryGetTrackAtDistance(distance, out track, out trackId, out percent);

        public bool TryGetCumulativeDistanceOnTrack(int trackId, Vector3 position,
            out double cumulativeDistance) =>
            _lengths.TryGetCumulativeDistanceOnTrack(trackId, position, out cumulativeDistance);

        public PathTrack GetPath(int pathId)
        {
            if (!_pathTracks.TryGetValue(pathId, out PathTrack pathTrack))
            {
                throw new KeyNotFoundException($"Path with id {pathId} does not exist");
            }
            return pathTrack;
        }

        public PathTrack GetNextPath(int pathId)
        {
            bool isFound = false;
            foreach (var pathTrack in _pathTracks)
            {
                if (isFound)
                {
                    return pathTrack.Value;
                }
                if (pathTrack.Key == pathId)
                {
                    isFound = true;
                }
            }

            if (isFound)
            {
                return _lengths.First;
            }

            return null;
        }

        public PathTrack GetPrevPath(int pathId)
        {
            PathTrack prev = null;
            foreach (var pathTrack in _pathTracks)
            {
                if (pathTrack.Key == pathId)
                {
                    if (prev != null)
                    {
                        return prev;
                    }

                    return _lengths.Last;
                }
                prev = pathTrack.Value;
            }

            return null;
        }

        public int GetPathId(PathTrack pathTrack)
        {
            foreach (var pair in _pathTracks)
            {
                if (pair.Value == pathTrack)
                {
                    return pair.Key;
                }
            }
            return -1;
        }

        public double GetCumulativeDistance(Vector3 pos)
        {
            var orderedTracks = GetOrderedTracks();
            if (orderedTracks.Count == 0) return 0;

            double closestDist = double.MaxValue;
            double bestCumulativeDistance = 0;
            double currentSum = 0;

            foreach (var track in orderedTracks)
            {
                float len = track.Length();
                if (track.SplineComputer != null)
                {
                    var sample = track.SplineComputer.Project(pos);
                    float distToSpline = Vector3.Distance(pos, sample.position);
                    if (distToSpline < closestDist)
                    {
                        closestDist = distToSpline;
                        bestCumulativeDistance = currentSum + (sample.percent * len);
                    }
                }
                currentSum += len;
            }

            return bestCumulativeDistance;
        }

        public Vector3 GetMovementDirection(Vector3 position, int trackId, bool isForward)
        {
            var path = GetPath(trackId);
            if (path != null && path.SplineComputer != null)
            {
                var sample = path.SplineComputer.Project(position);
                Vector3 direction = sample.forward * (isForward ? 1f : -1f);
                direction.z = 0f;
                direction.Normalize();
                return direction;
            }
            return Vector3.zero;
        }
    }
}
