using Dreamteck.Splines;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Computes the world-space bounding center of the authored content (holders' renderer bounds + path
    /// spline points). Shared by normalization and validation so they agree on where the map's center is.
    /// </summary>
    public static class MapContentBounds
    {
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
                    if (path == null || path.SplineComputer == null) continue;
                    foreach (SplinePoint point in path.SplineComputer.GetPoints())
                    {
                        EncPoint(point.position);
                    }
                }
            }

            center = has ? bounds.center : Vector3.zero;
            return has;
        }
    }
}
