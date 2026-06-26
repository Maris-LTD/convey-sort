using BallSort.Common.Singleton;
using BallSort.OutGame;
using Electron.Eject;

namespace BallSort
{
    public class ServiceRegister : PersistentMonoBehaviourSingleton<ServiceRegister>, IEjectable
    {
        public void Register(IScope scope)
        {
            EjectService<IShopData>.Register(new IAPDataConfig());
            EjectService<IGameAdsService>.Register(new GameAdsManager());
        }

        public void Unregister(IScope scope)
        {
            EjectService<IShopData>.Unregister();
            EjectService<IGameAdsService>.Unregister();
        }
    }
}