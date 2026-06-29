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
            EjectService<IGameAdsService>.Register(new GameAdsManager());
        }

        public void Unregister(IScope scope)
        {
            EjectService<IIapService>.Unregister();
            EjectService<IShopData>.Unregister();
            EjectService<IGameAdsService>.Unregister();
        }
    }
}