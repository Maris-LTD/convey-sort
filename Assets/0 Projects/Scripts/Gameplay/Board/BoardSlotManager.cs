using System;
using System.Collections.Generic;
using BallSort.Common.Pooling;
using Electron.Eject;
using UnityEngine;

namespace BallSort.Gameplay.Board
{
    public class BoardSlotManager
    {
        [Inject] private readonly ISpawner _spawner;
        private readonly List<MovingSlotPoint> _slotPoints = new();
        private readonly Dictionary<Transform, MovingSlotPoint> _slotByTransform = new();

        public IReadOnlyList<MovingSlotPoint> SlotPoints => _slotPoints;

        public void Clear()
        {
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
                        UnityEngine.Object.Destroy(sp.gameObject);
                    }
                }
            }
            _slotPoints.Clear();
            _slotByTransform.Clear();
        }

        public void SetupSlots(int totalSlots, float segment, GameObject slotPointPrefab, Transform parent)
        {
            Clear();

            if (totalSlots <= 0) return;

            for (int i = 0; i < totalSlots; i++)
            {
                double startDist = i * segment;
                var go = CreateSlotPointVisual(slotPointPrefab, parent);
                Register(new MovingSlotPoint
                {
                    gameObject = go,
                    transform = go.transform,
                    distance = startDist,
                    targetDistance = startDist
                });
            }
        }

        private void Register(MovingSlotPoint slot)
        {
            _slotPoints.Add(slot);
            if (slot.transform != null)
            {
                _slotByTransform[slot.transform] = slot;
            }
        }

        // Movers target slot point transforms, so their arc position and track are already known
        // here. Lets MovingSpline skip re-deriving both by projecting onto every track each frame.
        public bool TryGetSlotInfo(Transform slotTransform, out double cumulativeDistance, out int trackId)
        {
            cumulativeDistance = 0.0;
            trackId = -1;

            if (slotTransform == null) return false;
            if (!_slotByTransform.TryGetValue(slotTransform, out var slot)) return false;
            if (slot.trackId < 0) return false;

            cumulativeDistance = slot.distance;
            trackId = slot.trackId;
            return true;
        }

        private GameObject CreateSlotPointVisual(GameObject slotPointPrefab, Transform parent)
        {
            if (slotPointPrefab == null)
            {
                throw new Exception("Slot point prefab is null");
            }

            if (_spawner != null)
            {
                return _spawner.Spawn(slotPointPrefab, parent.position, parent.rotation, parent);
            }

            return UnityEngine.Object.Instantiate(slotPointPrefab, parent);
        }

        public void MoveSlots(float velocity, float deltaTime, float totalLength, float lerpSpeed = 5f)
        {
            if (_slotPoints.Count == 0 || totalLength <= 0f) return;

            foreach (var sp in _slotPoints)
            {
                // Increment both by velocity * deltaTime
                sp.distance += velocity * deltaTime;
                sp.targetDistance += velocity * deltaTime;

                // Wrap distance and targetDistance to [0, totalLength]
                sp.distance %= totalLength;
                if (sp.distance < 0) sp.distance += totalLength;

                sp.targetDistance %= totalLength;
                if (sp.targetDistance < 0) sp.targetDistance += totalLength;

                // Lerp current distance to target distance using wrapped interpolation
                double diff = sp.targetDistance - sp.distance;
                double halfLen = totalLength / 2.0;
                diff = (diff + halfLen) % totalLength;
                if (diff < 0) diff += totalLength;
                diff -= halfLen;

                // Lerp factor: frame-rate independent
                sp.distance += diff * (1.0 - Math.Exp(-lerpSpeed * deltaTime));
                
                // Wrap distance again just to be safe
                sp.distance %= totalLength;
                if (sp.distance < 0) sp.distance += totalLength;
            }
        }

        public void AddSlotRuntime(GameObject slotPointPrefab, Transform parent, float totalLength)
        {
            if (totalLength <= 0f) return;

            double baseDistance = _slotPoints.Count > 0 ? _slotPoints[0].targetDistance : 0.0;
            int newTotalSlots = _slotPoints.Count + 1;
            double newSegment = totalLength / newTotalSlots;

            // Spawn new slot point in the widest gap (at the end of the chain before wrapping)
            double oldSegment = _slotPoints.Count > 0 ? totalLength / _slotPoints.Count : totalLength;
            double initialDist = baseDistance + (_slotPoints.Count - 0.5) * oldSegment;

            var go = CreateSlotPointVisual(slotPointPrefab, parent);
            var newSlot = new MovingSlotPoint
            {
                gameObject = go,
                transform = go.transform,
                distance = initialDist,
                targetDistance = baseDistance + (_slotPoints.Count) * newSegment
            };
            Register(newSlot);

            // Update targetDistance for all slots
            for (int i = 0; i < _slotPoints.Count; i++)
            {
                _slotPoints[i].targetDistance = baseDistance + i * newSegment;

                // Wrap targetDistance and distance
                _slotPoints[i].targetDistance %= totalLength;
                if (_slotPoints[i].targetDistance < 0) _slotPoints[i].targetDistance += totalLength;

                _slotPoints[i].distance %= totalLength;
                if (_slotPoints[i].distance < 0) _slotPoints[i].distance += totalLength;
            }
        }

        public void UpdateSlotPositions(BoardPathManager pathManager, bool isForward)
        {
            if (_slotPoints.Count == 0 || pathManager == null) return;

            float directionSign = isForward ? 1f : -1f;

            foreach (var sp in _slotPoints)
            {
                if (sp.transform == null) continue;

                if (!pathManager.TryGetTrackAtDistance(sp.distance, out var track, out int trackId,
                        out double percent))
                {
                    continue;
                }

                sp.trackId = trackId;

                var sample = track.SplineComputer.Evaluate(percent);
                sp.transform.position = sample.position;

                Vector3 direction = sample.forward * directionSign;
                direction.z = 0f;
                direction.Normalize();
                sp.transform.rotation = Quaternion.LookRotation(
                    sample.up, direction.sqrMagnitude > 0.0001f ? direction : Vector3.up);
            }
        }

        public List<Transform> GetSlotPointTransforms()
        {
            List<Transform> list = new List<Transform>();
            foreach (var sp in _slotPoints)
            {
                if (sp != null && sp.transform != null)
                {
                    list.Add(sp.transform);
                }
            }
            return list;
        }

        public void DrawGizmos()
        {
            if (_slotPoints.Count > 0)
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
