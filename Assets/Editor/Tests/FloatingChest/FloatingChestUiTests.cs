using System;
using System.Collections.Generic;
using BallSort.Gameplay.FloatingChest;
using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Tests.FloatingChest
{
    public class FloatingChestUiTests
    {
        private sealed class FakeFloatingChestService : IFloatingChestService
        {
            public bool CanShowChest { get; set; } = true;
            public bool IsCooldownActive { get; set; } = false;
            public float RemainingCooldownSeconds { get; set; } = 0f;
            public int RemainingClaimsToday { get; set; } = 4;
            public int ClaimsToday { get; set; } = 0;
            public int MaxClaimsPerDay { get; set; } = 4;
            public float CooldownSeconds { get; set; } = 180f;
            public bool IsReadyToClaim => CanShowChest && !IsCooldownActive;

            public int RollRewardCallCount;
            public int ClaimRewardCallCount;
            public FloatingChestReward NextReward = new(FloatingChestRewardType.Coin, 200);

            public FloatingChestReward RollReward()
            {
                RollRewardCallCount++;
                return NextReward;
            }

            public bool ClaimReward(FloatingChestReward reward)
            {
                ClaimRewardCallCount++;
                ClaimsToday++;
                RemainingClaimsToday--;
                IsCooldownActive = true;
                RemainingCooldownSeconds = CooldownSeconds;
                CanShowChest = RemainingClaimsToday > 0;
                return true;
            }

            public bool TryClaimChestReward(out FloatingChestReward reward)
            {
                if (!CanShowChest || IsCooldownActive)
                {
                    reward = default;
                    return false;
                }

                reward = RollReward();
                return ClaimReward(reward);
            }

            public bool TryClaimChestReward()
            {
                return TryClaimChestReward(out _);
            }
        }

        private sealed class FakeGameAds : IGameAds
        {
            public bool CanShowRewardResult = true;
            public bool TryShowRewardResult = true;
            public string OfferedPlacement;
            public string RequestedPlacement;
            public int OfferedCount;
            public int TryShowCount;
            public bool AutoComplete = true;
            public bool AutoFail = false;

            public bool CanShowReward(string placement)
            {
                return CanShowRewardResult;
            }

            public void NotifyRewardOffered(string placement)
            {
                OfferedPlacement = placement;
                OfferedCount++;
            }

            public bool TryShowReward(string placement, Action onComplete, Action onFail)
            {
                RequestedPlacement = placement;
                TryShowCount++;

                if (!TryShowRewardResult)
                {
                    onFail?.Invoke();
                    return false;
                }

                if (AutoComplete)
                    onComplete?.Invoke();
                else if (AutoFail)
                    onFail?.Invoke();

                return true;
            }

            public bool TryShowInter(string placement, Action onComplete, Action onFail)
            {
                return false;
            }
        }

        private sealed class FakeGameToast : IGameToast
        {
            public string LastMessage;
            public int ShowCount;

            public void Show(string message, float duration = 2)
            {
                LastMessage = message;
                ShowCount++;
            }
        }

        private sealed class FakeGamePopup : IGamePopup
        {
            public int ShowCount;
            public Type LastShownPopupType;

            public T Show<T>() where T : PopupBase
            {
                ShowCount++;
                LastShownPopupType = typeof(T);
                return null;
            }

            public void Hide<T>() where T : PopupBase
            {
            }

            public void Hide(PopupBase popup)
            {
            }

            public bool IsShowing<T>() where T : PopupBase => false;
            public bool IsVisible<T>() where T : PopupBase => false;
            public bool IsAnyVisible() => false;
            public T Get<T>() where T : PopupBase => null;
        }

        private GameObject _rootGo;
        private FloatingChestView _view;
        private FakeFloatingChestService _chestService;
        private FakeGameAds _ads;
        private FakeGameToast _toast;
        private FakeGamePopup _popup;

        private GameObject _readyGo;
        private GameObject _cooldownGo;
        private TMP_Text _badgeText;
        private TMP_Text _timerText;
        private CanvasGroup _canvasGroup;
        private Button _button;

        [SetUp]
        public void SetUp()
        {
            _rootGo = new GameObject("FloatingChestTestRoot");
            _view = _rootGo.AddComponent<FloatingChestView>();

            _button = _rootGo.AddComponent<Button>();
            _canvasGroup = _rootGo.AddComponent<CanvasGroup>();

            _readyGo = new GameObject("ReadyVisual");
            _readyGo.transform.SetParent(_rootGo.transform);

            _cooldownGo = new GameObject("CooldownVisual");
            _cooldownGo.transform.SetParent(_rootGo.transform);

            var badgeGo = new GameObject("BadgeText");
            badgeGo.transform.SetParent(_rootGo.transform);
            _badgeText = badgeGo.AddComponent<TextMeshProUGUI>();

            var timerGo = new GameObject("TimerText");
            timerGo.transform.SetParent(_rootGo.transform);
            _timerText = timerGo.AddComponent<TextMeshProUGUI>();

            _chestService = new FakeFloatingChestService();
            _ads = new FakeGameAds();
            _toast = new FakeGameToast();
            _popup = new FakeGamePopup();

            _view.BindFields(_button, _readyGo, _cooldownGo, _badgeText, _timerText, _canvasGroup);
            _view.Configure(_chestService, _ads, null, _toast, _popup);
            _ads.OfferedCount = 0;
            _ads.OfferedPlacement = null;
        }

        [TearDown]
        public void TearDown()
        {
            if (_rootGo != null)
                UnityEngine.Object.DestroyImmediate(_rootGo);
        }

        [Test]
        public void Refresh_WhenReady_ShowsReadyVisual_HidesCooldown_SetsBadge_NotifiesAdOffered()
        {
            _chestService.CanShowChest = true;
            _chestService.IsCooldownActive = false;
            _chestService.RemainingClaimsToday = 4;
            _chestService.MaxClaimsPerDay = 4;

            _view.Refresh();

            Assert.IsTrue(_rootGo.activeSelf);
            Assert.IsTrue(_readyGo.activeSelf);
            Assert.IsFalse(_cooldownGo.activeSelf);
            Assert.AreEqual("4/4", _badgeText.text);
            Assert.AreEqual(1f, _canvasGroup.alpha, 0.01f);
            Assert.AreEqual(AdPlacementIds.HomeFloatingChest, _ads.OfferedPlacement);
            Assert.AreEqual(1, _ads.OfferedCount);
        }

        [Test]
        public void Refresh_WhenInCooldown_HidesReadyVisual_ShowsCooldown_SetsTimerText_DimsCanvas()
        {
            _chestService.CanShowChest = true;
            _chestService.IsCooldownActive = true;
            _chestService.RemainingCooldownSeconds = 125f;

            _view.Refresh();

            Assert.IsTrue(_rootGo.activeSelf);
            Assert.IsFalse(_readyGo.activeSelf);
            Assert.IsTrue(_cooldownGo.activeSelf);
            Assert.AreEqual("02:05", _timerText.text);
            Assert.AreEqual(0.5f, _canvasGroup.alpha, 0.01f);
        }

        [Test]
        public void Refresh_WhenNoClaimsLeft_DeactivatesGameObject()
        {
            _chestService.RemainingClaimsToday = 0;
            _chestService.CanShowChest = false;

            _view.Refresh();

            Assert.IsFalse(_rootGo.activeSelf);
        }

        [Test]
        public void Click_WhenInCooldown_ShowsToastWithRemainingTime_DoesNotRequestAd()
        {
            _chestService.CanShowChest = true;
            _chestService.IsCooldownActive = true;
            _chestService.RemainingCooldownSeconds = 65f;
            _view.Refresh();

            _view.OnChestClicked();

            Assert.AreEqual(1, _toast.ShowCount);
            StringAssert.Contains("01:05", _toast.LastMessage);
            Assert.AreEqual(0, _ads.TryShowCount);
        }

        [Test]
        public void Click_WhenReadyAndAdsUnavailable_ShowsUnavailableToast_DoesNotShowAd()
        {
            _chestService.CanShowChest = true;
            _chestService.IsCooldownActive = false;
            _ads.CanShowRewardResult = false;
            _view.Refresh();

            _view.OnChestClicked();

            Assert.AreEqual(1, _toast.ShowCount);
            StringAssert.Contains("Quảng cáo chưa sẵn sàng", _toast.LastMessage);
            Assert.AreEqual(0, _ads.TryShowCount);
        }

        [Test]
        public void Click_WhenReadyAndAdsAvailable_RequestsAd_WhenAdCompletes_ClaimsRewardAndRefreshesUI()
        {
            _chestService.CanShowChest = true;
            _chestService.IsCooldownActive = false;
            _chestService.RemainingClaimsToday = 3;
            _ads.CanShowRewardResult = true;
            _ads.AutoComplete = true;
            _view.Refresh();

            _view.OnChestClicked();

            Assert.AreEqual(1, _ads.TryShowCount);
            Assert.AreEqual(AdPlacementIds.HomeFloatingChest, _ads.RequestedPlacement);
            Assert.AreEqual(1, _chestService.ClaimRewardCallCount);
            Assert.AreEqual(2, _chestService.RemainingClaimsToday);
            Assert.IsTrue(_chestService.IsCooldownActive);
            Assert.IsTrue(_cooldownGo.activeSelf);
            Assert.IsFalse(_readyGo.activeSelf);
        }

        [Test]
        public void Click_WhenReady_WhenAdFails_DoesNotClaimReward()
        {
            _chestService.CanShowChest = true;
            _chestService.IsCooldownActive = false;
            _chestService.RemainingClaimsToday = 4;
            _ads.CanShowRewardResult = true;
            _ads.AutoComplete = false;
            _ads.AutoFail = true;
            _view.Refresh();

            _view.OnChestClicked();

            Assert.AreEqual(1, _ads.TryShowCount);
            Assert.AreEqual(0, _chestService.ClaimRewardCallCount);
            Assert.AreEqual(4, _chestService.RemainingClaimsToday);
            Assert.IsFalse(_chestService.IsCooldownActive);
            Assert.IsTrue(_readyGo.activeSelf);
        }

        [Test]
        public void UpdateCooldownTimerText_FormatsMinutesAndSecondsCorrectly()
        {
            _view.UpdateCooldownTimerText(0f);
            Assert.AreEqual("00:00", _timerText.text);

            _view.UpdateCooldownTimerText(59f);
            Assert.AreEqual("00:59", _timerText.text);

            _view.UpdateCooldownTimerText(60f);
            Assert.AreEqual("01:00", _timerText.text);

            _view.UpdateCooldownTimerText(365f);
            Assert.AreEqual("06:05", _timerText.text);
        }

        [Test]
        public void PlayEnter_CallsRefresh()
        {
            _chestService.CanShowChest = true;
            _chestService.IsCooldownActive = false;
            _chestService.RemainingClaimsToday = 4;

            _view.PlayEnter();

            Assert.IsTrue(_readyGo.activeSelf);
            Assert.AreEqual("4/4", _badgeText.text);
        }
    }
}
