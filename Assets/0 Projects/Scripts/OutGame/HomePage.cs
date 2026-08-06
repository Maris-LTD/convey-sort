using MNV;
using System;
using System.Collections;
using System.Collections.Generic;
using BallSort.Adapter;
using BallSort.Journey;
using BallSort.MagicStreak;
using BallSort.UserSegment;
using _0_Projects.Scripts.OutGame.DailyBonus;
using Electron.Eject;
using MNV.Monetization;
using MNV.Notification;
using MNV.WelcomeBack;
using Sirenix.OdinInspector;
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
        [SerializeField] private DailyBonusConfig dailyBonusConfig;
        [SerializeField] private OfferCatalogConfig offerCatalog;
        [SerializeField] private string removeAdsOfferId = "remove_ads";
        [SerializeField] private string coinFlyWaitMessage = "Please wait";

        public event Action OnPlayClicked;

        [Inject] private readonly IGameCoinData _gameCoinData;
        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly HomeOfferPresenter _offerPresenter;
        [Inject] private readonly IOfferService _offerService;
        [Inject] private readonly IOfferPopupRouter _offerRouter;
        [Inject] private readonly IMagicStreakController _magicStreakController;
        [Inject] private readonly IJourneyController _journeyController;
        [Inject] private readonly ISegmentTrackingStore _segmentStore;

        private DailyBonusPresenter _dailyBonus;
        private DailyBonusPresenter DailyBonus =>
            _dailyBonus ??= new DailyBonusPresenter(new DailyBonusService(dailyBonusConfig, _segmentStore));

        private WelcomeBackService _welcomeBackService;
        private WelcomeBackService WelcomeBackService =>
            _welcomeBackService ??= new WelcomeBackService(new WelcomeBackConfigFactory().Create());

        public void ShowSceneEntry()
        {
            if (levelChain != null)
            {
                levelChain.Show(sceneEntryDelay);
            }

            RefreshOfferButtons();
            RefreshMagicStreakSlider();

            // Vào scene lần đầu (không qua slide transition) → animate ngay.
            if (magicStreakSlider != null && magicStreakSlider.gameObject.activeSelf)
                magicStreakSlider.PlayEnterAnimation();

            SetInputBlocked(true);
            StartCoroutine(EntrySequence());
        }

        private IEnumerator EntrySequence()
        {
            yield return new WaitForSeconds(sceneEntryDelay);

            yield return CollectDefaultCoin();
            yield return ClaimWelcomeBack();
            yield return PresentOffers();
            yield return ShowMagicStreak();
            yield return PlayCoinFly();
            yield return DailyBonus.CheckAndShow();
            yield return CheckToRequestNotify();

            SetInputBlocked(false);
            yield return ShowJourneyReward();
        }

        private void SetInputBlocked(bool blocked)
        {
            if (playButton != null)
                playButton.SetInteract(!blocked);

            blockedButtons.ForEach(b =>
            {
                if (b != null)
                    b.interactable = !blocked;
            });

            if (blocked)
                PageSwipeGate.Block(this);
            else
                PageSwipeGate.Unblock(this);
        }

        // EntrySequence bị Unity huỷ khi page tắt (bấm tab khác giữa chừng) → SetInputBlocked(false)
        // ở cuối coroutine không bao giờ chạy, gate + button kẹt vĩnh viễn. Phải tự nhả ở đây.
        private void OnDisable()
        {
            SetInputBlocked(false);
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

            // Gate là static: nếu scene bị đổi giữa EntrySequence thì phải nhả, không thì swipe chết luôn.
            PageSwipeGate.Unblock(this);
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
                    .Init(ContinueToPlay, ShowRemoveAdsOffer);
                PopupManager.Instance.Show<AdsConfirmPopup>();
                return;
            }

            ContinueToPlay();
        }

        private void ContinueToPlay()
        {
            OnPlayClicked?.Invoke();
        }

        /// <summary>
        /// "Check offer" của AdsConfirmPopup → mở RemoveAdsOffer popup.
        /// Present thẳng qua router, không qua OfferService.Show() vì cái đó chặn ở
        /// ShowRule.levelUnlock (25) trong khi AdsConfirmGate đã mở từ level 15.
        /// </summary>
        private void ShowRemoveAdsOffer()
        {
            IapOfferConfig offer = FindOffer(removeAdsOfferId);
            if (offer == null || _offerRouter == null)
            {
                Debug.LogWarning($"[HomePage] Không present được offer '{removeAdsOfferId}' " +
                                 "(offerCatalog chưa wire hoặc offerId sai).");
                return;
            }

            _offerRouter.Present(offer.PopupKind, popup =>
            {
                popup.Setup(offer);

               
                void OnPurchased(string productId)
                {
                    _offerService?.NotifyChanged();
                    RefreshOfferButtons();
                }

                void OnClosed()
                {
                    popup.OnClosed -= OnClosed;
                    popup.ProductPurchased -= OnPurchased;
                }

                popup.ProductPurchased += OnPurchased;
                popup.OnClosed += OnClosed;
            });
        }

        private IapOfferConfig FindOffer(string offerId)
        {
            if (offerCatalog == null || string.IsNullOrEmpty(offerId))
                return null;

            IReadOnlyList<IapOfferConfig> offers = offerCatalog.Offers;
            for (int i = 0; i < offers.Count; i++)
            {
                if (offers[i] != null && offers[i].OfferId == offerId)
                    return offers[i];
            }

            return null;
        }

        private IEnumerator CollectDefaultCoin()
        {
            if (_gameCoinData.IsCollectDefaultCoin)
                yield break;

            if (_gameUserData.Level != GameConfigAdapter.LevelForcePlay + 1)
            {
                yield break;
            }

            _gameCoinData.IsCollectDefaultCoin = true;
            
            var rewardPopup = PopupManager.Instance.Get<RewardPopup>();
            _gameCoinData.AddCoin(GameConfigAdapter.DefaultCoin, addToCache:true);
            rewardPopup.Setup("Collect Reward!", new RewardData(ItemType.Coin, GameConfigAdapter.DefaultCoin));
            PopupManager.Instance.Show<RewardPopup>();

            yield return null;
            yield return new WaitUntil(() => !PopupManager.Instance.IsShowing<RewardPopup>());
        }

        private IEnumerator ClaimWelcomeBack()
        {
            WelcomeBackConfig currentConfig = WelcomeBackService.GetAvailableReward();
            if (currentConfig == null)
            {
                WelcomeBackService.MarkLoginNow();
                yield break;
            }

            RewardData[] rewards = currentConfig.ToRewards();
            WelcomeBackService.Claim(currentConfig);
            PopupManager.Instance.Show<RewardPopup>().Setup("Welcome back!", rewards);

            yield return null;
            yield return new WaitUntil(() => !PopupManager.Instance.IsShowing<RewardPopup>());
        }

        private IEnumerator PresentOffers()
        {
            if (_offerPresenter == null)
                yield break;

            _offerPresenter.Present();
            yield return null;
            yield return new WaitUntil(() => !_offerPresenter.IsRunning);
        }

        private IEnumerator CheckToRequestNotify()
        {
            if (_gameUserData.Level != GameConfigAdapter.LevelForcePlay + 1)
            {
                yield break;
            }

            // Để tạm đây, sau này có thể check điều kiện để request permission
            NotificationService.RequestPermission();
        }                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             

        /// <summary>
        /// Kiểm tra & show MagicStreakPopUp. Đợi user đóng rồi mới tiếp tục sequence.
        /// </summary>
        private IEnumerator ShowMagicStreak()
        {
            if (_magicStreakController == null)
                yield break;

            _magicStreakController.CheckExpiredNow();
            _magicStreakController.TryStartEvent();

            RefreshMagicStreakSlider();

            if (!_magicStreakController.PendingIntroPopup && !_magicStreakController.PendingCompletePopup)
                yield break;

            _magicStreakController.PendingIntroPopup = false;
            _magicStreakController.PendingCompletePopup = false;
            PopupManager.Instance.Show<MagicStreakPopUp>();

            yield return null;
            yield return new WaitUntil(() => !PopupManager.Instance.IsShowing<MagicStreakPopUp>());
            yield return new WaitUntil(() => !PopupManager.Instance.IsShowing<MagicStreakInfoPopup>());
            yield return new WaitUntil(() => !PopupManager.Instance.IsShowing<MagicStreakEventPopup>());
        }

        /// <summary>
        /// Journey reward khi về Home:
        /// - Có pending chapter → mở trang Journey.
        /// </summary>
        private IEnumerator ShowJourneyReward()
        {
            if (_journeyController == null)
                yield break;

            _journeyController.RefreshPendingRewards();

            if (_journeyController.PendingChapterReward)
                PageManager.Instance.Open(PageType.Journey);

            yield break;
        }

        private IEnumerator PlayCoinFly()
        {
            if (coinRewardPresenter == null || !coinRewardPresenter.CanPlayAnim())
                yield break;

            bool done = false;
            // Coin đang bay: button trên Home đã disable, overlay này bắt tap để bung
            // toast "Please wait" làm phản hồi cho user.
            CoinFlyTapGuard.SetActive(true, coinFlyWaitMessage);
            coinRewardPresenter.Play(() => done = true);
            yield return new WaitUntil(() => done);
            CoinFlyTapGuard.SetActive(false);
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


        [Button]
        public void TestReward(RewardData[] rewards)
        {
            var popupRW = PopupManager.Instance.Get<RewardPopup>();
            popupRW.Setup("Welcome back!", rewards);
            PopupManager.Instance.Show<RewardPopup>();
        }
    }
}
