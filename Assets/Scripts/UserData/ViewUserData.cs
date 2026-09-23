using System.Collections.Generic;
using BallSort;
using BallSort.OutGame;
using Electron.Eject;
using Games.Core.Modules;
using Games.Core.Singletons;
using Sirenix.OdinInspector;

namespace MNV
{
    public class ViewUserData : SingletonDontDestroy<ViewUserData>
    {
        [Inject] private readonly ModuleInstaller _modules;

        [ShowInInspector] private UserDataModel userData;
        [ShowInInspector, FoldoutGroup("Modules")] private Dictionary<string, object> moduleSaves = new();

        private void Start()
        {
            Refresh();
        }

        [Button]
        public void Refresh()
        {
            userData = UserData.Data;
            moduleSaves.Clear();
            foreach (IModuleSaveOwner owner in SaveOwners())
                moduleSaves[owner.ModuleId] = owner.LoadSave();
        }

        [Button]
        public void SaveUserData()
        {
            UserData.Save();
            foreach (IModuleSaveOwner owner in SaveOwners())
            {
                if (moduleSaves.TryGetValue(owner.ModuleId, out object data) && data != null)
                    owner.WriteSave(data);
            }
        }

        private IEnumerable<IModuleSaveOwner> SaveOwners()
        {
            if (_modules == null)
                yield break;

            foreach (ILiveOpsModule module in _modules.Modules)
            {
                if (module is IModuleSaveOwner owner)
                    yield return owner;
            }
        }
    }
}
