using System;
using System.Linq;
using BallSort.Gameplay;
using Electron.Eject;
using MNV;
using UnityEngine;

namespace BallSort
{
    public interface IGameUserData
    {
        string UserName { get; }
        int Level { get; }
        string WinRate { get; }
        int FirstTryWinRate { get; }
        int HighestWinStreak { get; }
        int WinStreakCount { get; }
        void LevelResult(bool isWin, bool firstTryWin);
    }

    public interface IGameCoinData
    {
        // source/sink = hằng Source.*/Sink.* của registry; bỏ trống thì không log economy.
        void AddCoin(int amount, bool isEventCallLater = false, bool isSaveDataNow = true, bool addToCache = false,
            string source = null);
        bool SpendCoin(int amount, string sink = null);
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
        TimeSpan GetLifeCountdown();
        event Action OnLifeChange;
        bool IsUnlimitedLive { get; }
        bool IsMaxLive { get; }
    }

    public interface IGamePurchasedData
    {
        bool IsRemoveAdsPurchased();
        double LTV { get; }
        double MaxPurchase { get; }
    }

    public interface IGameBoosterData
    {
        BoosterData GetBoosterData(BoosterType boosterType);
        int GetBoosterAmount(BoosterType boosterType);
        void AddQuantity(BoosterType boosterType, int quantity, string source = null);
        void SpendBooster(BoosterType boosterType, int quantity, string sink = null);
    }

    public class GameUserData : MonoBehaviour, IEjectable, IGameUserData, IGameCoinData, IGameLiveData, IGameBoosterData, IGamePurchasedData
    {
        public string UserName => UserData.UserName;
        public int Level => UserData.Level;
        public string WinRate => UserData.WinRate;
        public int FirstTryWinRate => UserData.FirstTryWinRate;
        public int HighestWinStreak => UserData.HighestWinStreak;
        public int WinStreakCount => UserData.WinStreakCount;

        public event Action OnCoinChange
        {
            add => UserData.OnCoinChange += value;
            remove => UserData.OnCoinChange -= value;
        }

        public bool IsCollectDefaultCoin
        {
            get => UserData.IsCollectDefaultCoin;
            set => UserData.IsCollectDefaultCoin = value;
        }

        public event Action OnLifeChange
        {
            add => UserData.OnLifeChange += value;
            remove => UserData.OnLifeChange -= value;
        }

        public bool IsUnlimitedLive => UserData.IsUnlimitedLife;
        public bool IsMaxLive => UserData.Data.life >= UserData.MAX_LIFE;

        private int _cachedCoin;

        public int CachedCoin => _cachedCoin;
        public int DisplayCoin => Mathf.Max(0, UserData.Data.coin - _cachedCoin);

        public void AddCoin(int amount, bool isEventCallLater = false, bool isSaveDataNow = true, bool addToCache = false,
            string source = null)
        {
            if (addToCache && amount > 0)
                _cachedCoin += amount;

            UserData.AddCoin(amount, isEventCallLater, isSaveDataNow, source);
        }

        public void ReleaseCache(int amount)
        {
            if (_cachedCoin <= 0)
                return;

            _cachedCoin = Mathf.Max(0, _cachedCoin - amount);
            UserData.UpdateCoinUI();
        }

        public bool SpendCoin(int amount, string sink = null)
        {
            return UserData.SpendCoin(amount, sink);
        }

        public bool UseLife()
        {
            if (IsUnlimitedLive)
            {
                return false;
            }
            return UserData.UseLife();
        }

        public bool HasLife()
        {
            return IsUnlimitedLive || UserData.Data.life > 0;
        }

        public void AddLife(int amount, bool isEventCallLater = false)
        {
            UserData.AddLife(amount, isEventCallLater);
        }

        public TimeSpan GetLifeCountdown()
        {
            return UserData.GetLifeCountdown();
        }

        public void LevelResult(bool isWin, bool firstTryWin)
        {
            UserData.LevelResult(isWin, firstTryWin);
        }

        public BoosterData GetBoosterData(BoosterType boosterType)
        {
            return UserData.GetBoosterData(boosterType);
        }

        public int GetBoosterAmount(BoosterType boosterType)
        {
            return UserData.GetBoosterAmount(boosterType);
        }

        public void AddQuantity(BoosterType boosterType, int quantity, string source = null)
        {
            UserData.AddQuantity(boosterType, quantity, source);
        }

        public void SpendBooster(BoosterType boosterType, int quantity, string sink = null)
        {
            UserData.SpendBooster(boosterType, quantity, sink);
        }

        public bool IsRemoveAdsPurchased()
        {
            var boughtProduct = UserData.Data.productBuyeds;
            bool isRemoveAdsPurchased = boughtProduct.Any(x => x.productId.Contains("remove_ads"));
            return isRemoveAdsPurchased;
        }

        public double LTV
        {
            get
            {
                var bought = UserData.Data.productBuyeds;
                if (bought == null)
                    return 0d;

                double sum = 0d;
                foreach (var t in bought)
                    sum += t.price;

                return sum;
            }
        }

        public double MaxPurchase
        {
            get
            {
                var highest = UserData.GetHighestPurchasedPrice();
                return highest?.price ?? 0d;
            }
        }

        public void Register(IScope scope)
        {
            scope.Register<IGameUserData>(this);
            scope.Register<IGameCoinData>(this);
            scope.Register<IGameLiveData>(this);
            scope.Register<IGameBoosterData>(this);
            scope.Register<IGamePurchasedData>(this);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<IGameUserData>();
            scope.Unregister<IGameCoinData>();
            scope.Unregister<IGameLiveData>();
            scope.Unregister<IGameBoosterData>();
            scope.Unregister<IGamePurchasedData>();
        }
    }
}