using Dreamteck.Splines;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Computes the world-space bounding center of the authored content (holders' renderer bounds + path
    /// spline points, plus the entry/exit gates an open path grows past its end points).
    /// Shared by normalization and validation so they agree on where the map's center is.
    /// </summary>
    public static class MapContentBounds
    {
        public const float GateLength = 0.75f;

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

            if (context != null)
            {
                foreach (var entry in context.Holders)
                {
                    var view = entry?.view;
                    if (view == null) continue;

                    bool encapsulated = false;
                    var renderers = view.HolderRenderers;
                    if (renderers != null)
                    {
                        foreach (var r in renderers)
                        {
                            if (r == null) continue;
                            EncBounds(r.bounds);
                            encapsulated = true;
                        }
                    }
                    if (!encapsulated) EncPoint(view.transform.position);
                }

                foreach (var path in context.Paths)
                {
                    var spline = path == null ? null : path.SplineComputer;
                    if (spline == null) continue;

                    foreach (SplinePoint point in spline.GetPoints())
                    {
                        EncPoint(point.position);
                    }

                    if (!TryGetGateTips(spline, out Vector3 startTip, out Vector3 endTip)) continue;
                    EncPoint(startTip);
                    EncPoint(endTip);
                }
            }

            center = has ? bounds.center : Vector3.zero;
            return has;
        }

        /// <summary>
        /// Tips of the two gates a broken (non-closed) path spawns at its ends. They stick out along the
        /// spline direction by <see cref="GateLength"/>, so they widen the map beyond the spline points.
        /// False for a closed path — it has no gates.
        /// </summary>
        public static bool TryGetGateTips(SplineComputer spline, out Vector3 startTip, out Vector3 endTip)
        {
            startTip = endTip = Vector3.zero;
            if (spline == null || spline.isClosed || spline.pointCount < 2) return false;

            SplineSample start = spline.Evaluate(0.0, SplineComputer.EvaluateMode.Calculate);
            SplineSample end = spline.Evaluate(1.0, SplineComputer.EvaluateMode.Calculate);

            Vector3 startDir = start.forward.sqrMagnitude > 1e-6f
                ? start.forward.normalized
                : (spline.GetPoint(1).position - spline.GetPoint(0).position).normalized;
            Vector3 endDir = end.forward.sqrMagnitude > 1e-6f
                ? end.forward.normalized
                : (spline.GetPoint(spline.pointCount - 1).position - spline.GetPoint(spline.pointCount - 2).position).normalized;

            startTip = start.position - startDir * GateLength;
            endTip = end.position + endDir * GateLength;
            return true;
        }
    }
}
