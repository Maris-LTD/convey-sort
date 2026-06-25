using BallSort.Common.Command;
using BallSort.Common.Pooling;
using BallSort.GameData;
using BallSort.Gameplay.Board;
using BallSort.Gameplay.Events;
using BallSort.Gameplay.GameCamera;
using BallSort.Gameplay.Modifiers;
using BallSort.Gameplay.Services;
using BallSort.Global;
using BallSort.Tutorial;
using Electron.Eject;
using Newtonsoft.Json;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class GameplayBoostrap : MonoBehaviour, IEjectable
    {
        [SerializeField] private LevelData levelData;
        [SerializeField] private HolderManager holderManager;
        [SerializeField] private BoardController boardController;
        [SerializeField] private CameraController cameraController;
        [SerializeField] private GameStatusService gameStatusService;
        [SerializeField] private CommandManager commandManager;
        [SerializeField] private ObjectPooler pooler;
        [SerializeField] private InGameUIManager inGameUIManager;
        [SerializeField] private PostProcessingManager postProcessingManager;
        [SerializeField] private TutorialManager tutorialManager;

        [Inject] private readonly IGameBoosterData _gameBoosterData;
        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IEventBus _eventBus;

        private IBoosterInventory _boosterInventory;
        private BoosterManager _boosterManager;

        private void Awake()
        {
            _eventBus.Clear();
            GameplayRequestBus.Clear();
            var registry = new GameplayRegistry();

            EjectService<IColorReservationService>.Register(new ColorReservationService());
            EjectService<IFrozenManager>.Register(new FrozenManager(_eventBus));
            EjectService<ILockManager>.Register(new LockManager());

            _boosterInventory = new DefaultBoosterInventory(_gameBoosterData, _gameUserData, _eventBus);

            if (pooler != null)
            {
                if (boardController != null)
                {
                    boardController.Initialize(gameStatusService);
                }

                if (holderManager != null)
                {
                    holderManager.Initialize(boardController, registry, gameStatusService);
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

            if (tutorialManager != null)
            {
                tutorialManager.Initialize();
            }

            _eventBus.Subscribe<PlayLevelEvent>(HandlePlayLevelEvent);
            _eventBus.Subscribe<TutorialStartedEvent>(HandleTutorialStartedEvent);
            _eventBus.Subscribe<TutorialCompletedEvent>(HandleTutorialCompletedEvent);

            GameplayRequestBus.RegisterHandler<GetMapDimensionsRequest, MapDimensionsResponse>(HandleGetMapDimensionsRequest);
            GameplayRequestBus.RegisterHandler<GetHolderPositionRequest, HolderPositionResponse>(HandleGetHolderPositionRequest);
        }

        public void Register(IScope scope)
        {
            scope.Register<ISpawner>(pooler);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<ISpawner>();
        }

        private void OnDestroy()
        {
            _eventBus.Unsubscribe<PlayLevelEvent>(HandlePlayLevelEvent);
            _eventBus.Unsubscribe<TutorialStartedEvent>(HandleTutorialStartedEvent);
            _eventBus.Unsubscribe<TutorialCompletedEvent>(HandleTutorialCompletedEvent);
            GameplayRequestBus.UnregisterHandler<GetMapDimensionsRequest, MapDimensionsResponse>(HandleGetMapDimensionsRequest);
            GameplayRequestBus.UnregisterHandler<GetHolderPositionRequest, HolderPositionResponse>(HandleGetHolderPositionRequest);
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

            int loadLevelIndex =  levelIndex;
            
            if (loadLevelIndex > 9)
            {
                loadLevelIndex = 15;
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
                if (tutorialManager != null && tutorialManager.CheckLevelTutorial(levelIndex))
                {
                    tutorialManager.StartTutorial(levelIndex);
                }
                inGameUIManager.SetUp(levelIndex);
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"[GameplayBoostrap] Failed to decompress/deserialize level {levelIndex}: {ex.Message} \n {ex.StackTrace}",
                    this);
            }
        }

        private void Setup(LevelData data)
        {
            levelData = data;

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

            _boosterManager = new BoosterManager(_boosterInventory, holderManager, _eventBus, gameStatusService);

            if (inGameUIManager != null)
            {
                inGameUIManager.Initialize(_boosterManager, _boosterInventory, gameStatusService);
            }
        }

        private void HandleTutorialStartedEvent(TutorialStartedEvent evt)
        {
        }

        private void HandleTutorialCompletedEvent(TutorialCompletedEvent evt)
        {
        }

        private MapDimensionsResponse HandleGetMapDimensionsRequest(GetMapDimensionsRequest request)
        {
            return new MapDimensionsResponse
            {
                Width = levelData?.width ?? 0,
                Height = levelData?.height ?? 0
            };
        }

        private HolderPositionResponse HandleGetHolderPositionRequest(GetHolderPositionRequest request)
        {
            if (holderManager == null)
            {
                return new HolderPositionResponse { Found = false };
            }

            var holders = holderManager.Holders;
            if (request.HolderId < 0 || request.HolderId >= holders.Count)
            {
                return new HolderPositionResponse { Found = false };
            }

            var holder = holders[request.HolderId];
            var holderView = holderManager.GetHolderView(holder);

            if (holderView != null)
            {
                return new HolderPositionResponse
                {
                    Position = holderView.transform.position,
                    Found = true
                };
            }

            return new HolderPositionResponse { Found = false };
        }

        public LevelData LevelData
        {
            get => levelData;
            set => levelData = value;
        }
    }
}