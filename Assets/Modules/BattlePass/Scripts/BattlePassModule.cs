using System;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Modules;
using Games.Core.Services;

namespace Games.Modules.BattlePass
{
    public class BattlePassModule : ILiveOpsModule, IModuleSaveOwner
    {
        [Inject] private readonly IModuleSaveStore _store;
        [Inject] private readonly IGameRemoteConfig _remoteConfig;
        [Inject] private readonly IGameUserData _userData;
        [Inject] private readonly IGameLiveData _liveData;
        [Inject] private readonly IRewardGranter _granter;
        [Inject] private readonly IIapStore _iapStore;
        [Inject] private readonly IIapProductHandlerRegistry _productHandlers;

        private BattlePassSession _session;
        private BattlePassService _service;
        private BattlePassProductRouter _router;
        private IDisposable _levelCompletedSub;
        private IGameRemoteConfig _subscribedRemoteConfig;

        public string ModuleId => BattlePassIds.ModuleId;

        public void Install()
        {
            var lifecycle = new BattlePassLifecycle(new SeasonCalendar(new DeviceBattlePassClock()));
            var repository = new BattlePassSaveRepository(_store);
            _session = new BattlePassSession(repository, new BattlePassConfigProvider(_remoteConfig));
            var perks = new BattlePassPerks(lifecycle, new CorePerkTarget(_liveData, _userData));
            _router = new BattlePassProductRouter(_session, new PremiumPassEffect(lifecycle, perks));
            var settlement = new SeasonSettlement(lifecycle, repository, _granter);
            _service = new BattlePassService(_session, lifecycle, settlement, perks, _router, _granter, _iapStore,
                PlayerLevel);

            EjectService<BattlePassService>.Register(_service);
            EjectService<IBattlePassOfferGate>.Register(new BattlePassOfferGate(_session, _router));
            _productHandlers?.Register(_router);
            _levelCompletedSub ??= GameEventBus.SubscribeAsDisposable<LevelCompletedEvent>(OnLevelCompleted);
            SubscribeRemoteConfig();

            _service.Refresh(refreshPerks: true);
        }

        public void Uninstall()
        {
            _levelCompletedSub?.Dispose();
            _levelCompletedSub = null;
            UnsubscribeRemoteConfig();
            _productHandlers?.Unregister(_router);

            EjectService<IBattlePassOfferGate>.Unregister();
            EjectService<BattlePassService>.Unregister();

            _router = null;
            _service = null;
            _session = null;
        }

        public object LoadSave() => _store.Load<BattlePassSaveData>(ModuleId);

        public void WriteSave(object data)
        {
            _store.Save(ModuleId, (BattlePassSaveData)data);
            _session?.Reload();
        }

        private int PlayerLevel() => _userData?.Level ?? 0;

        private void OnLevelCompleted(LevelCompletedEvent evt) => _service?.HandleWin(evt.Difficulty);

        private void OnRemoteConfigFetched() => _service?.Refresh();

        private void SubscribeRemoteConfig()
        {
            if (_subscribedRemoteConfig != null || _remoteConfig == null)
                return;

            _subscribedRemoteConfig = _remoteConfig;
            _subscribedRemoteConfig.Fetched += OnRemoteConfigFetched;
        }

        private void UnsubscribeRemoteConfig()
        {
            if (_subscribedRemoteConfig == null)
                return;

            _subscribedRemoteConfig.Fetched -= OnRemoteConfigFetched;
            _subscribedRemoteConfig = null;
        }
    }
}
