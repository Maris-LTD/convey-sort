using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
using MNV;
using System;
using System.Collections.Generic;
using BallSort.OutGame.HomeEntry;
using Electron.Eject;
using MNV.Monetization;
using Sirenix.OdinInspector;
using UnityEngine;

namespace BallSort.OutGame
{
    public class HomePage : SlidePage
    {
        [SerializeField] private PlayButton playButton;
        [SerializeField] private LevelChainController levelChain;
        [SerializeField] private float sceneEntryDelay = 3f;
        [SerializeField] private List<OfferButton> offerButtons = new();
        [SerializeField] private OfferCatalogConfig offerCatalog;
        [SerializeField] private string removeAdsOfferId = "remove_ads";

        [Header("Entry Sequence")]
        [SerializeField] private HomeInputGate inputGate;
        [SerializeField] private HomeMagicStreakSliderView streakSliderView;
        [SerializeField] private List<HomeEntryStepComponent> entrySteps = new();

        public event Action OnPlayClicked;

        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IOfferService _offerService;
        [Inject] private readonly IOfferPopupRouter _offerRouter;

        private HomeEntrySequence _entrySequence;

        private HomeEntrySequence EntrySequence =>
            _entrySequence ??= new HomeEntrySequenceBuilder().AddRange(entrySteps).Build();

        public void ShowSceneEntry()
        {
            if (levelChain != null)
            {
                levelChain.Show(sceneEntryDelay);
            }

            RefreshOfferButtons();

            if (streakSliderView != null)
            {
                streakSliderView.Refresh();
                // Vào scene lần đầu (không qua slide transition) → animate ngay.
                streakSliderView.PlayEnterAnimation();
            }

            if (inputGate != null)
                inputGate.SetBlocked(true);

            StartCoroutine(EntrySequence.Run());
        }

        // Sequence bị Unity huỷ khi page tắt (bấm tab khác giữa chừng) → ReleaseInputStep
        // không bao giờ chạy, gate + button kẹt vĩnh viễn. Phải tự nhả ở đây, kèm guard của step.
        private void OnDisable()
        {
            if (inputGate != null)
                inputGate.SetBlocked(false);

            _entrySequence?.Abort();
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

            if (streakSliderView != null)
                streakSliderView.Refresh();
        }

        /// <summary>
        /// Transition trượt vào Home xong → tween tăng tiến độ slider từ giá trị cũ → mới.
        /// </summary>
        protected override void OnShowComplete()
        {
            base.OnShowComplete();

            if (streakSliderView != null)
                streakSliderView.PlayEnterAnimation();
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

        private void ContinueToPlay() { OnPlayClicked?.Invoke(); }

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

        [Button]
        public void TestReward(RewardData[] rewards)
        {
            var popupRW = PopupManager.Instance.Get<RewardPopup>();
            popupRW.Setup("Welcome back!", 100, rewards);
            PopupManager.Instance.Show<RewardPopup>();
        }
    }
}
