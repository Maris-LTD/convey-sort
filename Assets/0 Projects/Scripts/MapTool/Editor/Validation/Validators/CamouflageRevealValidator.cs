using System.Collections.Generic;
using BallSort.Gameplay;

namespace BallSort.MapTool.Editor.Validation
{
    /// <summary>
    /// Kiểm tra bảng lộ diện của camouflage. Sai ở đây không gây lỗi lúc chạy mà gây KẸT MÀN: camo ball
    /// không bao giờ lột được, hoặc lột ra một bộ màu không thể xếp kín holder nào.
    /// </summary>
    public class CamouflageRevealValidator : IMapValidator
    {
        private const int DefaultHolderCapacity = 8;

        private readonly ICamouflageAuthoringService _service = new CamouflageAuthoringService();

        public string Name => "Camouflage Reveals";

        public IEnumerable<ValidationIssue> Validate(MapAuthoringContext context)
        {
            if (context == null) yield break;

            var camoCounts = _service.CountCamoBallsByColor(context);
            var plainCounts = _service.CountOrdinaryBallsByColor(context);

            if (camoCounts.Count == 0 && context.CamouflageGroups.Count == 0) yield break;

            int capacity = _service.ResolveHolderCapacity(context, out bool mixedCapacities);
            if (capacity <= 0) capacity = DefaultHolderCapacity;

            if (mixedCapacities)
            {
                yield return ValidationIssue.Warning(
                    "Camouflage: map có nhiều sức chứa holder khác nhau — kiểm tra bội số dùng tạm " +
                    $"{capacity}, hãy tự soát lại số camo ball mỗi màu.");
            }

            var seen = new HashSet<int>();
            foreach (var group in context.CamouflageGroups)
            {
                if (group == null) continue;

                if (!seen.Add(group.camoColorId))
                {
                    yield return ValidationIssue.Error(
                        $"Camouflage: có nhiều nhóm cho màu {group.camoColorId} — chỉ một nhóm được dùng.");
                    continue;
                }

                camoCounts.TryGetValue(group.camoColorId, out int ballCount);
                if (ballCount == 0)
                {
                    yield return ValidationIssue.Warning(
                        $"Camouflage: nhóm màu {group.camoColorId} không còn camo ball nào trên map.");
                }

                int revealCount = group.reveals?.Count ?? 0;
                if (revealCount != ballCount)
                {
                    yield return ValidationIssue.Error(
                        $"Camouflage màu {group.camoColorId}: {ballCount} camo ball nhưng {revealCount} entry " +
                        "lộ diện — hàng đợi phải khớp đúng số ball.");
                }

                if (group.reveals == null) continue;
                foreach (var issue in ValidateEntries(context, group)) yield return issue;
            }

            foreach (var pair in camoCounts)
            {
                if (context.GetCamouflageGroup(pair.Key) == null)
                {
                    yield return ValidationIssue.Error(
                        $"Camouflage: màu {pair.Key} có {pair.Value} camo ball nhưng chưa có nhóm lộ diện " +
                        "(bấm Rebuild from Map trong cửa sổ Camouflage Data).");
                }

                if (pair.Value % capacity != 0)
                {
                    yield return ValidationIssue.Error(
                        $"Camouflage màu {pair.Key}: {pair.Value} camo ball, không chia hết cho {capacity} — " +
                        "nhóm dư không bao giờ xếp kín được một holder nên không lột được.");
                }

                // Runtime tách hai nhóm bằng Mover.ColorMatchId nên camo ball KHÔNG gộp được với ball
                // thường cùng màu — không còn kẹt màn. Vẫn cảnh báo vì hai nhóm chỉ khác nhau ở hoạ tiết,
                // và mỗi nhóm phải tự chia hết cho sức chứa holder.
                if (plainCounts.TryGetValue(pair.Key, out int plain) && plain > 0)
                {
                    yield return ValidationIssue.Warning(
                        $"Camouflage màu {pair.Key}: còn {plain} ball thường cùng màu. Hai loại không xếp " +
                        "chung được, người chơi chỉ phân biệt bằng hoạ tiết — cân nhắc đổi màu ngụy trang.");
                }
            }

            // Tổng mỗi màu sau khi lột do ColorCountValidator lo (nó đã tính trên post-reveal totals và
            // tách hai rổ thường/star), ở đây không kiểm lại để tránh báo trùng.

            foreach (var issue in ValidateStartingHolders(context)) yield return issue;
            foreach (var issue in ValidateCamoBallsAreOrdinary(context)) yield return issue;
        }

        // Camo ball phải chơi được như ball thường thì mới gom đủ một holder để lột. Mang sẵn Star thì nó
        // chỉ vào được Star holder, và luật bội số ở trên (theo sức chứa holder thường) không còn đúng.
        private static IEnumerable<ValidationIssue> ValidateCamoBallsAreOrdinary(MapAuthoringContext context)
        {
            var reported = new HashSet<int>();

            foreach (var entry in context.Holders)
            {
                if (entry?.movers == null) continue;
                foreach (var mover in entry.movers)
                {
                    if (mover == null || !CamouflageAuthoringService.IsCamo(mover)) continue;
                    if (!CamouflageAuthoringService.IsStar(mover)) continue;
                    if (!reported.Add(mover.colorId)) continue;

                    yield return ValidationIssue.Error(
                        $"Camo ball màu {mover.colorId} mang sẵn mechanic Star: nó chỉ vào được Star holder " +
                        "nên không gom chung với camo ball thường được. Star phải đặt ở bảng lộ diện, " +
                        "không đặt trên ball.");
                }
            }
        }

        // Holder author sẵn đầy camo ball cùng màu đã thoả điều kiện hoàn thành ngay từ đầu, nên
        // Holder.StartLevel() lột nó lúc dựng board: người chơi chưa đánh nước nào đã thấy màu thật.
        // Với model mới đây là bẫy dễ dính, vì xếp sẵn một khay camo là cách phát ball tự nhiên nhất.
        private static IEnumerable<ValidationIssue> ValidateStartingHolders(MapAuthoringContext context)
        {
            foreach (var entry in context.Holders)
            {
                if (entry?.view == null || entry.isContinue || entry.movers == null) continue;

                int capacity = HolderCapacity.Max(entry, entry.view);
                if (capacity == int.MaxValue || entry.movers.Count != capacity || capacity == 0) continue;

                int colorId = entry.movers[0]?.colorId ?? -1;
                if (colorId < 0) continue;

                bool allCamoSameColor = true;
                foreach (var mover in entry.movers)
                {
                    if (mover != null && mover.colorId == colorId && CamouflageAuthoringService.IsCamo(mover)) continue;
                    allCamoSameColor = false;
                    break;
                }

                if (allCamoSameColor)
                {
                    yield return ValidationIssue.Warning(
                        $"Holder {context.IndexOf(entry.view)} được xếp sẵn đầy camo ball màu {colorId} — " +
                        "nó sẽ bị lột ngay lúc vào màn, trước khi người chơi đánh nước nào.");
                }
            }
        }

        private static IEnumerable<ValidationIssue> ValidateEntries(MapAuthoringContext context,
            CamouflageGroupEntry group)
        {
            var db = context.ColorConfigDb;

            for (int i = 0; i < group.reveals.Count; i++)
            {
                var reveal = group.reveals[i];
                if (reveal == null)
                {
                    yield return ValidationIssue.Error(
                        $"Camouflage màu {group.camoColorId}: entry #{i} rỗng.");
                    continue;
                }

                if (!HasColor(db, reveal.colorId))
                {
                    yield return ValidationIssue.Error(
                        $"Camouflage màu {group.camoColorId}: entry #{i} trỏ tới màu {reveal.colorId} " +
                        "không có trong ColorConfigDb.");
                }

                if (!IsAllowed(reveal.mechanicType))
                {
                    yield return ValidationIssue.Error(
                        $"Camouflage màu {group.camoColorId}: entry #{i} dùng mechanic {reveal.mechanicType} — " +
                        "chỉ None, Hidden hoặc Star biểu diễn được (các mechanic khác cần tham số).");
                }
            }
        }

        private static bool IsAllowed(MechanicType type)
        {
            foreach (var allowed in BallRevealEntry.Allowed)
            {
                if (allowed == type) return true;
            }
            return false;
        }

        private static bool HasColor(BallSort.GameData.ColorConfigDb db, int colorId)
        {
            if (db == null) return false;
            foreach (var config in db.Configs)
            {
                if (config.colorId == colorId) return true;
            }
            return false;
        }
    }
}
