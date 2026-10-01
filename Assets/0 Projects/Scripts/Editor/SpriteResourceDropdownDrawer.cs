#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using Games.Core.Ui;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace BallSort.EditorTools
{
    public class SpriteResourceDropdownDrawer : OdinAttributeDrawer<SpriteResourceDropdownAttribute, string>
    {
        private List<string> _names;

        protected override void Initialize()
        {
            _names = BuildNameList(Attribute.AssetFolderPath);
        }

        protected override void DrawPropertyLayout(GUIContent label)
        {
            var current = ValueEntry.SmartValue ?? "";
            int currentIndex = _names.IndexOf(current);
            if (currentIndex < 0) currentIndex = 0;

            int selected = EditorGUILayout.Popup(
                label,
                currentIndex,
                _names.ToArray()
            );

            if (selected >= 0 && selected < _names.Count)
                ValueEntry.SmartValue = _names[selected];
        }

        private static List<string> BuildNameList(string folderPath)
        {
            var result = new List<string>();
            var guids = AssetDatabase.FindAssets("t:Sprite", new[] { folderPath });

            foreach (var guid in guids)
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(guid);
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
                if (sprite == null) continue;

                result.Add(Path.GetFileNameWithoutExtension(assetPath));
            }

            return result;
        }
    }
}
#endif