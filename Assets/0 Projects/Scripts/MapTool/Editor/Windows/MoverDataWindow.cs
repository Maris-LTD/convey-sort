using System.Collections.Generic;
using BallSort.Gameplay;
using BallSort.MapTool.Modifiers;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Inspector for the mover preview(s) selected in the scene. Supports multi-select (Unity ctrl+click):
    /// picking a color applies to every selected mover at once. Movers belong to holders' stacks
    /// (HolderEntry.movers); editing updates the data and regenerates the previews.
    /// </summary>
    public class MoverDataWindow : OdinEditorWindow, IMapToolContextWindow
    {
        [MenuItem("VcGame/Map Tool/Mover Data")]
        private static void Open()
        {
            var window = GetWindow<MoverDataWindow>("Mover Data");
            window.minSize = new Vector2(280, 240);
            window.Show();
        }

        private readonly IMoverAuthoringService _service = new MoverAuthoringService();
        private readonly IChainedAuthoringService _chainedService = new ChainedAuthoringService();

        // Transient inspector state — never persisted (keeps the window valid to save into a Unity layout).
        [System.NonSerialized] private MapAuthoringContext _context;
        [System.NonSerialized] private readonly List<MoverRef> _targets = new();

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

        [Title("Modifier (primary)"), ShowIf(nameof(IsSingle))]
        [Tooltip("Primary modifier on this mover (Hidden/Frozen/Lock key). Editable for a single selection.")]
        [ShowInInspector, HideLabel]
        [OnValueChanged(nameof(MarkContextDirty), IncludeChildren = true)]
        private MoverModifierConfig Modifier
        {
            get => SingleEntry?.modifier;
            set
            {
                var entry = SingleEntry;
                if (entry == null || _context == null) return;
                Undo.RecordObject(_context, "Set Mover Modifier");
                entry.modifier = value;
                EditorUtility.SetDirty(_context);
                // Regenerate the holder's mover previews so the modifier visual appears, then reselect.
                _service.RefreshPreviews(_context, _targets[0].holder);
                ReselectPreviews();
            }
        }

        [Title("Extra Modifiers"), ShowIf(nameof(IsSingle))]
        [Tooltip("Additional modifiers stacked on this mover. All are exported into metaData with the primary.")]
        [ShowInInspector, HideLabel]
        [OnValueChanged(nameof(MarkContextDirty), IncludeChildren = true)]
        private List<MoverModifierConfig> ExtraModifiers
        {
            get => SingleEntry?.extraModifiers;
            set
            {
                var entry = SingleEntry;
                if (entry == null || _context == null) return;
                Undo.RecordObject(_context, "Set Mover Extra Modifiers");
                entry.extraModifiers = value ?? new List<MoverModifierConfig>();
                EditorUtility.SetDirty(_context);
                _service.RefreshPreviews(_context, _targets[0].holder);
                ReselectPreviews();
            }
        }

        [Title("Modifier — apply to all selected"), ShowIf(nameof(IsMulti)), PropertyOrder(50)]
        [ShowInInspector, HideLabel, LabelText("Template"), System.NonSerialized]
        private MoverModifierConfig _template;

        [ShowIf(nameof(IsMulti)), PropertyOrder(51), HorizontalGroup("batch")]
        [Button("Apply to Selected"), GUIColor(0.5f, 0.85f, 0.5f)]
        private void ApplyTemplateToSelected() => BatchSetModifier(useTemplate: true);

        [ShowIf(nameof(IsMulti)), PropertyOrder(52), HorizontalGroup("batch")]
        [Button("Clear on Selected"), GUIColor(0.9f, 0.5f, 0.5f)]
        private void ClearOnSelected() => BatchSetModifier(useTemplate: false);

        private void BatchSetModifier(bool useTemplate)
        {
            if (_context == null || _targets.Count == 0) return;
            Undo.RecordObject(_context, "Set Mover Modifier");

            var holders = new HashSet<HolderView>();
            foreach (var t in _targets)
            {
                var entry = _context.GetHolderEntry(t.holder);
                if (entry == null || t.index < 0 || t.index >= entry.movers.Count) continue;
                var mover = entry.movers[t.index];
                mover.ClearModifiers();
                mover.modifier = useTemplate && _template != null ? (MoverModifierConfig)_template.Clone() : null;
                holders.Add(t.holder);
            }

            EditorUtility.SetDirty(_context);
            foreach (var holder in holders) _service.RefreshPreviews(_context, holder);
            ReselectPreviews();
        }

        [Title("Chained Ball"), PropertyOrder(60), ShowIf(nameof(HasSelection))]
        [InfoBox("Chọn TRỌN 2..4 hàng liền nhau trong cùng một Park rồi bấm Chain — tool tự cấp groupId " +
                 "và gán order theo thứ tự hàng (0 = hàng gần miệng Park nhất).")]
        [Button("Chain Selected Rows"), GUIColor(0.55f, 0.75f, 0.95f)]
        private void ChainSelected()
        {
            if (_context == null) return;

            if (!_chainedService.Chain(_context, _targets, out string error))
            {
                EditorUtility.DisplayDialog("Chained Ball", error, "OK");
                return;
            }

            ReselectPreviews();
            Repaint();
        }

        [PropertyOrder(61), ShowIf(nameof(HasSelection))]
        [Button("Unchain Selected"), GUIColor(0.9f, 0.6f, 0.5f)]
        private void UnchainSelected()
        {
            if (_context == null) return;
            if (!_chainedService.Unchain(_context, _targets)) return;

            ReselectPreviews();
            Repaint();
        }

        private bool HasSelection => _targets.Count > 0;
        private bool IsSingle => SingleEntry != null;
        private bool IsMulti => _targets.Count > 1;

        private MoverEntry SingleEntry
        {
            get
            {
                if (_context == null || _targets.Count != 1) return null;
                var t = _targets[0];
                var entry = _context.GetHolderEntry(t.holder);
                if (entry == null || t.index < 0 || t.index >= entry.movers.Count) return null;
                return entry.movers[t.index];
            }
        }

        // Fires on modifier inner-field edits (e.g. key color). Regenerate the preview so the change shows,
        // then reselect the mover (the old preview GO was destroyed by the refresh).
        private void MarkContextDirty()
        {
            if (_context == null) return;
            EditorUtility.SetDirty(_context);
            if (_targets.Count != 1) return;

            // Frozen 'remaining' is a group property: propagate it to every mover sharing the groupId so
            // the whole group (and its view text) stays consistent when one member is edited.
            var frozen = SingleEntry?.FirstModifier<FrozenConfig>();
            if (frozen != null)
            {
                _service.SyncFrozenRemaining(_context, frozen.groupId, frozen.remaining);
            }

            _service.RefreshPreviews(_context, _targets[0].holder);
            ReselectPreviews();
        }

        private void GetCommonColor(out int colorId, out bool mixed)
        {
            colorId = -1;
            mixed = false;
            bool any = false;
            foreach (var t in _targets)
            {
                var entry = _context.GetHolderEntry(t.holder);
                if (entry == null || t.index < 0 || t.index >= entry.movers.Count) continue;
                int c = entry.movers[t.index].colorId;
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

        public void ReacquireContext()
        {
            _context = null;
            SyncSelection();
            Repaint();
        }
    }
}
