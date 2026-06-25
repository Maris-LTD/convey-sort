using UnityEditor;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.UIElements;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Floating, collapsible Scene overlay listing per-color totals: a swatch, color id, mover count, and the
    /// sum of the second ('b') numbers from the a/b group labels. Polls the scene so it tracks edits live.
    /// </summary>
    [Overlay(typeof(SceneView), "maptool-mover-color-totals", "Mover Color Totals", true)]
    public class MoverColorTotalsOverlay : Overlay
    {
        private VisualElement _list;

        public override VisualElement CreatePanelContent()
        {
            var root = new VisualElement { style = { minWidth = 170 } };
            _list = new VisualElement();
            root.Add(_list);

            Rebuild();
            root.schedule.Execute(Rebuild).Every(500);
            return root;
        }

        private void Rebuild()
        {
            if (_list == null) return;
            _list.Clear();

            var context = ResolveContext();
            if (context == null)
            {
                _list.Add(new Label("No MapAuthoringContext in scene."));
                return;
            }

            var totals = MoverColorTotals.Compute(context);
            if (totals.Count == 0)
            {
                _list.Add(new Label("No movers."));
                return;
            }

            foreach (var t in totals) _list.Add(Row(t));
        }

        private static VisualElement Row(ColorTotal t)
        {
            var row = new VisualElement
            {
                style = { flexDirection = FlexDirection.Row, alignItems = Align.Center, marginBottom = 2 },
            };

            var swatch = new VisualElement
            {
                style =
                {
                    width = 14, height = 14, marginRight = 6,
                    backgroundColor = t.color,
                    borderTopWidth = 1, borderBottomWidth = 1, borderLeftWidth = 1, borderRightWidth = 1,
                    borderTopColor = Color.black, borderBottomColor = Color.black,
                    borderLeftColor = Color.black, borderRightColor = Color.black,
                },
            };

            row.Add(swatch);
            row.Add(new Label($"#{t.colorId}    x{t.moverCount}    Σb {t.secondSum}"));
            return row;
        }

        private static MapAuthoringContext ResolveContext()
        {
#if UNITY_2023_1_OR_NEWER
            return Object.FindFirstObjectByType<MapAuthoringContext>();
#else
            return Object.FindObjectOfType<MapAuthoringContext>();
#endif
        }
    }
}
