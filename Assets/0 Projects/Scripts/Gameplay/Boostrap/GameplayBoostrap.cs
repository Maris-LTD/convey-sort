using System;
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
        [SerializeField] private ObjectPooler pooler;
        [SerializeField] private InGameUIManager inGameUIManager;
        [SerializeField] private PostProcessingManager postProcessingManager;
        [SerializeField] private TutorialManager tutorialManager;
        [SerializeField] private BoosterManager boosterManager;
        [SerializeField] private NewFeatureIntroPresenter newFeatureIntro;

        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IRequestBus _requestBus;

        private void Awake()
        {
            var registry = new GameplayRegistry();

            RegisterServices(registry);

            boardController?.Initialize();
            
            holderManager?.Initialize(boardController, registry, gameStatusService);

            boosterManager?.Initialize();

            postProcessingManager?.Setup();
            
            tutorialManager?.Initialize();
           
            _eventBus.Subscribe<PlayLevelEvent>(HandlePlayLevelEvent);
            _eventBus.Subscribe<TutorialStartedEvent>(HandleTutorialStartedEvent);
            _eventBus.Subscribe<TutorialCompletedEvent>(HandleTutorialCompletedEvent);

            _requestBus.RegisterHandler<GetMapDimensionsRequest, MapDimensionsResponse>(
                HandleGetMapDimensionsRequest);
            _requestBus.RegisterHandler<GetHolderPositionRequest, HolderPositionResponse>(
                HandleGetHolderPositionRequest);
        }

        private void RegisterServices(IGameplayRegistry registry)
        {
            EjectService<IColorReservationService>.Register(new ColorReservationService());
            EjectService<IFrozenManager>.Register(new FrozenManager(_eventBus));
            EjectService<ILongMoverManager>.Register(new LongMoverManager(_eventBus, registry));
            EjectService<ILockManager>.Register(new LockManager());
            EjectService<IBoosterInventory>.Register(new DefaultBoosterInventory(_eventBus));
            EjectService<MNV.IReviveOfferService>.Register(new MNV.ReviveOfferService());
        }

        private void UnregisterServices()
        {
            DisposeAndUnregister<IColorReservationService>();
            DisposeAndUnregister<IFrozenManager>();
            DisposeAndUnregister<ILongMoverManager>();
            DisposeAndUnregister<ILockManager>();
            DisposeAndUnregister<IBoosterInventory>();
            DisposeAndUnregister<MNV.IReviveOfferService>();
        }

        private static void DisposeAndUnregister<T>()
        {
            (Eject.GetService<T>() as IDisposable)?.Dispose();
            EjectService<T>.Unregister();
        }

        public void Register(IScope scope)
        {
            scope.Register<ISpawner>(pooler);
            scope.Register<IGameStatusService>(gameStatusService);
            scope.Register<IGamePause>(gameStatusService);
            scope.Register<BoosterManager>(boosterManager);
            scope.Register<IHolderService>(holderManager);
            scope.Register<IBoardService>(boardController);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<ISpawner>();
            scope.Unregister<IGameStatusService>();
            scope.Unregister<BoosterManager>();
            scope.Unregister<IGamePause>();
            scope.Unregister<IHolderService>();
            scope.Unregister<IBoardService>();
        }

        private void OnDestroy()
        {
            _eventBus.Unsubscribe<PlayLevelEvent>(HandlePlayLevelEvent);
            _eventBus.Unsubscribe<TutorialStartedEvent>(HandleTutorialStartedEvent);
            _eventBus.Unsubscribe<TutorialCompletedEvent>(HandleTutorialCompletedEvent);
            _requestBus.UnregisterHandler<GetMapDimensionsRequest, MapDimensionsResponse>(
                HandleGetMapDimensionsRequest);
            _requestBus.UnregisterHandler<GetHolderPositionRequest, HolderPositionResponse>(
                HandleGetHolderPositionRequest);

            postProcessingManager?.Clear();

            boardController?.Clear();

            UnregisterServices();
        }

        private void HandlePlayLevelEvent(PlayLevelEvent evt)
        {
            Setup(evt.LevelIndex);
        }

        private async void Setup(int levelIndex)
        {
            if (TestSession.HasPendingLevel)
            {
                Setup(TestSession.Consume());
                inGameUIManager.SetUp(levelIndex);
                return;
            }

            try
            {
                // TODO(camdebug): log tạm để chẩn đoán lệch camera — xoá sau khi xong
                int beforeFrame = Time.frameCount;
                Debug.Log($"[CamDebug] Boostrap.Setup BEGIN lv={levelIndex} f={beforeFrame}");
                // Lineup platform (LiveOps) trước, LevelLoader tự fallback bundled Resources;
                // vị trí vượt lineup được clamp về level cuối (thay clamp 150 cứng cũ).
                LevelData data = await LevelLoader.LoadAsync(levelIndex);
                Debug.Log($"[CamDebug] Boostrap.Setup DATA lv={levelIndex} awaitFrames={Time.frameCount - beforeFrame} size={(data != null ? $"{data.width}x{data.height}" : "NULL")}");
                if (data == null)
                {
                    Debug.LogError($"[GameplayBoostrap] Level {levelIndex} not available (no lineup, no bundled asset).", this);
                    return;
                }

                Setup(data);

                inGameUIManager.SetUp(levelIndex);

                if (newFeatureIntro == null || !newFeatureIntro.TryShow(levelIndex, gameStatusService, () => StartLevelTutorial(levelIndex)))
                {
                    StartLevelTutorial(levelIndex);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError(
                    $"[GameplayBoostrap] Failed to load level {levelIndex}: {ex.Message} \n {ex.StackTrace}",
                    this);
            }
        }

        private void StartLevelTutorial(int levelIndex)
        {
            if (tutorialManager != null && tutorialManager.CheckLevelTutorial(levelIndex))
            {
                tutorialManager.StartTutorial(levelIndex);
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
                boardController.SetupPath(levelData.pathData, levelData.lightData.number, levelData.speedMoving);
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

            if (inGameUIManager != null)
            {
                inGameUIManager.Initialize();
            }

            if (gameStatusService != null)
            {
                gameStatusService.Clear();
                gameStatusService.SetUp();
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