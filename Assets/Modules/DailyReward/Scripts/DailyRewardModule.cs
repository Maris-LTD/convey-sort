using System;
using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.DailyReward
{
    public class DailyRewardModule : ILiveOpsModule, IModuleSaveOwner
    {
        public const string ConfigResourcePath = "DailyReward/DailyRewardConfig";
        public const string HomeButtonSlot = "home.left_rail";
        public const string HomeButtonResourcePath = "DailyReward/DailyRewardButton";

        [Inject] private readonly IModuleSaveStore _store;
        [Inject] private readonly IRewardGranter _granter;
        [Inject] private readonly IModuleUiRegistry _ui;

        private readonly DailyRewardConfig _injectedConfig;
        private DailyRewardConfig _fallbackConfig;
        private GameObject _homeButtonPrefab;

        public DailyRewardModule(DailyRewardConfig config = null)
        {
            _injectedConfig = config;
        }

        public string ModuleId => DailyRewardIds.ModuleId;

        public void Install()
        {
            DailyRewardConfig config = _injectedConfig != null
                ? _injectedConfig
                : Resources.Load<DailyRewardConfig>(ConfigResourcePath);
            if (config == null)
            {
                _fallbackConfig = ScriptableObject.CreateInstance<DailyRewardConfig>();
                config = _fallbackConfig;
            }

            var controller = new DailyRewardController(config, _store, () => DateTime.UtcNow, _granter);
            EjectService<IDailyRewardController>.Register(controller);

            _homeButtonPrefab = Resources.Load<GameObject>(HomeButtonResourcePath);
            if (_homeButtonPrefab != null)
                _ui?.Provide(HomeButtonSlot, _homeButtonPrefab);
        }

        public void Uninstall()
        {
            if (_homeButtonPrefab != null)
            {
                _ui?.Withdraw(HomeButtonSlot, _homeButtonPrefab);
                _homeButtonPrefab = null;
            }

            EjectService<IDailyRewardController>.Unregister();
            if (_fallbackConfig != null)
            {
                if (Application.isPlaying)
                    UnityEngine.Object.Destroy(_fallbackConfig);
                else
                    UnityEngine.Object.DestroyImmediate(_fallbackConfig);
                _fallbackConfig = null;
            }
        }

        public object LoadSave() => _store.Load<DailyRewardSaveData>(ModuleId);

        public void WriteSave(object data) => _store.Save(ModuleId, (DailyRewardSaveData)data);
    }
}
