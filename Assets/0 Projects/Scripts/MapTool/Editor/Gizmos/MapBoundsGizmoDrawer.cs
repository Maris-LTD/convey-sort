using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Always-on visualization of the play-area bounds (width × height, centered on the map root) so the
    /// designer can see what the camera will fit. Interactive resize handles live in the custom editor.
    /// </summary>
    public static class MapBoundsGizmoDrawer
    {
        private static readonly Color BoundsColor = new(0.3f, 0.8f, 1f, 0.9f);

        [DrawGizmo(GizmoType.NonSelected | GizmoType.Selected | GizmoType.Pickable)]
        private static void DrawBounds(MapAuthoringContext context, GizmoType gizmoType)
        {
            if (context.Width <= 0f || context.Height <= 0f) return;

            Vector3 c = context.Root.position;
            float hw = context.Width * 0.5f;
            float hh = context.Height * 0.5f;

            Vector3 bl = c + new Vector3(-hw, -hh, 0f);
            Vector3 tl = c + new Vector3(-hw, hh, 0f);
            Vector3 tr = c + new Vector3(hw, hh, 0f);
            Vector3 br = c + new Vector3(hw, -hh, 0f);

            Gizmos.color = BoundsColor;
            Gizmos.DrawLine(bl, tl);
            Gizmos.DrawLine(tl, tr);
            Gizmos.DrawLine(tr, br);
            Gizmos.DrawLine(br, bl);
        }
    }
}
