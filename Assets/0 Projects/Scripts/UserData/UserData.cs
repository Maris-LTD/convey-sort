using System;
using System.Collections.Generic;
using UnityEngine;
using BallSort.Gameplay;

namespace MNV
{
    public static partial class UserData
    {
        private static string SAVE_KEY = "USER_DATA_" + Application.identifier;

        public const int BASE_MAX_LIFE = 5;
        public const int LIFE_RECOVER_MINUTES = 30;

        private static UserDataModel _data;

        public static event Action OnCoinChange, OnLifeChange, OnBoosterChange;
        public static event Action<Sprite> OnAvatarChange;
        public static event Action<string> OnNameChange;

        private static Dictionary<int, int> dicAvatarUnlocked;


        public static UserDataModel Data
        {
            get
            {
                if (_data == null)
                    Load();

                RefreshLife();

                return _data;
            }
        }

        public static string UserName => Data.playerName;
        public static int Level => Data.level;
        public static bool IsUnlimitedLife
        {
            get
            {
                if (Data == null)
                    return false;

                if (Data.unlimitedLifeEndTimeTicks <= DateTime.UtcNow.Ticks)
                {
                    if (Data.unlimitedLifeEndTimeTicks != 0)
                    {
                        Data.unlimitedLifeEndTimeTicks = 0;
                        Save();
                    }

                    return false;
                }

                return true;
            }
        }

        public static void CallALlEvent()
        {
            OnCoinChange?.Invoke();
            OnLifeChange?.Invoke();
        }

        public static void UpdateCoinUI()
        {
            OnCoinChange?.Invoke();
        }

        #region Save Load

        public static void Load()
        {
            if (PlayerPrefs.HasKey(SAVE_KEY))
            {
                string json = PlayerPrefs.GetString(SAVE_KEY);
                _data = JsonUtility.FromJson<UserDataModel>(json);
            }

            if (_data == null)
            {
                _data = new UserDataModel();
                Save();
            }

            RefreshLife();
        }

        public static void Save()
        {
            string json = JsonUtility.ToJson(_data);

            PlayerPrefs.SetString(SAVE_KEY, json);
            PlayerPrefs.Save();
        }

        #endregion

        #region Coin

        /// <param name="source">Hằng <c>Source.*</c> để log resource_earn. Bỏ trống = không log.
        /// Log ngay sau khi cộng để balance_after đúng.</param>
        public static void AddCoin(int amount, bool isEventCallLater = false, bool isSaveDataNow = true,
            string source = null)
        {
            Data.coin += amount;
            Save();

            if (amount > 0 && !string.IsNullOrEmpty(source))
            {
                BallSort.Analytics.GameEconomyAnalytics.Earn(
                    VCGames.LiveOps.Analytics.Game.ResourceType.Coin, amount, source);
                BallSort.Analytics.Amore.AmoreLogger.CoinEarn(amount, source);
            }

            if(!isEventCallLater)
                OnCoinChange?.Invoke();
        }

        /// <param name="sink">Hằng <c>Sink.*</c> để log resource_spend. Bỏ trống = không log.
        /// Chỉ log khi trừ được thật (thiếu coin đã return false ở trên).</param>
        public static bool SpendCoin(int amount, string sink = null)
        {
            if (Data.coin < amount)
                return false;

            Data.coin -= amount;
            Save();

            if (amount > 0 && !string.IsNullOrEmpty(sink))
            {
                BallSort.Analytics.GameEconomyAnalytics.Spend(
                    VCGames.LiveOps.Analytics.Game.ResourceType.Coin, amount, sink);
                BallSort.Analytics.Amore.AmoreLogger.CoinSpend(amount, sink);
            }

            OnCoinChange?.Invoke();

            return true;
        }

        public static bool IsCollectDefaultCoin
        {
            get => _data.isCollectDefaultCoin;
            set => _data.isCollectDefaultCoin = value;
        }

        #endregion

        #region Life

        public static bool UseLife()
        {
            RefreshLife();

            if (IsUnlimitedLife)
                return true;

            if (Data.life <= 0)
                return false;

            Data.life--;

            // Sink năng lượng chính của game. Log ở đây vì đây là chỗ DUY NHẤT một mạng thật sự bị
            // trừ (unlimited life đã return ở trên) — log ở call site sẽ đếm cả lượt không tốn mạng.
            BallSort.Analytics.GameEconomyAnalytics.Spend(
                VCGames.LiveOps.Analytics.Game.ResourceType.Life, 1,
                VCGames.LiveOps.Analytics.Game.Sink.PlayLevel);

            if (Data.life == MaxLife - 1)
            {
                Data.nextLifeRecoverTimeTicks =
                    DateTime.UtcNow
                        .AddMinutes(LIFE_RECOVER_MINUTES)
                        .Ticks;
            }

            Save();

            OnLifeChange?.Invoke();

            return true;
        }

        /// <param name="source">Hằng <c>Source.*</c> để log resource_earn. Bỏ trống = không log.
        /// Log ở đây chứ không ở call site vì chỉ tại đây mới biết phần THỰC nhận sau khi chặn trần
        /// MAX_LIFE — cộng 5 mạng lúc đang có 3/5 thì chỉ vào 2, log 5 là thổi phồng economy.</param>
        public static void AddLife(int amount, bool isEventCallLater = false, string source = null)
        {
            RefreshLife();

            int lifeBefore = Data.life;
            Data.life = Mathf.Min(MaxLife, Data.life + amount);

            if (Data.life >= MaxLife)
            {
                Data.nextLifeRecoverTimeTicks = 0;
            }

            Save();

            int gained = Data.life - lifeBefore;
            if (gained > 0 && !string.IsNullOrEmpty(source))
            {
                BallSort.Analytics.GameEconomyAnalytics.Earn(
                    VCGames.LiveOps.Analytics.Game.ResourceType.Life, gained, source);
                BallSort.Analytics.Amore.AmoreLogger.LifeEarn(gained, source);
            }

            if(!isEventCallLater)
                OnLifeChange?.Invoke();
        }

        // Chống TÁI NHẬP. Analytics đọc số dư qua UserData.Data, mà getter đó lại gọi RefreshLife().
        // Không chặn thì mỗi lần hồi mạng sẽ tự gọi lại chính nó TRƯỚC khi nextLifeRecoverTimeTicks
        // kịp dời tới, nên cứ thế cộng thêm mạng tới khi đầy — vừa sai data vừa CHO KHÔNG người chơi
        // tối đa MAX_LIFE mạng mỗi lần hồi.
        private static bool _refreshingLife;

        public static void RefreshLife()
        {
            if (_data == null)
                return;

            if (_refreshingLife)
                return;

            _refreshingLife = true;
            try
            {
                if (_data.life >= MaxLife)
                {
                    bool exceededCap = _data.life > MaxLife;
                    _data.life = MaxLife;
                    _data.nextLifeRecoverTimeTicks = 0;
                    if (exceededCap)
                    {
                        Save();
                        OnLifeChange?.Invoke();
                    }
                    return;
                }

                if (_data.nextLifeRecoverTimeTicks <= 0)
                    return;

                DateTime now = DateTime.UtcNow;

                DateTime recoverTime =
                    new DateTime(_data.nextLifeRecoverTimeTicks);

                if (now < recoverTime)
                    return;

                TimeSpan elapsed = now - recoverTime;

                int recoveredLives =
                    1 + (int)(elapsed.TotalMinutes / LIFE_RECOVER_MINUTES);

                int lifeBefore = _data.life;
                _data.life =
                    Mathf.Min(MaxLife, _data.life + recoveredLives);

                if (_data.life >= MaxLife)
                {
                    _data.nextLifeRecoverTimeTicks = 0;
                }
                else
                {
                    DateTime nextRecoverTime =
                        recoverTime.AddMinutes(
                            recoveredLives * LIFE_RECOVER_MINUTES);

                    _data.nextLifeRecoverTimeTicks =
                        nextRecoverTime.Ticks;
                }

                Save();

                // Log SAU khi state đã nhất quán, và chỉ phần THỰC SỰ cộng được (recoveredLives có
                // thể vượt trần MAX_LIFE). Vẫn nằm trong guard nên BalanceOf đọc được số đúng.
                int gained = _data.life - lifeBefore;
                if (gained > 0)
                {
                    BallSort.Analytics.GameEconomyAnalytics.Earn(
                        VCGames.LiveOps.Analytics.Game.ResourceType.Life, gained,
                        VCGames.LiveOps.Analytics.Game.Source.LifeRegen);
                    BallSort.Analytics.Amore.AmoreLogger.LifeEarn(
                        gained, VCGames.LiveOps.Analytics.Game.Source.LifeRegen);
                }

                OnLifeChange?.Invoke();
            }
            finally
            {
                _refreshingLife = false;
            }
        }

        public static TimeSpan GetLifeCountdown()
        {
            RefreshLife();

            if (Data.life >= MaxLife)
                return TimeSpan.Zero;

            return new DateTime(Data.nextLifeRecoverTimeTicks)
                   - DateTime.UtcNow;
        }

        public static void SetUnlimitedLife(int minutes, bool extendIfAlreadyActive = true)
        {
            DateTime now = DateTime.UtcNow;

            if (extendIfAlreadyActive &&
                Data.unlimitedLifeEndTimeTicks > now.Ticks)
            {
                Data.unlimitedLifeEndTimeTicks =
                    new DateTime(Data.unlimitedLifeEndTimeTicks)
                        .AddMinutes(minutes)
                        .Ticks;
            }
            else
            {
                Data.unlimitedLifeEndTimeTicks =
                    now.AddMinutes(minutes).Ticks;
            }

            Save();

            OnLifeChange?.Invoke();
        }

        public static TimeSpan GetUnlimitedLifeRemaining()
        {
            if (!IsUnlimitedLife)
                return TimeSpan.Zero;

            return new DateTime(Data.unlimitedLifeEndTimeTicks)
                   - DateTime.UtcNow;
        }

        #endregion

        #region Level
        public static void LevelResult(bool isWin, bool firstTryWin)
        {
            if (isWin)
            {
                Data.level++;
                if (firstTryWin)
                {
                    Data.firstTryWin++;
                }
                Data.winStreakCount++;
                if (Data.highestWinStreak < Data.winStreakCount)
                {
                    Data.highestWinStreak = Data.winStreakCount;
                }
            }
            else
            {
                Data.matchFail++;
                Data.winStreakCount = 0;
            }

            Save();
        }

        public static string WinRate
        {
            get
            {
                if (Data.level > 1)
                    return (float)Math.Round((float)Data.level / (Data.level + Data.matchFail) * 100f, 2) + "%";
                else
                    return "0%";
            }
        }
        public static int FirstTryWinRate => Data.firstTryWin;

        public static int HighestWinStreak => Data.highestWinStreak;

        public static int WinStreakCount => Data.winStreakCount;
        #endregion

        #region avatar
        public static bool IsAvatarUnlocked(int avatarId)
        {
            if (dicAvatarUnlocked == null)
            {
                dicAvatarUnlocked = new Dictionary<int, int>();
                foreach (var id in Data.unlockedAvatarIds)
                {
                    dicAvatarUnlocked.Add(id, id);
                }
            }

            if (!dicAvatarUnlocked.ContainsKey(avatarId))
            {
                return false;
            }
            return true;
        }

        public static void UserChange(int avatarId, Sprite spr, string playerName)
        {
            Data.avatarId = avatarId;
            Data.playerName = playerName;

            OnAvatarChange?.Invoke(spr);
            OnNameChange?.Invoke(playerName);

            Save();
        }
        #endregion

        #region IAP Data
        public static void AddProductBuyed(string productId, float price, int quantity, string receipt)
        {
            if (string.IsNullOrEmpty(receipt))
            {
                Debug.LogError("Receipt is null");
                return;
            }

            if (HasReceipt(receipt))
            {
                Debug.LogWarning(
                    $"Receipt already exists: {receipt}");

                return;
            }

            Data.productBuyeds.Add(
                new ProductBuyed(
                    productId,
                    price,
                    quantity,
                    DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                    receipt));

            Save();
        }

        /// <summary>
        /// Returns the most expensive purchase.
        /// Returns null if no purchases exist.
        /// </summary>
        public static ProductBuyed GetHighestPurchasedPrice()
        {
            if (Data.productBuyeds == null ||
                Data.productBuyeds.Count == 0)
            {
                return null;
            }

            ProductBuyed highest = Data.productBuyeds[0];

            for (int i = 1; i < Data.productBuyeds.Count; i++)
            {
                if (Data.productBuyeds[i].price > highest.price)
                {
                    highest = Data.productBuyeds[i];
                }
            }

            return highest;
        }

        private static bool HasReceipt(string receipt)
        {
            if (string.IsNullOrEmpty(receipt))
                return false;

            return Data.productBuyeds.Exists(
                x => x.reciept == receipt);
        }
        #endregion

        #region  Booster

        public static BoosterData GetBoosterData(BoosterType boosterType)
        {
            return boosterType switch
            {
                BoosterType.AddSlot => _data.addSlotBooster,
                BoosterType.Undo => _data.undoBooster,
                BoosterType.Shuffle => _data.shuffleBooster,
                BoosterType.RemoveColor  => _data.removeColorBooster,
                _ => null,
            };
        }

        public static int GetBoosterAmount(BoosterType boosterType)
        {
            var data = GetBoosterData(boosterType);
            if (data == null)
            {
                return 0;
            }

            return data.quantity;
        }

        /// <param name="source">Hằng <c>Source.*</c> để log resource_earn. Bỏ trống = không log
        /// (booster mặc định lúc mở khoá chưa có Source tương ứng trong registry).</param>
        public static void AddQuantity(BoosterType boosterType, int quantity, string source = null)
        {
            BoosterData data = null;
            switch (boosterType)
            {
                case BoosterType.AddSlot:
                    data = _data.addSlotBooster;
                    break;
                case BoosterType.Undo:
                    data = _data.undoBooster;
                    break;
                case BoosterType.Shuffle:
                    data = _data.shuffleBooster;
                    break;
                case BoosterType.RemoveColor:
                    data = _data.removeColorBooster;
                    break;
            }

            if (data != null)
            {
                data.quantity += quantity;
                Save();

                if (quantity > 0 && !string.IsNullOrEmpty(source))
                {
                    BallSort.Analytics.GameEconomyAnalytics.Earn(
                        BallSort.Analytics.GameEconomyAnalytics.BoosterResource(boosterType), quantity, source);
                }

                OnBoosterChange?.Invoke();
            }
        }

        /// <param name="sink">Hằng <c>Sink.*</c> để log resource_spend. Bỏ trống = không log.</param>
        public static void SpendBooster(BoosterType boosterType, int quantity, string sink = null)
        {
            BoosterData data = null;
            switch (boosterType)
            {
                case BoosterType.AddSlot:
                    data = _data.addSlotBooster;
                    break;
                case BoosterType.Undo:
                    data = _data.undoBooster;
                    break;
                case BoosterType.Shuffle:
                    data = _data.shuffleBooster;
                    break;
                case BoosterType.RemoveColor:
                    data = _data.removeColorBooster;
                    break;
            }

            if (data != null)
            {
                data.quantity -= quantity;
                Save();

                if (quantity > 0 && !string.IsNullOrEmpty(sink))
                {
                    BallSort.Analytics.GameEconomyAnalytics.Spend(
                        BallSort.Analytics.GameEconomyAnalytics.BoosterResource(boosterType), quantity, sink);
                }

                OnBoosterChange?.Invoke();
            }
        }

        #endregion
    }
}