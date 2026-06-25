using BallSort.Gameplay.Board;
using Dreamteck.Splines;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Scene visualization for the authoring paths: trackId labels, per-track flow arrows (respecting
    /// moveDir) and dashed order links track0 -> track1 -> ... so the designer can see how sheep flow.
    /// Kept separate from data/services so visualization can evolve without touching either.
    /// </summary>
    public static class MapPathGizmoDrawer
    {
        private static readonly Color LabelColor = new(1f, 0.92f, 0.4f);
        private static readonly Color ArrowColor = new(0.4f, 0.85f, 1f);
        private static readonly Color OrderLinkColor = new(1f, 0.6f, 0.2f);

        [DrawGizmo(GizmoType.NonSelected | GizmoType.Selected | GizmoType.Pickable)]
        private static void DrawPathGizmos(MapAuthoringContext context, GizmoType gizmoType)
        {
            var paths = context.Paths;
            if (paths == null || paths.Count == 0) return;

            float dir = context.MoveDir >= 0 ? 1f : -1f;

            for (int i = 0; i < paths.Count; i++)
            {
                var path = paths[i];
                if (path == null || path.SplineComputer == null) continue;

                var spline = path.SplineComputer;
                SplineSample mid = spline.Evaluate(0.5);

                DrawTrackLabel(i, mid.position);
                DrawFlowArrow(mid, dir);
                DrawOrderLink(paths, i);
            }
        }

        private static void DrawTrackLabel(int trackId, Vector3 position)
        {
            var style = new GUIStyle(EditorStyles.boldLabel)
            {
                normal = { textColor = LabelColor },
                fontSize = 13,
            };
            Handles.Label(position + Vector3.up * 0.4f, $"#{trackId}", style);
        }

        private static void DrawFlowArrow(SplineSample sample, float dir)
        {
            Vector3 pos = sample.position;
            Vector3 forward = sample.forward.normalized * dir;
            if (forward == Vector3.zero) return;

            Handles.color = ArrowColor;
            Vector3 tip = pos + forward * 0.6f;
            Handles.DrawLine(pos, tip);

            // simple 2D arrowhead in the XY plane
            Vector3 right = new Vector3(-forward.y, forward.x, 0f).normalized * 0.18f;
            Handles.DrawLine(tip, tip - forward * 0.25f + right);
            Handles.DrawLine(tip, tip - forward * 0.25f - right);
        }

        private static void DrawOrderLink(System.Collections.Generic.IReadOnlyList<PathTrack> paths, int index)
        {
            int next = index + 1;
            if (next >= paths.Count) return;
            if (paths[index]?.SplineComputer == null || paths[next]?.SplineComputer == null) return;

            Vector3 from = paths[index].SplineComputer.EvaluatePosition(1.0);
            Vector3 to = paths[next].SplineComputer.EvaluatePosition(0.0);

            Handles.color = OrderLinkColor;
            Handles.DrawDottedLine(from, to, 4f);
        }
    }
}
