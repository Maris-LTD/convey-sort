using System;
using BallSort.Common.Pooling;
using BallSort.GameData;
using BallSort.Gameplay.Board;
using BallSort.Gameplay.Events;
using BallSort.Gameplay.GameCamera;
using BallSort.Gameplay.Modifiers;
using BallSort.Gameplay.Services;
using BallSort.Global;
using BallSort.LevelBalance;
using BallSort.Tutorial;
using Electron.Eject;
using Games.Core.Events;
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
        [SerializeField] private TutorialManager tutorialManager;
        [SerializeField] private BoosterManager boosterManager;
        [SerializeField] private NewFeatureIntroPresenter newFeatureIntro;
        [SerializeField] private ColorConfigDb colorConfig;
        [SerializeField] private bool logLevelBalance = true;
        
        [Inject] private readonly IEventBus _eventBus;
        [Inject] private readonly IRequestBus _requestBus;
        [Inject] private readonly ILevelBalanceService _levelBalanceService;

        private GameLevelBalanceContext _levelBalanceContext;
        private FocusLayerHighlighter _focusLayerHighlighter;

        private void Awake()
        {
            var registry = new GameplayRegistry();

            RegisterServices(registry);

            boardController?.Initialize();
            
            holderManager?.Initialize(boardController, registry, gameStatusService);

            boosterManager?.Initialize();

            _focusLayerHighlighter = new FocusLayerHighlighter(_eventBus, cameraController);
            _focusLayerHighlighter.Setup();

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
            EjectService<IChainedMoverManager>.Register(new ChainedMoverManager(_eventBus));
            EjectService<ILockManager>.Register(new LockManager());
            EjectService<ICamouflageRevealService>.Register(new CamouflageRevealService());
            EjectService<IGlassConveyorService>.Register(new GlassConveyorManager(_eventBus));
            EjectService<IBoosterInventory>.Register(new DefaultBoosterInventory(_eventBus));
            EjectService<Games.Modules.Shop.IReviveOfferService>.Register(new Games.Modules.Shop.ReviveOfferService());
            LevelBalanceLog.Enabled = logLevelBalance;
            var levelBalanceStore = new PlayerPrefsLevelBalanceStore();
            _levelBalanceContext = new GameLevelBalanceContext(levelBalanceStore);
            EjectService<ILevelBalanceService>.Register(
                LevelBalanceServiceFactory.CreateRemote(colorConfig, _levelBalanceContext, levelBalanceStore));
        }

        private void UnregisterServices()
        {
            DisposeAndUnregister<IColorReservationService>();
            DisposeAndUnregister<IFrozenManager>();
            DisposeAndUnregister<ILongMoverManager>();
            DisposeAndUnregister<IChainedMoverManager>();
            DisposeAndUnregister<ILockManager>();
            DisposeAndUnregister<ICamouflageRevealService>();
            DisposeAndUnregister<IGlassConveyorService>();
            DisposeAndUnregister<IBoosterInventory>();
            DisposeAndUnregister<Games.Modules.Shop.IReviveOfferService>();
            DisposeAndUnregister<ILevelBalanceService>();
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

            _focusLayerHighlighter?.Clear();

            boardController?.Clear();

            UnregisterServices();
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

            try
            {
                // Đọc đồng bộ: cổng LevelLoader.EnsureReady ở phía gọi đã lo phần chờ mạng, nhờ
                // vậy board dựng xong trong đúng frame nhận PlayLevelEvent.
                LevelData data = LevelLoader.Load(levelIndex);
                if (data == null)
                {
                    Debug.LogError($"[GameplayBoostrap] Level {levelIndex} not available (no lineup, no bundled asset).", this);
                    return;
                }

                _levelBalanceContext.NotifyLevelStarted(levelIndex);
                data = _levelBalanceService.ResolveLevel(data);

                Setup(data, levelIndex);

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

        private void Setup(LevelData data, int levelIndex = 0)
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
                int extraSlots = levelData.lightData != null ? levelData.lightData.extraNumber : 0;
                boardController.SetupPath(levelData.pathData, levelData.lightData.number, levelData.speedMoving,
                    levelData.defaultOutOfDuration, extraSlots);
            }
            else
            {
                Debug.LogWarning("boardController or levelData.pathData is null.", this);
            }

            // Phải nạp TRƯỚC holderManager.SetUp: Holder.StartLevel() có thể lột ngay lúc dựng board
            // (level author sẵn một holder đầy camo ball), lúc đó hàng đợi phải sẵn sàng.
            Eject.GetService<ICamouflageRevealService>()?.LoadLevel(levelData.camouflageData);

            if (holderManager != null)
            {
                holderManager.SetUp(levelData, levelIndex);
            }
            else
            {
                Debug.LogWarning("holderManager is null.", this);
            }

            // Sau holderManager.SetUp: tunnel lấy hình dạng từ path và tự dò các holder bị nó chắn,
            // nên cả path lẫn holder đều phải tồn tại trước.
            Eject.GetService<IGlassConveyorService>()?.LoadLevel(levelData.glassConveyors);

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

            if (holderView == null)
            {
                return new HolderPositionResponse { Found = false };
            }

            if (request.MoverIndex >= 0 && request.MoverIndex < holderView.SlotCount)
            {
                var moverView = holderView.GetMoverView(request.MoverIndex);
                if (moverView != null)
                {
                    return new HolderPositionResponse { Position = moverView.transform.position, Found = true };
                }

                // Slot rỗng: vẫn trả vị trí slot để tutorial có chỗ trỏ tay.
                var slot = holderView.GetSlot(request.MoverIndex);
                if (slot != null)
                {
                    return new HolderPositionResponse { Position = slot.position, Found = true };
                }
            }

            return new HolderPositionResponse
            {
                Position = holderView.transform.position,
                Found = true
            };
        }

        public LevelData LevelData
        {
            get => levelData;
            set => levelData = value;
        }
    }
}