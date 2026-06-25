using BallSort.GameData;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Shared IMGUI color swatch grid used by the mover editing/painting windows. Paints the EXACT
    /// ColorConfig colors with EditorGUI.DrawRect (unlike tinted buttons, which the skin darkens) and
    /// reports the colorId clicked this event.
    /// </summary>
    public static class MoverColorPalette
    {
        private const int PerRow = 6;
        private const float Size = 30f;

        public static bool Draw(ColorConfigDb db, int current, out int picked)
        {
            picked = current;
            if (db == null) return false;

            int result = int.MinValue;
            int i = 0;
            EditorGUILayout.BeginHorizontal();
            foreach (var config in db.Configs)
            {
                if (i > 0 && i % PerRow == 0)
                {
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.BeginHorizontal();
                }

                Rect rect = GUILayoutUtility.GetRect(Size, Size, GUILayout.Width(Size), GUILayout.Height(Size));
                bool selected = config.colorId == current;

                EditorGUI.DrawRect(rect, selected ? Color.white : new Color(0f, 0f, 0f, 0.6f));
                float b = selected ? 2f : 1f;
                EditorGUI.DrawRect(new Rect(rect.x + b, rect.y + b, rect.width - 2 * b, rect.height - 2 * b),
                    config.mainColor);

                GUI.Label(rect, new GUIContent(selected ? "✓" : string.Empty, $"Color {config.colorId}"),
                    CheckStyle(config.mainColor));

                if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
                {
                    result = config.colorId;
                    Event.current.Use();
                }

                i++;
            }
            EditorGUILayout.EndHorizontal();

            if (result == int.MinValue) return false;
            picked = result;
            return true;
        }

        private static GUIStyle CheckStyle(Color swatch)
        {
            float luminance = 0.299f * swatch.r + 0.587f * swatch.g + 0.114f * swatch.b;
            return new GUIStyle(EditorStyles.boldLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = luminance > 0.5f ? Color.black : Color.white },
            };
        }
    }
}
