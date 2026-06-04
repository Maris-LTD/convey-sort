using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VcGame.GameData;
using VCGame.Common.Pooling;
using VcGame.Gameplay.Services;

namespace VcGame.Gameplay.Board
{
    public class BoardController : MonoBehaviour, IBoardService
    {
        [SerializeField] private PathTrack pathTrackPrefab;
        [SerializeField] private GameObject slotPointPrefab;
        [SerializeField] private MoverMovementData movementData;
        [SerializeField] private bool isForward = true;

        private readonly Dictionary<int, PathTrack> _pathTracks = new();
        private ISpawner _spawner;
        private GameStatusService _gameStatusService;

        private float _v;

        private class MovingSlotPoint
        {
            public GameObject gameObject;
            public double distance;
        }

        private readonly List<MovingSlotPoint> _slotPoints = new();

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
        }

        public void SetupPath(List<TrackData> tracksData, int totalSlots)
        {
            // Clear existing slot points
            foreach (var sp in _slotPoints)
            {
                if (sp.gameObject != null)
                {
                    if (_spawner != null)
                    {
                        _spawner.Return(sp.gameObject);
                    }
                    else
                    {
                        Destroy(sp.gameObject);
                    }
                }
            }

            _slotPoints.Clear();

            // Clear existing path tracks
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
                        Destroy(pair.Value.gameObject);
                    }
                }
            }

            _pathTracks.Clear();

            foreach (var track in tracksData)
            {
                if (track == null) continue;

                if (_pathTracks.ContainsKey(track.trackId))
                {
                    Debug.Log($"{track.trackId} already exists");
                    continue;
                }

                var pathObj = GetPathTrack();
                pathObj.Setup(track.nodes, track.isClosed);
                _pathTracks.Add(track.trackId, pathObj);
            }

            var totalLength = _pathTracks.Sum(x => x.Value.Length());
            Segment = totalSlots > 0 ? totalLength / totalSlots : 0f;

            if (movementData != null && movementData.movingPointVelocity > 0f)
            {
                movementData.outOfHolderDuration = Segment / movementData.movingPointVelocity;
            }

            if (_pathTracks.Count > 0 && totalSlots > 0 && totalLength > 0f)
            {
                for (int i = 0; i < totalSlots; i++)
                {
                    double startDist = i * Segment;
                    var go = CreateSlotPointVisual();
                    _slotPoints.Add(new MovingSlotPoint
                    {
                        gameObject = go,
                        distance = startDist
                    });
                }

                UpdateSlotPointPositions();
            }
        }

        private GameObject CreateSlotPointVisual()
        {
            if (slotPointPrefab == null)
            {
                throw new Exception("Slot point prefab is null");
            }

            if (_spawner != null)
            {
                return _spawner.Spawn(slotPointPrefab, transform.position, transform.rotation, transform);
            }

            return Instantiate(slotPointPrefab, transform);
        }

        private void Update()
        {
            if (_gameStatusService.CurrentStatus != GameStatus.InGame) return;
            if (_slotPoints.Count == 0) return;

            var orderedTracks = _pathTracks.Values.ToList();
            if (orderedTracks.Count == 0) return;

            float totalLength = orderedTracks.Sum(x => x.Length());
            if (totalLength <= 0f) return;

            _v = movementData.movingPointVelocity * (isForward ? 1f : -1f);

            foreach (var sp in _slotPoints)
            {
                sp.distance += _v * Time.deltaTime;
            }

            UpdateSlotPointPositions();
        }

        private void UpdateSlotPointPositions()
        {
            var orderedTracks = _pathTracks.Values.ToList();
            if (orderedTracks.Count == 0) return;

            float totalLength = orderedTracks.Sum(x => x.Length());
            if (totalLength <= 0f) return;

            foreach (var sp in _slotPoints)
            {
                if (sp.gameObject == null) continue;

                double wrappedDist = sp.distance % totalLength;
                if (wrappedDist < 0) wrappedDist += totalLength;

                double currentSum = 0;
                bool positionSet = false;

                foreach (var track in orderedTracks)
                {
                    float len = track.Length();
                    if (wrappedDist >= currentSum && wrappedDist <= currentSum + len)
                    {
                        double localDist = wrappedDist - currentSum;
                        double percent = len > 0f ? localDist / len : 0.0;

                        var sample = track.SplineComputer.Evaluate(percent);
                        sp.gameObject.transform.position = sample.position;

                        Vector3 direction = sample.forward * (isForward ? 1f : -1f);
                        direction.z = 0f;
                        direction.Normalize();
                        if (direction.sqrMagnitude > 0.0001f)
                        {
                            sp.gameObject.transform.rotation = Quaternion.LookRotation(sample.up, direction);
                        }
                        else
                        {
                            sp.gameObject.transform.rotation = Quaternion.LookRotation(sample.up, Vector3.up);
                        }

                        positionSet = true;
                        break;
                    }

                    currentSum += len;
                }

                if (!positionSet && orderedTracks.Count > 0)
                {
                    var sample = orderedTracks[^1].SplineComputer.Evaluate(1.0);
                    sp.gameObject.transform.position = sample.position;
                    Vector3 direction = sample.forward * (isForward ? 1f : -1f);
                    direction.z = 0f;
                    direction.Normalize();
                    if (direction.sqrMagnitude > 0.0001f)
                    {
                        sp.gameObject.transform.rotation = Quaternion.LookRotation(sample.up, direction);
                    }
                    else
                    {
                        sp.gameObject.transform.rotation = Quaternion.LookRotation(sample.up, Vector3.up);
                    }
                }
            }
        }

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
                return _pathTracks.First().Value;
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
                    else
                    {
                        return _pathTracks.Last().Value;
                    }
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

        public float GetTotalPathLength()
        {
            return _pathTracks.Sum(x => x.Value.Length());
        }

        public double GetCumulativeDistance(Vector3 pos)
        {
            var orderedTracks = _pathTracks.Values.ToList();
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

        public List<Transform> GetSlotPointTransforms()
        {
            List<Transform> list = new List<Transform>();
            foreach (var sp in _slotPoints)
            {
                if (sp != null && sp.gameObject != null)
                {
                    list.Add(sp.gameObject.transform);
                }
            }

            return list;
        }

        public Vector3 GetMovementDirection(Vector3 position, int trackId)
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

        private PathTrack GetPathTrack()
        {
            if (_spawner != null)
            {
                var go = _spawner.Spawn(pathTrackPrefab.gameObject, transform.position, transform.rotation, transform);
                return go.GetComponent<PathTrack>();
            }

            return Instantiate(pathTrackPrefab, transform);
        }

        private void OnDestroy()
        {
            foreach (var sp in _slotPoints)
            {
                if (sp.gameObject != null)
                {
                    if (_spawner != null) _spawner.Return(sp.gameObject);
                    else Destroy(sp.gameObject);
                }
            }

            _slotPoints.Clear();

            foreach (var pair in _pathTracks)
            {
                if (pair.Value != null)
                {
                    if (_spawner != null) _spawner.Return(pair.Value.gameObject);
                    else Destroy(pair.Value.gameObject);
                }
            }

            _pathTracks.Clear();
        }

        private void OnDrawGizmos()
        {
            if (_slotPoints is { Count: > 0 })
            {
                Gizmos.color = Color.red;

                foreach (var sp in _slotPoints)
                {
                    if (sp.gameObject != null)
                    {
                        Gizmos.DrawSphere(sp.gameObject.transform.position, 0.1f);
                    }
                }
            }
        }
    }
}