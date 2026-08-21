using BallSort.Gameplay.Board;
using Dreamteck.Splines;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Computes the world-space bounding center of the authored content: holders' renderer bounds, the
    /// road ribbon (spline swept by its PathGenerator width) and the gates an open path grows past its
    /// two ends. Shared by normalization and validation so they agree on where the map's center is.
    /// </summary>
    public static class MapContentBounds
    {
        public const float GateLength = 0.75f;

        public readonly struct GateEnd
        {
            public readonly Vector3 Tip;
            public readonly Vector3 Forward;
            public readonly float Size;

            public GateEnd(Vector3 tip, Vector3 forward, float size)
            {
                Tip = tip;
                Forward = forward;
                Size = size;
            }
        }

        public static bool TryGetCenter(MapAuthoringContext context, out Vector3 center)
        {
            bool has = false;
            Bounds bounds = default;

            void EncPoint(Vector3 p)
            {
                if (!has) { bounds = new Bounds(p, Vector3.zero); has = true; }
                else bounds.Encapsulate(p);
            }

            void EncBounds(Bounds b)
            {
                if (!has) { bounds = b; has = true; }
                else bounds.Encapsulate(b);
            }

            void EncRibbon(Vector3 p, Vector3 forward, float halfWidth)
            {
                EncPoint(p);
                if (halfWidth <= 0f) return;

                Vector3 lateral = Vector3.Cross(forward, Vector3.forward);
                if (lateral.sqrMagnitude < 1e-6f) return;

                lateral = lateral.normalized * halfWidth;
                EncPoint(p + lateral);
                EncPoint(p - lateral);
            }

            if (context != null)
            {
                foreach (var entry in context.Holders)
                {
                    var view = entry?.view;
                    if (view == null) continue;

                    var box = view.GetComponent<BoxCollider2D>();
                    if (box != null)
                    {
                        foreach (Vector3 corner in BoxCorners(box))
                        {
                            EncPoint(corner);
                        }
                        continue;
                    }

                    bool encapsulated = false;
                    foreach (var r in view.GetComponentsInChildren<Renderer>())
                    {
                        if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                        EncBounds(r.bounds);
                        encapsulated = true;
                    }
                    if (!encapsulated) EncPoint(view.transform.position);
                }

                foreach (var path in context.Paths)
                {
                    var spline = path == null ? null : path.SplineComputer;
                    if (spline == null) continue;

                    float roadWidth = RoadWidth(path);

                    foreach (SplinePoint point in spline.GetPoints())
                    {
                        EncPoint(point.position);
                    }

                    int sampleCount = spline.sampleCount;
                    if (sampleCount >= 2)
                    {
                        for (int i = 0; i < sampleCount; i++)
                        {
                            SplineSample sample = spline[i];
                            EncRibbon(sample.position, sample.forward, roadWidth * sample.size * 0.5f);
                        }
                    }
                    else
                    {
                        int steps = Mathf.Max(8, spline.pointCount * 8);
                        for (int i = 0; i <= steps; i++)
                        {
                            SplineSample sample = spline.Evaluate((double)i / steps, SplineComputer.EvaluateMode.Calculate);
                            EncRibbon(sample.position, sample.forward, roadWidth * sample.size * 0.5f);
                        }
                    }

                    if (!TryGetGateEnds(spline, out GateEnd start, out GateEnd end)) continue;
                    EncRibbon(start.Tip, start.Forward, roadWidth * start.Size * 0.5f);
                    EncRibbon(end.Tip, end.Forward, roadWidth * end.Size * 0.5f);
                }
            }

            center = has ? bounds.center : Vector3.zero;
            return has;
        }

        public static Vector3[] BoxCorners(BoxCollider2D box)
        {
            Vector2 half = box.size * 0.5f;
            Vector2 offset = box.offset;
            Transform t = box.transform;

            return new[]
            {
                t.TransformPoint(new Vector3(offset.x - half.x, offset.y - half.y, 0f)),
                t.TransformPoint(new Vector3(offset.x + half.x, offset.y - half.y, 0f)),
                t.TransformPoint(new Vector3(offset.x + half.x, offset.y + half.y, 0f)),
                t.TransformPoint(new Vector3(offset.x - half.x, offset.y + half.y, 0f)),
            };
        }

        public static float RoadWidth(PathTrack path)
            => path != null && path.PathGenerator != null ? path.PathGenerator.size : 0f;

        public static bool TryGetGateEnds(SplineComputer spline, out GateEnd start, out GateEnd end)
        {
            start = default;
            end = default;
            if (spline == null || spline.isClosed || spline.pointCount < 2) return false;

            SplineSample startSample = spline.Evaluate(0.0, SplineComputer.EvaluateMode.Calculate);
            SplineSample endSample = spline.Evaluate(1.0, SplineComputer.EvaluateMode.Calculate);

            Vector3 startDir = Direction(
                spline.GetPoint(1).position - spline.GetPoint(0).position, startSample.forward);
            Vector3 endDir = Direction(
                spline.GetPoint(spline.pointCount - 1).position - spline.GetPoint(spline.pointCount - 2).position,
                endSample.forward);

            start = new GateEnd(startSample.position - startDir * GateLength, startDir, startSample.size);
            end = new GateEnd(endSample.position + endDir * GateLength, endDir, endSample.size);
            return true;
        }

        private static Vector3 Direction(Vector3 preferred, Vector3 fallback)
        {
            if (preferred.sqrMagnitude > 1e-6f) return preferred.normalized;
            return fallback.sqrMagnitude > 1e-6f ? fallback.normalized : Vector3.right;
        }
    }
}
