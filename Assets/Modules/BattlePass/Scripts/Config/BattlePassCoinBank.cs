using System;

namespace Games.Modules.BattlePass
{
    public readonly struct BattlePassCoinBank
    {
        public int KeysPerPayout { get; }
        public int CoinsPerPayout { get; }

        public BattlePassCoinBank(int keysPerPayout, int coinsPerPayout)
        {
            KeysPerPayout = keysPerPayout;
            CoinsPerPayout = coinsPerPayout;
        }

        public bool IsValid => KeysPerPayout > 0 && CoinsPerPayout > 0;

        public int PayoutsFor(int keys) => IsValid && keys > 0 ? keys / KeysPerPayout : 0;

        public int LeftoverKeys(int keys) => IsValid && keys > 0 ? keys % KeysPerPayout : 0;

        public int CoinsFor(int keys)
        {
            long coins = (long)PayoutsFor(keys) * CoinsPerPayout;
            return (int)Math.Min(coins, int.MaxValue);
        }
    }
}
