using System;
using System.Collections.Generic;
using BallSort.Common.Pooling;
using UnityEngine;

namespace BallSort.Gameplay.Board
{
    public class BoardSlotManager
    {
        private readonly List<MovingSlotPoint> _slotPoints = new();

        public IReadOnlyList<MovingSlotPoint> SlotPoints => _slotPoints;

        public void Clear(ISpawner spawner)
        {
            foreach (var sp in _slotPoints)
            {
                if (sp.gameObject != null)
                {
                    if (spawner != null)
                    {
                        spawner.Return(sp.gameObject);
                    }
                    else
                    {
                        UnityEngine.Object.Destroy(sp.gameObject);
                    }
                }
            }
            _slotPoints.Clear();
        }

        public void SetupSlots(int totalSlots, float segment, ISpawner spawner, GameObject slotPointPrefab, Transform parent)
        {
            Clear(spawner);

            if (totalSlots <= 0) return;

            for (int i = 0; i < totalSlots; i++)
            {
                double startDist = i * segment;
                var go = CreateSlotPointVisual(spawner, slotPointPrefab, parent);
                _slotPoints.Add(new MovingSlotPoint
                {
                    gameObject = go,
                    distance = startDist,
                    targetDistance = startDist
                });
            }
        }

        private GameObject CreateSlotPointVisual(ISpawner spawner, GameObject slotPointPrefab, Transform parent)
        {
            if (slotPointPrefab == null)
            {
                throw new Exception("Slot point prefab is null");
            }

            if (spawner != null)
            {
                return spawner.Spawn(slotPointPrefab, parent.position, parent.rotation, parent);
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

        public void AddSlotRuntime(ISpawner spawner, GameObject slotPointPrefab, Transform parent, float totalLength)
        {
            if (totalLength <= 0f) return;

            double baseDistance = _slotPoints.Count > 0 ? _slotPoints[0].targetDistance : 0.0;
            int newTotalSlots = _slotPoints.Count + 1;
            double newSegment = totalLength / newTotalSlots;

            // Spawn new slot point in the widest gap (at the end of the chain before wrapping)
            double oldSegment = _slotPoints.Count > 0 ? totalLength / _slotPoints.Count : totalLength;
            double initialDist = baseDistance + (_slotPoints.Count - 0.5) * oldSegment;

            var go = CreateSlotPointVisual(spawner, slotPointPrefab, parent);
            var newSlot = new MovingSlotPoint
            {
                gameObject = go,
                distance = initialDist,
                targetDistance = baseDistance + (_slotPoints.Count) * newSegment
            };
            _slotPoints.Add(newSlot);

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

        public void UpdateSlotPositions(float totalLength, bool isForward, List<PathTrack> orderedTracks)
        {
            if (orderedTracks.Count == 0 || totalLength <= 0f) return;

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
                        sp.gameObject.transform.rotation = Quaternion.LookRotation(sample.up, direction.sqrMagnitude > 0.0001f ? direction : Vector3.up);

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
                    sp.gameObject.transform.rotation = Quaternion.LookRotation(sample.up, direction.sqrMagnitude > 0.0001f ? direction : Vector3.up);
                }
            }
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
