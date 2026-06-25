using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Labels the map's light marker with its number so designers can read the conveyor slot count at a
    /// glance. The light itself is a real prefab instance, so only the annotation lives here.
    /// </summary>
    public static class MapLightGizmoDrawer
    {
        private static readonly Color LightColor = new(1f, 0.95f, 0.5f);

        [DrawGizmo(GizmoType.NonSelected | GizmoType.Selected | GizmoType.Pickable)]
        private static void DrawLight(MapAuthoringContext context, GizmoType gizmoType)
        {
            if (context.LightView == null) return;

            Vector3 pos = context.LightView.transform.position;

            Handles.color = LightColor;
            Handles.DrawWireDisc(pos, Vector3.forward, 0.25f);

            var style = new GUIStyle(EditorStyles.boldLabel)
            {
                normal = { textColor = LightColor },
                fontSize = 12,
            };
            Handles.Label(pos + Vector3.up * 0.4f, $"Light #{context.LightNumber}", style);
        }
    }
}
