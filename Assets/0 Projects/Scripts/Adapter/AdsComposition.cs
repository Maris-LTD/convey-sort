using Electron.Eject;
using Games.Modules.Ads;
using Games.Modules.Ads.Max;
using UnityEngine;

namespace BallSort
{
    public class AdsComposition
    {
        private const string AdConfigPath = "AdConfig";

        public IAdsBackend Register()
        {
            var backend = CreateBackend();
            EjectService<IAdsInitializer>.Register(backend);
            EjectService<IAdsEvents>.Register(backend.Events);
            if (backend.Privacy != null)
                EjectService<IAdsPrivacy>.Register(backend.Privacy);
            return backend;
        }

        private static IAdsBackend CreateBackend()
        {
            return new MaxAdsBackend(Resources.Load<AdConfig>(AdConfigPath));
        }

        public void Unregister()
        {
            EjectService<IAdsInitializer>.Unregister();
            EjectService<IAdsEvents>.Unregister();
            EjectService<IAdsPrivacy>.Unregister();
        }
    }
}
