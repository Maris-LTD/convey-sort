using Games.Core.Services;

namespace Games.Modules.BattlePass
{
    public sealed class BattlePassConfigProvider : IBattlePassConfigSource
    {
        private readonly IGameRemoteConfig _remote;
        private BattlePassConfig _current;
        private int _loadedGeneration;

        public BattlePassConfigProvider(IGameRemoteConfig remote)
        {
            _remote = remote;
        }

        public BattlePassConfig Current
        {
            get
            {
                int generation = _remote?.Generation ?? 0;
                if (_current != null && generation == _loadedGeneration)
                    return _current;

                _current = Load();
                _loadedGeneration = generation;
                return _current;
            }
        }

        private BattlePassConfig Load()
        {
            if (_remote == null)
                return BattlePassConfigParser.CreateDefault();

            return BattlePassConfigParser.Parse(
                _remote.GetInt(BattlePassIds.UnlockLevelKey, BattlePassConfigDefaults.UnlockLevel),
                _remote.GetString(BattlePassIds.LevelKeysKey, BattlePassConfigDefaults.LevelKeys),
                _remote.GetString(BattlePassIds.StageCostsKey, BattlePassConfigDefaults.StageCosts),
                _remote.GetString(BattlePassIds.CoinBankKey, BattlePassConfigDefaults.CoinBank),
                _remote.GetString(BattlePassIds.RewardsKey, BattlePassConfigDefaults.Rewards));
        }
    }
}
