using System.Collections.Generic;
using BallSort.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Draws grab-anywhere position handles on every glass tunnel's Start/End points, so the designer drags
    /// the ends straight in the Scene view — no selecting the child handle object first and no switching to
    /// the Move tool. Dropping a handle refits that tunnel immediately.
    ///
    /// These are real Handles (not gizmos), so they are always pickable regardless of what is selected.
    /// </summary>
    [InitializeOnLoad]
    public static class GlassConveyorSceneHandles
    {
        private static readonly IGlassConveyorAuthoringService Service = new GlassConveyorAuthoringService();

        private static readonly Color StartColor = new(0.45f, 1f, 0.55f);
        private static readonly Color EndColor = new(1f, 0.6f, 0.35f);

        // Handles are drawn in the XY plane; the board is 2D so dragging must never introduce depth.
        private static readonly Vector3 DragPlaneNormal = Vector3.forward;

        // Last known handle positions, so a move made with the ordinary Move tool or typed into the
        // Inspector also triggers a refit. Both paths land here, so a drag never refits twice in a frame.
        private static readonly Dictionary<GlassConveyorView, (Vector3 start, Vector3 end)> LastPositions = new();

        private static MapAuthoringContext _context;

        static GlassConveyorSceneHandles()
        {
            SceneView.duringSceneGui += OnSceneGui;
            EditorSceneManager.sceneOpened += (_, __) => Reset();
            EditorSceneManager.sceneClosed += _ => Reset();
        }

        private static void Reset()
        {
            _context = null;
            LastPositions.Clear();
        }

        private static void OnSceneGui(SceneView sceneView)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            var context = ResolveContext();
            if (context == null) return;

            IReadOnlyList<GlassConveyorEntry> conveyors = context.GlassConveyors;
            if (conveyors == null || conveyors.Count == 0) return;

            for (int i = 0; i < conveyors.Count; i++)
            {
                var entry = conveyors[i];
                if (entry == null || !entry.IsValid) continue;

                bool moved = DrawHandle(entry.startHandle, StartColor);
                moved |= DrawHandle(entry.endHandle, EndColor);
                moved |= MovedSinceLastFrame(entry);

                if (!moved) continue;

                Service.Refit(context, entry);
                LastPositions[entry.view] = (entry.startHandle.position, entry.endHandle.position);
            }
        }

        private static bool MovedSinceLastFrame(GlassConveyorEntry entry)
        {
            if (!LastPositions.TryGetValue(entry.view, out var last)) return true;

            return (last.start - entry.startHandle.position).sqrMagnitude > 1e-6f
                   || (last.end - entry.endHandle.position).sqrMagnitude > 1e-6f;
        }

        private static bool DrawHandle(Transform handle, Color color)
        {
            Handles.color = color;

            float size = HandleUtility.GetHandleSize(handle.position) * 0.16f;

            EditorGUI.BeginChangeCheck();
            Vector3 next = Handles.FreeMoveHandle(
                handle.position, size, Vector3.zero, Handles.SphereHandleCap);
            if (!EditorGUI.EndChangeCheck()) return false;

            // Keep the drag on the board plane; the snap onto the road happens in Refit.
            next = Vector3.ProjectOnPlane(next - handle.position, DragPlaneNormal) + handle.position;

            Undo.RecordObject(handle, "Move Glass Conveyor End");
            handle.position = next;
            return true;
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
