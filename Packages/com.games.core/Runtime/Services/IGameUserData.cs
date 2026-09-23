using System;
using Games.Core.Economy;
using UnityEngine;

namespace Games.Core.Services
{
    public interface IGameUserData
    {
        string UserName { get; }
        int Level { get; }
        int AvatarId { get; }
        string WinRate { get; }
        int FirstTryWinRate { get; }
        int HighestWinStreak { get; }
        int WinStreakCount { get; }
        void LevelResult(bool isWin, bool firstTryWin);
        event Action<Sprite> OnAvatarChange;
        event Action<string> OnNameChange;
    }

    public interface IGameCoinData
    {
        // source/sink = hằng Source.*/Sink.* của registry; bỏ trống thì không log economy.
        void AddCoin(int amount, bool isEventCallLater = false, bool isSaveDataNow = true, bool addToCache = false,
            string source = null);
        bool SpendCoin(int amount, string sink = null);
        int Coin { get; }
        int DisplayCoin { get; }
        int CachedCoin { get; }
        void ReleaseCache(int amount);
        event Action OnCoinChange;
        bool IsCollectDefaultCoin { get; set; }
    }

    public interface IGameLiveData
    {
        bool UseLife();
        bool HasLife();
        void AddLife(int amount, bool isEventCallLater = false);
        void SetUnlimitedLife(int minutes, bool addToCache = false);
        TimeSpan GetLifeCountdown();
        event Action OnLifeChange;
        int Life { get; }
        bool IsUnlimitedLive { get; }
        bool IsMaxLive { get; }
    }

    public interface IGameBoosterData
    {
        int GetAmount(ItemType boosterItem);
        void AddQuantity(ItemType boosterItem, int quantity, string source = null, bool addToCache = false);
        event Action OnBoosterChange;
    }
}
