using BallSort.GameData;
using BallSort.Global;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    [InitializeOnLoad]
    public static class PlayTestReturnHook
    {
        private const string ReturnSceneKey = "MapTool.PlayTest.ReturnScene";
        private const string PendingLevelKey = "MapTool.PlayTest.PendingLevel";

        static PlayTestReturnHook()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        public static void Stash(string authoringScenePath, string levelJson)
        {
            SessionState.SetString(ReturnSceneKey, authoringScenePath);
            SessionState.SetString(PendingLevelKey, levelJson);
        }

        // Runs after the enter-play-mode domain reload, before the first scene Awake — the safe point to
        // rebuild the static TestSession that the reload wiped.
        [InitializeOnEnterPlayMode]
        private static void RestorePendingLevel()
        {
            string json = SessionState.GetString(PendingLevelKey, string.Empty);
            if (string.IsNullOrEmpty(json)) return;

            SessionState.EraseString(PendingLevelKey);
            var level = JsonConvert.DeserializeObject<LevelData>(json);
            if (level != null) TestSession.Prepare(level);
        }

        // On stopping play, return to the authoring scene saved before the test (it preserves the exact
        // authored state — no rebuild needed).
        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredEditMode) return;

            string scenePath = SessionState.GetString(ReturnSceneKey, string.Empty);
            bool hadPlayTest = !string.IsNullOrEmpty(scenePath)
                || !string.IsNullOrEmpty(SessionState.GetString(PendingLevelKey, string.Empty));
            if (!hadPlayTest) return;

            // Always clean up, even when the scene path is empty (unsaved authoring scene) or play entry was
            // aborted — otherwise a stale PendingLevel would hijack the next normal Play and testing mode stays on.
            SessionState.EraseString(ReturnSceneKey);
            SessionState.EraseString(PendingLevelKey);
            TestSession.Clear();
            GlobalService.IsTestingMode = false;

            if (!string.IsNullOrEmpty(scenePath) && EditorSceneManager.GetActiveScene().path != scenePath)
            {
                EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            }
        }
    }
}
