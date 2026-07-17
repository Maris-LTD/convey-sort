using MNV;
using System;
using System.Collections;
using System.Collections.Generic;
using Electron.Eject;
using MNV.Monetization;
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

        public event Action OnPlayClicked;
        
        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly HomeOfferPresenter _offerPresenter;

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
            CheckWelcomeBackGift();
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
        
        private IEnumerator ShowGiftWelcomeBack(WelcomeBackConfig currentConfig)
        {
            yield return new WaitForSeconds(sceneEntryDelay);
            RewardData[] rewards = currentConfig.ToRewards();
            WelcomeBackService.Claim(currentConfig);
            PopupManager.Instance.Show<RewardPopup>().Setup("Daily Reward!", rewards);

            yield return null;
            yield return new WaitUntil(() => !PopupManager.Instance.IsShowing<RewardPopup>());
            _offerPresenter?.Present();
        }


        private void CheckWelcomeBackGift()
        {
            WelcomeBackConfig currentConfig = WelcomeBackService.GetAvailableReward();

            if (currentConfig == null)
            {
                WelcomeBackService.MarkLoginNow();
                StartCoroutine(PresentOffersAfter(sceneEntryDelay + 0.5f));
                return;
            }

            StartCoroutine(ShowGiftWelcomeBack(currentConfig));
        }

        private IEnumerator PresentOffersAfter(float delay)
        {
            yield return new WaitForSeconds(delay);
            _offerPresenter?.Present();
        }
    }
}
