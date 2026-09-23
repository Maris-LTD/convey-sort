using Electron.Eject;
using Games.Core.Services;

namespace Games.Modules.Journey
{
    public class JourneySave
    {
        public const string ModuleId = "journey";

        [Inject] private readonly IModuleSaveStore _store;

        private JourneySaveData Data => _store.Load<JourneySaveData>(ModuleId);

        public int RewardClaimed { get => Data.rewardClaimed; set => Data.rewardClaimed = value; }
        public int ImageIndex { get => Data.imageIndex; set => Data.imageIndex = value; }

        public void Save() => _store.Save(ModuleId, Data);
    }
}
