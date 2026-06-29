using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Concrete <see cref="ILevelGeneratorService"/>. Owns the Undo/dirty/preview-refresh side of generation
    /// and delegates the row-mixing math to <see cref="RowRedistributor"/> (SRP). Holders are filled bottom
    /// up; rows are partitioned with the same size the gameplay shuffle uses so authoring matches runtime.
    /// </summary>
    public class LevelGeneratorService : ILevelGeneratorService
    {
        private const int RowSize = 2;

        private readonly IMoverAuthoringService _moverService = new MoverAuthoringService();
        private readonly IPathAuthoringService _pathService = new PathAuthoringService();
        private readonly IHolderAuthoringService _holderService = new HolderAuthoringService();
        private readonly ILightAuthoringService _lightService = new LightAuthoringService();

        public bool Generate(MapAuthoringContext context, IReadOnlyList<int> holderColors, bool superShuffle)
        {
            var holders = CollectHolders(context);
            if (holders.Count == 0)
            {
                Debug.LogError("[LevelGeneratorService] No holders to generate into.");
                return false;
            }
            if (holderColors == null || holderColors.Count == 0)
            {
                Debug.LogError("[LevelGeneratorService] No colors supplied.");
                return false;
            }
            if (holderColors.Count > holders.Count)
            {
                Debug.LogError($"[LevelGeneratorService] {holderColors.Count} colors but only {holders.Count} holders.");
                return false;
            }

            Undo.RecordObject(context, "Generate Level");

            foreach (var entry in holders) entry.movers.Clear();

            var fillSet = PickRandom(holders, holderColors.Count);
            for (int i = 0; i < fillSet.Count; i++) FillHolder(fillSet[i], holderColors[i]);

            RedistributeRows(holders, superShuffle);

            EditorUtility.SetDirty(context);
            _moverService.RefreshAll(context);
            return true;
        }

        public bool ShuffleRows(MapAuthoringContext context, bool superShuffle)
        {
            var holders = CollectHolders(context);
            if (holders.Count == 0) return false;

            Undo.RecordObject(context, "Shuffle Rows");
            RedistributeRows(holders, superShuffle);
            EditorUtility.SetDirty(context);
            _moverService.RefreshAll(context);
            return true;
        }

        public bool ClearAll(MapAuthoringContext context)
        {
            if (context == null) return false;

            Undo.RecordObject(context, "Clear All Movers");
            bool any = false;
            foreach (var entry in context.Holders)
            {
                if (entry?.movers == null || entry.movers.Count == 0) continue;
                entry.movers.Clear();
                any = true;
            }
            if (!any) return false;

            EditorUtility.SetDirty(context);
            _moverService.RefreshAll(context);
            return true;
        }

        public bool ClearMap(MapAuthoringContext context)
        {
            if (context == null) return false;

            bool any = false;
            foreach (var entry in context.Holders.ToList())
            {
                if (entry?.view == null) continue;
                _holderService.DeleteHolder(context, entry.view);
                any = true;
            }
            foreach (var path in context.Paths.ToList())
            {
                if (path == null) continue;
                _pathService.DeletePath(context, path);
                any = true;
            }
            if (context.LightView != null)
            {
                _lightService.Remove(context);
                any = true;
            }

            if (any) EditorUtility.SetDirty(context);
            return any;
        }

        private static void FillHolder(HolderEntry entry, int colorId)
        {
            int capacity = entry.view.SlotCount;
            for (int i = 0; i < capacity; i++) entry.movers.Add(new MoverEntry(colorId));
        }

        private static void RedistributeRows(List<HolderEntry> holders, bool superShuffle)
        {
            var rows = new List<HolderRow>();
            var slotCounts = new int[holders.Count];

            for (int hi = 0; hi < holders.Count; hi++)
            {
                slotCounts[hi] = holders[hi].view.SlotCount;
                var movers = holders[hi].movers;
                for (int i = 0; i < movers.Count; i += RowSize)
                {
                    var row = new List<MoverEntry>(RowSize);
                    for (int j = 0; j < RowSize && i + j < movers.Count; j++) row.Add(movers[i + j]);
                    rows.Add(new HolderRow(row, hi));
                }
            }

            var result = RowRedistributor.Redistribute(rows, slotCounts, superShuffle);
            for (int hi = 0; hi < holders.Count; hi++)
            {
                holders[hi].movers.Clear();
                holders[hi].movers.AddRange(result[hi]);
            }
        }

        // Continue holders are spawned only on 'continue' (often overlapping a normal holder), so the
        // generator never fills, sources or targets them — it would inject illegal movers and visually
        // stack a second mover onto a normal holder's slot.
        private static List<HolderEntry> CollectHolders(MapAuthoringContext context)
        {
            var list = new List<HolderEntry>();
            if (context == null) return list;
            foreach (var entry in context.Holders)
            {
                if (entry?.view != null && !entry.isContinue) list.Add(entry);
            }
            return list;
        }

        private static List<HolderEntry> PickRandom(List<HolderEntry> source, int count)
        {
            var pool = new List<HolderEntry>(source);
            for (int i = 0; i < count && i < pool.Count; i++)
            {
                int j = Random.Range(i, pool.Count);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }
            return pool.GetRange(0, count);
        }
    }
}
