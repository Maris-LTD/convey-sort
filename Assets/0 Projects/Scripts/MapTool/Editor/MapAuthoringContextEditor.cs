using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Custom editor for <see cref="MapAuthoringContext"/>: keeps the Odin inspector and adds Scene-view
    /// handles to resize the play-area bounds. Bounds stay centered on the map root, so dragging an edge
    /// resizes symmetrically.
    /// </summary>
    [CustomEditor(typeof(MapAuthoringContext))]
    public class MapAuthoringContextEditor : OdinEditor
    {
        private void OnSceneGUI()
        {
            var context = target as MapAuthoringContext;
            if (context == null) return;

            Vector3 center = context.Root.position;

            DrawEdgeHandle(context, center, Vector3.right, isWidth: true);
            DrawEdgeHandle(context, center, Vector3.left, isWidth: true);
            DrawEdgeHandle(context, center, Vector3.up, isWidth: false);
            DrawEdgeHandle(context, center, Vector3.down, isWidth: false);
        }

        private static void DrawEdgeHandle(MapAuthoringContext context, Vector3 center, Vector3 dir, bool isWidth)
        {
            float half = (isWidth ? context.Width : context.Height) * 0.5f;
            Vector3 pos = center + dir * half;

            EditorGUI.BeginChangeCheck();
            float size = HandleUtility.GetHandleSize(pos) * 0.1f;
            Handles.color = Color.cyan;
            Vector3 moved = Handles.Slider(pos, dir, size, Handles.DotHandleCap, 0f);
            if (!EditorGUI.EndChangeCheck()) return;

            float newHalf = Mathf.Max(0.1f, Vector3.Dot(moved - center, dir));
            Undo.RecordObject(context, "Resize Map");
            if (isWidth) context.SetSize(newHalf * 2f, context.Height);
            else context.SetSize(context.Width, newHalf * 2f);
            EditorUtility.SetDirty(context);
        }
    }
}
