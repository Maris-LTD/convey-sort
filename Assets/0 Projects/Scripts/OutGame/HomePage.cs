using MNV;
using System;
using System.Collections;
using System.Collections.Generic;
using BallSort.Adapter;
using Electron.Eject;
using BallSort.MagicStreak;
using BallSort.Journey;
using MNV.Monetization;
using MNV.Notification;
using MNV.WelcomeBack;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.OutGame
{
    public class HomePage : SlidePage
    {
        [SerializeField] private PlayButton playButton;
        [SerializeField] private LevelChainController levelChain;
        [SerializeField] private CoinRewardFlyPresenter coinRewardPresenter;
        [SerializeField] private float sceneEntryDelay = 3f;
        [SerializeField] private List<Button> blockedButtons = new();
        [SerializeField] private List<OfferButton> offerButtons = new();

        [SerializeField] private UIMagicStreakSlider magicStreakSlider;

        public event Action OnPlayClicked;

        [Inject] private readonly IGameCoinData _gameCoinData;
        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly HomeOfferPresenter _offerPresenter;
        [Inject] private readonly IMagicStreakController _magicStreakController;
        [Inject] private readonly IJourneyController _journeyController;
        [Inject] private readonly IGamePopup _gamePopup;

        private WelcomeBackService _welcomeBackService;

        private WelcomeBackService WelcomeBackService =>
            _welcomeBackService ??= new WelcomeBackService(new WelcomeBackConfigFactory().Create());

        public void ShowSceneEntry()
        {
            if (levelChain != null)
            {
                levelChain.Show(sceneEntryDelay);
            }

            if (coinRewardPresenter.CanPlayAnim())
            {
                playButton.SetInteract(false);
                StartCoroutine(StartCoin());
            }

            RefreshOfferButtons();
            RefreshMagicStreakSlider();

            // Vào scene lần đầu (không qua slide transition) → animate sau 1 frame.
            if (magicStreakSlider != null && magicStreakSlider.gameObject.activeSelf)
                magicStreakSlider.PlayEnterAnimation();

            StartCoroutine(HomeEntryPopupSequence());
        }

        private void RefreshOfferButtons()
        {
            foreach (var offerButton in offerButtons)
            {
                if (offerButton != null)
                    offerButton.Refresh();
            }
        }

        public override void Show(bool fromRight)
        {
            base.Show(fromRight);
            if (levelChain != null)
            {
                levelChain.Show(0f);
            }

            RefreshMagicStreakSlider();
        }

        /// <summary>
        /// Transition trượt vào Home xong → tween tăng tiến độ slider từ giá trị cũ → mới.
        /// </summary>
        protected override void OnShowComplete()
        {
            base.OnShowComplete();

            if (magicStreakSlider != null && magicStreakSlider.gameObject.activeSelf)
                magicStreakSlider.PlayEnterAnimation();
        }

        protected override void Awake()
        {
            base.Awake();
            if (playButton != null)
            {
                playButton.OnButtonClick += (HandlePlayButtonClicked);
            }
        }

        private void OnDestroy()
        {
            if (playButton != null)
            {
                playButton.OnButtonClick -= (HandlePlayButtonClicked);
            }
        }

        private void OnEnable()
        {
            playButton.SetUp(_gameUserData.Level);
        }

        private void HandlePlayButtonClicked()
        {
            if (AdsConfirmGate.ShouldShow(_gameUserData.Level))
            {
                AdsConfirmGate.MarkShown();
                PopupManager.Instance.Get<AdsConfirmPopup>()
                    .Init(ContinueToPlay, GoToShop);
                PopupManager.Instance.Show<AdsConfirmPopup>();
                return;
            }

            ContinueToPlay();
        }

        private void ContinueToPlay()
        {
            OnPlayClicked?.Invoke();
        }

        private void GoToShop()
        {
            PageManager.Instance.Open(PageType.Shop);
        }

        private IEnumerator StartCoin()
        {
            yield return new WaitForSeconds(sceneEntryDelay + 1f);
            if (coinRewardPresenter != null)
            {
                coinRewardPresenter.Play();
            }

            blockedButtons.ForEach(b => b.interactable = false);

            yield return new WaitForSeconds(2f);
            playButton.SetInteract(true);
            blockedButtons.ForEach(b => b.interactable = true);
        }

        private IEnumerator CollectDefaultCoin()
        {
            if (_gameCoinData == null || _gameCoinData.IsCollectDefaultCoin)
                yield break;

            _gameCoinData.IsCollectDefaultCoin = true;

            // Để tạm đây, sau này có thể check điều kiện để request permission
            NotificationService.RequestPermission();

            var rewardPopup = PopupManager.Instance.Get<RewardPopup>();
            _gameCoinData.AddCoin(GameConfigAdapter.DefaultCoin, addToCache: true);
            rewardPopup.Setup("Collect Reward!", new RewardData(ItemType.Coin, GameConfigAdapter.DefaultCoin));
            PopupManager.Instance.Show<RewardPopup>();

            yield return null;
            yield return new WaitUntil(() => !PopupManager.Instance.IsShowing<RewardPopup>());
        }

        /// <summary>
        /// Chuỗi popup khi vào Home: Daily Reward trước, offer, MagicStreak sau.
        /// Nếu Daily Reward có show thì đợi user đóng rồi mới present offer / show MagicStreak.
        /// </summary>
        private IEnumerator HomeEntryPopupSequence()
        {
            yield return new WaitForSeconds(sceneEntryDelay);

            yield return CollectDefaultCoin();

            bool shownGift = TryShowWelcomeBackGift();

            if (shownGift)
            {
                yield return null;
                yield return new WaitUntil(() => !PopupManager.Instance.IsShowing<RewardPopup>());
            }
            else
            {
                yield return new WaitForSeconds(0.5f);
            }

            _offerPresenter?.Present();

            TryShowMagicStreak();

            yield return new WaitUntil(() => !PopupManager.Instance.IsShowing<MagicStreakPopUp>());

            TryHandleJourneyReward();
        }

        /// <summary>
        /// Journey reward khi về Home:
        /// - Có pending chapter → show popup nhận chapter (popup tự nhận cả level sau đó).
        /// - Chỉ pending level → grant thẳng, không show popup chapter.
        /// </summary>
        private void TryHandleJourneyReward()
        {
            if (_journeyController == null)
                return;

            _journeyController.RefreshPendingRewards();

            if (_journeyController.PendingChapterReward)
            {
                // _gamePopup.Show<JourneyPopUp>();
                PageManager.Instance.Open(PageType.Journey);
            }
        }

        /// <summary>
        /// Show Daily Reward nếu có. Trả về true nếu đã show.
        /// </summary>
        private bool TryShowWelcomeBackGift()
        {
            WelcomeBackConfig currentConfig = WelcomeBackService.GetAvailableReward();

            if (currentConfig == null)
            {
                WelcomeBackService.MarkLoginNow();
                return false;
            }

            RewardData[] rewards = currentConfig.ToRewards();
            WelcomeBackService.Claim(currentConfig);
            PopupManager.Instance.Show<RewardPopup>().Setup("Daily Reward!", rewards);
            return true;
        }

        /// <summary>
        /// Kiểm tra & show MagicStreakPopUp khi có event pending (vừa mở / vừa kết thúc).
        /// </summary>
        private void TryShowMagicStreak()
        {
            if (_magicStreakController == null)
                return;

            // Bắt kịp event vừa hết hạn (set PendingCompletePopup nếu còn reward chưa nhận).
            _magicStreakController.CheckExpiredNow();
            _magicStreakController.TryStartEvent();

            RefreshMagicStreakSlider();

            if (_magicStreakController.PendingIntroPopup || _magicStreakController.PendingCompletePopup)
            {
                _magicStreakController.PendingIntroPopup = false;
                _magicStreakController.PendingCompletePopup = false;
                PopupManager.Instance.Show<MagicStreakPopUp>();
            }
        }

        /// <summary>
        /// Slider chỉ hiện khi event đang active.
        /// </summary>
        private void RefreshMagicStreakSlider()
        {
            if (magicStreakSlider == null)
                return;

            bool shouldShow = _magicStreakController != null && _magicStreakController.IsEventActive;
            magicStreakSlider.gameObject.SetActive(shouldShow);

            // Giữ nguyên fill cũ; đợi transition xong (OnShowComplete) mới tween tăng dần.
            if (shouldShow)
                magicStreakSlider.ShowKeepFill();
        }
    }
}
