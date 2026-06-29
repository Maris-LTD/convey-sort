using UnityEditor;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.UIElements;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Floating, collapsible Scene overlay showing the map's step-difficulty estimate (step max / average /
    /// min and road pressure). Polls the scene so it tracks edits live. Continue holders are excluded.
    /// </summary>
    [Overlay(typeof(SceneView), "maptool-step-metrics", "Step Metrics", true)]
    public class MapStepMetricsOverlay : Overlay
    {
        private VisualElement _list;

        public override VisualElement CreatePanelContent()
        {
            var root = new VisualElement { style = { minWidth = 190 } };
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

            var m = MapStepMetrics.Compute(context);
            _list.Add(new Label($"Step max:      {m.stepMax}"));
            _list.Add(new Label($"Step tb:       {m.stepAverage}"));
            _list.Add(new Label($"Step min:      {m.stepMin}"));
            _list.Add(new Label($"Road pressure: {m.roadPressure:0.00}"));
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
