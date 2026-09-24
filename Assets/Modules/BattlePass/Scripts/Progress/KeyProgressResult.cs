namespace Games.Modules.BattlePass
{
    public readonly struct KeyProgressResult
    {
        public int StagesReached { get; }
        public int KeysBanked { get; }
        public int KeysDiscarded { get; }

        public KeyProgressResult(int stagesReached, int keysBanked, int keysDiscarded)
        {
            StagesReached = stagesReached;
            KeysBanked = keysBanked;
            KeysDiscarded = keysDiscarded;
        }

        public bool HasChanges => StagesReached > 0 || KeysBanked > 0 || KeysDiscarded > 0;
    }
}
