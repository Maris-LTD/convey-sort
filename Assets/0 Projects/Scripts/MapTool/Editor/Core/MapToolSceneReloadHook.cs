using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    public interface IMapToolContextWindow
    {
        void ReacquireContext();
    }

    // A scene round-trip (e.g. Play Test) destroys the authored scene and reopens it as a fresh instance,
    // leaving every tool window's cached MapAuthoringContext pointing at a destroyed object. Windows only
    // re-resolve on enable/selection-change, so they would show null until the user clicks around. This
    // re-resolves them the moment any scene opens.
    [InitializeOnLoad]
    public static class MapToolSceneReloadHook
    {
        private static readonly IModifierPreviewService ModifierPreview = new ModifierPreviewService();
        private static readonly IMoverAuthoringService MoverAuthoring = new MoverAuthoringService();

        static MapToolSceneReloadHook()
        {
            EditorSceneManager.sceneOpened += OnSceneOpened;
        }

        private static void OnSceneOpened(UnityEngine.SceneManagement.Scene scene, OpenSceneMode mode)
        {
            foreach (var window in Resources.FindObjectsOfTypeAll<EditorWindow>())
            {
                if (window is IMapToolContextWindow contextWindow) contextWindow.ReacquireContext();
            }

            // Mover/modifier previews are HideFlags.DontSave, so a freshly opened scene has none until a tool
            // window rebuilds them. Regenerate here so holders show their movers even with no window open.
#if UNITY_2023_1_OR_NEWER
            var context = Object.FindFirstObjectByType<MapAuthoringContext>();
#else
            var context = Object.FindObjectOfType<MapAuthoringContext>();
#endif
            if (context == null) return;
            ModifierPreview.RefreshAll(context);
            MoverAuthoring.RefreshAll(context);
        }
    }
}
