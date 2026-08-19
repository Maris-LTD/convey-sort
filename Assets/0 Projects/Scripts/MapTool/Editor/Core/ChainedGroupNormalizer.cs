using System.Collections.Generic;
using BallSort.MapTool.Modifiers;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Soi lại toàn bộ cụm Chained theo LƯỚI HIỆN TẠI và đánh lại order/groupId, chạy sau mọi thao tác sửa
    /// mover. Nhờ vậy designer chỉ cần thêm/xoá/kéo ball như bình thường — thêm một ball phía trên làm cả
    /// stack tụt xuống một hàng, order cũ lập tức sai; pass này tính lại từ vị trí thật.
    ///
    /// Luật chuẩn hoá:
    ///  - Một "dải" là các hàng LIỀN KỀ và cùng groupId. Hàng nào cũng thuộc đúng một dải.
    ///  - Trong mỗi dải, order được đánh lại 0..N-1 theo thứ tự hàng từ miệng Park vào.
    ///  - Mọi ball trong cùng một hàng nhận cùng order và cùng groupId (một hàng = một mắt xích).
    ///  - Mỗi dải giữ groupId cũ nếu id đó chưa bị dải khác chiếm, nếu không nhận id trống nhỏ nhất.
    ///
    /// Cố ý KHÔNG tự gỡ mechanic của ball nào: dải 1 hàng, hàng thiếu ball hay dải quá 4 hàng vẫn giữ
    /// nguyên dữ liệu và do <see cref="Validation.ChainedMoverValidator"/> báo lỗi. Nếu gỡ tự động thì
    /// designer không thể sơn tay từng hàng (hàng đầu tiên sẽ biến mất ngay khi refresh).
    /// </summary>
    public static class ChainedGroupNormalizer
    {
        private class Run
        {
            public readonly List<List<ChainedMoverConfig>> rows = new();
            public int preferredId = -1;
            public int assignedId = -1;
        }

        public static bool Normalize(MapAuthoringContext context)
        {
            if (context == null) return false;

            var runs = new List<Run>();
            foreach (var entry in context.Holders) CollectHolder(entry, runs);

            AssignGroupIds(runs);

            if (!NeedsWrite(runs)) return false;

            Undo.RecordObject(context, "Normalize Chained Groups");
            Apply(runs);
            EditorUtility.SetDirty(context);
            return true;
        }

        private static void CollectHolder(HolderEntry entry, List<Run> runs)
        {
            if (entry?.view == null || entry.movers == null) return;

            int width = entry.modifier != null
                ? entry.modifier.HolderSize.x
                : HolderModifierConfig.DefaultHolderSize.x;
            int capacity = entry.modifier != null
                ? entry.modifier.MoverCapacity(entry.view.SlotCount)
                : entry.view.SlotCount;

            // capacity < 0 = holder hàng đợi (Tunnel): không có lưới hàng nên không suy ra được order.
            if (width <= 0 || capacity < 0) return;

            int offset = capacity - Mathf.Min(entry.movers.Count, capacity);
            var rowMap = new SortedDictionary<int, List<ChainedMoverConfig>>();

            for (int i = 0; i < entry.movers.Count; i++)
            {
                var config = entry.movers[i]?.FirstModifier<ChainedMoverConfig>();
                if (config == null) continue;

                int row = (offset + i) / width;
                if (!rowMap.TryGetValue(row, out var members))
                {
                    members = new List<ChainedMoverConfig>();
                    rowMap[row] = members;
                }
                members.Add(config);
            }

            if (rowMap.Count == 0) return;

            var rows = new List<int>(rowMap.Keys);

            int index = 0;
            while (index < rows.Count)
            {
                int end = index;
                int runGroupId = rowMap[rows[index]][0].groupId;

                while (end + 1 < rows.Count &&
                       rows[end + 1] == rows[end] + 1 &&
                       rowMap[rows[end + 1]][0].groupId == runGroupId)
                {
                    end++;
                }

                var run = new Run { preferredId = runGroupId };
                for (int k = index; k <= end; k++) run.rows.Add(rowMap[rows[k]]);
                runs.Add(run);

                index = end + 1;
            }
        }

        private static void AssignGroupIds(List<Run> runs)
        {
            var used = new HashSet<int>();

            foreach (var run in runs)
            {
                if (run.preferredId >= 0 && used.Add(run.preferredId)) run.assignedId = run.preferredId;
            }

            int next = 0;
            foreach (var run in runs)
            {
                if (run.assignedId >= 0) continue;
                while (!used.Add(next)) next++;
                run.assignedId = next;
            }
        }

        private static bool NeedsWrite(List<Run> runs)
        {
            foreach (var run in runs)
            {
                for (int order = 0; order < run.rows.Count; order++)
                {
                    foreach (var config in run.rows[order])
                    {
                        if (config.groupId != run.assignedId || config.order != order) return true;
                    }
                }
            }
            return false;
        }

        private static void Apply(List<Run> runs)
        {
            foreach (var run in runs)
            {
                for (int order = 0; order < run.rows.Count; order++)
                {
                    foreach (var config in run.rows[order])
                    {
                        config.groupId = run.assignedId;
                        config.order = order;
                    }
                }
            }
        }
    }
}
