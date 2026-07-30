using System.Collections.Generic;
using System.Linq;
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
            window.minSize = new Vector2(720, 420);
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

        [ShowInInspector, ReadOnly, DisplayAsString, LabelText("Khoảng hợp lệ")]
        private string BudgetLabel
        {
            get
            {
                var budget = BallSpacingBudget.Create(MovementDataLocator.Find(), 0f, 0);
                return budget.Valid
                    ? $"velocity {budget.Velocity:0.###}, out of holder {budget.DurationMin:0.###}–{budget.DurationMax:0.###}s, " +
                      $"segment {budget.SegmentMin:0.###}–{budget.SegmentMax:0.###}"
                    : "Không tìm thấy asset MoverMovementData";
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

        [ShowInInspector, ReadOnly, DisplayAsString, HideLabel, PropertySpace(4)]
        private string Summary
        {
            get
            {
                if (!_hasRun) return "Bấm Kiểm tra folder để quét.";
                int failed = _results.Count(r => !r.passed);
                return failed == 0
                    ? $"Cả {_results.Count} level đều hợp lệ ✓"
                    : $"{failed}/{_results.Count} level chưa hợp lệ";
            }
        }

        [ShowInInspector, HideLabel]
        [TableList(IsReadOnly = true, ShowPaging = true, NumberOfItemsPerPage = 25, AlwaysExpanded = true)]
        private List<LevelSpacingReport> _filtered = new();

        private void RebuildFiltered()
        {
            _filtered = failuresOnly ? _results.Where(r => !r.passed).ToList() : new List<LevelSpacingReport>(_results);
        }

        [PropertySpace]
        [Button("Log level sai ra Console", ButtonSizes.Medium), EnableIf(nameof(HasFailures))]
        private void LogFailures()
        {
            foreach (var report in _results.Where(r => !r.passed))
            {
                var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(report.assetPath);
                Debug.Log($"[BallSpacing] {report.level}: {report.note}", asset);
            }
        }

        private List<LevelSpacingReport> _results = new();
        private bool _hasRun;

        private bool HasFailures => _results.Any(r => !r.passed);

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
