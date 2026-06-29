using System.Collections.Generic;
using BallSort.Common.Singleton;
using BallSort.OutGame;
using BallSort.UserSegment;
using Electron.Eject;

namespace BallSort
{
    public class ServiceRegister : PersistentMonoBehaviourSingleton<ServiceRegister>, IEjectable
    {
        public void Register(IScope scope)
        {
            var shopData = new IAPDataConfig();
            EjectService<IShopData>.Register(shopData);
            EjectService<IIapService>.Register(new IapService(shopData));

            var segmentStore = new SegmentTrackingStore();
            segmentStore.Load();
            var segmentService = new SegmentService(segmentStore, new SegmentKeyBuilder(CreateSegmentDimensions()));
            EjectService<ISegmentTrackingStore>.Register(segmentStore);
            EjectService<ISegmentService>.Register(segmentService);
            EjectService<SegmentHook>.Register(new SegmentHook(segmentStore));

            EjectService<IAdsConfigService>.Register(CreateAdsConfigService(segmentService));
            EjectService<IGameAdsService>.Register(new GameAdsManager());
        }

        private static IReadOnlyList<ISegmentDimension> CreateSegmentDimensions()
        {
            return new ISegmentDimension[]
            {
                new EngagementDimension(),
                new SkillDimension(),
                new MonetizationDimension(new GameMonetizationMetrics()),
                new MotivationDimension(),
                new BoosterUsageDimension(),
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
            EjectService<IIapService>.Unregister();
            EjectService<IShopData>.Unregister();
            EjectService<SegmentHook>.Unregister();
            EjectService<ISegmentService>.Unregister();
            EjectService<ISegmentTrackingStore>.Unregister();
            EjectService<IAdsConfigService>.Unregister();
            EjectService<IGameAdsService>.Unregister();
        }
    }
}