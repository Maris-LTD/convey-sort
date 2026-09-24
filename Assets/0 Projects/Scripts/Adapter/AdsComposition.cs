using BallSort.UserSegment;
using Electron.Eject;
using Games.Core.Services;
using Games.Modules.Ads;
using Games.Modules.Ads.Max;
using UnityEngine;

namespace BallSort
{
    public class AdsComposition
    {
        private const string AdConfigPath = "AdConfig";
        private const string AdsConfigKey = "CONFIG_IAA";

        private const string DefaultAdsConfig =
            "H4sIAAAAAAAA/43OwQnAMAwDwIVckFxCQ5fJIhq+TvVo84vBEgd++D4o6IKYtR3KhkHMYWy23rKCpJNOOkcpEk7N4zgXJf+qTwKf2qK0Hpe6MKG7AAAA";

        public void Register(ISegmentService segmentService)
        {
            var backend = CreateBackend();
            var placements = new GamePlacementMap();
            var config = new AdsConfigService(
                new RemoteAdsConfigSource(new GameRemoteConfigAdapter(), AdsConfigKey, DefaultAdsConfig),
                new SemicolonAdsConfigParser(),
                new SegmentMatcher(),
                new AdsConfigSelector(),
                placements,
                new GameAdsUserContext(segmentService),
                new InterCadenceTracker(),
                new RewardLimitTracker());
            var ads = new GameAds(backend, config, placements, new AdsEntitlementAdapter(), new AdsAnalyticsAdapter(),
                Global.AppBuildVariant.AdsEnabledByDefault);

            EjectService<IGameAds>.Register(ads);
            EjectService<IAdsSwitch>.Register(ads);
            EjectService<IAdsInitializer>.Register(backend);
            EjectService<IAdsEvents>.Register(backend.Events);
            if (backend.Privacy != null)
                EjectService<IAdsPrivacy>.Register(backend.Privacy);
        }

        private static IAdsBackend CreateBackend()
        {
            return new MaxAdsBackend(Resources.Load<AdConfig>(AdConfigPath));
        }

        public void Unregister()
        {
            EjectService<IGameAds>.Unregister();
            EjectService<IAdsSwitch>.Unregister();
            EjectService<IAdsInitializer>.Unregister();
            EjectService<IAdsEvents>.Unregister();
            EjectService<IAdsPrivacy>.Unregister();
        }
    }
}
