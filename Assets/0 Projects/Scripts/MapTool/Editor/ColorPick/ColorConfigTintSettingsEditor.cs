using BallSort.GameData;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    [CustomEditor(typeof(ColorConfigTintSettings))]
    public class ColorConfigTintSettingsEditor : UnityEditor.Editor
    {
        private SerializedObject _dbSo;
        private ColorConfigDb _db;

        private bool _mainFold = true;
        private bool _starFold;
        private bool _keyFold;
        private bool _camoFold;
        private bool _inFold;
        private bool _outFold;
        private bool _extraFold;

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            var settings = (ColorConfigTintSettings)target;
            if (settings.Db == null)
            {
                EditorGUILayout.HelpBox("Assign a ColorConfigDb.", MessageType.Info);
                return;
            }

            if (_db != settings.Db)
            {
                _db = settings.Db;
                _dbSo = new SerializedObject(_db);
            }

            _dbSo.Update();
            var listProp = _dbSo.FindProperty("colorConfigs");

            EditorGUILayout.Space();
            DrawToolbar(listProp);
            EditorGUILayout.Space();

            _mainFold = DrawGroup(_mainFold, "Main Materials", listProp, DrawMainRow);
            _starFold = DrawGroup(_starFold, "Star Materials", listProp, DrawStarRow);
            _keyFold = DrawGroup(_keyFold, "Key Materials", listProp, DrawKeyRow);
            _camoFold = DrawGroup(_camoFold, "Camouflage Materials", listProp, DrawCamouflageRow);
            _inFold = DrawGroup(_inFold, "Same Color - In", listProp, DrawInRow);
            _outFold = DrawGroup(_outFold, "Same Color - Out", listProp, DrawOutRow);
            _extraFold = DrawGroup(_extraFold, "Extra Materials", listProp, DrawExtraRow);

            _dbSo.ApplyModifiedProperties();
        }

        private void DrawToolbar(SerializedProperty listProp)
        {
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Pull from Materials")) ColorConfigTintBaker.PullFromMaterials(_db);
            if (GUILayout.Button("Bake to Materials")) ColorConfigTintBaker.Bake(_db);
            EditorGUILayout.EndHorizontal();

            if (GUILayout.Button("Add Color")) AddColor(listProp);
        }

        private delegate void RowDrawer(SerializedProperty element);

        private static bool DrawGroup(bool fold, string title, SerializedProperty listProp, RowDrawer drawRow)
        {
            fold = EditorGUILayout.BeginFoldoutHeaderGroup(fold, title);
            if (fold)
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                for (var i = 0; i < listProp.arraySize; i++)
                {
                    drawRow(listProp.GetArrayElementAtIndex(i));
                }
                EditorGUILayout.EndVertical();
            }
            EditorGUILayout.EndFoldoutHeaderGroup();
            return fold;
        }

        private static void DrawMainRow(SerializedProperty element) => DrawColorMatRow(element, "mainColor", "mainMaterial");
        private static void DrawStarRow(SerializedProperty element) => DrawColorMatRow(element, "starColor", "starMaterial");
        private static void DrawKeyRow(SerializedProperty element) => DrawColorMatRow(element, "keyColor", "keyMaterial");
        private static void DrawCamouflageRow(SerializedProperty element) => DrawColorMatRow(element, "camouflageColor", "camouflageMaterial");
        private static void DrawInRow(SerializedProperty element) => DrawColorMatRow(element, "sameColorInColor", "sameColorInMaterial");
        private static void DrawOutRow(SerializedProperty element) => DrawColorMatRow(element, "sameColorOutColor", "sameColorOutMaterial");

        private static void DrawColorMatRow(SerializedProperty element, string colorField, string matField)
        {
            EditorGUILayout.BeginHorizontal();
            DrawIdLabel(element);
            EditorGUILayout.PropertyField(element.FindPropertyRelative(colorField), GUIContent.none, GUILayout.Width(70));
            EditorGUILayout.PropertyField(element.FindPropertyRelative(matField), GUIContent.none);
            EditorGUILayout.EndHorizontal();
        }

        private static void DrawExtraRow(SerializedProperty element)
        {
            var extras = element.FindPropertyRelative("extraMaterials");
            EditorGUILayout.PropertyField(extras,
                new GUIContent($"#{element.FindPropertyRelative("colorId").intValue} (uses main color)"), true);
        }

        private static void DrawIdLabel(SerializedProperty element)
        {
            EditorGUILayout.LabelField($"#{element.FindPropertyRelative("colorId").intValue}", GUILayout.Width(32));
        }

        private static void AddColor(SerializedProperty listProp)
        {
            var newId = 0;
            for (var i = 0; i < listProp.arraySize; i++)
            {
                var id = listProp.GetArrayElementAtIndex(i).FindPropertyRelative("colorId").intValue;
                if (id >= newId) newId = id + 1;
            }

            listProp.arraySize++;
            var elem = listProp.GetArrayElementAtIndex(listProp.arraySize - 1);
            elem.FindPropertyRelative("colorId").intValue = newId;
            elem.FindPropertyRelative("extraMaterials").arraySize = 0;
        }
    }
}
