using System;
using Electron.Eject;
using Games.Core.Events;
using Games.Core.Modules;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.DailyTasks
{
    public class DailyTasksModule : ILiveOpsModule, IModuleSaveOwner
    {
        public const string ConfigResourcePath = "DailyTasks/DailyTasksConfig";
        public const string HomeButtonSlot = "home.left_rail";
        public const string HomeButtonResourcePath = "DailyTasks/DailyTasksButton";

        [Inject] private readonly IModuleSaveStore _store;
        [Inject] private readonly IRewardGranter _granter;
        [Inject] private readonly IModuleUiRegistry _ui;
        [Inject] private readonly IEventBus _eventBus;

        private readonly DailyTasksConfig _injectedConfig;
        private DailyTasksConfig _fallbackConfig;
        private GameObject _homeButtonPrefab;
        private DailyTasksController _controller;

        public DailyTasksModule(DailyTasksConfig config = null)
        {
            _injectedConfig = config;
        }

        public string ModuleId => DailyTasksIds.ModuleId;

        public void Install()
        {
            DailyTasksConfig config = _injectedConfig != null
                ? _injectedConfig
                : Resources.Load<DailyTasksConfig>(ConfigResourcePath);
            if (config == null)
            {
                _fallbackConfig = ScriptableObject.CreateInstance<DailyTasksConfig>();
                config = _fallbackConfig;
            }

            IModuleSaveStore store = _store ?? EjectService<IModuleSaveStore>.Value;
            IRewardGranter granter = _granter ?? EjectService<IRewardGranter>.Value;
            IEventBus eventBus = _eventBus ?? EjectService<IEventBus>.Value;
            IModuleUiRegistry ui = _ui ?? EjectService<IModuleUiRegistry>.Value;

            _controller = new DailyTasksController(config, store, () => DateTime.UtcNow, granter, eventBus);
            EjectService<IDailyTasksController>.Register(_controller);

            _homeButtonPrefab = Resources.Load<GameObject>(HomeButtonResourcePath);
            if (_homeButtonPrefab != null)
                ui?.Provide(HomeButtonSlot, _homeButtonPrefab);
        }

        public void Uninstall()
        {
            IModuleUiRegistry ui = _ui ?? EjectService<IModuleUiRegistry>.Value;
            if (_homeButtonPrefab != null)
            {
                ui?.Withdraw(HomeButtonSlot, _homeButtonPrefab);
                _homeButtonPrefab = null;
            }

            if (_controller != null)
            {
                _controller.Dispose();
                _controller = null;
            }

            EjectService<IDailyTasksController>.Unregister();
            if (_fallbackConfig != null)
            {
                if (Application.isPlaying)
                    UnityEngine.Object.Destroy(_fallbackConfig);
                else
                    UnityEngine.Object.DestroyImmediate(_fallbackConfig);
                _fallbackConfig = null;
            }
        }

        public object LoadSave()
        {
            IModuleSaveStore store = _store ?? EjectService<IModuleSaveStore>.Value;
            return store?.Load<DailyTasksSaveData>(ModuleId);
        }

        public void WriteSave(object data)
        {
            IModuleSaveStore store = _store ?? EjectService<IModuleSaveStore>.Value;
            store?.Save(ModuleId, (DailyTasksSaveData)data);
        }
    }
}
