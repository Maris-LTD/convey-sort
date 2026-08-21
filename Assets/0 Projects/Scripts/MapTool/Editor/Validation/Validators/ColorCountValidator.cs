using System.Collections.Generic;

namespace BallSort.MapTool.Editor.Validation
{
    /// <summary>
    /// Mỗi màu phải đủ để lấp kín trọn số holder, tính trên trạng thái SAU KHI mọi camo ball đã lộ diện.
    ///
    /// Hai rổ tách riêng vì chúng không bao giờ hoàn thành chung một holder (xem <see cref="ExclusiveKeys"/>):
    /// ball thường theo sức chứa holder thường, star ball theo sức chứa Star holder. Camo ball không tính
    /// vào màu ngụy trang mà tính vào màu nó sẽ lộ ra, và vào đúng rổ theo mechanic được cấu hình.
    /// </summary>
    public class ColorCountValidator : IMapValidator
    {
        private const int DefaultHolderCapacity = 8;

        private readonly ICamouflageAuthoringService _camouflage = new CamouflageAuthoringService();

        public string Name => "Color Counts";

        public IEnumerable<ValidationIssue> Validate(MapAuthoringContext context)
        {
            if (context == null) yield break;

            var totals = _camouflage.ComputePostRevealTotals(context);
            if (totals.Normal.Count == 0 && totals.Star.Count == 0)
            {
                yield return ValidationIssue.Warning("No movers placed on the map.");
                yield break;
            }

            int capacity = _camouflage.ResolveHolderCapacity(context, out _);
            if (capacity <= 0) capacity = DefaultHolderCapacity;

            foreach (var pair in totals.Normal)
            {
                if (pair.Value % capacity != 0)
                {
                    yield return ValidationIssue.Error(
                        $"Color {pair.Key}: {pair.Value} movers — not a multiple of {capacity}.");
                }
            }

            if (totals.Star.Count == 0) yield break;

            int starCapacity = _camouflage.ResolveStarHolderCapacity(context);
            if (starCapacity <= 0)
            {
                yield return ValidationIssue.Error(
                    "Star movers exist but the map has no Star holder to hold them.");
                yield break;
            }

            foreach (var pair in totals.Star)
            {
                if (pair.Value % starCapacity != 0)
                {
                    yield return ValidationIssue.Error(
                        $"Color {pair.Key}: {pair.Value} star movers — not a multiple of {starCapacity} " +
                        "(Star holder capacity).");
                }
            }
        }
    }
}
