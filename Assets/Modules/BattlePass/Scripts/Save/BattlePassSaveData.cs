using System;
using System.Collections.Generic;

namespace Games.Modules.BattlePass
{
    [Serializable]
    public class BattlePassSaveData
    {
        public int seasonId;
        public bool joined;
        public int anchorStage;
        public int keysSinceAnchor;
        public int bankKeys;
        public bool premium;
        public List<int> claimedFree = new();
        public List<int> claimedPremium = new();
        public int settledSeasonId;
        public int perksSeasonId;

        public void Normalize()
        {
            claimedFree ??= new List<int>();
            claimedPremium ??= new List<int>();
            anchorStage = Math.Max(0, anchorStage);
            keysSinceAnchor = Math.Max(0, keysSinceAnchor);
            bankKeys = Math.Max(0, bankKeys);
        }

        public void StartSeason(int newSeasonId)
        {
            Normalize();
            seasonId = newSeasonId;
            joined = true;
            anchorStage = 0;
            keysSinceAnchor = 0;
            bankKeys = 0;
            premium = false;
            claimedFree.Clear();
            claimedPremium.Clear();
        }

        public List<int> ClaimsOf(BattlePassTrack track) =>
            track == BattlePassTrack.Premium ? claimedPremium : claimedFree;
    }
}
