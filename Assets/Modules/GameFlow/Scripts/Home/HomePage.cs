using Games.Core.Economy;
using Games.Core.Services;
using Games.Core.Ui;
using System;
using System.Collections.Generic;
using Electron.Eject;
using UnityEngine;

namespace Games.Modules.GameFlow
{
    public class HomePage : SlidePage
    {
        [SerializeField] private PlayButton playButton;
        [SerializeField] private LevelChainController levelChain;
        [SerializeField] private float sceneEntryDelay = 3f;
        [SerializeField] private string removeAdsOfferId = "remove_ads";

        [Header("Entry Sequence")]
        [SerializeField] private HomeInputGate inputGate;
        [SerializeField] private List<HomeEntryStepComponent> entrySteps = new();

        public event Action OnPlayClicked;

        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly IRemoveAdsGate _removeAdsGate;

        private readonly List<IUiSlotContent> _slotContents = new();
        private HomeEntrySequence _entrySequence;

        private HomeEntrySequence EntrySequence =>
            _entrySequence ??= new HomeEntrySequenceBuilder().AddRange(entrySteps).Build();

        public void ShowSceneEntry()
        {
            if (levelChain != null)
            {
                levelChain.Show(sceneEntryDelay);
            }

            RefreshSlotContents();
            // Vào scene lần đầu (không qua slide transition) → animate ngay.
            PlaySlotContentsEnter();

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

        private void RefreshSlotContents()
        {
            GetComponentsInChildren(true, _slotContents);
            for (int i = 0; i < _slotContents.Count; i++)
                _slotContents[i].Refresh();
        }

        private void PlaySlotContentsEnter()
        {
            GetComponentsInChildren(true, _slotContents);
            for (int i = 0; i < _slotContents.Count; i++)
                _slotContents[i].PlayEnter();
        }

        public override void Show(bool fromRight)
        {
            base.Show(fromRight);
            if (levelChain != null)
            {
                levelChain.Show(0f);
            }

            RefreshSlotContents();
        }

        /// <summary>
        /// Transition trượt vào Home xong → tween tăng tiến độ slider từ giá trị cũ → mới.
        /// </summary>
        protected override void OnShowComplete()
        {
            base.OnShowComplete();

            PlaySlotContentsEnter();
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


        public void TriggerPlay() => HandlePlayButtonClicked();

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
        /// </summary>
        private void ShowRemoveAdsOffer()
        {
            if (_removeAdsGate == null || !_removeAdsGate.TryPresent(removeAdsOfferId, RefreshSlotContents))
            {
                Debug.LogWarning($"[HomePage] Không present được offer '{removeAdsOfferId}' " +
                                 "(offerCatalog chưa wire hoặc offerId sai).");
            }
        }

        [ContextMenu("Test Reward")]
        private void TestReward()
        {
            var popupRW = PopupManager.Instance.Get<RewardPopup>();
            popupRW.Setup("Welcome back!", 100, new RewardData(ItemType.Coin, 100));
            PopupManager.Instance.Show<RewardPopup>();
        }
    }
}
