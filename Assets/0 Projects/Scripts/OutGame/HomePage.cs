using MNV;
using System;
using System.Collections;
using System.Collections.Generic;
using Electron.Eject;
using BallSort.MagicStreak;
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
        [SerializeField] private UIMagicStreakSlider magicStreakSlider;

        public event Action OnPlayClicked;

        [Inject] private readonly IGameUserData _gameUserData;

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

            RefreshMagicStreakSlider();

            StartCoroutine(HomeEntryPopupSequence());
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
            OnPlayClicked?.Invoke();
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

        /// <summary>
        /// Chuỗi popup khi vào Home: Daily Reward trước, MagicStreak sau.
        /// Nếu Daily Reward có show thì đợi user đóng rồi mới show MagicStreak.
        /// </summary>
        private IEnumerator HomeEntryPopupSequence()
        {
            yield return new WaitForSeconds(sceneEntryDelay);

            bool shownGift = TryShowWelcomeBackGift();

            if (shownGift)
            {
                yield return null;
                yield return new WaitUntil(() => !PopupManager.Instance.IsShowing<RewardPopup>());
            }

            TryShowMagicStreak();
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
            var controller = MagicStreakEventController.Instance;
            if (controller == null)
                return;

            controller.TryStartEvent();

            RefreshMagicStreakSlider();

            if (controller.PendingIntroPopup || controller.PendingCompletePopup)
            {
                controller.PendingIntroPopup = false;
                controller.PendingCompletePopup = false;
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

            var controller = MagicStreakEventController.Instance;
            bool shouldShow = controller != null && controller.IsEventActive;
            magicStreakSlider.gameObject.SetActive(shouldShow);
            magicStreakSlider.RefreshAll(true,true);
        }
    }
}
