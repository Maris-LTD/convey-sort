using System.Collections.Generic;
using BallSort.Gameplay;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Scene visualization for glass tunnels: the covered stretch of road, its two handles, and a marker on
    /// every holder the tunnel currently seals. Since the sealed set is auto-detected rather than authored,
    /// this is the only way for the designer to see which parks a drag just captured or released.
    /// </summary>
    public static class MapGlassConveyorGizmoDrawer
    {
        private static readonly Color SpanColor = new(0.45f, 0.85f, 1f);
        private static readonly Color HandleColor = new(1f, 0.85f, 0.3f);
        private static readonly Color SealedColor = new(1f, 0.45f, 0.45f);
        private static readonly Color LabelColor = new(0.7f, 0.95f, 1f);
        private const int SpanSamples = 48;

        // Reused across the draw so a repaint does not allocate per tunnel.
        private static readonly List<(Vector3 position, double distance)> HolderDistances = new();
        private static readonly Vector3[] SpanPoints = new Vector3[SpanSamples];

        [DrawGizmo(GizmoType.NonSelected | GizmoType.Selected | GizmoType.Pickable)]
        private static void DrawGlassConveyorGizmos(MapAuthoringContext context, GizmoType gizmoType)
        {
            var conveyors = context.GlassConveyors;
            if (conveyors == null || conveyors.Count == 0) return;

            var road = new RoadSampler(context.Paths);
            if (!road.IsValid) return;

            // Project every holder once, not once per tunnel per test: Project walks all tracks.
            CacheHolderDistances(context, road);

            for (int i = 0; i < conveyors.Count; i++)
            {
                var entry = conveyors[i];
                if (entry == null || !entry.IsValid) continue;

                double start = road.Project(entry.startHandle.position);
                double end = road.Project(entry.endHandle.position);
                double span = GlassConveyorFitter.SpanOf(road, start, end);

                DrawSpan(road, start, span);
                DrawHandles(entry);
                int sealedCount = DrawSealedHolders(road, start, end);
                DrawLabel(road, start, span, i, entry.requiredCompletions, sealedCount);
            }
        }

        private static void CacheHolderDistances(MapAuthoringContext context, RoadSampler road)
        {
            HolderDistances.Clear();
            var holders = context.Holders;
            if (holders == null) return;

            foreach (var holder in holders)
            {
                if (holder?.view == null) continue;

                Vector3 position = holder.view.transform.position;
                HolderDistances.Add((position, road.Project(position)));
            }
        }

        private static void DrawSpan(RoadSampler road, double start, double span)
        {
            for (int i = 0; i < SpanSamples; i++)
            {
                double distance = start + span * ((double)i / (SpanSamples - 1));
                if (!road.TryEvaluate(distance, out SpanPoints[i])) return;
            }

            Handles.color = SpanColor;
            Handles.DrawAAPolyLine(5f, SpanPoints);
        }

        private static void DrawHandles(GlassConveyorEntry entry)
        {
            Handles.color = HandleColor;
            Handles.DrawWireDisc(entry.startHandle.position, Vector3.forward, 0.22f);
            Handles.DrawWireDisc(entry.endHandle.position, Vector3.forward, 0.22f);
        }

        // Mirrors GlassConveyorManager.SealCoveredHolders so the scene shows the same decision the runtime
        // will make. Returns how many parks the tunnel seals.
        private static int DrawSealedHolders(RoadSampler road, double start, double end)
        {
            Handles.color = SealedColor;
            int count = 0;

            foreach (var (position, distance) in HolderDistances)
            {
                if (!road.Contains(start, end, distance)) continue;

                count++;
                if (road.TryEvaluate(distance, out Vector3 onRoad))
                {
                    Handles.DrawDottedLine(position, onRoad, 3f);
                }
                Handles.DrawWireCube(position, Vector3.one * 0.3f);
            }

            return count;
        }

        private static void DrawLabel(RoadSampler road, double start, double span, int index,
            int requiredCompletions, int sealedCount)
        {
            if (!road.TryEvaluate(start + span * 0.5, out Vector3 mid)) return;

            var style = new GUIStyle(EditorStyles.boldLabel)
            {
                normal = { textColor = LabelColor },
                fontSize = 11,
            };
            Handles.Label(mid + Vector3.up * 0.4f,
                $"GC{index}  need {requiredCompletions}  seals {sealedCount}  len {span:0.##}", style);
        }
    }
}
