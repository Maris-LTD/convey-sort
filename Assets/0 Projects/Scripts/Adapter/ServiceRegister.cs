using System.Collections.Generic;
using BallSort.Adapter;
using BallSort.GameFlow;
using BallSort.Gameplay.FloatingChest;
using BallSort.UserSegment;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Events;
using Games.Core.Singletons;
using Games.Core.Ui;
using Games.Modules.Feedback;
using Games.Modules.GameFlow;
using UnityEngine;

namespace BallSort
{
    public class ServiceRegister : PersistentMonoBehaviourSingleton<ServiceRegister>, IEjectable
    {
        [SerializeField] private RewardItemFactory rewardItems = new();
        [SerializeField] private UiThemeConfig uiTheme;

        private readonly GameEventRelay _eventRelay = new();
        private readonly ModuleInstaller _modules = new();
        private readonly IapComposition _iap = new();
        private readonly AdsComposition _ads = new();
        private System.IDisposable _adsImpressionSub;
        private bool _adShowing;
        private float _adShowingSince;

        public void Register(IScope scope)
        {
            EjectService<IUiTheme>.Register(uiTheme);
            var moduleSaveStore = new PrefsModuleSaveStore();
            EjectService<IModuleSaveStore>.Register(moduleSaveStore);
            EjectService<IModulePrefs>.Register(new PrefsModulePrefs(ModuleSaveMigration.LegacyPrefsRules));
            ModuleSaveMigration.Run(moduleSaveStore);

            _iap.Register();

            var segmentStore = new SegmentTrackingStore();
            segmentStore.Load();
            var segmentConfig = new ReloadableSegmentConfig(new RemoteSegmentConfigSource());
            var segmentService = new SegmentService(segmentStore,
                new SegmentKeyBuilder(CreateSegmentDimensions(segmentConfig)), segmentConfig);
            EjectService<ISegmentTrackingStore>.Register(segmentStore);
            EjectService<ISegmentService>.Register(segmentService);
            EjectService<SegmentHook>.Register(new SegmentHook(segmentStore));

            _ads.Register(segmentService);
            EjectService<INotificationPermission>.Register(new NotificationPermissionAdapter());
            EjectService<IShopEntry>.Register(new Games.Modules.Shop.ShopEntry());
            EjectService<ILevelSession>.Register(new LevelSessionAdapter());
            EjectService<ILevelTrackerManager>.Register(new LevelManagerAdapter());
            EjectService<IGameplayHost>.Register(new GameplayHostAdapter());
            EjectService<IUiAnalytics>.Register(new UiAnalyticsAdapter());
            EjectService<IGameAnalytics>.Register(new GameAnalyticsAdapter());
            EjectService<IRewardGranter>.Register(new RewardGranterAdapter());
            EjectService<IGameRemoteConfig>.Register(new GameRemoteConfigAdapter());
            EjectService<IAvatarProvider>.Register(new AvatarProviderAdapter());
            EjectService<IUiFeedback>.Register(new UiFeedbackAdapter());
            EjectService<IFeedbackSettings>.Register(new FeedbackSettingsService());
            EjectService<IRewardDisplayState>.Register(new RewardDisplayStateAdapter());
            EjectService<IPageNavigator>.Register(new PageNavigatorAdapter());
            EjectService<IRewardPresenter>.Register(new RewardPresenterAdapter());
            EjectService<IProfileEditor>.Register(new ProfileEditorAdapter());
            EjectService<IRewardItemFactory>.Register(rewardItems);
            EjectService<IRewardIconProvider>.Register(rewardItems);
            EjectService<IPlayerActivityLog>.Register(new PlayerActivityLogAdapter(segmentStore));
            EjectService<IRewardFly>.Register(new RewardFlyAdapter());
            EjectService<IRewardClaimFlyPlayer>.Register(new RewardClaimFlyPlayerAdapter());
            EjectService<IGameplayLauncher>.Register(new GameplayLauncherAdapter());
            var chestConfig = Resources.Load<FloatingChestConfig>("FloatingChestConfig");
            EjectService<IFloatingChestService>.Register(new FloatingChestService(chestConfig, moduleSaveStore, new RewardGranterAdapter()));
            var moduleUi = new ModuleUiRegistry();
            EjectService<IModuleUiRegistry>.Register(moduleUi);
            GameSlotContents.Provide(moduleUi);
            EjectService<ModuleInstaller>.Register(_modules);
        }

        private void Start()
        {
            _eventRelay.Install();
            _modules.Install();
            _iap.Start();
        }

        private static IReadOnlyList<ISegmentDimension> CreateSegmentDimensions(ISegmentConfig config)
        {
            var device = new UnityDeviceInfoProvider();
            return new ISegmentDimension[]
            {
                new EngagementDimension(config),
                new SkillDimension(config),
                new MonetizationDimension(new GameMonetizationMetrics(), config),
                new MotivationDimension(config),
                new BoosterUsageDimension(config),
                new PlatformDimension(device),
                new GeoDimension(device),
            };
        }

        public void Unregister(IScope scope)
        {
            _modules.Uninstall();
            _eventRelay.Uninstall();
            _iap.Unregister();
            _ads.Unregister();

            EjectService<SegmentHook>.Unregister();
            EjectService<ISegmentService>.Unregister();
            EjectService<ISegmentTrackingStore>.Unregister();
            EjectService<INotificationPermission>.Unregister();
            EjectService<IShopEntry>.Unregister();
            EjectService<ILevelSession>.Unregister();
            EjectService<ILevelTrackerManager>.Unregister();
            EjectService<IGameplayHost>.Unregister();
            EjectService<IUiAnalytics>.Unregister();
            EjectService<IGameAnalytics>.Unregister();
            EjectService<IRewardGranter>.Unregister();
            EjectService<IGameRemoteConfig>.Unregister();
            EjectService<IAvatarProvider>.Unregister();
            EjectService<IUiFeedback>.Unregister();
            EjectService<IFeedbackSettings>.Unregister();
            EjectService<IRewardDisplayState>.Unregister();
            EjectService<IPageNavigator>.Unregister();
            EjectService<IRewardPresenter>.Unregister();
            EjectService<IProfileEditor>.Unregister();
            EjectService<IRewardItemFactory>.Unregister();
            EjectService<IRewardIconProvider>.Unregister();
            EjectService<IPlayerActivityLog>.Unregister();
            EjectService<IRewardFly>.Unregister();
            EjectService<IRewardClaimFlyPlayer>.Unregister();
            EjectService<IGameplayLauncher>.Unregister();
            EjectService<IFloatingChestService>.Unregister();
            EjectService<IModuleUiRegistry>.Unregister();
            EjectService<ModuleInstaller>.Unregister();
            EjectService<IModulePrefs>.Unregister();
            EjectService<IModuleSaveStore>.Unregister();
            EjectService<IUiTheme>.Unregister();

            _adsImpressionSub?.Dispose();
            _adsImpressionSub = null;
        }
    }
}
