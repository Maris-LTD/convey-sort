using System;
using System.Collections.Generic;
using Electron.Eject;
using MNV;

namespace BallSort.Analytics.Amore
{
    public class AmoreGameDataSource : IAmoreGameData
    {
        private static readonly int[] EmptyCounts = new int[4];

        public int CurrentLevelId => UserData.Level;

        public int LevelDisplay => UserData.Level;

        public DateTime FirstOpenUtc
        {
            get
            {
                AmoreSession.EnsureInitialized();
                return AmoreSession.FirstOpenUtc;
            }
        }

        public bool IsLifeInfinity => UserData.IsUnlimitedLife;

        public int Heart => UserData.Data?.life ?? 0;

        public int TotalHeart => UserData.MAX_LIFE;

        public int Gold => UserData.Data?.coin ?? 0;

        public bool IsCheating => false;

        public bool IsAdsAndIapOff => false;

        public bool IsNoAdsPurchased => Eject.GetService<IGamePurchasedData>()?.IsRemoveAdsPurchased() ?? false;

        public IReadOnlyList<int> BoosterCounts => AmoreBoosterMap.Counts() ?? EmptyCounts;

        public int BuyIapCount
        {
            get => AmoreAdsCounters.BuyIapCount;
            set => AmoreAdsCounters.BuyIapCount = value;
        }
    }
}
