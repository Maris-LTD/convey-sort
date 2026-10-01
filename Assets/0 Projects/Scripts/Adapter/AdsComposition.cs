using BallSort.UserSegment;
using Electron.Eject;
using Games.Core.Services;
using BallSort.Analytics.Amore;
using Games.Modules.Ads;
using Games.Modules.Ads.Amobear;
using Games.Modules.Ads.Max;
using UnityEngine;

namespace BallSort
{
    public enum AdsBackendKind
    {
        Max,
        Amobear
    }

    public class AdsComposition
    {
        private const AdsBackendKind Backend = AdsBackendKind.Max;

        private const string AdConfigPath = "AdConfig";
        private const string AdsConfigKey = "CONFIG_IAA";

        private const string DefaultAdsConfig =
            "H4sIAAAAAAAA/32MQQqAMBADP7TFZKVS/Uw/ksfbdbHUizkkDAy5CgXtUIUaREcnIrS5/F09WtpvM5vZZB9rHjQMhWb7h5wrscEw6VzhSOjGUoHNS7yO3AKKpHHIAAAA";

        private static readonly string[] DebugInterPlacements =
        {
            AdPlacementIds.WinLevel, AdPlacementIds.LoseLevel, AdPlacementIds.TryLevelAgain,
            AdPlacementIds.ResumeLevel, AdPlacementIds.QuitLevel
        };

        private static readonly string[] DebugRewardPlacements =
        {
            AdPlacementIds.Victory, AdPlacementIds.PlayOnContinue, AdPlacementIds.BoosterUndo,
            AdPlacementIds.BoosterShuffle, AdPlacementIds.BoosterAddSlot, AdPlacementIds.BoosterRemoveColor,
            AdPlacementIds.RefillLives
        };

        public void Register(ISegmentService segmentService)
        {
            var backend = CreateBackend();
            var placements = new GamePlacementMap();
            var userContext = new GameAdsUserContext(segmentService);
            var interCadence = new InterCadenceTracker();
            var rewardLimit = new RewardLimitTracker();
            var entitlement = new AdsEntitlementAdapter();
            var config = new AdsConfigService(
                new RemoteAdsConfigSource(new GameRemoteConfigAdapter(), AdsConfigKey, DefaultAdsConfig),
                new SemicolonAdsConfigParser(),
                new SegmentMatcher(),
                new AdsConfigSelector(),
                placements,
                userContext,
                interCadence,
                rewardLimit);
            var ads = new GameAds(backend, config, placements, entitlement, new AdsAnalyticsAdapter(),
                Global.AppBuildVariant.AdsEnabledByDefault);

            if (Global.AppBuildVariant.TestToolsEnabled)
                AdsDebugOverlay.Spawn(
                    new AdsDebugReport(config, config, interCadence, rewardLimit, userContext, backend, ads, entitlement,
                        DebugInterPlacements, DebugRewardPlacements),
                    config, interCadence);

            EjectService<IGameAds>.Register(ads);
            EjectService<IAdsSwitch>.Register(ads);
            EjectService<IAdsInitializer>.Register(backend);
            EjectService<IAdsEvents>.Register(backend.Events);
            if (backend.Privacy != null)
                EjectService<IAdsPrivacy>.Register(backend.Privacy);
        }

        private static IAdsBackend CreateBackend()
        {
            AmoreAdsTracker.UseBackendCoreLogging(Backend == AdsBackendKind.Amobear);

            return Backend switch
            {
                AdsBackendKind.Amobear => new AmobearAdsBackend(new AmobearAdPlacementMap()),
                _ => new MaxAdsBackend(Resources.Load<AdConfig>(AdConfigPath))
            };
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
