using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Services;
using Games.Core.Ui;
using UnityEngine;

namespace Games.Modules.MagicStreak
{
    public class MagicStreakModule : ILiveOpsModule, IModuleSaveOwner
    {
        private const string ControllerPrefabPath = "MagicStreak/MagicStreakController";
        private static readonly (string slot, string path)[] Mounts =
        {
            ("home.top_bar", "MagicStreak/HomeMagicStreak"),
            ("losepopup.streak", "MagicStreak/LoseStreak"),
            ("winpopup.extra", "MagicStreak/WinStreak"),
            ("winpopup.legacy_extra", "MagicStreak/LegacyWinStreak"),
            ("holdon.crown", "MagicStreak/HoldOnCrown"),
        };

        [Inject] private readonly IModuleSaveStore _store;
        [Inject] private readonly IModuleUiRegistry _ui;

        private readonly List<(string slot, GameObject prefab)> _mounted = new();
        private GameObject _controller;

        public string ModuleId => MagicStreakSave.ModuleId;

        public void Install()
        {
            _controller = Object.Instantiate(Resources.Load<GameObject>(ControllerPrefabPath));
            foreach (var (slot, path) in Mounts)
            {
                GameObject prefab = Resources.Load<GameObject>(path);
                _mounted.Add((slot, prefab));
                _ui.Provide(slot, prefab);
            }
        }

        public void Uninstall()
        {
            foreach (var (slot, prefab) in _mounted)
                _ui?.Withdraw(slot, prefab);
            _mounted.Clear();

            if (_controller != null)
                Object.Destroy(_controller);

            _controller = null;
        }

        public object LoadSave() => _store.Load<MagicStreakSaveData>(ModuleId);

        public void WriteSave(object data) => _store.Save(ModuleId, (MagicStreakSaveData)data);
    }
}
