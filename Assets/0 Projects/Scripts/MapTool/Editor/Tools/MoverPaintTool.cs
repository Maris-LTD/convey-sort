using BallSort.Gameplay;
using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Scene "paint" tool: click a mover to stamp the brush configured in <see cref="MoverPaintWindow"/>
    /// (color and/or modifier) onto it — one mover per click. Only consumes clicks that hit a mover, so normal
    /// selection still works elsewhere. Delegates the data edit to <see cref="IMoverPaintService"/>.
    /// </summary>
    [EditorTool("Paint Mover (Map)")]
    public class MoverPaintTool : EditorTool
    {
        private static readonly Color RingColor = new(1f, 0.85f, 0.4f);

        private readonly IMoverPaintService _service = new MoverPaintService();
        private MapAuthoringContext _context;
        private string _status;

        [MenuItem("VcGame/Map Tool/Paint Mover Tool")]
        private static void Activate() => ToolManager.SetActiveTool<MoverPaintTool>();

        public override GUIContent toolbarIcon => EditorGUIUtility.IconContent("Grid.PaintTool");

        public override void OnActivated() => MoverPaintWindow.Open();

        public override void OnToolGUI(EditorWindow window)
        {
            if (window is not SceneView sceneView) return;
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            ResolveContext();
            if (_context == null) return;

            HandleClick(Event.current);
            DrawOverlay(sceneView);
        }

        private void HandleClick(Event e)
        {
            if (e.type != EventType.MouseDown || e.button != 0) return;

            var picked = HandleUtility.PickGameObject(e.mousePosition, false);
            var preview = picked != null ? picked.GetComponentInParent<MoverPreview>() : null;
            if (preview == null) return; // not a mover — leave default selection alone

            var holder = preview.GetComponentInParent<HolderView>();
            if (holder == null || _context.IndexOf(holder) < 0) return;

            var brushWindow = MoverPaintWindow.Opened;
            if (brushWindow == null)
            {
                _status = "Open the Mover Paint window to set a brush.";
                MoverPaintWindow.Open();
                return;
            }

            e.Use();
            _status = _service.Paint(_context, holder, preview.index, brushWindow.CurrentBrush)
                ? null
                : "Can't paint this mover";
        }

        private void DrawOverlay(SceneView sceneView)
        {
            Ray ray = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);
            var plane = new Plane(Vector3.forward, Vector3.zero);
            if (plane.Raycast(ray, out float dist))
            {
                Vector3 at = ray.GetPoint(dist);
                Handles.color = RingColor;
                Handles.DrawWireDisc(at, Vector3.forward, 0.18f);
                Handles.Label(at + Vector3.up * 0.4f, _status ?? "Click a mover to paint");
            }
            sceneView.Repaint();
        }

        private void ResolveContext()
        {
            if (_context != null) return;
#if UNITY_2023_1_OR_NEWER
            _context = Object.FindFirstObjectByType<MapAuthoringContext>();
#else
            _context = Object.FindObjectOfType<MapAuthoringContext>();
#endif
        }
    }
}
