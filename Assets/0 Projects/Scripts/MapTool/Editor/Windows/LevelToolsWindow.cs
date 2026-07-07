using System.Linq;
using BallSort.MapTool.Editor.Validation;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEditor;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    /// <summary>
    /// Level tools: export the authored map to the gzip level format the runtime loads, and reload an
    /// existing level back into the scene for editing (round-trip). Export runs validation first.
    /// </summary>
    public class LevelToolsWindow : OdinEditorWindow, IMapToolContextWindow
    {
        [MenuItem("VcGame/Map Tool/Level Tools")]
        private static void Open()
        {
            var window = GetWindow<LevelToolsWindow>("Level Tools");
            window.minSize = new Vector2(340, 260);
            window.Show();
        }

        private readonly ILevelExportService _exportService = new LevelExportService();
        private readonly ILevelImportService _importService = new LevelImportService();
        private readonly ILevelPlayTestService _playTestService = new LevelPlayTestService();
        private readonly MapValidationRunner _runner = new();

        [Title("Map")]
        [SerializeField, Required]
        private MapAuthoringContext context;

        [Title("Export")]
        [FolderPath(RequireExistingPath = false)]
        [SerializeField, Tooltip("Folder the level file is written to (created if missing).")]
        private string exportFolder = "Assets/0 Projects/Resources/Levels";

        [SerializeField, Tooltip("Level file name (the runtime loads by index, e.g. 0). '.txt' is added.")]
        private string fileName = "0";

        [Button(ButtonSizes.Large), GUIColor(0.5f, 0.85f, 0.5f), EnableIf(nameof(HasContext))]
        private void ExportLevel()
        {
            EnsureContext();
            if (context == null) return;

            var issues = _runner.Run(context);
            int errors = issues.Count(i => i.Severity == ValidationSeverity.Error);
            if (errors > 0)
            {
                bool proceed = EditorUtility.DisplayDialog(
                    "Validation",
                    $"{errors} validation error(s) found (see the Validator window). Export anyway?",
                    "Export anyway", "Cancel");
                if (!proceed) return;
            }

            string file = fileName.EndsWith(".txt") ? fileName : fileName + ".txt";
            string path = System.IO.Path.Combine(exportFolder, file);
            if (System.IO.File.Exists(path))
            {
                bool overwrite = EditorUtility.DisplayDialog(
                    "Overwrite File?",
                    $"A file named '{file}' already exists. Do you want to overwrite it?",
                    "Overwrite", "Cancel");
                if (!overwrite) return;
            }

            _exportService.Export(context, exportFolder, fileName);
        }

        [Title("Play Test")]
        [Button(ButtonSizes.Large), GUIColor(0.95f, 0.8f, 0.4f), EnableIf(nameof(HasContext)), DisableInPlayMode]
        [InfoBox("Builds the current map into memory and runs it in the Play scene. Returns to this scene when you stop.")]
        private void PlayTest()
        {
            EnsureContext();
            if (context == null) return;
            _playTestService.Play(context);
        }

        private const string LevelAssetPrefsKey = "BallSort.MapTool.LevelToolsWindow.LevelAsset";

        [Title("Load (round-trip)")]
        [SerializeField, Tooltip("The gzip level text asset to load back into the scene.")]
        [OnValueChanged(nameof(OnLevelAssetChanged))]
        private TextAsset levelAsset;

        private void OnLevelAssetChanged()
        {
            if (levelAsset != null)
            {
                string path = AssetDatabase.GetAssetPath(levelAsset);
                string guid = AssetDatabase.AssetPathToGUID(path);
                EditorPrefs.SetString(LevelAssetPrefsKey, guid);
            }
            else
            {
                EditorPrefs.DeleteKey(LevelAssetPrefsKey);
            }
        }

        [Button(ButtonSizes.Large), GUIColor(0.6f, 0.8f, 1f), EnableIf(nameof(CanLoad))]
        private void LoadLevel()
        {
            EnsureContext();
            if (context == null || levelAsset == null) return;

            bool proceed = EditorUtility.DisplayDialog(
                "Load Level",
                "This clears the current authored content and rebuilds it from the file. Continue?",
                "Load", "Cancel");
            if (!proceed) return;

            _importService.LoadIntoScene(context, levelAsset.text);
        }

        private bool HasContext => context != null;
        private bool CanLoad => context != null && levelAsset != null;

        protected override void OnEnable()
        {
            base.OnEnable();
            EnsureContext();
            LoadLevelAssetFromPrefs();
        }

        private void LoadLevelAssetFromPrefs()
        {
            if (EditorPrefs.HasKey(LevelAssetPrefsKey))
            {
                string guid = EditorPrefs.GetString(LevelAssetPrefsKey);
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!string.IsNullOrEmpty(path))
                {
                    levelAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
                }
            }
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
