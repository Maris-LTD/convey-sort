using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Generates a starting layout: tick the colors to fill (one holder per ticked color, in the order shown),
    /// press Apply, and the tool fills random holders solid then mixes them by moving whole rows between
    /// holders. Pure UI — all work is delegated to <see cref="ILevelGeneratorService"/> (DIP).
    /// </summary>
    public class LevelGeneratorWindow : OdinEditorWindow, IMapToolContextWindow
    {
        [MenuItem("VcGame/Map Tool/Level Generator")]
        private static void Open()
        {
            var window = GetWindow<LevelGeneratorWindow>("Level Generator");
            window.minSize = new Vector2(320, 320);
            window.Show();
        }

        private const string SelectedColorsPrefsKey = "BallSort.MapTool.LevelGenerator.SelectedColors";

        private readonly ILevelGeneratorService _service = new LevelGeneratorService();
        private readonly HashSet<int> _selectedColors = new();

        [Title("Map")]
        [SerializeField, Required]
        private MapAuthoringContext context;

        [PropertyOrder(10), OnInspectorGUI]
        private void DrawColorChecks()
        {
            GUILayout.Space(6f);
            EditorGUILayout.LabelField("Màu cần fill (1 holder cho mỗi màu được tick)", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Tick màu nào thì màu đó được add từ trên xuống dưới. Holder được chọn ngẫu nhiên; " +
                "các holder còn lại để trống làm buffer.", MessageType.None);

            var db = HasContext ? context.ColorConfigDb : null;
            if (db == null)
            {
                EditorGUILayout.HelpBox("Chưa có Color Config Db trên map context.", MessageType.Warning);
                return;
            }

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Tick tất cả")) SetAllColors(true);
            if (GUILayout.Button("Bỏ tick tất cả")) SetAllColors(false);
            EditorGUILayout.EndHorizontal();

            GUILayout.Space(2f);
            if (MoverColorCheckList.Draw(db, _selectedColors)) SaveSelection();
        }

        [PropertyOrder(20), PropertySpace]
        [SerializeField, ToggleLeft]
        [InfoBox("On: no holder ends up with two consecutive same-color rows after shuffling.")]
        private bool superShuffle = true;

        [PropertyOrder(30)]
        [ShowInInspector, ReadOnly, DisplayAsString, LabelText("Plan")]
        private string Plan
        {
            get
            {
                if (!HasContext) return "(no map context)";
                int total = AvailableHolderCount;
                int fill = _selectedColors.Count;
                if (fill == 0) return "⚠ chưa tick màu nào";
                if (fill > total) return $"⚠ tick {fill} màu nhưng chỉ có {total} holder (không tính continue holder)";
                return $"Fill {fill} / {total} holder, để trống {total - fill}";
            }
        }

        [PropertyOrder(40), PropertySpace]
        [Button(ButtonSizes.Large), GUIColor(0.5f, 0.85f, 0.5f), EnableIf(nameof(CanApply))]
        private void Apply()
        {
            if (_service.Generate(context, SelectedColorIds(), superShuffle)) Repaint();
        }

        [PropertyOrder(50)]
        [Button(ButtonSizes.Medium), GUIColor(0.6f, 0.8f, 1f), EnableIf(nameof(HasContext))]
        [InfoBox("Re-mixes the current movers by moving rows again (does not refill colors).")]
        private void ShuffleAgain()
        {
            if (_service.ShuffleRows(context, superShuffle)) Repaint();
        }

        [PropertyOrder(60)]
        [Button(ButtonSizes.Medium), GUIColor(0.9f, 0.5f, 0.5f), EnableIf(nameof(HasContext))]
        [InfoBox("Removes every mover from all holders.")]
        private void ClearAll()
        {
            if (_service.ClearAll(context)) Repaint();
        }

        [PropertyOrder(70)]
        [Button(ButtonSizes.Medium), GUIColor(0.85f, 0.3f, 0.3f), EnableIf(nameof(HasContext))]
        [InfoBox("Destroys every holder, path and the light (keeps map size).")]
        private void ClearMap()
        {
            bool proceed = EditorUtility.DisplayDialog(
                "Clear All Map",
                "This destroys every holder, path and the light in the scene. Continue?",
                "Clear Map", "Cancel");
            if (proceed && _service.ClearMap(context)) Repaint();
        }

        private bool HasContext => context != null;

        private bool CanApply => HasContext && _selectedColors.Count > 0
                                            && _selectedColors.Count <= AvailableHolderCount;

        private List<int> SelectedColorIds() =>
            MoverColorCheckList.Ordered(HasContext ? context.ColorConfigDb : null, _selectedColors);

        // Continue holders are excluded from generation, so they don't count toward fillable holders.
        private int AvailableHolderCount
        {
            get
            {
                if (!HasContext) return 0;
                int n = 0;
                foreach (var entry in context.Holders)
                {
                    if (entry?.view != null && !entry.isContinue) n++;
                }
                return n;
            }
        }

        private void SetAllColors(bool value)
        {
            MoverColorCheckList.SetAll(context != null ? context.ColorConfigDb : null, _selectedColors, value);
            SaveSelection();
        }

        // The window is recreated on every recompile, so the ticked set is kept in EditorPrefs.
        private void SaveSelection() =>
            EditorPrefs.SetString(SelectedColorsPrefsKey, string.Join(",", _selectedColors));

        private void LoadSelection()
        {
            _selectedColors.Clear();
            string raw = EditorPrefs.GetString(SelectedColorsPrefsKey, string.Empty);
            if (string.IsNullOrEmpty(raw)) return;

            foreach (string part in raw.Split(','))
            {
                if (int.TryParse(part, out int id)) _selectedColors.Add(id);
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            EnsureContext();
            LoadSelection();
        }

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
