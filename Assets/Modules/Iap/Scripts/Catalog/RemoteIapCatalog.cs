using System;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;

namespace Games.Modules.Iap
{
    public class RemoteIapCatalog : IIapCatalog
    {
        private readonly string _remoteKey;
        private readonly string _defaultEncoded;
        private readonly List<string> _productIds = new();
        private readonly Dictionary<string, IapBundle> _byId = new();
        private bool _loaded;
        private int _loadedVersion;

        public RemoteIapCatalog(string remoteKey, string defaultEncoded)
        {
            _remoteKey = remoteKey;
            _defaultEncoded = defaultEncoded;
        }

        private static IGameRemoteConfig Remote => Eject.GetService<IGameRemoteConfig>();

        public int Version => Remote?.Generation ?? 0;

        public event Action Changed
        {
            add
            {
                IGameRemoteConfig remote = Remote;
                if (remote != null)
                    remote.Fetched += value;
            }
            remove
            {
                IGameRemoteConfig remote = Remote;
                if (remote != null)
                    remote.Fetched -= value;
            }
        }

        public IReadOnlyList<string> ProductIds
        {
            get
            {
                EnsureLoaded();
                return _productIds.Count > 0 ? _productIds : null;
            }
        }

        public bool TryGetPack(string productId, out IapPackInfo pack)
        {
            IapBundle bundle = Find(productId);
            pack = bundle != null
                ? new IapPackInfo(bundle.coinAmount, bundle.boostersAmount, bundle.timeLimitMin, bundle.price,
                    bundle.oneTime)
                : default;
            return bundle != null;
        }

        public IReadOnlyList<RewardData> GetRewards(string productId)
        {
            return Find(productId)?.Rewards ?? Array.Empty<RewardData>();
        }

        private IapBundle Find(string productId)
        {
            if (string.IsNullOrEmpty(productId))
                return null;

            EnsureLoaded();
            return _byId.TryGetValue(productId, out IapBundle bundle) ? bundle : null;
        }

        private void EnsureLoaded()
        {
            int version = Version;
            if (_loaded && _loadedVersion == version)
                return;

            _loaded = true;
            _loadedVersion = version;
            _productIds.Clear();
            _byId.Clear();

            foreach (IapBundle bundle in IapBundleCodec.Decode(ReadEncoded()))
            {
                _productIds.Add(bundle.productId);
                _byId[bundle.productId] = bundle;
            }
        }

        private string ReadEncoded()
        {
            string encoded = Remote?.GetString(_remoteKey, _defaultEncoded);
            return string.IsNullOrEmpty(encoded) ? _defaultEncoded : encoded;
        }
    }
}
