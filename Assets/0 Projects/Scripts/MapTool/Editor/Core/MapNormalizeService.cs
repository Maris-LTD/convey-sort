using Dreamteck.Splines;
using UnityEditor;
using UnityEngine;
using VcGame.Gameplay.Board;

namespace VcGame.MapTool.Editor
{
    /// <summary>
    /// Concrete <see cref="IMapNormalizeService"/>. Centers the authored content on the world origin so the
    /// (Root-centered) play-area bounds line up with the map. Operates on X/Y only — Z is preserved since
    /// the game is laid out on the Z plane.
    /// </summary>
    public class MapNormalizeService : IMapNormalizeService
    {
        private const string UndoLabel = "Normalize Map";

        public bool CenterAtOrigin(MapAuthoringContext context)
        {
            if (context == null) return false;

            // Phase 1: bring the root to the X/Y origin (bounds are drawn centered on it). Keep Z.
            var root = context.Root;
            Undo.RecordObject(root, UndoLabel);
            var rootPos = root.position;
            root.position = new Vector3(0f, 0f, rootPos.z);

            // Phase 2: measure the content center after the root moved.
            if (!TryGetContentCenter(context, out Vector3 center))
            {
                Debug.LogWarning("[MapNormalizeService] No paths or holders to normalize.");
                return false;
            }

            var offset = new Vector3(center.x, center.y, 0f);
            if (offset.sqrMagnitude < 1e-6f) return true;

            // Phase 3: shift every content object so the center lands on the origin.
            foreach (var path in context.Paths)
            {
                if (path == null) continue;
                Undo.RecordObject(path.transform, UndoLabel);
                path.transform.position -= offset;
            }
            foreach (var entry in context.Holders)
            {
                if (entry?.view == null) continue;
                Undo.RecordObject(entry.view.transform, UndoLabel);
                entry.view.transform.position -= offset;
            }

            EditorUtility.SetDirty(context);
            return true;
        }

        private static bool TryGetContentCenter(MapAuthoringContext context, out Vector3 center)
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

            foreach (var entry in context.Holders)
            {
                var view = entry?.view;
                if (view == null) continue;

                // Use the holder's real renderer bounds so the center accounts for its pivot being at the
                // top-center (the body extends downward) and any rotation — not just the pivot point.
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

            center = has ? bounds.center : Vector3.zero;
            return has;
        }
    }
}
