using System;
using System.Collections.Generic;
using Amobear.Core;

public static class AmoreCoreBridge
{
    internal static IAmoreGameData Game { get; private set; }

    public static bool IsInitialized => AmobearBridge.IsInitialized;

    public static void Init(IAmoreGameData gameData)
    {
        if (gameData == null || AmobearBridge.IsInitialized) return;

        Game = gameData;
        AmobearBridge.Init(new AmoreDataBridge(gameData), new AmoreTimeBridge());
    }
}

internal class AmoreDataBridge : IAmobearDataBridge
{
    private static readonly BoosterType[] Slots =
    {
        BoosterType.BOOSTER_1,
        BoosterType.BOOSTER_2,
        BoosterType.BOOSTER_3,
        BoosterType.BOOSTER_4,
    };

    private static readonly int[] EmptyCounts = new int[Slots.Length];

    private readonly IAmoreGameData _game;

    public AmoreDataBridge(IAmoreGameData game) => _game = game;

    public int CurrentLevelId => _game.CurrentLevelId;
    public int LevelDisplay => _game.LevelDisplay;
    public DateTime FirstTimeOpenApp => _game.FirstOpenUtc;
    public bool IsLifeInfinity => _game.IsLifeInfinity;
    public int Heart => _game.Heart;
    public int TotalHeart => _game.TotalHeart;
    public int Gold => _game.Gold;
    public bool IsCheating => _game.IsCheating;
    public bool IsAdsAndIAPOff => _game.IsAdsAndIapOff;
    public bool IsNoAdsPurchased => _game.IsNoAdsPurchased;

    public IReadOnlyList<BoosterType> TrackedBoosters => Slots;

    public IReadOnlyList<int> BoosterCounts => _game.BoosterCounts ?? EmptyCounts;

    public int BuyIapCount
    {
        get => _game.BuyIapCount;
        set => _game.BuyIapCount = value;
    }
}

internal class AmoreTimeBridge : IAmobearTimeBridge
{
    public bool IsNewDay(long lastLoginUtc) => GameTime.IsNewDay(lastLoginUtc);
    public long GetUtcTime() => GameTime.GetUtcTime();
    public DateTime Now() => GameTime.Now();
    public string ToIsoTimestamp(DateTime dt) => dt.ToString("yyyy-MM-dd HH:mm:ss");
}
