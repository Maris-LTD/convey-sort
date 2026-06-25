using BallSort.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Keeps selected authoring holders glued to their linked track while the designer drags them with the
    /// normal move tool: every scene-GUI tick the holder is re-projected onto the nearest spline point
    /// (slide-along, no pull-away) and re-aligned to the tangent (flipped 180° per entry). Inert outside the
    /// map scene (no context) and in play mode, so it never touches unrelated HolderView instances.
    /// </summary>
    [InitializeOnLoad]
    public static class HolderPathDragConstraint
    {
        private static MapAuthoringContext _context;

        static HolderPathDragConstraint()
        {
            SceneView.duringSceneGui += OnSceneGui;
            // Drop the cached context when scenes change so it never constrains against a stale/other-scene map.
            EditorSceneManager.sceneOpened += (_, __) => _context = null;
            EditorSceneManager.sceneClosed += _ => _context = null;
        }

        private static void OnSceneGui(SceneView view)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            var transforms = Selection.transforms;
            if (transforms.Length == 0) return;

            var context = ResolveContext();
            if (context == null) return;

            foreach (var t in transforms)
            {
                var holder = t.GetComponentInParent<HolderView>();
                if (holder == null) continue;

                var entry = context.GetHolderEntry(holder);
                if (entry == null || entry.linkedTrack < 0 || entry.linkedTrack >= context.PathCount) continue;

                var track = context.Paths[entry.linkedTrack];
                if (track == null || track.SplineComputer == null) continue;

                var snap = HolderPathSnapper.Snap(
                    track.SplineComputer, holder.transform.position, entry.flipped);
                if (snap.Valid) ApplyIfChanged(holder.transform, snap);
            }
        }

        private static void ApplyIfChanged(Transform t, HolderPathSnapper.PathSnap snap)
        {
            bool moved = (t.position - snap.Position).sqrMagnitude > 1e-6f;
            bool rotated = Mathf.Abs(Mathf.DeltaAngle(t.eulerAngles.z, snap.RotationZ)) > 1e-3f;
            if (!moved && !rotated) return;

            Undo.RecordObject(t, "Snap Holder To Path");
            if (moved) t.position = snap.Position;
            if (rotated)
            {
                var euler = t.eulerAngles;
                euler.z = snap.RotationZ;
                t.eulerAngles = euler;
            }
        }

        private static MapAuthoringContext ResolveContext()
        {
            if (_context != null) return _context;
#if UNITY_2023_1_OR_NEWER
            _context = Object.FindFirstObjectByType<MapAuthoringContext>();
#else
            _context = Object.FindObjectOfType<MapAuthoringContext>();
#endif
            return _context;
        }
    }
}
