using System.Collections.Generic;
using BallSort.Gameplay;
using Dreamteck.Splines;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Inspector for the glass conveyor currently selected in the scene, the counterpart of
    /// <see cref="PathDataWindow"/>. A conveyor is authored like a path — it owns a spline whose nodes lie
    /// along the road — but its shape is always derived, so the editing here is "where does it start/end,
    /// how many nodes, refit" rather than free node dragging.
    /// </summary>
    public class GlassConveyorDataWindow : OdinEditorWindow, IMapToolContextWindow
    {
        [MenuItem("VcGame/Map Tool/Glass Conveyor Data")]
        private static void Open()
        {
            var window = GetWindow<GlassConveyorDataWindow>("Glass Conveyor");
            window.minSize = new Vector2(320, 380);
            window.Show();
        }

        private readonly IGlassConveyorAuthoringService _service = new GlassConveyorAuthoringService();
        private readonly List<Vector3> _nodeBuffer = new();

        private MapAuthoringContext _context;
        private GlassConveyorView _selected;

        [ShowInInspector, ReadOnly, DisplayAsString, HideLabel, PropertyOrder(-100)]
        private string Header => _selected == null
            ? "Select a conveyor (or one of its Start/End handles) in the scene."
            : $"Editing: {_selected.name}";

        [Title("Identity"), ShowIf(nameof(HasSelection))]
        [ShowInInspector, ReadOnly, LabelText("Conveyor Id")]
        private int ConveyorId => _context != null && _selected != null ? _context.IndexOf(_selected) : -1;

        [Title("Unlock"), ShowIf(nameof(HasSelection))]
        [ShowInInspector, LabelText("Required Completions"), MinValue(0)]
        [Tooltip("Parks that must be completed before this tunnel opens. 0 = starts open.")]
        private int RequiredCompletions
        {
            get => Entry?.requiredCompletions ?? 0;
            set
            {
                var entry = Entry;
                if (entry == null || entry.requiredCompletions == value) return;

                Undo.RecordObject(_context, "Set Conveyor Required Completions");
                entry.requiredCompletions = Mathf.Max(0, value);
                EditorUtility.SetDirty(_context);
                Refit();
            }
        }

        [Title("Geometry"), ShowIf(nameof(HasSelection))]
        [ShowInInspector, ReadOnly, LabelText("Start Distance"), SuffixLabel("units", true)]
        private float StartDistance => _window.start;

        [ShowIf(nameof(HasSelection))]
        [ShowInInspector, ReadOnly, LabelText("End Distance"), SuffixLabel("units", true)]
        private float EndDistance => _window.end;

        [ShowIf(nameof(HasSelection))]
        [ShowInInspector, ReadOnly, LabelText("Length"), SuffixLabel("units", true)]
        private float Length => _window.span;

        [ShowIf(nameof(HasSelection))]
        [ShowInInspector, LabelText("Node Count"), MinValue(0)]
        [Tooltip("0 = place nodes only where the road bends; a straight run gets just its two ends. " +
                 "Set a number to force that many, evenly spaced.")]
        private int NodeCount
        {
            get => Entry?.nodeCount ?? 0;
            set
            {
                var entry = Entry;
                if (entry == null || entry.nodeCount == value) return;

                Undo.RecordObject(_context, "Set Conveyor Node Count");
                entry.nodeCount = Mathf.Max(0, value);
                EditorUtility.SetDirty(_context);
                Refit();
            }
        }

        // Read back off the fitted spline rather than predicted, so adaptive placement reports the truth.
        [ShowIf(nameof(HasSelection))]
        [ShowInInspector, ReadOnly, LabelText("Nodes In Use")]
        private int ResolvedNodeCount => _nodeBuffer.Count;

        [Title("Mesh Check"), ShowIf(nameof(HasSelection))]
        [ShowInInspector, ReadOnly, LabelText("Render Mode"), DisplayAsString]
        [Tooltip("Set on the GlassConveyorView component. Tube is procedural and bends cleanly at any " +
                 "radius; Extruded Mesh uses the SplineMesh channel art.")]
        private string RenderModeLabel => _selected == null
            ? "-"
            : _selected.UsesTube ? "Tube (procedural)" : "Extruded Mesh (channel art)";

        [ShowIf(nameof(IsExtrudedMode))]
        [ShowInInspector, ReadOnly, LabelText("Section"), DisplayAsString]
        private string SectionLabel
        {
            get
            {
                var report = _section;
                if (report.RingCount == 0) return "no channel mesh";

                return $"{report.RingCount} rings over {report.Length:0.##} " +
                       $"(largest ringless stretch {report.MaxRingGapFraction * 100f:0}%)";
            }
        }

        [ShowIf(nameof(IsSectionUnsuitable))]
        [InfoBox("This mesh is not an extrudable tunnel section. SplineMesh places one vertex ring per " +
                 "distinct local-Z level, and this mesh has one long stretch with no rings at all — over " +
                 "the length of a tunnel that becomes a single flat panel, which cannot follow a bend. " +
                 "That is the gap and the warping you see at corners.\n\n" +
                 "It needs a mesh modelled as a tunnel section: a constant cross-section in local X/Y, " +
                 "running straight along local +Z, with evenly spaced rings and no caps on the ends.",
            InfoMessageType.Error)]
        [ShowInInspector, HideLabel, DisplayAsString]
        private string SectionWarning => " ";

        [Title("Width"), ShowIf(nameof(HasSelection))]
        [ShowInInspector, ReadOnly, LabelText("Road Width"), SuffixLabel("units", true)]
        [Tooltip("The road ribbon's full width, from its PathGenerator size.")]
        private float RoadWidth => MeasureRoadWidth();

        [ShowIf(nameof(HasSelection))]
        [ShowInInspector, ReadOnly, LabelText("Tunnel Width"), SuffixLabel("units", true)]
        [Tooltip("The tunnel's current cross-section width: the mesh's modelled width x Width Scale.")]
        private float TunnelWidth => _selected != null ? _selected.AuthoredWidth * WidthScale : 0f;

        [ShowIf(nameof(HasSelection))]
        [ShowInInspector, LabelText("Width Scale"), MinValue(0.01f)]
        [Tooltip("In Tube mode this IS the tunnel width in world units. In Extruded Mesh mode it is a " +
                 "multiplier on the width the art was modelled at.")]
        private float WidthScale
        {
            get => Entry?.widthScale ?? 1f;
            set
            {
                var entry = Entry;
                if (entry == null || Mathf.Approximately(entry.widthScale, value)) return;

                Undo.RecordObject(_context, "Set Conveyor Width Scale");
                entry.widthScale = Mathf.Max(0.01f, value);
                EditorUtility.SetDirty(_context);
                Refit();
            }
        }

        [ShowIf(nameof(HasSelection))]
        [ShowInInspector, ReadOnly, LabelText("Min Bend Radius"), SuffixLabel("units", true)]
        [Tooltip("Tightest bend the tunnel covers. A U-turn has a small radius.")]
        private string MinBendRadiusLabel =>
            float.IsPositiveInfinity(_bendRadius) ? "straight" : $"{_bendRadius:0.##}";

        [ShowIf(nameof(HasSelection))]
        [ShowInInspector, ReadOnly, LabelText("Max Safe Width"), SuffixLabel("units", true)]
        [Tooltip("Widest cross-section this bend can take before the inner edge folds through itself.")]
        private string MaxSafeWidthLabel
        {
            get
            {
                float max = GlassConveyorFitter.MaxSafeWidth(_bendRadius);
                return float.IsPositiveInfinity(max) ? "unlimited" : $"{max:0.##}";
            }
        }

        [ShowIf(nameof(IsTooWideForBend))]
        [InfoBox("The tunnel is wider than this bend can take, so the inner edge folds through the centre " +
                 "and the mesh looks smeared. Fix it one of these ways: press Match Road Width (or lower " +
                 "Width Scale) until Tunnel Width is under Max Safe Width; or drag an end handle so the " +
                 "stretch no longer covers the tight turn.", InfoMessageType.Warning)]
        [ShowInInspector, HideLabel, DisplayAsString]
        private string BendWarning => " ";

        [ShowIf(nameof(HasSelection))]
        [ShowInInspector, LabelText("Depth Offset"), SuffixLabel("units toward camera", true)]
        [Tooltip("Lift toward the camera (+Z). 0 = the road's own depth. Raise it only if the glass " +
                 "z-fights the road or needs to draw over the cars (they sit at 0.3).")]
        private float DepthOffset
        {
            get => Entry?.depthOffset ?? 0f;
            set
            {
                var entry = Entry;
                if (entry == null || Mathf.Approximately(entry.depthOffset, value)) return;

                Undo.RecordObject(_context, "Set Conveyor Depth Offset");
                entry.depthOffset = value;
                EditorUtility.SetDirty(_context);
                Refit();
            }
        }

        [ShowIf(nameof(HasSelection))]
        [ShowInInspector, ReadOnly, LabelText("Edge Gap"), SuffixLabel("units each side", true)]
        [Tooltip("How far the tunnel's edge sits from the road's edge. 0 = the edges line up. " +
                 "Positive = the tunnel overhangs the road; negative = it is inset.")]
        private string EdgeGapLabel
        {
            get
            {
                float road = MeasureRoadWidth();
                if (road <= 0f) return "road width unknown";

                float gap = (TunnelWidth - road) * 0.5f;
                return Mathf.Abs(gap) < 0.005f ? "0 (aligned)" : $"{gap:+0.###;-0.###}";
            }
        }

        [ShowIf(nameof(IsExtrudedMode))]
        [ShowInInspector, ReadOnly, LabelText("Mesh Pivot Offset"), SuffixLabel("units", true)]
        [Tooltip("How far the art's cross-section centre sits from its own origin. Fit cancels this " +
                 "automatically, so it is shown only to explain what the art needed correcting for.")]
        private string MeshPivotLabel
        {
            get
            {
                if (_selected == null) return "-";
                float centre = _selected.AuthoredCenterX;
                return Mathf.Abs(centre) < 0.0005f ? "0 (centred)" : $"{centre:0.###} (auto-corrected)";
            }
        }

        [ShowIf(nameof(HasSelection))]
        [ShowInInspector, LabelText("Lateral Offset"), SuffixLabel("units across road", true)]
        [Tooltip("Sideways nudge. Leave at 0 — Fit already centres the art on the road.")]
        private float LateralOffset
        {
            get => Entry?.lateralOffset ?? 0f;
            set
            {
                var entry = Entry;
                if (entry == null || Mathf.Approximately(entry.lateralOffset, value)) return;

                Undo.RecordObject(_context, "Set Conveyor Lateral Offset");
                entry.lateralOffset = value;
                EditorUtility.SetDirty(_context);
                Refit();
            }
        }

        [ShowIf(nameof(HasSelection))]
        [Button("Match Road Width")]
        private void MatchRoadWidth()
        {
            var entry = Entry;
            if (entry == null || _selected == null) return;

            float roadWidth = MeasureRoadWidth();
            if (roadWidth <= 0f)
            {
                Debug.LogWarning("[GlassConveyorDataWindow] Could not read the road width.");
                return;
            }

            float scale = _selected.WidthScaleFor(roadWidth);
            if (scale <= 0f)
            {
                Debug.LogWarning("[GlassConveyorDataWindow] The tunnel mesh has no measurable width.");
                return;
            }

            WidthScale = scale;
        }

        // The road's full width is its PathGenerator size (PathGenerator lays vertices at +/- fullSize * 0.5)
        // times the spline point size, and PathTrack.Setup pins every road point to size 1.
        private float MeasureRoadWidth()
        {
            if (_context == null) return 0f;

            foreach (var path in _context.Paths)
            {
                if (path?.PathGenerator != null) return path.PathGenerator.size;
            }
            return 0f;
        }

        [Title("Fit"), ShowIf(nameof(HasSelection))]
        [InfoBox("Drag the green (start) and orange (end) balls directly in the Scene view — no need to " +
                 "select them or switch to the Move tool. Fit re-projects both onto the road, spaces the " +
                 "nodes evenly and takes each node's orientation from the road.")]
        [Button(ButtonSizes.Large), GUIColor(0.5f, 0.85f, 0.5f)]
        private void FitToPath() => Refit();

        [ShowIf(nameof(HasSelection)), HorizontalGroup("nav")]
        [Button("Select Start Handle")]
        private void SelectStart()
        {
            var entry = Entry;
            if (entry?.startHandle != null) Selection.activeGameObject = entry.startHandle.gameObject;
        }

        [ShowIf(nameof(HasSelection)), HorizontalGroup("nav")]
        [Button("Select End Handle")]
        private void SelectEnd()
        {
            var entry = Entry;
            if (entry?.endHandle != null) Selection.activeGameObject = entry.endHandle.gameObject;
        }

        [ShowIf(nameof(HasSelection))]
        [Button("Frame in Scene")]
        private void Frame() => SceneView.FrameLastActiveSceneView();

        [Title("Nodes (read-only — derived from the road)"), ShowIf(nameof(HasSelection))]
        [ShowInInspector, ReadOnly, LabelText("Node Positions"), ListDrawerSettings(ShowFoldout = false)]
        private List<Vector3> NodePositions => _nodeBuffer;

        private bool HasSelection => _selected != null;

        private GlassConveyorEntry Entry =>
            _context != null && _selected != null ? _context.GetGlassConveyorEntry(_selected) : null;

        // Cached between frames: reading these lazily inside the drawn properties would re-measure the whole
        // road on every repaint.
        private (float start, float end, float span) _window;
        private float _bendRadius = float.PositiveInfinity;
        private GlassConveyorFitter.SectionReport _section;

        private bool IsTooWideForBend =>
            HasSelection && TunnelWidth > GlassConveyorFitter.MaxSafeWidth(_bendRadius);

        private bool IsExtrudedMode => HasSelection && !_selected.UsesTube;

        // Only meaningful for extruded art; a procedural tube has no channel mesh to judge.
        private bool IsSectionUnsuitable =>
            IsExtrudedMode && _section.RingCount > 0 && !_section.IsExtrudable;

        private void Refit()
        {
            var entry = Entry;
            if (_context == null || entry == null) return;

            _service.Refit(_context, entry);
            RebuildBuffer();
            Repaint();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            SyncSelection();
        }

        // Resolve selection BETWEEN frames only: mutating the visible-member set or the node buffer count
        // during a draw makes IMGUI's Layout and Repaint passes disagree on control count.
        private void SyncSelection()
        {
            EnsureContext();
            var current = ResolveSelected();
            if (current != _selected)
            {
                _selected = current;
            }
            RebuildBuffer();
        }

        private GlassConveyorView ResolveSelected()
        {
            if (_context == null || Selection.activeGameObject == null) return null;
            var conveyor = Selection.activeGameObject.GetComponentInParent<GlassConveyorView>();
            return conveyor != null && _context.IndexOf(conveyor) >= 0 ? conveyor : null;
        }

        private void RebuildBuffer()
        {
            _nodeBuffer.Clear();
            _window = default;
            _bendRadius = float.PositiveInfinity;
            _section = default;

            var entry = Entry;
            if (_context == null || entry == null || !entry.IsValid) return;

            _section = _selected.InspectSection();

            if (_service.TryGetWindow(_context, entry, out double start, out double end))
            {
                var road = new RoadSampler(_context.Paths);
                _window = ((float)start, (float)end,
                    (float)GlassConveyorFitter.SpanOf(road, start, end));
                _bendRadius = GlassConveyorFitter.MinBendRadius(road, start, end);
            }

            SplineComputer spline = _selected.TunnelSpline;
            if (spline == null) return;

            foreach (SplinePoint point in spline.GetPoints())
            {
                _nodeBuffer.Add(point.position);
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

        // Unity message: fires between frames, so resyncing selection-dependent state here is safe.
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
