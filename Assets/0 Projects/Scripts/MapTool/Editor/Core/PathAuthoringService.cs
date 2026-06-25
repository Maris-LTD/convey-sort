using BallSort.Gameplay.Board;
using Dreamteck.Splines;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Concrete <see cref="IPathAuthoringService"/>: owns the "how" of path creation/deletion/reorder
    /// — prefab instantiation, default spline seeding, Undo registration, selection and dirtying.
    /// Keeps all UnityEditor-specific concerns out of <see cref="MapAuthoringContext"/>.
    /// </summary>
    public class PathAuthoringService : IPathAuthoringService
    {
        private const string UndoCreate = "Create Path";
        private const string UndoDelete = "Delete Path";
        private const string UndoMove = "Move Path";

        public PathTrack CreatePath(MapAuthoringContext context)
        {
            if (context == null || context.PathTrackPrefab == null)
            {
                Debug.LogError("[PathAuthoringService] Context or PathTrack prefab is missing.");
                return null;
            }

            var go = (GameObject)PrefabUtility.InstantiatePrefab(
                context.PathTrackPrefab.gameObject, context.Root);
            Undo.RegisterCreatedObjectUndo(go, UndoCreate);

            var path = go.GetComponent<PathTrack>();
            SeedDefaultSpline(path);

            Undo.RecordObject(context, UndoCreate);
            context.RegisterPath(path);
            EditorUtility.SetDirty(context);

            RenameByOrder(context);
            Selection.activeGameObject = go;
            return path;
        }

        public void DeletePath(MapAuthoringContext context, PathTrack path)
        {
            if (context == null || path == null) return;

            Undo.RecordObject(context, UndoDelete);
            context.UnregisterPath(path);
            EditorUtility.SetDirty(context);

            Undo.DestroyObjectImmediate(path.gameObject);
            RenameByOrder(context);
        }

        public void MovePath(MapAuthoringContext context, PathTrack path, int delta)
        {
            if (context == null || path == null || delta == 0) return;

            int current = context.IndexOf(path);
            if (current < 0) return;

            Undo.RecordObject(context, UndoMove);
            int moved = context.MovePath(path, current + delta);
            if (moved >= 0)
            {
                EditorUtility.SetDirty(context);
                RenameByOrder(context);
            }
        }

        /// <summary>Seeds a brand-new track with a minimal 2-point open spline so it is immediately editable.</summary>
        private static void SeedDefaultSpline(PathTrack path)
        {
            if (path == null || path.SplineComputer == null) return;

            var spline = path.SplineComputer;
            spline.SetPoints(new[]
            {
                new SplinePoint(new Vector3(-2f, 0f, 0f)),
                new SplinePoint(new Vector3(2f, 0f, 0f)),
            });
            spline.type = Spline.Type.Bezier;
            spline.Break();
            spline.RebuildImmediate();
        }

        /// <summary>Keeps GameObject names aligned with their trackId so the hierarchy reflects flow order.</summary>
        private static void RenameByOrder(MapAuthoringContext context)
        {
            var paths = context.Paths;
            for (int i = 0; i < paths.Count; i++)
            {
                if (paths[i] == null) continue;

                string desired = $"Path_{i}";
                if (paths[i].gameObject.name != desired)
                {
                    Undo.RecordObject(paths[i].gameObject, "Rename Path");
                    paths[i].gameObject.name = desired;
                }
            }
        }
    }
}
