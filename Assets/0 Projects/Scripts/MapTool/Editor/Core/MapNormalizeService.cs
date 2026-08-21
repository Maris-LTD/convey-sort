using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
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
            if (!MapContentBounds.TryGetCenter(context, out Vector3 center))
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
            foreach (var entry in context.GlassConveyors)
            {
                if (entry?.view == null) continue;
                Undo.RecordObject(entry.view.transform, UndoLabel);
                entry.view.transform.position -= offset;
            }

            EditorUtility.SetDirty(context);
            return true;
        }
    }
}
