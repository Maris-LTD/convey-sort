using System.Collections.Generic;
using BallSort.Gameplay.Board;
using Dreamteck.Splines;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Inspector for the data of the path currently selected in the scene: trackId, closed state,
    /// node positions and length. Structural add/remove of nodes is done with Dreamteck's native
    /// scene handles; this window is for numeric fine-tuning and per-track metadata.
    /// </summary>
    public class PathDataWindow : OdinEditorWindow, IMapToolContextWindow
    {
        [MenuItem("VcGame/Map Tool/Path Data")]
        private static void Open()
        {
            var window = GetWindow<PathDataWindow>("Path Data");
            window.minSize = new Vector2(300, 360);
            window.Show();
        }

        private MapAuthoringContext _context;
        private PathTrack _selected;
        private readonly List<Vector3> _nodeBuffer = new();

        [ShowInInspector, ReadOnly, DisplayAsString, HideLabel, PropertyOrder(-100)]
        private string Header =>
            _selected == null ? "Select a track in the scene to edit it." : $"Editing: {_selected.name}";

        [Title("Identity"), ShowIf(nameof(HasSelection))]
        [ShowInInspector, ReadOnly, LabelText("Track Id")]
        private int TrackId => _context != null && _selected != null ? _context.IndexOf(_selected) : -1;

        [ShowIf(nameof(HasSelection))]
        [ShowInInspector, LabelText("Is Closed")]
        private bool IsClosed
        {
            get => Spline != null && Spline.isClosed;
            set
            {
                if (Spline == null || Spline.isClosed == value) return;
                Undo.RecordObject(Spline, "Toggle Path Closed");
                if (value) Spline.Close();
                else Spline.Break();
                Spline.RebuildImmediate();
                EditorUtility.SetDirty(Spline);
                RebuildBuffer();
            }
        }

        [Title("Geometry"), ShowIf(nameof(HasSelection))]
        [ShowInInspector, ReadOnly, LabelText("Node Count")]
        private int NodeCount => Spline != null ? Spline.pointCount : 0;

        [ShowInInspector, ReadOnly, LabelText("Length"), SuffixLabel("units", true)]
        private float Length => _selected != null ? _selected.Length() : 0f;

        [ShowIf(nameof(HasSelection))]
        [Tooltip("Node positions (world space). Edit values then press Apply. " +
                 "To add/remove nodes use Dreamteck's handles in the Scene view.")]
        [ShowInInspector, LabelText("Node Positions"), ListDrawerSettings(ShowFoldout = false)]
        private List<Vector3> NodePositions => _nodeBuffer;

        [ShowIf(nameof(HasSelection))]
        [HorizontalGroup("apply")]
        [Button(ButtonSizes.Medium), GUIColor(0.5f, 0.85f, 0.5f)]
        private void ApplyNodes()
        {
            if (Spline == null) return;

            var points = Spline.GetPoints();
            int n = Mathf.Min(points.Length, _nodeBuffer.Count);
            if (points.Length != _nodeBuffer.Count)
            {
                Debug.LogWarning("[PathDataWindow] Node count changed in the list; only matching nodes were applied. " +
                                 "Add/remove nodes via Dreamteck handles in the Scene view.");
            }

            Undo.RecordObject(Spline, "Edit Path Nodes");
            for (int i = 0; i < n; i++)
            {
                // SetPosition moves the point together with its tangents, preserving curve shape.
                points[i].SetPosition(_nodeBuffer[i]);
            }
            Spline.SetPoints(points);
            Spline.RebuildImmediate();
            EditorUtility.SetDirty(Spline);
            RebuildBuffer();
        }

        [ShowIf(nameof(HasSelection))]
        [HorizontalGroup("apply")]
        [Button(ButtonSizes.Medium)]
        private void Revert() => RebuildBuffer();

        [ShowIf(nameof(HasSelection))]
        [Button("Frame in Scene")]
        private void Frame() => SceneView.FrameLastActiveSceneView();

        private bool HasSelection => _selected != null;

        private SplineComputer Spline => _selected != null ? _selected.SplineComputer : null;

        protected override void OnEnable()
        {
            base.OnEnable();
            SyncSelection();
        }

        // Resolve selection BETWEEN frames only. Mutating selection-dependent state (which ShowIf
        // members are visible, the node buffer count) during a draw makes IMGUI's Layout and Repaint
        // passes disagree on control count -> "group with only N controls".
        private void SyncSelection()
        {
            EnsureContext();
            var current = ResolveSelectedPath();
            if (current != _selected)
            {
                _selected = current;
                RebuildBuffer();
            }
        }

        private PathTrack ResolveSelectedPath()
        {
            if (_context == null || Selection.activeGameObject == null) return null;
            var path = Selection.activeGameObject.GetComponentInParent<PathTrack>();
            return path != null && _context.IndexOf(path) >= 0 ? path : null;
        }

        private void RebuildBuffer()
        {
            _nodeBuffer.Clear();
            if (Spline == null) return;
            foreach (var p in Spline.GetPoints())
            {
                _nodeBuffer.Add(p.position);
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

        // Unity message: fires between frames, so it is safe to resync selection-dependent state here.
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
