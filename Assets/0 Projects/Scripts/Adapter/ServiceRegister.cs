using System.Collections.Generic;
using BallSort.Analytics;
using BallSort.Common.Singleton;
using BallSort.OutGame;
using BallSort.UserSegment;
using Electron.Eject;
using MNV.Monetization;
using UnityEngine;

namespace BallSort
{
    public class ServiceRegister : PersistentMonoBehaviourSingleton<ServiceRegister>, IEjectable
    {
        [SerializeField] private OfferCatalogConfig offerCatalog;

        private LevelAnalyticsTracker _levelAnalytics;

        public void Register(IScope scope)
        {
            var shopData = new IAPDataConfig();
            EjectService<IShopData>.Register(shopData);
            EjectService<IIapService>.Register(new IapService(shopData));

            RegisterOfferServices();

            var segmentStore = new SegmentTrackingStore();
            segmentStore.Load();
            var segmentConfig = new SegmentConfig(new RemoteSegmentConfigSource().GetRawConfig());
            var segmentService = new SegmentService(segmentStore, new SegmentKeyBuilder(CreateSegmentDimensions(segmentConfig)));
            EjectService<ISegmentTrackingStore>.Register(segmentStore);
            EjectService<ISegmentService>.Register(segmentService);
            EjectService<SegmentHook>.Register(new SegmentHook(segmentStore));

            EjectService<IAdsConfigService>.Register(CreateAdsConfigService(segmentService));
            EjectService<IGameAdsService>.Register(new GameAdsManager());
        }

        private void Start()
        {
            // Subscribe EventBus ở Start (sau mọi Awake, kể cả EventBusAdapter.Awake()→Clear()).
            // Level analytics đi qua SDK LiveOpsAnalytics.Level (Economy/IAP/UserActivity log
            // trực tiếp tại call-site nên không cần khởi tạo ở đây).
            BallSort.Analytics.AnalyticsDebug.Log("ServiceRegister.Start(): khởi tạo analytics trackers.");
            _levelAnalytics = new LevelAnalyticsTracker(EventBusAdapter.Instance);
            _levelAnalytics.Initialize();

            // Ad revenue/impression: AdsManager init async -> forwarder tự chờ rồi subscribe.
            var adImpressionGo = new GameObject("AdImpressionForwarder");
            DontDestroyOnLoad(adImpressionGo);
            adImpressionGo.AddComponent<AdImpressionForwarder>().Init();

            // Ad funnel: Shown/Finished/Failed/Clicked bám MaxSdkCallbacks (GameAdsManager gọi BeginShow).
            var adFunnelGo = new GameObject("AdsFunnelTracker");
            DontDestroyOnLoad(adFunnelGo);
            adFunnelGo.AddComponent<AdsFunnelTracker>().Init();
        }

        // Kill app ở màn thua = mất hẳn level_fail: _lossPending chỉ được flush lúc retry hoặc quit.
        // SDK đã persist queue xuống disk nên bắn ở đây là sống qua session-kill.
        //
        // ĐÁNH ĐỔI đã biết: nếu user background ở màn thua rồi quay lại bấm Continue (revive) thì
        // lượt đó có cả level_fail lẫn level_complete. Chấp nhận, vì mất trắng event thua tệ hơn
        // đếm dư một ít — và OnApplicationQuit trên mobile thường không chạy, pause mới là tín hiệu
        // "app đi khỏi" đáng tin.
        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
                _levelAnalytics?.FlushPendingFail();
        }

        protected override void OnApplicationQuit()
        {
            base.OnApplicationQuit();
            _levelAnalytics?.FlushPendingFail();
        }

        private void RegisterOfferServices()
        {
            var history = new PrefsOfferHistory();
            var session = new OfferSessionTracker();
            var interstitial = new InterstitialWatchTracker();
            var context = new OfferContext(history, session, interstitial);
            var provider = new OfferEligibilityService(offerCatalog);
            var queue = new PopupQueueService();
            var router = new OfferPopupRouter();
            var offerService = new OfferService(offerCatalog, context, history, session, router, queue);
            var presenter = new HomeOfferPresenter(provider, queue, context, history, session, router, offerService);

            EjectService<IOfferHistory>.Register(history);
            EjectService<IOfferSessionTracker>.Register(session);
            EjectService<IInterstitialWatchTracker>.Register(interstitial);
            EjectService<IOfferContext>.Register(context);
            EjectService<IOfferProvider>.Register(provider);
            EjectService<IPopupQueue>.Register(queue);
            EjectService<IOfferPopupRouter>.Register(router);
            EjectService<IOfferService>.Register(offerService);
            EjectService<HomeOfferPresenter>.Register(presenter);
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
            EjectService<HomeOfferPresenter>.Unregister();
            EjectService<IOfferService>.Unregister();
            EjectService<IOfferPopupRouter>.Unregister();
            EjectService<IPopupQueue>.Unregister();
            EjectService<IOfferProvider>.Unregister();
            EjectService<IOfferContext>.Unregister();
            EjectService<IInterstitialWatchTracker>.Unregister();
            EjectService<IOfferSessionTracker>.Unregister();
            EjectService<IOfferHistory>.Unregister();

            EjectService<IIapService>.Unregister();
            EjectService<IShopData>.Unregister();
            EjectService<SegmentHook>.Unregister();
            EjectService<ISegmentService>.Unregister();
            EjectService<ISegmentTrackingStore>.Unregister();
            EjectService<IAdsConfigService>.Unregister();
            EjectService<IGameAdsService>.Unregister();

            _levelAnalytics?.Dispose();
            _levelAnalytics = null;
        }
    }
}