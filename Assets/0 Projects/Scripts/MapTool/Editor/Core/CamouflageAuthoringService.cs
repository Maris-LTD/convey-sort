using System.Collections.Generic;
using BallSort.Gameplay;
using BallSort.MapTool.Modifiers;
using UnityEditor;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Concrete <see cref="ICamouflageAuthoringService"/>. Camo ball mang chính màu ngụy trang trong
    /// <see cref="MoverEntry.colorId"/>, nên mọi phép đếm ở đây đều gom theo colorId của ball và chỉ tách
    /// camo/thường bằng sự có mặt của <see cref="CamouflageConfig"/>.
    /// </summary>
    public class CamouflageAuthoringService : ICamouflageAuthoringService
    {
        private const string UndoEdit = "Edit Camouflage Reveals";

        public Dictionary<int, int> CountCamoBallsByColor(MapAuthoringContext context)
            => CountBalls(context, mover => IsCamo(mover));

        public Dictionary<int, int> CountOrdinaryBallsByColor(MapAuthoringContext context)
            => CountBalls(context, mover => !IsCamo(mover) && !IsStar(mover));

        private static Dictionary<int, int> CountBalls(MapAuthoringContext context,
            System.Func<MoverEntry, bool> predicate)
        {
            var counts = new Dictionary<int, int>();
            if (context == null) return counts;

            foreach (var entry in context.Holders)
            {
                if (entry?.movers == null) continue;
                foreach (var mover in entry.movers)
                {
                    if (mover == null || mover.colorId < 0 || !predicate(mover)) continue;

                    Add(counts, mover.colorId);
                }
            }
            return counts;
        }

        public void RebuildGroups(MapAuthoringContext context)
        {
            if (context == null) return;

            var camoCounts = CountCamoBallsByColor(context);

            Undo.RecordObject(context, UndoEdit);

            foreach (var colorId in camoCounts.Keys)
            {
                context.RegisterCamouflageGroup(new CamouflageGroupEntry(colorId));
            }

            // Xoá group mồ côi (màu không còn camo ball nào). Gom khoá trước rồi mới xoá để không sửa
            // list đang duyệt.
            var orphans = new List<int>();
            foreach (var group in context.CamouflageGroups)
            {
                if (group != null && !camoCounts.ContainsKey(group.camoColorId)) orphans.Add(group.camoColorId);
            }
            foreach (var colorId in orphans) context.UnregisterCamouflageGroup(colorId);

            EditorUtility.SetDirty(context);
        }

        public void SyncRevealCount(MapAuthoringContext context, int camoColorId)
        {
            if (context == null) return;

            var group = context.GetCamouflageGroup(camoColorId);
            if (group == null) return;

            CountCamoBallsByColor(context).TryGetValue(camoColorId, out int target);

            Undo.RecordObject(context, UndoEdit);
            Resize(group, target);
            EditorUtility.SetDirty(context);
        }

        public void SyncAllRevealCounts(MapAuthoringContext context)
        {
            if (context == null) return;

            var camoCounts = CountCamoBallsByColor(context);

            Undo.RecordObject(context, UndoEdit);
            foreach (var group in context.CamouflageGroups)
            {
                if (group == null) continue;
                camoCounts.TryGetValue(group.camoColorId, out int target);
                Resize(group, target);
            }
            EditorUtility.SetDirty(context);
        }

        // Entry mới mặc định mang chính màu camo: một giá trị hợp lệ, designer đổi sau. Để 0 sẽ âm thầm
        // biến thành màu 0 và validator không bắt được vì nó vẫn là màu hợp lệ.
        private static void Resize(CamouflageGroupEntry group, int target)
        {
            group.reveals ??= new List<BallRevealEntry>();

            while (group.reveals.Count > target) group.reveals.RemoveAt(group.reveals.Count - 1);
            while (group.reveals.Count < target) group.reveals.Add(new BallRevealEntry(group.camoColorId));
        }

        public void FillRange(MapAuthoringContext context, int camoColorId, int start, int count, int colorId)
        {
            if (context == null || count <= 0) return;

            var group = context.GetCamouflageGroup(camoColorId);
            if (group?.reveals == null) return;

            Undo.RecordObject(context, UndoEdit);
            for (int i = start; i < start + count && i < group.reveals.Count; i++)
            {
                if (i < 0) continue;
                group.reveals[i] ??= new BallRevealEntry(colorId);
                group.reveals[i].colorId = colorId;
            }
            EditorUtility.SetDirty(context);
        }

        public RevealTotals ComputePostRevealTotals(MapAuthoringContext context)
        {
            var normal = new Dictionary<int, int>();
            var star = new Dictionary<int, int>();
            if (context == null) return new RevealTotals(normal, star);

            foreach (var entry in context.Holders)
            {
                if (entry?.movers == null) continue;
                foreach (var mover in entry.movers)
                {
                    if (mover == null || mover.colorId < 0 || IsCamo(mover)) continue;
                    Add(IsStar(mover) ? star : normal, mover.colorId);
                }
            }

            // Camo ball KHÔNG tính vào màu camo mà tính vào màu nó sẽ lộ ra — và vào đúng rổ theo
            // mechanic được cấu hình, vì reveal ra Star nghĩa là ball đó chuyển sang nhóm Star holder.
            foreach (var group in context.CamouflageGroups)
            {
                if (group?.reveals == null) continue;
                foreach (var reveal in group.reveals)
                {
                    if (reveal == null || reveal.colorId < 0) continue;
                    Add(reveal.mechanicType == MechanicType.Star ? star : normal, reveal.colorId);
                }
            }

            return new RevealTotals(normal, star);
        }

        private static void Add(Dictionary<int, int> counts, int colorId)
        {
            counts[colorId] = (counts.TryGetValue(colorId, out int n) ? n : 0) + 1;
        }

        public int ResolveHolderCapacity(MapAuthoringContext context, out bool mixedCapacities)
        {
            mixedCapacities = false;
            if (context == null) return -1;

            int resolved = -1;
            foreach (var entry in context.Holders)
            {
                if (entry?.view == null) continue;
                if (IsStarHolder(entry)) continue; // sức chứa riêng, đếm ở ResolveStarHolderCapacity

                int capacity = HolderCapacity.Max(entry, entry.view);
                if (capacity == int.MaxValue) continue; // Tunnel: hàng đợi vô hạn, không dùng để chia block

                if (resolved < 0) resolved = capacity;
                else if (resolved != capacity) mixedCapacities = true;
            }
            return resolved;
        }

        public int ResolveStarHolderCapacity(MapAuthoringContext context)
        {
            if (context == null) return -1;

            foreach (var entry in context.Holders)
            {
                if (entry?.view == null || !IsStarHolder(entry)) continue;

                int capacity = HolderCapacity.Max(entry, entry.view);
                if (capacity != int.MaxValue) return capacity;
            }
            return -1;
        }

        public static bool IsCamo(MoverEntry mover) => mover?.FirstModifier<CamouflageConfig>() != null;

        public static bool IsStar(MoverEntry mover) => mover?.FirstModifier<StarMoverConfig>() != null;

        private static bool IsStarHolder(HolderEntry entry) => entry.FirstModifier<StarHolderConfig>() != null;
    }
}
