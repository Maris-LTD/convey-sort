using System.Collections.Generic;
using BallSort.Gameplay;
using BallSort.MapTool.Modifiers;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    public class ChainedAuthoringService : IChainedAuthoringService
    {
        private const int MinSegments = 2;
        private const int MaxSegments = 4;

        private readonly IMoverAuthoringService _moverService = new MoverAuthoringService();

        public int NextFreeGroupId(MapAuthoringContext context)
        {
            var used = new HashSet<int>();
            if (context == null) return 0;

            foreach (var entry in context.Holders)
            {
                if (entry?.movers == null) continue;
                foreach (var mover in entry.movers)
                {
                    var chained = mover?.FirstModifier<ChainedMoverConfig>();
                    if (chained != null) used.Add(chained.groupId);
                }
            }

            int id = 0;
            while (used.Contains(id)) id++;
            return id;
        }

        public bool Chain(MapAuthoringContext context, IReadOnlyList<MoverRef> targets, out string error)
        {
            error = null;

            if (context == null || targets == null || targets.Count == 0)
            {
                error = "Chưa chọn ball nào.";
                return false;
            }

            var holderView = targets[0].holder;
            foreach (var target in targets)
            {
                if (target.holder == holderView) continue;
                error = "Một cụm Chained phải nằm trọn trong MỘT Park.";
                return false;
            }

            var entry = context.GetHolderEntry(holderView);
            if (entry == null)
            {
                error = "Holder không thuộc map hiện tại.";
                return false;
            }

            int width = entry.modifier != null
                ? entry.modifier.HolderSize.x
                : HolderModifierConfig.DefaultHolderSize.x;
            int capacity = entry.modifier != null
                ? entry.modifier.MoverCapacity(holderView.SlotCount)
                : holderView.SlotCount;

            if (width <= 0 || capacity < 0)
            {
                error = "Holder này không có lưới hàng cố định nên không dùng được cụm Chained.";
                return false;
            }

            // Holder xếp đáy: slot thật = offset + index trong list movers.
            int offset = capacity - Mathf.Min(entry.movers.Count, capacity);

            var rows = new SortedDictionary<int, List<int>>();
            foreach (var target in targets)
            {
                if (target.index < 0 || target.index >= entry.movers.Count) continue;

                int row = (offset + target.index) / width;
                if (!rows.TryGetValue(row, out var indices))
                {
                    indices = new List<int>();
                    rows[row] = indices;
                }
                if (!indices.Contains(target.index)) indices.Add(target.index);
            }

            if (rows.Count < MinSegments || rows.Count > MaxSegments)
            {
                error = $"Cụm phải gồm {MinSegments}..{MaxSegments} hàng (đang chọn {rows.Count}).";
                return false;
            }

            int previousRow = -1;
            foreach (var row in rows)
            {
                if (row.Value.Count != width)
                {
                    error = $"Hàng {row.Key} mới chọn {row.Value.Count}/{width} ball — phải chọn trọn hàng.";
                    return false;
                }

                if (previousRow >= 0 && row.Key != previousRow + 1)
                {
                    error = "Các hàng trong cụm phải liền kề nhau.";
                    return false;
                }
                previousRow = row.Key;
            }

            int groupId = NextFreeGroupId(context);

            Undo.RecordObject(context, "Chain Movers");
            int order = 0;
            foreach (var row in rows)
            {
                foreach (int index in row.Value)
                {
                    entry.movers[index].AddOrReplaceModifier(
                        new ChainedMoverConfig { groupId = groupId, order = order });
                }
                order++;
            }
            EditorUtility.SetDirty(context);

            _moverService.RefreshPreviews(context, holderView);
            return true;
        }

        public bool Unchain(MapAuthoringContext context, IReadOnlyList<MoverRef> targets)
        {
            if (context == null || targets == null || targets.Count == 0) return false;

            Undo.RecordObject(context, "Unchain Movers");

            bool removed = false;
            var holders = new HashSet<HolderView>();

            foreach (var target in targets)
            {
                var entry = context.GetHolderEntry(target.holder);
                if (entry == null || target.index < 0 || target.index >= entry.movers.Count) continue;

                if (!entry.movers[target.index].RemoveModifier(MechanicType.Chained)) continue;

                removed = true;
                holders.Add(target.holder);
            }

            if (!removed) return false;

            EditorUtility.SetDirty(context);
            foreach (var holder in holders) _moverService.RefreshPreviews(context, holder);
            return true;
        }
    }
}
