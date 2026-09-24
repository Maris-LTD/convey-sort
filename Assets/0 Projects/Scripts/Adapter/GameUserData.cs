using System;
using System.Collections.Generic;
using BallSort.Gameplay;
using Electron.Eject;
using Games.Core.Economy;
using Games.Core.Services;
using MNV;
using UnityEngine;

namespace BallSort
{
    public partial class GameUserData : MonoBehaviour, IEjectable, IGameUserData, IGameCoinData, IGameLiveData, IBallSortBoosterData, IGamePurchasedData, IGameRewardCache
    {
        public string UserName => UserData.UserName;
        public int Level => UserData.Level;
        public string WinRate => UserData.WinRate;
        public int FirstTryWinRate => UserData.FirstTryWinRate;
        public int HighestWinStreak => UserData.HighestWinStreak;
        public int WinStreakCount => UserData.WinStreakCount;
        public int AvatarId => UserData.Data.avatarId;

        public event Action<Sprite> OnAvatarChange
        {
            add => UserData.OnAvatarChange += value;
            remove => UserData.OnAvatarChange -= value;
        }

        public event Action<string> OnNameChange
        {
            add => UserData.OnNameChange += value;
            remove => UserData.OnNameChange -= value;
        }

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

        public event Action OnBoosterChange
        {
            add => UserData.OnBoosterChange += value;
            remove => UserData.OnBoosterChange -= value;
        }

        public int Life => UserData.Data.life;
        public bool IsUnlimitedLive => UserData.IsUnlimitedLife;
        public bool IsMaxLive => UserData.Data.life >= UserData.MAX_LIFE;

        private readonly List<(BoosterType type, int quantity, string source)> _pendingBoosters = new();
        private int _pendingLifeMinutes;

        private int _cachedCoin;

        public int Coin => UserData.Data.coin;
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

        public void AddLife(int amount, bool isEventCallLater = false, string source = null)
        {
            UserData.AddLife(amount, isEventCallLater, source);
        }

        public void SetUnlimitedLife(int minutes, bool addToCache = false)
        {
            if (minutes <= 0)
                return;

            if (addToCache)
            {
                _pendingLifeMinutes += minutes;
                return;
            }

            UserData.SetUnlimitedLife(minutes);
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

        public void AddQuantity(BoosterType boosterType, int quantity, string source = null, bool addToCache = false)
        {
            if (addToCache && quantity > 0)
            {
                _pendingBoosters.Add((boosterType, quantity, source));
                return;
            }

            UserData.AddQuantity(boosterType, quantity, source);
        }

        public int GetAmount(ItemType boosterItem)
        {
            return BoosterItemMap.TryGet(boosterItem, out var boosterType) ? GetBoosterAmount(boosterType) : 0;
        }

        public void AddQuantity(ItemType boosterItem, int quantity, string source = null, bool addToCache = false)
        {
            if (BoosterItemMap.TryGet(boosterItem, out var boosterType))
                AddQuantity(boosterType, quantity, source, addToCache);
        }

        public bool HasPending => _pendingLifeMinutes > 0 || _pendingBoosters.Count > 0;

        public void FlushPending()
        {
            if (_pendingBoosters.Count > 0)
            {
                for (int i = 0; i < _pendingBoosters.Count; i++)
                {
                    var pending = _pendingBoosters[i];
                    UserData.AddQuantity(pending.type, pending.quantity, pending.source);
                }

                _pendingBoosters.Clear();
            }

            if (_pendingLifeMinutes > 0)
            {
                int minutes = _pendingLifeMinutes;
                _pendingLifeMinutes = 0;
                UserData.SetUnlimitedLife(minutes);
            }
        }

        private void OnApplicationPause(bool pause)
        {
            if (pause)
                FlushPending();
        }

        private void OnApplicationQuit()
        {
            FlushPending();
        }

        private void OnDestroy()
        {
            FlushPending();
        }

        public void SpendBooster(BoosterType boosterType, int quantity, string sink = null)
        {
            UserData.SpendBooster(boosterType, quantity, sink);
        }

        public void Register(IScope scope)
        {
            scope.Register<IGameUserData>(this);
            scope.Register<IGameCoinData>(this);
            scope.Register<IGameLiveData>(this);
            scope.Register<IGameBoosterData>(this);
            scope.Register<IBallSortBoosterData>(this);
            scope.Register<IGamePurchasedData>(this);
            scope.Register<IGameRewardCache>(this);
            scope.Register<IGamePurchaseHistory>(this);
            scope.Register<IUserDataDebug>(this);
        }

        public void Unregister(IScope scope)
        {
            scope.Unregister<IGameUserData>();
            scope.Unregister<IGameCoinData>();
            scope.Unregister<IGameLiveData>();
            scope.Unregister<IGameBoosterData>();
            scope.Unregister<IBallSortBoosterData>();
            scope.Unregister<IGamePurchasedData>();
            scope.Unregister<IGameRewardCache>();
            scope.Unregister<IGamePurchaseHistory>();
            scope.Unregister<IUserDataDebug>();
        }
    }
}