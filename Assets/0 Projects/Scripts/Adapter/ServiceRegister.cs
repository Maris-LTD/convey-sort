using BallSort.Common.Singleton;
using BallSort.OutGame;
using Electron.Eject;
using UnityEngine;

namespace BallSort
{
    public class ServiceRegister : PersistentMonoBehaviourSingleton<ServiceRegister>, IEjectable
    {
        public void Register(IScope scope)
        {
            EjectService<IShopData>.Register(new IAPDataConfig());
        }

        public void Unregister(IScope scope)
        {
            EjectService<IShopData>.Unregister();
        }
    }
}