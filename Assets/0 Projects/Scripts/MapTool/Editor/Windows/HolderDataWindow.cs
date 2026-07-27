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
    /// Inspector for the holder(s) selected in the scene. With a single holder you edit its routing,
    /// transform and modifier live. With multiple holders (ctrl+click) you configure a modifier template
    /// and apply (a clone of) it to all selected holders at once.
    /// </summary>
    public class HolderDataWindow : OdinEditorWindow, IMapToolContextWindow
    {
        [MenuItem("VcGame/Map Tool/Holder Data")]
        private static void Open()
        {
            var window = GetWindow<HolderDataWindow>("Holder Data");
            window.minSize = new Vector2(300, 340);
            window.Show();
        }

        private readonly IModifierPreviewService _previewService = new ModifierPreviewService();
        private readonly IHolderAuthoringService _holderService = new HolderAuthoringService();
        private readonly IMoverAuthoringService _moverService = new MoverAuthoringService();

        // Transient inspector state — never persisted (keeps the window valid to save into a Unity layout).
        [System.NonSerialized] private MapAuthoringContext _context;
        [System.NonSerialized] private readonly List<HolderView> _selected = new();

        [Title("Modifier — apply to all selected"), ShowIf(nameof(IsMulti)), PropertyOrder(50)]
        [ShowInInspector, HideLabel, LabelText("Template"), System.NonSerialized]
        private HolderModifierConfig _template;

        [ShowInInspector, ReadOnly, DisplayAsString, HideLabel, PropertyOrder(-100)]
        private string Header
        {
            get
            {
                if (_selected.Count == 0) return "Select holder(s) in the scene to edit. (ctrl+click for many)";
                if (_selected.Count == 1) return $"Editing: {_selected[0].name}";
                return $"{_selected.Count} holders selected";
            }
        }

        // ===================== Single-holder fields =====================

        [Title("Identity"), ShowIf(nameof(IsSingle))]
        [ShowInInspector, ReadOnly, LabelText("Holder Index")]
        private int HolderIndex => SingleHolder != null ? _context.IndexOf(SingleHolder) : -1;

        [Title("Routing"), ShowIf(nameof(IsSingle))]
        [InfoBox("This holder has no valid linked track. Pick one, or it will release in no direction.",
            InfoMessageType.Warning, nameof(HasInvalidLink))]
        [ShowInInspector, ValueDropdown(nameof(TrackOptions)), LabelText("Linked Track")]
        private int LinkedTrack
        {
            get => SingleEntry?.linkedTrack ?? -1;
            set
            {
                var entry = SingleEntry;
                if (entry == null) return;
                Undo.RecordObject(_context, "Set Linked Track");
                entry.linkedTrack = value;
                EditorUtility.SetDirty(_context);
                _holderService.SnapToPath(_context, SingleHolder);
            }
        }

        [ShowIf(nameof(IsSingle))]
        [ShowInInspector, LabelText("Flip Side"), EnableIf(nameof(HasValidLink))]
        [Tooltip("Drops the holder on the opposite side of the linked track (adds 180° to its facing).")]
        private bool FlipSide
        {
            get => SingleEntry?.flipped ?? false;
            set
            {
                var entry = SingleEntry;
                if (entry == null) return;
                Undo.RecordObject(_context, "Flip Holder Side");
                entry.flipped = value;
                EditorUtility.SetDirty(_context);
                _holderService.SnapToPath(_context, SingleHolder);
            }
        }

        [ShowIf(nameof(IsSingle))]
        [ShowInInspector, LabelText("Is Continue Holder")]
        private bool IsContinue
        {
            get => SingleEntry?.isContinue ?? false;
            set
            {
                if (SingleEntry == null) return;
                var newHolder = _holderService.SetContinue(_context, SingleHolder, value);
                _moverService.RefreshPreviews(_context, newHolder);
                _previewService.RefreshHolder(_context, newHolder);
            }
        }

        [ShowIf(nameof(IsSingle))]
        [Button("Sync Prefab to Continue Flag"), GUIColor(0.6f, 0.8f, 1f)]
        [Tooltip("Rebuilds this holder from the prefab matching its Is Continue flag (fixes legacy holders).")]
        private void SyncContinuePrefab()
        {
            var entry = SingleEntry;
            if (entry == null) return;
            var newHolder = _holderService.SetContinue(_context, SingleHolder, entry.isContinue);
            _previewService.RefreshHolder(_context, newHolder);
            _moverService.RefreshPreviews(_context, newHolder);
        }

        [Title("Transform"), ShowIf(nameof(IsSingle))]
        [ShowInInspector, LabelText("Position")]
        private Vector3 Position
        {
            get => SingleHolder != null ? SingleHolder.transform.position : Vector3.zero;
            set
            {
                if (SingleHolder == null) return;
                Undo.RecordObject(SingleHolder.transform, "Move Holder");
                SingleHolder.transform.position = value;
            }
        }

        [ShowIf(nameof(IsSingle)), DisableIf(nameof(HasValidLink))]
        [ShowInInspector, LabelText("Rotation Z"), SuffixLabel("deg", true)]
        [InfoBox("Auto-aligned to the linked track's tangent.", InfoMessageType.None, nameof(HasValidLink))]
        private int RotationZ
        {
            get => SingleHolder != null ? Mathf.RoundToInt(SingleHolder.transform.eulerAngles.z) : 0;
            set
            {
                if (SingleHolder == null) return;
                Undo.RecordObject(SingleHolder.transform, "Rotate Holder");
                var euler = SingleHolder.transform.eulerAngles;
                euler.z = value;
                SingleHolder.transform.eulerAngles = euler;
            }
        }

        [Title("Modifier (primary)"), ShowIf(nameof(IsSingle))]
        [Tooltip("Primary modifier — drives capacity/size/layout. Pick a type to add one; clear to remove.")]
        [ShowInInspector, HideLabel]
        [OnValueChanged(nameof(RefreshSinglePreview), IncludeChildren = true)]
        private HolderModifierConfig Modifier
        {
            get => SingleEntry?.modifier;
            set
            {
                var entry = SingleEntry;
                if (entry == null) return;
                Undo.RecordObject(_context, "Set Holder Modifier");
                entry.modifier = value;
                EditorUtility.SetDirty(_context);
                RefreshSinglePreview();
            }
        }

        [Title("Extra Modifiers"), ShowIf(nameof(IsSingle))]
        [Tooltip("Additional modifiers stacked on the holder. All are exported into metaData with the primary.")]
        [ShowInInspector, HideLabel]
        [OnValueChanged(nameof(RefreshSinglePreview), IncludeChildren = true)]
        private List<HolderModifierConfig> ExtraModifiers
        {
            get => SingleEntry?.extraModifiers;
            set
            {
                var entry = SingleEntry;
                if (entry == null) return;
                Undo.RecordObject(_context, "Set Holder Extra Modifiers");
                entry.extraModifiers = value ?? new List<HolderModifierConfig>();
                EditorUtility.SetDirty(_context);
                RefreshSinglePreview();
            }
        }

        // ===================== Multi-holder batch =====================

        [ShowIf(nameof(IsMulti)), PropertyOrder(51)]
        [HorizontalGroup("batch"), Button("Apply to Selected"), GUIColor(0.5f, 0.85f, 0.5f)]
        private void ApplyTemplateToSelected()
        {
            if (_context == null || _selected.Count == 0) return;
            Undo.RecordObject(_context, "Apply Holder Modifier");
            foreach (var holder in _selected)
            {
                var entry = _context.GetHolderEntry(holder);
                if (entry == null) continue;
                entry.modifier = _template != null ? (HolderModifierConfig)_template.Clone() : null;
            }
            EditorUtility.SetDirty(_context);
            RefreshAllSelectedPreviews();
        }

        [ShowIf(nameof(IsMulti)), PropertyOrder(52)]
        [HorizontalGroup("batch"), Button("Clear on Selected"), GUIColor(0.9f, 0.5f, 0.5f)]
        private void ClearOnSelected()
        {
            if (_context == null || _selected.Count == 0) return;
            Undo.RecordObject(_context, "Clear Holder Modifier");
            foreach (var holder in _selected)
            {
                var entry = _context.GetHolderEntry(holder);
                if (entry == null) continue;
                entry.modifier = null;
                entry.extraModifiers?.Clear();
            }
            EditorUtility.SetDirty(_context);
            RefreshAllSelectedPreviews();
        }

        // ===================== Helpers =====================

        private bool HasSelection => _selected.Count > 0;
        private bool IsSingle => _selected.Count == 1;
        private bool IsMulti => _selected.Count > 1;

        private HolderView SingleHolder => IsSingle ? _selected[0] : null;
        private HolderEntry SingleEntry => SingleHolder != null ? _context.GetHolderEntry(SingleHolder) : null;

        private bool HasInvalidLink
        {
            get
            {
                var entry = SingleEntry;
                return entry != null && (entry.linkedTrack < 0 || entry.linkedTrack >= _context.PathCount);
            }
        }

        private bool HasValidLink
        {
            get
            {
                var entry = SingleEntry;
                return entry != null && entry.linkedTrack >= 0 && entry.linkedTrack < _context.PathCount;
            }
        }

        private ValueDropdownList<int> TrackOptions()
        {
            var list = new ValueDropdownList<int> { { "Unassigned (-1)", -1 } };
            if (_context != null)
            {
                for (int i = 0; i < _context.PathCount; i++) list.Add($"Track {i}", i);
            }
            return list;
        }

        private void RefreshSinglePreview()
        {
            if (_context == null) return;
            EditorUtility.SetDirty(_context);
            if (SingleHolder == null) return;
            // Modifier preview first (Star overrides the holder slots), then movers into the new slots.
            _previewService.RefreshHolder(_context, SingleHolder);
            _moverService.RefreshPreviews(_context, SingleHolder);
        }

        private void RefreshAllSelectedPreviews()
        {
            foreach (var holder in _selected)
            {
                _previewService.RefreshHolder(_context, holder);
                _moverService.RefreshPreviews(_context, holder);
            }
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
            _selected.Clear();
            if (_context == null) return;

            foreach (var go in Selection.gameObjects)
            {
                if (go == null) continue;
                var holder = go.GetComponentInParent<HolderView>();
                if (holder != null && _context.IndexOf(holder) >= 0 && !_selected.Contains(holder))
                {
                    _selected.Add(holder);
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

        public void ReacquireContext()
        {
            _context = null;
            SyncSelection();
            Repaint();
        }
    }
}
