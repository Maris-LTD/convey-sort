using System;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Modules;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.BattlePass
{
    public class BattlePassModule : ILiveOpsModule, IModuleSaveOwner
    {
        private const string HoldOnSlot = "holdon.crown";
        private const string HoldOnPath = "BattlePass/HoldOnKey";
        private const string HomeButtonSlot = "home.left_rail";
        private const string HomeButtonPath = "BattlePass/BattlePassButton";
        private const string HomeEntrySlot = "home.entry.battlepass";
        private const string KeyFlyEntrySlot = "home.entry.battlepass_fly";

        [Inject] private readonly IModuleSaveStore _store;
        [Inject] private readonly IGameRemoteConfig _remoteConfig;
        [Inject] private readonly IGameUserData _userData;
        [Inject] private readonly IGameLiveData _liveData;
        [Inject] private readonly IRewardGranter _granter;
        [Inject] private readonly IIapStore _iapStore;
        [Inject] private readonly IIapProductHandlerRegistry _productHandlers;
        [Inject] private readonly IModuleUiRegistry _ui;

        private BattlePassSession _session;
        private BattlePassService _service;
        private BattlePassProductRouter _router;
        private IDisposable _levelCompletedSub;
        private IDisposable _levelStartedSub;
        private GameObject _holdOn;
        private GameObject _homeButton;
        private BattlePassHomeStep _homeStep;
        private BattlePassKeyFlyStep _keyFlyStep;
        private IGameRemoteConfig _subscribedRemoteConfig;
        private readonly bool _debugTools;
        private BattlePassDebugOverlay _debugOverlay;

        public BattlePassModule(bool debugTools = false)
        {
            _debugTools = debugTools;
        }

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
            var navigator = new BattlePassNavigator();

            EjectService<BattlePassService>.Register(_service);
            EjectService<IBattlePassOfferGate>.Register(new BattlePassOfferGate(_session, _router));
            EjectService<BattlePassNavigator>.Register(navigator);
            _keyFlyStep = new BattlePassKeyFlyStep();
            EjectService<BattlePassKeyFlyStep>.Register(_keyFlyStep);
            _productHandlers?.Register(_router);
            _levelCompletedSub ??= GameEventBus.SubscribeAsDisposable<LevelCompletedEvent>(OnLevelCompleted);
            _levelStartedSub ??= GameEventBus.SubscribeAsDisposable<LevelStartedEvent>(OnLevelStarted);
            SubscribeRemoteConfig();
            _holdOn = Provide(HoldOnSlot, HoldOnPath);
            _homeButton = Provide(HomeButtonSlot, HomeButtonPath);
            _homeStep = new BattlePassHomeStep();
            _ui?.RegisterHomeEntryStep(HomeEntrySlot, _homeStep);
            _ui?.RegisterHomeEntryStep(KeyFlyEntrySlot, _keyFlyStep);

            _service.Refresh(refreshPerks: true);

            if (_debugTools && _debugOverlay == null)
                _debugOverlay = BattlePassDebugOverlay.Spawn(
                    new BattlePassDebugActions(_session, lifecycle, _service, navigator));
        }

        public void Uninstall()
        {
            if (_debugOverlay != null)
                UnityEngine.Object.Destroy(_debugOverlay.gameObject);
            _debugOverlay = null;
            _levelCompletedSub?.Dispose();
            _levelCompletedSub = null;
            _levelStartedSub?.Dispose();
            _levelStartedSub = null;
            UnsubscribeRemoteConfig();
            Withdraw(HoldOnSlot, ref _holdOn);
            Withdraw(HomeButtonSlot, ref _homeButton);
            if (_homeStep != null)
                _ui?.UnregisterHomeEntryStep(HomeEntrySlot, _homeStep);
            _homeStep = null;
            if (_keyFlyStep != null)
                _ui?.UnregisterHomeEntryStep(KeyFlyEntrySlot, _keyFlyStep);
            _keyFlyStep = null;
            EjectService<BattlePassKeyFlyStep>.Unregister();
            _productHandlers?.Unregister(_router);

            EjectService<BattlePassNavigator>.Unregister();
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
            _service?.Refresh(refreshPerks: true);
        }

        private int PlayerLevel() => _userData?.Level ?? 0;

        private void OnLevelCompleted(LevelCompletedEvent evt) => _service?.HandleWin(evt.Difficulty);

        private void OnLevelStarted(LevelStartedEvent evt) => _service?.OnLevelStarted(evt.Difficulty);

        private void OnRemoteConfigFetched() => _service?.Refresh();

        private GameObject Provide(string slotId, string path)
        {
            GameObject prefab = Resources.Load<GameObject>(path);
            if (prefab != null)
                _ui?.Provide(slotId, prefab);
            return prefab;
        }

        private void Withdraw(string slotId, ref GameObject prefab)
        {
            if (prefab != null)
                _ui?.Withdraw(slotId, prefab);
            prefab = null;
        }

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
