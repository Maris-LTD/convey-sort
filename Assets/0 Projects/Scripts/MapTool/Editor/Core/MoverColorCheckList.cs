using System.Collections.Generic;
using BallSort.GameData;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    // Danh sách tick màu (1 dòng/màu, kèm swatch đúng màu ColorConfig như MoverColorPalette). Thứ tự dòng
    // chính là thứ tự trong ColorConfigDb, nên bên gọi lấy màu đã tick từ trên xuống dưới.
    public static class MoverColorCheckList
    {
        private const float SwatchSize = 18f;
        private const float ToggleWidth = 18f;

        public static bool Draw(ColorConfigDb db, HashSet<int> selected)
        {
            if (db == null || selected == null) return false;

            bool changed = false;
            foreach (var config in db.Configs)
            {
                if (config == null) continue;

                EditorGUILayout.BeginHorizontal();
                bool was = selected.Contains(config.colorId);
                bool now = EditorGUILayout.Toggle(was, GUILayout.Width(ToggleWidth));

                Rect rect = GUILayoutUtility.GetRect(SwatchSize, SwatchSize,
                    GUILayout.Width(SwatchSize), GUILayout.Height(SwatchSize));
                EditorGUI.DrawRect(rect, new Color(0f, 0f, 0f, 0.6f));
                EditorGUI.DrawRect(new Rect(rect.x + 1f, rect.y + 1f, rect.width - 2f, rect.height - 2f),
                    config.mainColor);

                EditorGUILayout.LabelField($"Color {config.colorId}");
                EditorGUILayout.EndHorizontal();

                if (now == was) continue;
                if (now) selected.Add(config.colorId);
                else selected.Remove(config.colorId);
                changed = true;
            }

            return changed;
        }

        public static void SetAll(ColorConfigDb db, HashSet<int> selected, bool value)
        {
            if (db == null || selected == null) return;

            selected.Clear();
            if (!value) return;
            foreach (var config in db.Configs)
            {
                if (config != null) selected.Add(config.colorId);
            }
        }

        // Màu đã tick theo thứ tự hiển thị (trên → dưới).
        public static List<int> Ordered(ColorConfigDb db, HashSet<int> selected)
        {
            var list = new List<int>();
            if (db == null || selected == null) return list;
            foreach (var config in db.Configs)
            {
                if (config != null && selected.Contains(config.colorId)) list.Add(config.colorId);
            }
            return list;
        }
    }
}
