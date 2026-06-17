using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace VcGame.MapTool.Editor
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
        }
    }
}
