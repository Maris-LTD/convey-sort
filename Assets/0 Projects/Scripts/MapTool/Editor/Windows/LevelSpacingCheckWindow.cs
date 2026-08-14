using System.Collections.Generic;
using System.Linq;
using BallSort.Gameplay;
using BallSort.Gameplay.Board;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    public class LevelSpacingCheckWindow : OdinEditorWindow
    {
        [MenuItem("VcGame/Map Tool/Check Levels (Ball Spacing)")]
        private static void Open()
        {
            var window = GetWindow<LevelSpacingCheckWindow>("Check Levels");
            window.minSize = new Vector2(1040, 420);
            window.Show();
        }

        private readonly ILevelSpacingCheckService _service = new LevelSpacingCheckService();

        [Title("Phạm vi kiểm tra")]
        [SerializeField, FolderPath(RequireExistingPath = true), LabelText("Folder level")]
        [Tooltip("Folder chứa các file level đã export (*.txt).")]
        private string levelFolder = "Assets/0 Projects/Resources/Levels";

        [SerializeField, Required, AssetsOnly, LabelText("PathTrack Prefab")]
        [Tooltip("Prefab dùng để dựng lại spline của từng level ngoài scene, để đo length đúng như runtime.")]
        private PathTrack pathTrackPrefab;

        [ShowInInspector, ReadOnly, DisplayAsString, LabelText("Fallback (level chưa khai báo)")]
        [InfoBox("Level tự khai báo speedMoving / defaultOutOfDuration thì kiểm theo số của chính nó " +
                 "(xem cột Velocity và Mục tiêu); level cũ chưa khai báo thì runtime dùng fallback cố định bên trên.")]
        private string BudgetLabel
        {
            get
            {
                var budget = BallSpacingBudget.Create(LevelMovementValues.Fallback, 0f, 0);
                return $"velocity {budget.Velocity:0.###}, out of holder " +
                       $"{budget.DurationMin:0.###}–{budget.DurationMax:0.###}s, " +
                       $"segment {budget.SegmentMin:0.###}–{budget.SegmentMax:0.###}";
            }
        }

        [ShowInInspector, ReadOnly, DisplayAsString, LabelText("MovementData.asset")]
        [InfoBox("Asset đang khác fallback — vào level runtime sẽ ghi đè lại nên gameplay không bị ảnh hưởng, " +
                 "nhưng đây là dấu hiệu asset bị play mode ghi vào; nên chỉnh về đúng fallback.",
            InfoMessageType.Warning, nameof(AssetDrifted))]
        private string AssetLabel
        {
            get
            {
                var data = MovementDataLocator.Find();
                return data == null
                    ? "Không tìm thấy asset MoverMovementData"
                    : $"velocity {data.movingPointVelocity:0.###}, " +
                      $"default out of holder {data.defaultOutOfHolderDuration:0.###}s";
            }
        }

        private bool AssetDrifted
        {
            get
            {
                var data = MovementDataLocator.Find();
                if (data == null) return false;
                return !Mathf.Approximately(data.movingPointVelocity, LevelMovementApplier.FallbackVelocity)
                       || !Mathf.Approximately(data.defaultOutOfHolderDuration,
                           LevelMovementApplier.FallbackOutOfDuration);
            }
        }

        [PropertySpace]
        [Button("Kiểm tra folder", ButtonSizes.Large), GUIColor(0.5f, 0.85f, 0.5f)]
        private void CheckFolder()
        {
            _results = _service.CheckFolder(levelFolder, pathTrackPrefab);
            _hasRun = true;
            RebuildFiltered();
        }

        [ShowInInspector, ToggleLeft, LabelText("Chỉ hiện level sai")]
        [OnValueChanged(nameof(RebuildFiltered))]
        private bool failuresOnly = true;

        [Title("Filter (min = max ⇒ lọc đúng 1 giá trị)")]
        [SerializeField, HideLabel]
        [OnValueChanged(nameof(RebuildFiltered), IncludeChildren = true)]
        private LevelSpacingFilter filter = new();

        [Button("Bỏ hết filter"), EnableIf("@filter.Any")]
        private void ClearFilter()
        {
            filter.Clear();
            RebuildFiltered();
        }

        [ShowInInspector, ReadOnly, DisplayAsString, HideLabel, PropertySpace(4)]
        private string Summary
        {
            get
            {
                if (!_hasRun) return "Bấm Kiểm tra folder để quét.";

                int failed = _results.Count(r => !r.passed);
                string head = failed == 0
                    ? $"Cả {_results.Count} level đều hợp lệ ✓"
                    : $"{failed}/{_results.Count} level chưa hợp lệ";

                return _filtered.Count == _results.Count
                    ? head
                    : $"{head} — đang hiện {_filtered.Count} dòng";
            }
        }

        [ShowInInspector, HideLabel]
        [TableList(IsReadOnly = true, ShowPaging = true, NumberOfItemsPerPage = 25, AlwaysExpanded = true)]
        private List<LevelSpacingReport> _filtered = new();

        private void RebuildFiltered()
        {
            _filtered = _results
                .Where(r => !failuresOnly || !r.passed)
                .Where(r => filter.Matches(r))
                .ToList();
        }

        [PropertySpace]
        [Button("Log các dòng đang hiện ra Console", ButtonSizes.Medium), EnableIf(nameof(HasRows))]
        private void LogFailures()
        {
            foreach (var report in _filtered)
            {
                var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(report.assetPath);
                Debug.Log($"[BallSpacing] {report.level} ({report.status}, {report.balls} ball, " +
                          $"{report.holders}+{report.continueHolders} holder, velocity {report.velocity}, " +
                          $"mục tiêu {report.targetDuration}): {report.note}", asset);
            }
        }

        private List<LevelSpacingReport> _results = new();
        private bool _hasRun;

        private bool HasRows => _filtered.Count > 0;

        protected override void OnEnable()
        {
            base.OnEnable();
            if (pathTrackPrefab == null)
            {
                pathTrackPrefab = AssetDatabase
                    .LoadAssetAtPath<GameObject>(SplineLengthProbe.DefaultPathTrackPrefab)
                    ?.GetComponent<PathTrack>();
            }
        }
    }
}
