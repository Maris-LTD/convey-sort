using System;
using Games.Core.Services;

namespace Games.Modules.BattlePass
{
    public sealed class BattlePassSaveRepository
    {
        private readonly IModuleSaveStore _store;

        public BattlePassSaveRepository(IModuleSaveStore store)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
        }

        public BattlePassSaveData Load()
        {
            BattlePassSaveData data = _store.Load<BattlePassSaveData>(BattlePassIds.ModuleId);
            data.Normalize();
            return data;
        }

        public void Save(BattlePassSaveData data) => _store.Save(BattlePassIds.ModuleId, data);
    }
}
