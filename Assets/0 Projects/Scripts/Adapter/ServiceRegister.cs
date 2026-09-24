using System.Collections.Generic;
using BallSort.Analytics;
using BallSort.OutGame;
using BallSort.UserSegment;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Events;
using Games.Core.Singletons;
using Games.Core.Ui;
using Games.Modules.Feedback;
using Games.Modules.GameFlow;
using MNV;
using UnityEngine;

namespace BallSort
{
    public class ServiceRegister : PersistentMonoBehaviourSingleton<ServiceRegister>, IEjectable
    {
        [SerializeField] private RewardItemFactory rewardItems = new();
        [SerializeField] private UiThemeConfig uiTheme;

        // Backstop cho ca không có callback nào về (crash/ANR trong lúc ad đang mở): quá ngưỡng này
        // thì coi như không còn ad, thà flush level_fail hơi sớm còn hơn mất hẳn phần còn lại session.
        private const float AdShowingTimeoutSeconds = 180f;

        private readonly GameEventRelay _eventRelay = new();
        private readonly ModuleInstaller _modules = new();
        private readonly IapComposition _iap = new();
        private readonly AdsComposition _ads = new();
        private LevelAnalyticsTracker _levelAnalytics;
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

            var shopData = new IAPDataConfig();
            EjectService<IShopData>.Register(shopData);
            var iapService = new IapService(shopData);
            EjectService<IIapService>.Register(iapService);
            _iap.Register(shopData, iapService);

            var segmentStore = new SegmentTrackingStore();
            segmentStore.Load();
            var segmentConfig = new ReloadableSegmentConfig(new RemoteSegmentConfigSource());
            var segmentService = new SegmentService(segmentStore,
                new SegmentKeyBuilder(CreateSegmentDimensions(segmentConfig)), segmentConfig);
            EjectService<ISegmentTrackingStore>.Register(segmentStore);
            EjectService<ISegmentService>.Register(segmentService);
            EjectService<SegmentHook>.Register(new SegmentHook(segmentStore));

            EjectService<IAdsConfigService>.Register(CreateAdsConfigService(segmentService));
            EjectService<IGameAdsService>.Register(new GameAdsManager(_ads.Register()));
            EjectService<IGameAds>.Register(new GameAdsAdapter());
            EjectService<INotificationPermission>.Register(new NotificationPermissionAdapter());
            EjectService<IShopEntry>.Register(new Games.Modules.Shop.ShopEntry());
            EjectService<ILevelSession>.Register(new LevelSessionAdapter());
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

            if (!Global.AppBuildVariant.TrackingEnabled)
            {
                return;
            }

            BallSort.Analytics.AnalyticsDebug.Log("ServiceRegister.Start(): khởi tạo analytics trackers.");
            _levelAnalytics = new LevelAnalyticsTracker(EventBusAdapter.Instance);
            _levelAnalytics.Initialize();

         
            var adsAnalyticsGo = new GameObject("AdsAnalyticsTracker");
            DontDestroyOnLoad(adsAnalyticsGo);
            adsAnalyticsGo.AddComponent<AdsAnalyticsTracker>().Init();

            // Ad fullscreen gây OnApplicationPause(true) giả -> phải biết để không flush nhầm level_fail.
            _adsImpressionSub = EventBusAdapter.Instance
                .SubscribeAsDisposable<Gameplay.Events.TrackAdsImpressionEvent>(OnAdsImpression);
        }

        private void OnAdsImpression(Gameplay.Events.TrackAdsImpressionEvent e)
        {
            _adShowing = e.isOpen;
            if (e.isOpen)
                _adShowingSince = Time.realtimeSinceStartup;
        }
        private bool IsAdShowing()
        {
            if (!_adShowing) return false;

            var funnel = AdsAnalyticsTracker.Instance;
            if (funnel != null && !funnel.IsShowing)
            {
                _adShowing = false;
                return false;
            }

            if (Time.realtimeSinceStartup - _adShowingSince >= AdShowingTimeoutSeconds)
            {
                AnalyticsDebug.Log(
                    $"Cờ ad-đang-mở treo quá {AdShowingTimeoutSeconds}s -> hạ cờ, tiếp tục flush level_fail.");
                _adShowing = false;
                return false;
            }

            return true;
        }

        // Kill app ở màn thua = mất hẳn level_fail: _lossPending chỉ được flush lúc retry hoặc quit.
        // SDK đã persist queue xuống disk nên bắn ở đây là sống qua session-kill.
        //
        // Bỏ qua khi đang có ad fullscreen: rewarded revive mở từ màn thua cũng đẩy app sang
        // pause, flush ở đó sẽ ra CẢ level_fail lẫn level_complete cho cùng một lượt.
        private void OnApplicationPause(bool pauseStatus)
        {
            if (IsAdShowing()) return;

            if (pauseStatus)
                _levelAnalytics?.FlushPendingFail();
        }

        protected override void OnApplicationQuit()
        {
            base.OnApplicationQuit();
            _levelAnalytics?.FlushPendingFail();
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

        private static IAdsConfigService CreateAdsConfigService(ISegmentService segmentService)
        {
            return new AdsConfigService(
                new RemoteAdsConfigSource(),
                new SemicolonAdsConfigParser(),
                new SegmentMatcher(),
                new AdsConfigSelector(),
                new GamePlacementMap(),
                new GameAdsUserContext(segmentService),
                new InterCadenceTracker(),
                new RewardLimitTracker());
        }

        public void Unregister(IScope scope)
        {
            _modules.Uninstall();
            _eventRelay.Uninstall();
            _iap.Unregister();
            _ads.Unregister();

            EjectService<IIapService>.Unregister();
            EjectService<IShopData>.Unregister();
            EjectService<SegmentHook>.Unregister();
            EjectService<ISegmentService>.Unregister();
            EjectService<ISegmentTrackingStore>.Unregister();
            EjectService<IAdsConfigService>.Unregister();
            EjectService<IGameAdsService>.Unregister();
            EjectService<IGameAds>.Unregister();
            EjectService<INotificationPermission>.Unregister();
            EjectService<IShopEntry>.Unregister();
            EjectService<ILevelSession>.Unregister();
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
            EjectService<IModuleUiRegistry>.Unregister();
            EjectService<ModuleInstaller>.Unregister();
            EjectService<IModulePrefs>.Unregister();
            EjectService<IModuleSaveStore>.Unregister();
            EjectService<IUiTheme>.Unregister();

            _adsImpressionSub?.Dispose();
            _adsImpressionSub = null;
            _levelAnalytics?.Dispose();
            _levelAnalytics = null;
        }
    }
}