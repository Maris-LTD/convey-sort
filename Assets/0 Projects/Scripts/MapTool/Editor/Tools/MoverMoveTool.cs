using BallSort.Gameplay;
using UnityEditor;
using UnityEditor.EditorTools;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Scene tool to rearrange mover rows: click a mover to pick its row, then click another mover to swap
    /// the two rows, or click a holder body to move the picked row onto it (Esc cancels). Only consumes clicks
    /// once a source is picked, so normal selection still works. Delegates data edits to <see cref="IMoverMoveService"/>.
    /// </summary>
    [EditorTool("Move Mover Row (Map)")]
    public class MoverMoveTool : EditorTool
    {
        private const int RowSize = 2;
        private const float NearestHolderRadius = 1.5f; // max distance a drop click may be from a holder center
        private static readonly Color LineColor = new(0.5f, 0.85f, 1f);

        private readonly IMoverMoveService _service = new MoverMoveService();

        private MapAuthoringContext _context;
        private HolderView _source;
        private int _row;
        private Vector3 _sourcePos;
        private string _status;

        [MenuItem("VcGame/Map Tool/Move Mover Tool")]
        private static void Activate() => ToolManager.SetActiveTool<MoverMoveTool>();

        public override GUIContent toolbarIcon => EditorGUIUtility.IconContent("MoveTool");

        public override void OnToolGUI(EditorWindow window)
        {
            if (window is not SceneView sceneView) return;
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                if (_source != null) Reset();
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

            var picked = HandleUtility.PickGameObject(e.mousePosition, false);

            if (_source == null)
            {
                var preview = picked != null ? picked.GetComponentInParent<MoverPreview>() : null;
                if (preview == null) return; // not a mover — leave default selection alone

                var holder = preview.GetComponentInParent<HolderView>();
                var entry = holder != null ? _context.GetHolderEntry(holder) : null;
                if (entry == null || entry.isContinue) return;

                _source = holder;
                _row = preview.index / RowSize;
                _sourcePos = preview.transform.position;
                _status = null;
                e.Use();
                return;
            }

            // Click a mover B -> swap row A with row B (same holder or another).
            var bPreview = picked != null ? picked.GetComponentInParent<MoverPreview>() : null;
            if (bPreview != null)
            {
                var bHolder = bPreview.GetComponentInParent<HolderView>();
                var bEntry = bHolder != null ? _context.GetHolderEntry(bHolder) : null;
                if (bEntry == null || bEntry.isContinue || _context.IndexOf(bHolder) < 0)
                {
                    _status = "Can't swap with that mover";
                    return;
                }
                e.Use();
                if (_service.SwapRows(_context, _source, _row, bHolder, bPreview.index / RowSize)) Reset();
                else _status = "Can't swap (same row or no room)";
                return;
            }

            // Click a holder body/empty -> move row A onto it (top of stack).
            var target = ResolveTargetHolder(picked, e.mousePosition);
            if (target == null)
            {
                _status = "Click a mover to swap or a holder to move (Esc to cancel)";
                return; // keep the source picked so a misclick doesn't cancel it
            }

            e.Use();
            if (target == _source)
            {
                _status = "Same holder — click a mover to swap, or another holder";
                return;
            }
            if (_service.MoveRow(_context, _source, _row, target))
            {
                Reset();
            }
            else
            {
                _status = "Target is full — no room for the row";
            }
        }

        private void HandleCancel(Event e)
        {
            if (_source != null && e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
            {
                Reset();
                e.Use();
            }
        }

        private void DrawOverlay(SceneView sceneView)
        {
            if (_source == null) return;

            Ray ray = HandleUtility.GUIPointToWorldRay(Event.current.mousePosition);
            var plane = new Plane(Vector3.forward, new Vector3(0f, 0f, _sourcePos.z));
            Vector3 to = plane.Raycast(ray, out float dist) ? ray.GetPoint(dist) : _sourcePos;

            Handles.color = LineColor;
            Handles.DrawDottedLine(_sourcePos, to, 4f);
            Handles.DrawWireDisc(_sourcePos, Vector3.forward, 0.18f);
            Handles.Label(_sourcePos + Vector3.up * 0.4f,
                _status ?? "Click a mover to swap rows, or a holder to move (Esc to cancel)");

            sceneView.Repaint(); // keep the line following the cursor
        }

        // Holder bodies are often not pickable (thin/transparent frame), so fall back to the registered
        // holder nearest the click on the source's plane — clicking a mover, the body, or just near it all work.
        private HolderView ResolveTargetHolder(GameObject picked, Vector2 mousePos)
        {
            var hit = picked != null ? picked.GetComponentInParent<HolderView>() : null;
            if (hit != null && _context.IndexOf(hit) >= 0)
            {
                var hitEntry = _context.GetHolderEntry(hit);
                if (hitEntry != null && !hitEntry.isContinue) return hit;
            }

            Ray ray = HandleUtility.GUIPointToWorldRay(mousePos);
            var plane = new Plane(Vector3.forward, new Vector3(0f, 0f, _sourcePos.z));
            if (!plane.Raycast(ray, out float dist)) return null;
            Vector2 click = ray.GetPoint(dist);

            HolderView best = null;
            float bestSq = NearestHolderRadius * NearestHolderRadius;
            foreach (var entry in _context.Holders)
            {
                if (entry?.view == null || entry.isContinue) continue;
                float sq = ((Vector2)entry.view.transform.position - click).sqrMagnitude;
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
            _source = null;
            _row = 0;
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
