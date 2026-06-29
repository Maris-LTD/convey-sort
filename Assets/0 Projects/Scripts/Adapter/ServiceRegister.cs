using BallSort.Common.Singleton;
using BallSort.OutGame;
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
            EjectService<IAdsConfigService>.Register(CreateAdsConfigService());
            EjectService<IGameAdsService>.Register(new GameAdsManager());
        }

        private static IAdsConfigService CreateAdsConfigService()
        {
            return new AdsConfigService(
                new RemoteAdsConfigSource(),
                new SemicolonAdsConfigParser(),
                new SegmentMatcher(),
                new AdsConfigSelector(),
                new GamePlacementMap(),
                new GameAdsUserContext(),
                new InterCadenceTracker(),
                new RewardLimitTracker());
        }

        public void Unregister(IScope scope)
        {
            EjectService<IIapService>.Unregister();
            EjectService<IShopData>.Unregister();
            EjectService<IAdsConfigService>.Unregister();
            EjectService<IGameAdsService>.Unregister();
        }
    }
}