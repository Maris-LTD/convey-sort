using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;
using VcGame.Gameplay;

namespace VcGame.MapTool.Editor
{
    /// <summary>
    /// Inspector for the single mover preview currently selected in the scene: its color. The mover
    /// belongs to a holder's stack (HolderEntry.moverColorIds); editing here updates the data and
    /// regenerates the preview. (mechanic/metaData editing will be added in the modifiers round.)
    /// </summary>
    public class MoverDataWindow : OdinEditorWindow
    {
        [MenuItem("VcGame/Map Tool/Mover Data")]
        private static void Open()
        {
            var window = GetWindow<MoverDataWindow>("Mover Data");
            window.minSize = new Vector2(280, 240);
            window.Show();
        }

        private readonly IMoverAuthoringService _service = new MoverAuthoringService();

        private MapAuthoringContext _context;
        private HolderView _holder;
        private int _index = -1;

        [ShowInInspector, ReadOnly, DisplayAsString, HideLabel, PropertyOrder(-100)]
        private string Header => HasSelection
            ? $"Holder {_context.IndexOf(_holder)} · mover #{_index}"
            : "Select a mover (preview) in the scene to edit it.";

        // Color palette drawn with raw IMGUI. EditorGUI.DrawRect paints the EXACT color (unlike
        // GUI.backgroundColor, which multiplies the button skin and darkens it). The control count is
        // constant per frame, so picking on click here does not break IMGUI layout.
        [OnInspectorGUI]
        private void DrawColorPalette()
        {
            if (!HasSelection) return;
            var db = _context.ColorConfigDb;
            if (db == null) return;

            GUILayout.Space(6f);
            EditorGUILayout.LabelField("Color", EditorStyles.boldLabel);

            int current = _entry.moverColorIds[_index];
            int picked = int.MinValue;

            const int perRow = 6;
            const float size = 30f;
            int i = 0;
            EditorGUILayout.BeginHorizontal();
            foreach (var config in db.Configs)
            {
                if (i > 0 && i % perRow == 0)
                {
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.BeginHorizontal();
                }

                Rect rect = GUILayoutUtility.GetRect(size, size, GUILayout.Width(size), GUILayout.Height(size));
                bool selected = config.colorId == current;

                // Border (highlighted when selected) then the exact fill color inset inside it.
                EditorGUI.DrawRect(rect, selected ? Color.white : new Color(0f, 0f, 0f, 0.6f));
                float b = selected ? 2f : 1f;
                EditorGUI.DrawRect(new Rect(rect.x + b, rect.y + b, rect.width - 2 * b, rect.height - 2 * b),
                    config.mainColor);

                // Checkmark in a contrasting color + tooltip, without tinting the swatch.
                var label = new GUIContent(selected ? "✓" : string.Empty, $"Color {config.colorId}");
                GUI.Label(rect, label, CheckStyle(config.mainColor));

                if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
                {
                    picked = config.colorId;
                    Event.current.Use();
                }

                i++;
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.LabelField("Selected", $"Color {current}");

            if (picked != int.MinValue && picked != current)
            {
                _service.SetColor(_context, _holder, _index, picked);
                ReselectPreview();
                Repaint();
            }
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

        private HolderEntry _entry;

        private bool HasSelection =>
            _entry != null && _index >= 0 && _index < _entry.moverColorIds.Count;

        protected override void OnEnable()
        {
            base.OnEnable();
            SyncSelection();
        }

        // Resolve selection BETWEEN frames only (see PathDataWindow for the IMGUI rationale).
        private void SyncSelection()
        {
            EnsureContext();

            HolderView holder = null;
            int index = -1;
            if (_context != null && Selection.activeGameObject != null)
            {
                var preview = Selection.activeGameObject.GetComponentInParent<MoverPreview>();
                if (preview != null)
                {
                    var h = preview.GetComponentInParent<HolderView>();
                    if (h != null && _context.IndexOf(h) >= 0)
                    {
                        holder = h;
                        index = preview.index;
                    }
                }
            }

            _holder = holder;
            _index = index;
            _entry = holder != null ? _context.GetHolderEntry(holder) : null;
        }

        // The color edit destroys+respawns previews, so reselect the new preview at the same index.
        private void ReselectPreview()
        {
            if (_holder == null) return;
            var previews = _holder.GetComponentsInChildren<MoverPreview>(true);
            foreach (var preview in previews)
            {
                if (preview != null && preview.index == _index)
                {
                    Selection.activeGameObject = preview.gameObject;
                    return;
                }
            }
        }

        private void EnsureContext()
        {
            if (_context != null) return;
#if UNITY_2023_1_OR_NEWER
            _context = FindFirstObjectByType<MapAuthoringContext>();
#else
            _context = FindObjectOfType<MapAuthoringContext>();
#endif
        }

        private void OnSelectionChange()
        {
            SyncSelection();
            Repaint();
        }
    }
}
