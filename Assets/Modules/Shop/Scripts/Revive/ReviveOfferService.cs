using System;
using Electron.Eject;
using Games.Core.Services;
using UnityEngine;

namespace Games.Modules.Shop
{
    public class ReviveOfferService : IReviveOfferService
    {
        private const float WindowSeconds = 900f;   // 15 phút
        private const float MaxHighestPrice = 10f;
        private const int LevelFailThreshold = 2;
        private const int SessionFailThreshold = 3;
        private const string LastShownKey = "revive_offer_last_shown_ymd";

        [Inject] private readonly IGamePurchaseHistory _history;

        private int _sessionFail;
        private int _currentLevel = -1;
        private int _currentLevelFail;
        private bool _active;
        private float _endTime;

        public event Action OnChanged;

        public bool IsOfferActive => _active && RemainingSeconds > 0f;
        public float RemainingSeconds => _active ? Mathf.Max(0f, _endTime - Time.time) : 0f;

        public void OnLosePresented(int level)
        {
            if (level == _currentLevel)
                _currentLevelFail++;
            else
            {
                _currentLevel = level;
                _currentLevelFail = 1;
            }

            _sessionFail++;
            TryActivate();
        }

        public void ConsumeOnPurchase()
        {
            if (!_active)
                return;

            _active = false;
            OnChanged?.Invoke();
        }

        public void Expire()
        {
            if (!_active)
                return;

            _active = false;
            OnChanged?.Invoke();
        }

        private void TryActivate()
        {
            if (_active || ConsumedToday() || !MeetsConditions())
                return;

            MarkConsumedToday();
            _active = true;
            _endTime = Time.time + WindowSeconds;
            OnChanged?.Invoke();
        }

        private bool MeetsConditions()
        {
            float highest = _history.HighestPurchasePrice;
            if (highest >= MaxHighestPrice)
                return false;

            return _currentLevelFail >= LevelFailThreshold || _sessionFail >= SessionFailThreshold;
        }

        private static int Today() => int.Parse(DateTime.Now.ToString("yyyyMMdd"));
        private static bool ConsumedToday() => PlayerPrefs.GetInt(LastShownKey, 0) == Today();
        private static void MarkConsumedToday() => PlayerPrefs.SetInt(LastShownKey, Today());
    }
}
