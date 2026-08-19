using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    public class MapLengthBudgetWindow : OdinEditorWindow, IMapToolContextWindow
    {
        [MenuItem("VcGame/Map Tool/Length Budget")]
        private static void Open()
        {
            var window = GetWindow<MapLengthBudgetWindow>("Length Budget");
            window.minSize = new Vector2(340, 420);
            window.Show();
        }

        private readonly ILightAuthoringService _lightService = new LightAuthoringService();

        [Title("Map")]
        [SerializeField, Required]
        private MapAuthoringContext context;

        [Title("Movement của level (LevelData)")]
        [InfoBox("2 giá trị này được export theo từng level (speedMoving / defaultOutOfDuration). " +
                 "Để 0 thì runtime dùng fallback cố định 8 / 0.125s (LevelMovementApplier).")]
        [ShowInInspector, LabelText("Speed Moving"), MinValue(0f), EnableIf(nameof(HasContext))]
        private float SpeedMoving
        {
            get => HasContext ? context.SpeedMoving : 0f;
            set
            {
                if (!HasContext) return;
                Undo.RecordObject(context, "Set Speed Moving");
                context.SetSpeedMoving(value);
                EditorUtility.SetDirty(context);
            }
        }

        [ShowInInspector, LabelText("Default Out Of Duration"), MinValue(0f), EnableIf(nameof(HasContext))]
        private float DefaultOutOfDuration
        {
            get => HasContext ? context.DefaultOutOfDuration : 0f;
            set
            {
                if (!HasContext) return;
                Undo.RecordObject(context, "Set Default Out Of Duration");
                context.SetDefaultOutOfDuration(value);
                EditorUtility.SetDirty(context);
            }
        }

        [ShowInInspector, ReadOnly, DisplayAsString, LabelText("Đang áp dụng (velocity)")]
        private string VelocityLabel => Budget.Valid ? $"{Budget.Velocity:0.###}" : "-";

        [ShowInInspector, ReadOnly, DisplayAsString, LabelText("Khoảng cho phép")]
        private string DurationLabel => Budget.Valid
            ? $"{Budget.BaseDuration:0.###}s  →  cho phép {Budget.DurationMin:0.###} – {Budget.DurationMax:0.###}s " +
              $"(-{BallSpacingBudget.DurationMinus:0.###} / +{BallSpacingBudget.DurationPlus:0.###})"
            : "-";

        [ShowInInspector, ReadOnly, DisplayAsString, LabelText("Segment (duration × velocity)")]
        private string SegmentWindowLabel => Budget.Valid
            ? $"{Budget.SegmentMin:0.###} – {Budget.SegmentMax:0.###}"
            : "-";

        [Title("Map hiện tại")]
        [ShowInInspector, ReadOnly, DisplayAsString, LabelText("Tổng length spline")]
        private string TotalLengthLabel => HasContext ? $"{Budget.TotalLength:0.##}" : "-";

        [ShowInInspector, LabelText("Số ball (Light Number)"), MinValue(0), EnableIf(nameof(HasContext))]
        private int BallCount
        {
            get => HasContext ? context.LightNumber : 0;
            set
            {
                if (!HasContext) return;
                Undo.RecordObject(context, "Set Light Number");
                context.SetLightNumber(value);
                EditorUtility.SetDirty(context);
                _lightService.RefreshLabel(context);
            }
        }

        [ShowInInspector, ReadOnly, DisplayAsString, LabelText("Segment / Duration hiện tại")]
        private string CurrentLabel => Budget.BallCount > 0
            ? $"{Budget.CurrentSegment:0.###}  →  {Budget.CurrentDuration:0.###}s"
            : "-";

        [PropertySpace(4)]
        [ShowInInspector, ReadOnly, DisplayAsString, LabelText("Số ball cho phép (min – max)")]
        [InfoBox("$StatusMessage", InfoMessageType.Error, nameof(ShowError))]
        [InfoBox("$StatusMessage", InfoMessageType.Info, nameof(ShowOk))]
        private string BallRangeLabel => HasContext ? Budget.RangeLabel : "-";

        [Title("Tính length theo số ball")]
        [ShowInInspector, LabelText("Số ball mong muốn"), MinValue(1)]
        [InfoBox("Nhập số ball mà level cần có; khoảng length bên dưới là tổng chiều dài các spline phải đạt.")]
        private int targetBallCount = 8;

        [ShowInInspector, ReadOnly, DisplayAsString, LabelText("Tổng length cần có")]
        private string RequiredLengthLabel => Budget.Valid
            ? $"{Budget.LengthMinFor(targetBallCount):0.##} – {Budget.LengthMaxFor(targetBallCount):0.##}"
            : "-";

        [ShowInInspector, ReadOnly, DisplayAsString, LabelText("Cần chỉnh")]
        private string DeltaLabel
        {
            get
            {
                if (!Budget.Valid || !HasContext) return "-";
                float min = Budget.LengthMinFor(targetBallCount);
                float max = Budget.LengthMaxFor(targetBallCount);
                float length = Budget.TotalLength;
                if (length < min) return $"kéo dài spline thêm {min - length:0.##} (tối đa {max - length:0.##})";
                if (length > max) return $"thu ngắn spline bớt {length - max:0.##} (tối đa {length - min:0.##})";
                return "không cần — length hiện tại đã hợp lệ";
            }
        }

        [Button("Đặt làm Light Number", ButtonSizes.Medium), GUIColor(0.6f, 0.8f, 1f), EnableIf(nameof(HasContext))]
        private void ApplyTargetAsBallCount() => BallCount = targetBallCount;

        private BallSpacingBudget Budget => BallSpacingBudget.FromContext(context);

        private bool HasContext => context != null;

        private bool ShowError => HasContext && Budget.Valid && !Budget.InRange;

        private bool ShowOk => HasContext && Budget.Valid && Budget.InRange;

        private string StatusMessage
        {
            get
            {
                var budget = Budget;
                if (!budget.Valid) return "Speed Moving / Default Out Of Duration không hợp lệ (phải > 0).";
                if (budget.InRange)
                {
                    return $"Hợp lệ — {budget.BallCount} ball trên length {budget.TotalLength:0.##} " +
                           $"cho out of holder {budget.CurrentDuration:0.###}s.";
                }
                if (!budget.HasFeasibleCount)
                {
                    return $"Tổng length {budget.TotalLength:0.##} không có số ball nào hợp lệ. " +
                           "Dùng mục bên dưới để lấy khoảng length cần có.";
                }
                return $"Số ball {budget.BallCount} nằm ngoài khoảng {budget.RangeLabel} của length này " +
                       $"(segment {budget.CurrentSegment:0.###} → {budget.CurrentDuration:0.###}s).";
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            EnsureContext();
            if (HasContext && context.LightNumber > 0) targetBallCount = context.LightNumber;
        }

        private void OnSelectionChange() => Repaint();

        private void EnsureContext()
        {
            if (context != null) return;
#if UNITY_2023_1_OR_NEWER
            context = FindFirstObjectByType<MapAuthoringContext>();
#else
            context = FindObjectOfType<MapAuthoringContext>();
#endif
        }

        public void ReacquireContext()
        {
            context = null;
            EnsureContext();
            Repaint();
        }
    }
}
