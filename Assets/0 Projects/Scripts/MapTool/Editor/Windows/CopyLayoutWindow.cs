using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    public class CopyLayoutWindow : OdinEditorWindow, IMapToolContextWindow
    {
        [MenuItem("VcGame/Map Tool/Copy Layout")]
        private static void Open()
        {
            var window = GetWindow<CopyLayoutWindow>("Copy Layout");
            window.minSize = new Vector2(420, 340);
            window.Show();
        }

        private const string SourcePrefsKey = "BallSort.MapTool.CopyLayoutWindow.SourceLevel";

        private readonly ILevelLayoutCopyService _copyService = new LevelLayoutCopyService();

        [Title("Map đang mở")]
        [SerializeField, Required]
        private MapAuthoringContext context;

        [Title("Level nguồn")]
        [InfoBox("Kéo file level (.txt đã export) vào đây: path + vị trí holder + speed + out of duration của nó sẽ " +
                 "được áp vào map đang mở. Mover, modifier và cờ continue của map hiện tại giữ nguyên.")]
        [SerializeField, LabelText("File level"), OnValueChanged(nameof(OnSourceChanged))]
        private TextAsset sourceLevel;

        // Describe phải giải nén + parse cả file, nên cache lại thay vì gọi mỗi lần repaint.
        [ShowInInspector, ReadOnly, DisplayAsString(false), LabelText("Nội dung nguồn")]
        private string _sourceSummary = "-";

        [ShowInInspector, ReadOnly, DisplayAsString, LabelText("Map hiện tại")]
        private string CurrentSummary => HasContext
            ? $"{context.PathCount} path · {NormalHolderCount} holder (+{ContinueHolderCount} continue) · " +
              $"{context.LightNumber} ball · velocity {context.SpeedMoving:0.###} · " +
              $"out of duration {context.DefaultOutOfDuration:0.###}s"
            : "-";

        [Title("Tuỳ chọn")]
        [SerializeField, HideLabel]
        private LevelLayoutCopyOptions options = new();

        [PropertySpace]
        [Button("Copy layout vào map đang mở", ButtonSizes.Large), GUIColor(0.5f, 0.85f, 0.5f)]
        [EnableIf(nameof(CanCopy)), DisableInPlayMode]
        private void CopyLayout()
        {
            EnsureContext();
            if (!CanCopy()) return;

            bool proceed = EditorUtility.DisplayDialog(
                "Copy Layout",
                "Path của map hiện tại sẽ bị dựng lại và các holder bị đặt lại vị trí. Tiếp tục?",
                "Copy", "Cancel");
            if (!proceed) return;

            var result = _copyService.Copy(context, sourceLevel.text, options);
            _lastResult = result.message;
            if (!result.ok) Debug.LogWarning($"[CopyLayoutWindow] {result.message}", context);

            SceneView.RepaintAll();
            Repaint();
        }

        [ShowInInspector, ReadOnly, DisplayAsString(false), LabelText("Kết quả")]
        private string _lastResult = "-";

        private bool HasContext => context != null;

        private bool CanCopy() => HasContext && sourceLevel != null;

        private int NormalHolderCount => CountHolders(false);

        private int ContinueHolderCount => CountHolders(true);

        private int CountHolders(bool isContinue)
        {
            if (!HasContext) return 0;
            int count = 0;
            foreach (var entry in context.Holders)
            {
                if (entry?.view != null && entry.isContinue == isContinue) count++;
            }
            return count;
        }

        private void OnSourceChanged()
        {
            if (sourceLevel != null)
            {
                string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(sourceLevel));
                EditorPrefs.SetString(SourcePrefsKey, guid);
            }
            else
            {
                EditorPrefs.DeleteKey(SourcePrefsKey);
            }

            RefreshSourceSummary();
            Repaint();
        }

        private void RefreshSourceSummary()
        {
            _sourceSummary = sourceLevel != null ? _copyService.Describe(sourceLevel.text) : "-";
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            EnsureContext();
            LoadSourceFromPrefs();
            RefreshSourceSummary();
        }

        private void LoadSourceFromPrefs()
        {
            if (sourceLevel != null || !EditorPrefs.HasKey(SourcePrefsKey)) return;

            string path = AssetDatabase.GUIDToAssetPath(EditorPrefs.GetString(SourcePrefsKey));
            if (!string.IsNullOrEmpty(path)) sourceLevel = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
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
