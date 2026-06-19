using Newtonsoft.Json;
using UnityEngine;
using VcGame.Common.Command;
using VcGame.Common.Pooling;
using VcGame.GameData;
using VcGame.GameFlow;
using VcGame.Gameplay.Board;
using VcGame.Gameplay.Services;
using VcGame.Gameplay.GameCamera;
using VcGame.Gameplay.Events;
using VcGame.Global;

namespace VcGame.Gameplay.Testing
{
    public class GameplayBoostrap : MonoBehaviour
    {
        [SerializeField] private LevelData levelData;
        [SerializeField] private HolderManager holderManager;
        [SerializeField] private BoardController boardController;
        [SerializeField] private CameraController cameraController;
        [SerializeField] private GameStatusService gameStatusService;
        [SerializeField] private CommandManager commandManager;
        [SerializeField] private ObjectPooler pooler;
        [SerializeField] private bool isTestingMode;
        [SerializeField] private InGameUIManager inGameUIManager;
        [SerializeField] private PostProcessingManager postProcessingManager;

        private IBoosterInventory _boosterInventory;
        private BoosterManager _boosterManager;

        private void Awake()
        {
            GameplayEventBus.Clear();
            GameplayRequestBus.Clear();
            var registry = new GameplayRegistry();

            _boosterInventory = new DefaultBoosterInventory();

            if (pooler != null)
            {
                if (boardController != null)
                {
                    boardController.Initialize(pooler, gameStatusService);
                }

                if (holderManager != null)
                {
                    holderManager.Initialize(boardController, registry, pooler, gameStatusService);
                }
            }
            else
            {
                Debug.LogError("[TestGameplay] ObjectPooler is not assigned in the Inspector.", this);
            }

            if (gameStatusService != null && holderManager != null)
            {
                gameStatusService.Initialize(holderManager);
            }

            if (postProcessingManager != null)
            {
                postProcessingManager.Setup();
            }

            GameplayEventBus.Subscribe<PlayLevelEvent>(HandlePlayLevelEvent);
        }

        private void OnDestroy()
        {
            GameplayEventBus.Unsubscribe<PlayLevelEvent>(HandlePlayLevelEvent);
            if (_boosterManager != null)
            {
                _boosterManager.Dispose();
                _boosterManager = null;
            }
            if (_boosterInventory is System.IDisposable disposableInventory)
            {
                disposableInventory.Dispose();
            }
            
            postProcessingManager?.Clear();
            
            _boosterInventory = null;
            boardController.Clear();
        }

        private void HandlePlayLevelEvent(PlayLevelEvent evt)
        {
            Setup(evt.LevelIndex);
        }

        private void Setup(int levelIndex)
        {
            if (TestSession.HasPendingLevel)
            {
                Setup(TestSession.Consume());
                inGameUIManager.SetUp(levelIndex);
                return;
            }

            if (isTestingMode)
            {
                Setup(levelData);
                inGameUIManager.SetUp(levelIndex);
                return;
            }

            int loadLevelIndex =  levelIndex;
            
            if (loadLevelIndex > 7)
            {
                loadLevelIndex = 7;
            }

            TextAsset levelAsset = Resources.Load<TextAsset>($"Levels/{loadLevelIndex}");
            if (levelAsset == null)
            {
                Debug.LogError($"[GameplayBoostrap] Level {loadLevelIndex} asset not found in Resources/Levels.", this);
                return;
            }

            try
            {
                string decompressed = GzipStringHelper.Decompress(levelAsset.text);
                LevelData data = JsonConvert.DeserializeObject<LevelData>(decompressed);
                Setup(data);
                inGameUIManager.SetUp(levelIndex);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[GameplayBoostrap] Failed to decompress/deserialize level {levelIndex}: {ex.Message}",
                    this);
            }
        }

        private void Setup(LevelData data)
        {
            this.levelData = data;

            if (levelData == null)
            {
                Debug.LogError("[GameplayBoostrap] levelData is null! Cannot setup gameplay.", this);
                return;
            }

            if (cameraController != null)
            {
                cameraController.SetCameraSize(new Vector2(levelData.width, levelData.height));
            }
            else
            {
                Debug.LogWarning("cameraController is null.", this);
            }

            if (boardController != null && levelData.pathData != null)
            {
                boardController.IsForward = levelData.moveDir != -1;
                boardController.SetupPath(levelData.pathData, levelData.lightData.number);
            }
            else
            {
                Debug.LogWarning("boardController or levelData.pathData is null.", this);
            }

            if (holderManager != null)
            {
                holderManager.SetUp(levelData);
            }
            else
            {
                Debug.LogWarning("holderManager is null.", this);
            }

            // Recreate and initialize booster manager for this level run
            if (_boosterManager != null)
            {
                _boosterManager.Dispose();
                _boosterManager = null;
            }

            _boosterManager = new BoosterManager(_boosterInventory, holderManager, gameStatusService);

            if (inGameUIManager != null)
            {
                inGameUIManager.Initialize(_boosterManager, _boosterInventory, gameStatusService);
            }
        }

        public LevelData LevelData
        {
            get => levelData;
            set => levelData = value;
        }

        private void Update()
        {
#if ENABLE_INPUT_SYSTEM
            if (UnityEngine.InputSystem.Keyboard.current != null &&
                UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame)
#else
                if (Input.GetKeyDown(KeyCode.Space))
#endif
            {
                Debug.Log("Add Slot");
                boardController.AddSlotRuntime();
            }
        }


#if UNITY_EDITOR

        [SerializeField] private string folderPath;
        [SerializeField] private string fileName;

        [ContextMenu("Extract level data")]
        public void ExtractData()
        {
            if (LevelData == null)
            {
                Debug.LogError("[GameplayBoostrap] LevelData is null, cannot extract data.", this);
                return;
            }

            if (string.IsNullOrEmpty(folderPath) || string.IsNullOrEmpty(fileName))
            {
                Debug.LogError("[GameplayBoostrap] folderPath or fileName is empty. Please set them in the Inspector.",
                    this);
                return;
            }

            try
            {
                var json = JsonConvert.SerializeObject(LevelData, Formatting.Indented);

                var compressString = GzipStringHelper.Compress(json);

                if (!System.IO.Directory.Exists(folderPath))
                {
                    System.IO.Directory.CreateDirectory(folderPath);
                }

                string actualFileName = fileName;
                if (!actualFileName.EndsWith(".txt"))
                {
                    actualFileName += ".txt";
                }

                string filePath = System.IO.Path.Combine(folderPath, actualFileName);
                System.IO.File.WriteAllText(filePath, compressString);

                Debug.Log($"[GameplayBoostrap] Level data extracted successfully to: {filePath}", this);

                UnityEditor.AssetDatabase.Refresh();
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[GameplayBoostrap] Failed to extract level data: {ex.Message}", this);
            }
        }

#endif
    }
}