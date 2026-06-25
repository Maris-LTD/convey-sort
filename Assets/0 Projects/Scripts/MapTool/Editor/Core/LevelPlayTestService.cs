using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BallSort.MapTool.Editor
{
    public class LevelPlayTestService : ILevelPlayTestService
    {
        private const string PlayScenePath = "Assets/0 Projects/Scenes/Loading.unity";

        private readonly ILevelExportService _exportService;

        public LevelPlayTestService() : this(new LevelExportService()) { }

        public LevelPlayTestService(ILevelExportService exportService)
        {
            _exportService = exportService;
        }

        public bool Play(MapAuthoringContext context)
        {
            if (context == null)
            {
                Debug.LogError("[LevelPlayTestService] No context.");
                return false;
            }

            var authoringScene = context.gameObject.scene;
            if (authoringScene.isDirty && !EditorSceneManager.SaveScene(authoringScene))
            {
                return false;
            }

            var data = _exportService.BuildLevelData(context);
            if (data == null) return false;

            // Domain reload on entering play mode wipes statics, so carry the level as JSON in SessionState
            // (survives the reload); PlayTestReturnHook rebuilds TestSession from it after the reload.
            string json = JsonConvert.SerializeObject(data);
            PlayTestReturnHook.Stash(authoringScene.path, json);

            EditorSceneManager.OpenScene(PlayScenePath, OpenSceneMode.Single);
            EditorApplication.isPlaying = true;
            return true;
        }
    }
}
