#if UNITY_EDITOR
using Games.Core.Ui;
using MNV;
using UnityEditor;
using UnityEngine;

namespace BallSort.EditorTools
{
    [CustomPropertyDrawer(typeof(SfxIdAttribute))]
    public class SfxIdDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.Integer)
            {
                EditorGUI.PropertyField(position, property, label);
                return;
            }

            property.intValue = (int)(SfxId)EditorGUI.EnumPopup(position, label, (SfxId)property.intValue);
        }
    }
}
#endif
