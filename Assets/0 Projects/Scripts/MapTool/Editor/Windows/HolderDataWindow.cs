using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;
using VcGame.Gameplay;

namespace VcGame.MapTool.Editor
{
    /// <summary>
    /// Inspector for the holder currently selected in the scene: which track it feeds (linkedTrack),
    /// whether it is a continue-holder, and its transform (position/rotation). linkedTrack + isContinue
    /// are stored on the map document's <see cref="HolderEntry"/>; position/rotation live on the transform.
    /// </summary>
    public class HolderDataWindow : OdinEditorWindow
    {
        [MenuItem("VcGame/Map Tool/Holder Data")]
        private static void Open()
        {
            var window = GetWindow<HolderDataWindow>("Holder Data");
            window.minSize = new Vector2(300, 320);
            window.Show();
        }

        private MapAuthoringContext _context;
        private HolderView _selected;
        private HolderEntry _entry;

        [ShowInInspector, ReadOnly, DisplayAsString, HideLabel, PropertyOrder(-100)]
        private string Header =>
            _selected == null ? "Select a holder in the scene to edit it." : $"Editing: {_selected.name}";

        [Title("Identity"), ShowIf(nameof(HasSelection))]
        [ShowInInspector, ReadOnly, LabelText("Holder Index")]
        private int HolderIndex => _context != null && _selected != null ? _context.IndexOf(_selected) : -1;

        [Title("Routing"), ShowIf(nameof(HasSelection))]
        [InfoBox("This holder has no valid linked track. Pick one, or it will release in no direction.",
            InfoMessageType.Warning, nameof(HasInvalidLink))]
        [ShowInInspector, ValueDropdown(nameof(TrackOptions)), LabelText("Linked Track")]
        private int LinkedTrack
        {
            get => _entry?.linkedTrack ?? -1;
            set
            {
                if (_entry == null || _context == null) return;
                Undo.RecordObject(_context, "Set Linked Track");
                _entry.linkedTrack = value;
                EditorUtility.SetDirty(_context);
            }
        }

        [ShowIf(nameof(HasSelection))]
        [ShowInInspector, LabelText("Is Continue Holder")]
        private bool IsContinue
        {
            get => _entry?.isContinue ?? false;
            set
            {
                if (_entry == null || _context == null) return;
                Undo.RecordObject(_context, "Set Is Continue");
                _entry.isContinue = value;
                EditorUtility.SetDirty(_context);
            }
        }

        [Title("Transform"), ShowIf(nameof(HasSelection))]
        [ShowInInspector, LabelText("Position")]
        private Vector3 Position
        {
            get => _selected != null ? _selected.transform.position : Vector3.zero;
            set
            {
                if (_selected == null) return;
                Undo.RecordObject(_selected.transform, "Move Holder");
                _selected.transform.position = value;
            }
        }

        [ShowIf(nameof(HasSelection))]
        [ShowInInspector, LabelText("Rotation Z"), SuffixLabel("deg", true)]
        private int RotationZ
        {
            get => _selected != null ? Mathf.RoundToInt(_selected.transform.eulerAngles.z) : 0;
            set
            {
                if (_selected == null) return;
                Undo.RecordObject(_selected.transform, "Rotate Holder");
                var euler = _selected.transform.eulerAngles;
                euler.z = value;
                _selected.transform.eulerAngles = euler;
            }
        }

        private bool HasSelection => _selected != null && _entry != null;

        private bool HasInvalidLink =>
            _entry != null && _context != null &&
            (_entry.linkedTrack < 0 || _entry.linkedTrack >= _context.PathCount);

        private ValueDropdownList<int> TrackOptions()
        {
            var list = new ValueDropdownList<int> { { "Unassigned (-1)", -1 } };
            if (_context != null)
            {
                for (int i = 0; i < _context.PathCount; i++)
                {
                    list.Add($"Track {i}", i);
                }
            }
            return list;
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
            var current = ResolveSelectedHolder();
            if (current != _selected)
            {
                _selected = current;
                _entry = _context != null ? _context.GetHolderEntry(current) : null;
            }
        }

        private HolderView ResolveSelectedHolder()
        {
            if (_context == null || Selection.activeGameObject == null) return null;
            var holder = Selection.activeGameObject.GetComponentInParent<HolderView>();
            return holder != null && _context.IndexOf(holder) >= 0 ? holder : null;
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
