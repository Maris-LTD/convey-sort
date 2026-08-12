using System.Collections.Generic;
using BallSort.Gameplay;
using BallSort.MapTool.Modifiers;
using UnityEngine;

namespace BallSort.MapTool.Editor.Validation
{
    /// <summary>
    /// Một cụm Chained phải là 2..4 mắt xích, order liên tiếp từ 0, tất cả trong CÙNG một holder, mỗi mắt
    /// xích lấp trọn một hàng (đủ width ball), và các hàng phải liền kề nhau theo đúng thứ tự order.
    /// Runtime dựa vào chính các bất biến này để thả nguyên cụm, gộp khối lúc shuffle và dồn khối lúc compact.
    /// </summary>
    public class ChainedMoverValidator : IMapValidator
    {
        private const int MinSegments = 2;
        private const int MaxSegments = 4;

        public string Name => "Chained Ball";

        private class Member
        {
            public HolderEntry holder;
            public int holderIndex;
            public int slotIndex;
            public int width;
            public int order;
            public bool hasLongMover;
        }

        public IEnumerable<ValidationIssue> Validate(MapAuthoringContext context)
        {
            var groups = new Dictionary<int, List<Member>>();

            foreach (var entry in context.Holders)
            {
                if (entry?.view == null || entry.movers == null) continue;

                int holderIndex = context.IndexOf(entry.view);
                int width = entry.modifier != null
                    ? entry.modifier.HolderSize.x
                    : HolderModifierConfig.DefaultHolderSize.x;

                // Holder xếp đáy: export chèn các slot rỗng ở ĐẦU, nên slot thật = offset + index trong list.
                int capacity = entry.modifier != null
                    ? entry.modifier.MoverCapacity(entry.view.SlotCount)
                    : entry.view.SlotCount;
                int offset = capacity < 0 ? 0 : capacity - Mathf.Min(entry.movers.Count, capacity);

                for (int i = 0; i < entry.movers.Count; i++)
                {
                    var mover = entry.movers[i];
                    var chained = mover?.FirstModifier<ChainedMoverConfig>();
                    if (chained == null) continue;

                    if (!groups.TryGetValue(chained.groupId, out var list))
                    {
                        list = new List<Member>();
                        groups[chained.groupId] = list;
                    }

                    list.Add(new Member
                    {
                        holder = entry,
                        holderIndex = holderIndex,
                        slotIndex = offset + i,
                        width = width,
                        order = chained.order,
                        hasLongMover = mover.FirstModifier<LongMoverConfig>() != null,
                    });
                }
            }

            foreach (var pair in groups)
            {
                foreach (var issue in ValidateGroup(pair.Key, pair.Value)) yield return issue;
            }
        }

        private static IEnumerable<ValidationIssue> ValidateGroup(int groupId, List<Member> members)
        {
            var first = members[0];

            foreach (var member in members)
            {
                if (member.holder != first.holder)
                {
                    yield return ValidationIssue.Error(
                        $"Chained group {groupId}: mọi ball phải nằm trong cùng một holder " +
                        $"(gặp holder {first.holderIndex} và {member.holderIndex}).");
                    yield break;
                }

                if (member.hasLongMover)
                {
                    yield return ValidationIssue.Error(
                        $"Chained group {groupId} (holder {member.holderIndex}): một ball không thể vừa Chained " +
                        "vừa LongMover — hai mechanic khoá vị trí theo hai luật khác nhau.");
                    yield break;
                }
            }

            int width = first.width;
            if (width <= 0)
            {
                yield return ValidationIssue.Error(
                    $"Chained group {groupId} (holder {first.holderIndex}): holder width không hợp lệ ({width}).");
                yield break;
            }

            var segments = new SortedDictionary<int, List<int>>();
            foreach (var member in members)
            {
                if (!segments.TryGetValue(member.order, out var slots))
                {
                    slots = new List<int>();
                    segments[member.order] = slots;
                }
                slots.Add(member.slotIndex);
            }

            if (segments.Count < MinSegments || segments.Count > MaxSegments)
            {
                yield return ValidationIssue.Error(
                    $"Chained group {groupId} (holder {first.holderIndex}): cụm phải có {MinSegments}..{MaxSegments} " +
                    $"mắt xích (đang có {segments.Count}).");
                yield break;
            }

            // Chỉ 2 ball dính nhau thì runtime không coi là chain nữa, nên cụm author như vậy là vô nghĩa.
            if (members.Count < ChainedGroup.MinChainedBallCount)
            {
                yield return ValidationIssue.Error(
                    $"Chained group {groupId} (holder {first.holderIndex}): cụm phải có ít nhất " +
                    $"{ChainedGroup.MinChainedBallCount} ball (đang có {members.Count}) — 2 ball không còn là chain.");
                yield break;
            }

            int expectedOrder = 0;
            int previousRow = -1;

            foreach (var segment in segments)
            {
                if (segment.Key != expectedOrder)
                {
                    yield return ValidationIssue.Error(
                        $"Chained group {groupId} (holder {first.holderIndex}): order phải liên tiếp từ 0 " +
                        $"(thiếu order {expectedOrder}, gặp {segment.Key}).");
                    yield break;
                }
                expectedOrder++;

                var slots = segment.Value;
                if (slots.Count != width)
                {
                    yield return ValidationIssue.Error(
                        $"Chained group {groupId} (holder {first.holderIndex}): mắt xích order {segment.Key} phải lấp " +
                        $"trọn một hàng ({width} ball), đang có {slots.Count}.");
                    yield break;
                }

                slots.Sort();
                int row = slots[0] / width;
                for (int i = 0; i < slots.Count; i++)
                {
                    if (slots[i] == row * width + i) continue;

                    yield return ValidationIssue.Error(
                        $"Chained group {groupId} (holder {first.holderIndex}): mắt xích order {segment.Key} không nằm " +
                        $"trọn trên một hàng (slot {string.Join(",", slots)}, width {width}).");
                    yield break;
                }

                if (previousRow >= 0 && row != previousRow + 1)
                {
                    yield return ValidationIssue.Error(
                        $"Chained group {groupId} (holder {first.holderIndex}): các mắt xích phải nằm trên các hàng " +
                        $"liền kề theo thứ tự order (hàng {previousRow} rồi hàng {row}).");
                    yield break;
                }
                previousRow = row;
            }
        }
    }
}
