using System;
using System.Collections.Generic;

public interface IAmoreGameData
{
    int CurrentLevelId { get; }
    int LevelDisplay { get; }
    DateTime FirstOpenUtc { get; }
    bool IsLifeInfinity { get; }
    int Heart { get; }
    int TotalHeart { get; }
    int Gold { get; }
    bool IsCheating { get; }
    bool IsAdsAndIapOff { get; }
    bool IsNoAdsPurchased { get; }
    IReadOnlyList<int> BoosterCounts { get; }
    int BuyIapCount { get; set; }
}
