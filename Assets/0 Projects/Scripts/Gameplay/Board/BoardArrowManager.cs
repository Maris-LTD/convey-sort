using System;
using System.Collections.Generic;
using BallSort.Common.Pooling;
using Electron.Eject;
using UnityEngine;

namespace BallSort.Gameplay.Board
{
    public class BoardArrowManager
    {
        [Inject] private readonly ISpawner _spawner;
        private readonly List<MovingArrowPoint> _arrows = new();

        public void Clear()
        {
            foreach (var arrow in _arrows)
            {
                if (arrow.gameObject != null)
                {
                    if (_spawner != null)
                    {
                        _spawner.Return(arrow.gameObject);
                    }
                    else
                    {
                        UnityEngine.Object.Destroy(arrow.gameObject);
                    }
                }
            }
            _arrows.Clear();
        }

        public void SetupArrows(int totalArrows, GameObject arrowPrefab, Transform parent, float totalLength)
        {
            Clear();

            if (totalArrows <= 0 || totalLength <= 0f || arrowPrefab == null) return;

            float segment = totalLength / totalArrows;
            for (int i = 0; i < totalArrows; i++)
            {
                double startDist = i * segment;
                var go = SpawnArrowVisual(arrowPrefab, parent);
                _arrows.Add(new MovingArrowPoint
                {
                    gameObject = go,
                    transform = go.transform,
                    distance = startDist
                });
            }
        }

        private GameObject SpawnArrowVisual(GameObject prefab, Transform parent)
        {
            if (_spawner != null)
            {
                return _spawner.Spawn(prefab, parent.position, parent.rotation, parent);
            }
            return UnityEngine.Object.Instantiate(prefab, parent);
        }

        public void MoveArrows(float speed, float deltaTime, float totalLength)
        {
            if (_arrows.Count == 0 || totalLength <= 0f) return;

            foreach (var arrow in _arrows)
            {
                arrow.distance += speed * deltaTime;
                
                // Wrap distance to [0, totalLength]
                arrow.distance %= totalLength;
                if (arrow.distance < 0) arrow.distance += totalLength;
            }
        }

        public void UpdateArrowPositions(BoardPathManager pathManager, bool isForward)
        {
            if (_arrows.Count == 0 || pathManager == null) return;

            float directionSign = isForward ? 1f : -1f;

            foreach (var arrow in _arrows)
            {
                if (arrow.transform == null) continue;

                if (!pathManager.TryGetTrackAtDistance(arrow.distance, out var track, out _, out double percent))
                {
                    continue;
                }

                var sample = track.SplineComputer.Evaluate(percent);
                arrow.transform.position = sample.position;

                Vector3 direction = sample.forward * directionSign;
                direction.z = 0f;
                direction.Normalize();
                arrow.transform.rotation = Quaternion.LookRotation(
                    sample.up, direction.sqrMagnitude > 0.0001f ? direction : Vector3.up);
            }
        }
    }
}
