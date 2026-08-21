using BallSort.Gameplay;
using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    [EditorTool("Swap Holders (Map)")]
    public class HolderSwapTool : EditorTool
    {
        private const float PickRadiusPixels = 45f;
        private static readonly Color LineColor = new(1f, 0.82f, 0.35f);

        private readonly IHolderSwapService _service = new HolderSwapService();

        private MapAuthoringContext _context;
        private HolderView _first;
        private string _status;

        [MenuItem("VcGame/Map Tool/Swap Holders Tool")]
        private static void Activate() => ToolManager.SetActiveTool<HolderSwapTool>();

        public override GUIContent toolbarIcon => EditorGUIUtility.IconContent("RotateTool");

        public override void OnToolGUI(EditorWindow window)
        {
            if (window is not SceneView sceneView) return;
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                if (_first != null) Reset();
                return;
            }

            ResolveContext();
            if (_context == null) return;

            HandleClick(Event.current);
            HandleCancel(Event.current);
            DrawOverlay(sceneView);
        }

        private void HandleClick(Event e)
        {
            if (e.type != EventType.MouseDown || e.button != 0) return;

            var holder = ResolveHolder(e.mousePosition);

            if (_first == null)
            {
                if (holder == null) return;
                _first = holder;
                _status = null;
                e.Use();
                return;
            }

            if (holder == null)
            {
                _status = "Click another holder to swap (Esc to cancel)";
                return;
            }

            if (holder == _first)
            {
                _status = "Same holder — pick a different one";
                return;
            }

            e.Use();
            if (_service.Swap(_context, _first, holder)) Reset();
            else _status = "Can't swap those holders";
        }

        private void HandleCancel(Event e)
        {
            if (_first != null && e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
            {
                Reset();
                e.Use();
            }
        }

        private void DrawOverlay(SceneView sceneView)
        {
            var hovered = NearestHolder(Event.current.mousePosition);

            Handles.color = LineColor;
            if (hovered != null && hovered != _first)
            {
                Handles.DrawWireDisc(hovered.transform.position, Vector3.forward, 0.35f);
            }

            if (_first == null)
            {
                if (hovered != null)
                {
                    Handles.Label(hovered.transform.position + Vector3.up * 0.6f,
                        $"Swap: pick {hovered.name}");
                }
                sceneView.Repaint();
                return;
            }

            Vector3 from = _first.transform.position;
            Vector3 to = hovered != null ? hovered.transform.position : MouseOnPlane(from.z);

            Handles.DrawDottedLine(from, to, 4f);
            Handles.DrawWireDisc(from, Vector3.forward, 0.4f);
            Handles.Label(from + Vector3.up * 0.6f,
                _status ?? "Click the second holder to swap (Esc to cancel)");

            sceneView.Repaint();
        }

        private static Vector3 MouseOnPlane(float z)
        {
            Ray ray = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);
            var plane = new Plane(Vector3.forward, new Vector3(0f, 0f, z));
            return plane.Raycast(ray, out float dist) ? ray.GetPoint(dist) : Vector3.zero;
        }

        private HolderView ResolveHolder(Vector2 mousePosition)
        {
            var picked = HandleUtility.PickGameObject(mousePosition, false);
            var hit = picked != null ? picked.GetComponentInParent<HolderView>() : null;
            if (hit != null && _context.IndexOf(hit) >= 0) return hit;

            return NearestHolder(mousePosition);
        }

        private HolderView NearestHolder(Vector2 mousePosition)
        {
            HolderView best = null;
            float bestSq = PickRadiusPixels * PickRadiusPixels;
            foreach (var entry in _context.Holders)
            {
                if (entry?.view == null) continue;
                Vector2 gui = HandleUtility.WorldToGUIPoint(entry.view.transform.position);
                float sq = (gui - mousePosition).sqrMagnitude;
                if (sq < bestSq)
                {
                    bestSq = sq;
                    best = entry.view;
                }
            }
            return best;
        }

        private void Reset()
        {
            _first = null;
            _status = null;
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
