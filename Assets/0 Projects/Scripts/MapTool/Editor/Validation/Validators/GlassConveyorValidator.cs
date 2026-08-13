using System.Collections.Generic;
using BallSort.Gameplay;

namespace BallSort.MapTool.Editor.Validation
{
    /// <summary>
    /// Checks every glass tunnel can open and actually seals something. A tunnel needing more completions
    /// than the level has reachable parks never opens, which soft-locks the level.
    /// </summary>
    public class GlassConveyorValidator : IMapValidator
    {
        public string Name => "Glass Conveyor";

        public IEnumerable<ValidationIssue> Validate(MapAuthoringContext context)
        {
            var conveyors = context.GlassConveyors;
            if (conveyors == null || conveyors.Count == 0) yield break;

            var road = new RoadSampler(context.Paths);
            if (!road.IsValid)
            {
                yield return ValidationIssue.Error(
                    "Glass Conveyor: the map has no usable path, so the tunnels cannot be placed.");
                yield break;
            }

            // Sealed parks cannot complete, so they can never feed any tunnel's counter.
            var sealedByAny = new HashSet<int>();
            var windows = new List<(int index, double start, double end, double span, List<int> sealed_)>();

            for (int i = 0; i < conveyors.Count; i++)
            {
                var entry = conveyors[i];
                if (entry == null || !entry.IsValid)
                {
                    yield return ValidationIssue.Error(
                        $"Glass Conveyor {i}: missing its view or one of its Start/End handles. Recreate it.");
                    continue;
                }

                double start = road.Project(entry.startHandle.position);
                double end = road.Project(entry.endHandle.position);
                double span = GlassConveyorFitter.SpanOf(road, start, end);

                var covered = CoveredHolders(context, road, start, end);
                foreach (int h in covered) sealedByAny.Add(h);

                windows.Add((i, start, end, span, covered));
            }

            int totalHolders = 0;
            if (context.Holders != null)
            {
                foreach (var holder in context.Holders)
                {
                    if (holder?.view != null) totalHolders++;
                }
            }

            foreach (var window in windows)
            {
                if (window.span < 0.01)
                {
                    yield return ValidationIssue.Error(
                        $"Glass Conveyor {window.index}: the Start and End handles are at the same spot — " +
                        "drag one along the road to give the tunnel a length.");
                    continue;
                }

                if (window.span >= road.TotalLength - 0.01)
                {
                    yield return ValidationIssue.Error(
                        $"Glass Conveyor {window.index}: covers the entire road ({window.span:0.##}), " +
                        "which seals every park. Shorten it.");
                }

                if (window.sealed_.Count == 0)
                {
                    yield return ValidationIssue.Warning(
                        $"Glass Conveyor {window.index}: covers {window.span:0.##} of road but seals no park — " +
                        "it will block nothing.");
                }

                var entry = conveyors[window.index];

                // SplineMesh places one vertex ring per distinct local-Z level. A long ringless stretch
                // becomes a flat panel over the tunnel's length and cannot follow a bend at all.
                // A procedural tube has no channel mesh, so there is nothing to judge.
                var section = entry.view.UsesTube
                    ? default
                    : entry.view.InspectSection();
                if (section.RingCount > 0 && !section.IsExtrudable)
                {
                    yield return ValidationIssue.Error(
                        $"Glass Conveyor {window.index}: its channel mesh is not an extrudable tunnel " +
                        $"section — {section.MaxRingGapFraction * 100f:0}% of its length has no vertex " +
                        "rings, so that part flattens into a panel and tears open on corners. It needs a " +
                        "mesh with a constant cross-section along local +Z and no end caps.");
                }

                // An extruded profile inverts through its own centreline once half its width reaches the
                // bend radius, which reads as a smeared mesh rather than a tunnel.
                float bendRadius = GlassConveyorFitter.MinBendRadius(road, window.start, window.end);
                float maxSafeWidth = GlassConveyorFitter.MaxSafeWidth(bendRadius);
                float tunnelWidth = entry.view.AuthoredWidth * entry.widthScale;

                if (tunnelWidth > maxSafeWidth)
                {
                    yield return ValidationIssue.Warning(
                        $"Glass Conveyor {window.index}: width {tunnelWidth:0.##} exceeds what its tightest " +
                        $"bend can take ({maxSafeWidth:0.##}, radius {bendRadius:0.##}) — the inner edge will " +
                        "fold through itself. Lower Width Scale or move an end off the turn.");
                }

                // Only parks outside every tunnel can complete and drive the counters.
                int openParks = totalHolders - sealedByAny.Count;
                if (entry.requiredCompletions > openParks)
                {
                    yield return ValidationIssue.Error(
                        $"Glass Conveyor {window.index}: needs {entry.requiredCompletions} completions but only " +
                        $"{openParks} park(s) are reachable at level start — it can never open.");
                }
            }
        }

        private static List<int> CoveredHolders(MapAuthoringContext context, RoadSampler road,
            double start, double end)
        {
            var result = new List<int>();
            var holders = context.Holders;
            if (holders == null) return result;

            for (int i = 0; i < holders.Count; i++)
            {
                var holder = holders[i];
                if (holder?.view == null) continue;

                if (road.Contains(start, end, road.Project(holder.view.transform.position))) result.Add(i);
            }

            return result;
        }
    }
}
