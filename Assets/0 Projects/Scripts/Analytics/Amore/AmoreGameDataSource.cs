using System;
using System.Collections.Generic;
using Electron.Eject;
using Games.Core.Services;

namespace BallSort.Analytics.Amore
{
    public class AmoreGameDataSource : IAmoreGameData
    {
        private static readonly int[] EmptyCounts = new int[4];

        [Inject] private readonly IGameUserData _userData;
        [Inject] private readonly IGameLiveData _liveData;
        [Inject] private readonly IGameCoinData _coinData;

        public int CurrentLevelId => _userData?.Level ?? 0;

        public int LevelDisplay => _userData?.Level ?? 0;

        public DateTime FirstOpenUtc
        {
            get
            {
                AmoreSession.EnsureInitialized();
                return AmoreSession.FirstOpenUtc;
            }
        }

        public bool IsLifeInfinity => _liveData?.IsUnlimitedLive ?? false;

        public int Heart => _liveData?.Life ?? 0;

        public int TotalHeart => _liveData?.MaxLife ?? 0;

        public int Gold => _coinData?.Coin ?? 0;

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
