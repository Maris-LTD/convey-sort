using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;
using VcGame.Gameplay;

namespace VcGame.MapTool.Editor
{
    /// <summary>
    /// Inspector for the mover preview(s) selected in the scene. Supports multi-select (Unity ctrl+click):
    /// picking a color applies to every selected mover at once. Movers belong to holders' stacks
    /// (HolderEntry.moverColorIds); editing updates the data and regenerates the previews.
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
        private readonly List<MoverRef> _targets = new();

        [ShowInInspector, ReadOnly, DisplayAsString, HideLabel, PropertyOrder(-100)]
        private string Header
        {
            get
            {
                if (_targets.Count == 0) return "Select mover preview(s) in the scene to edit. (ctrl+click for many)";
                if (_targets.Count == 1)
                {
                    var t = _targets[0];
                    return $"Holder {_context.IndexOf(t.holder)} · mover #{t.index}";
                }
                return $"{_targets.Count} movers selected";
            }
        }

        // Color palette drawn with raw IMGUI. EditorGUI.DrawRect paints the EXACT color (unlike
        // GUI.backgroundColor, which multiplies the button skin and darkens it). The control count is
        // constant per frame, so picking on click here does not break IMGUI layout.
        [OnInspectorGUI]
        private void DrawColorPalette()
        {
            if (_targets.Count == 0) return;
            var db = _context != null ? _context.ColorConfigDb : null;
            if (db == null) return;

            GUILayout.Space(6f);
            EditorGUILayout.LabelField("Color", EditorStyles.boldLabel);

            GetCommonColor(out int current, out bool mixed);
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
                bool selected = !mixed && config.colorId == current;

                // Border (highlighted when selected) then the exact fill color inset inside it.
                EditorGUI.DrawRect(rect, selected ? Color.white : new Color(0f, 0f, 0f, 0.6f));
                float b = selected ? 2f : 1f;
                EditorGUI.DrawRect(new Rect(rect.x + b, rect.y + b, rect.width - 2 * b, rect.height - 2 * b),
                    config.mainColor);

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

            EditorGUILayout.LabelField("Selected", mixed ? "— mixed —" : $"Color {current}");

            if (picked != int.MinValue)
            {
                _service.SetColors(_context, _targets, picked);
                ReselectPreviews();
                Repaint();
            }
        }

        private void GetCommonColor(out int colorId, out bool mixed)
        {
            colorId = -1;
            mixed = false;
            bool any = false;
            foreach (var t in _targets)
            {
                var entry = _context.GetHolderEntry(t.holder);
                if (entry == null || t.index < 0 || t.index >= entry.moverColorIds.Count) continue;
                int c = entry.moverColorIds[t.index];
                if (!any) { colorId = c; any = true; }
                else if (c != colorId) { mixed = true; return; }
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

        protected override void OnEnable()
        {
            base.OnEnable();
            SyncSelection();
        }

        // Resolve selection BETWEEN frames only (see PathDataWindow for the IMGUI rationale).
        private void SyncSelection()
        {
            EnsureContext();
            _targets.Clear();
            if (_context == null) return;

            foreach (var go in Selection.gameObjects)
            {
                if (go == null) continue;
                var preview = go.GetComponentInParent<MoverPreview>();
                if (preview == null) continue;

                var holder = preview.GetComponentInParent<HolderView>();
                if (holder != null && _context.IndexOf(holder) >= 0)
                {
                    _targets.Add(new MoverRef(holder, preview.index));
                }
            }
        }

        // Color edits destroy+respawn previews, so reselect the new previews matching the same refs.
        private void ReselectPreviews()
        {
            var selection = new List<Object>();
            foreach (var t in _targets)
            {
                if (t.holder == null) continue;
                foreach (var preview in t.holder.GetComponentsInChildren<MoverPreview>(true))
                {
                    if (preview != null && preview.index == t.index)
                    {
                        selection.Add(preview.gameObject);
                        break;
                    }
                }
            }
            Selection.objects = selection.ToArray();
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
