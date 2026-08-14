using System.Collections.Generic;

namespace BallSort.MapTool.Editor.Validation
{
    // Số ball (light number) và tổng length spline phải cho ra segment mà out-of-holder suy ra từ nó vẫn nằm
    // trong khoảng quanh defaultOutOfDuration của level. Xem BallSpacingBudget.
    public class BallSpacingValidator : IMapValidator
    {
        public string Name => "Ball Spacing";

        public IEnumerable<ValidationIssue> Validate(MapAuthoringContext context)
        {
            var budget = BallSpacingBudget.FromContext(context);

            if (!budget.Valid)
            {
                yield return ValidationIssue.Warning(
                    "Không tính được khoảng ball hợp lệ — Speed Moving / Default Out Of Duration của level " +
                    "phải lớn hơn 0 (xem tab Map hoặc cửa sổ Length Budget).");
                yield break;
            }

            if (budget.TotalLength <= 0f)
            {
                yield return ValidationIssue.Error("Tổng length spline = 0: map chưa có path dùng được.");
                yield break;
            }

            if (budget.BallCount <= 0)
            {
                yield return ValidationIssue.Error("Light number (số ball) phải lớn hơn 0.");
                yield break;
            }

            if (budget.InRange) yield break;

            string window = $"segment {budget.SegmentMin:0.###}–{budget.SegmentMax:0.###} " +
                            $"(out of holder {budget.DurationMin:0.###}–{budget.DurationMax:0.###}s)";
            string lengthFix = $"với {budget.BallCount} ball thì tổng length spline phải là " +
                               $"{budget.LengthMinFor(budget.BallCount):0.##}–{budget.LengthMaxFor(budget.BallCount):0.##} " +
                               $"(hiện tại {budget.TotalLength:0.##})";

            if (!budget.HasFeasibleCount)
            {
                yield return ValidationIssue.Error(
                    $"Tổng length {budget.TotalLength:0.##} không có số ball nào hợp lệ — {window}. Sửa: {lengthFix}.");
                yield break;
            }

            yield return ValidationIssue.Error(
                $"Số ball {budget.BallCount} cho segment {budget.CurrentSegment:0.###} " +
                $"→ out of holder {budget.CurrentDuration:0.###}s, ngoài khoảng {window}. " +
                $"Dùng {budget.MinBalls}–{budget.MaxBalls} ball cho length này, hoặc {lengthFix}.");
        }
    }
}
