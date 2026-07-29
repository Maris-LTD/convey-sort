using MNV;
using System;
using System.Collections;
using System.Collections.Generic;
using BallSort.Adapter;
using BallSort.UserSegment;
using _0_Projects.Scripts.OutGame.DailyBonus;
using Electron.Eject;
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
        [SerializeField] private DailyBonusConfig dailyBonusConfig;

        public event Action OnPlayClicked;
        
        [Inject] private readonly IGameCoinData _gameCoinData;
        [Inject] private readonly IGameUserData _gameUserData;
        [Inject] private readonly HomeOfferPresenter _offerPresenter;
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

            playButton.SetInteract(false);
            blockedButtons.ForEach(b => b.interactable = false);
            StartCoroutine(EntrySequence());
        }

        private IEnumerator EntrySequence()
        {
            yield return new WaitForSeconds(sceneEntryDelay);

            yield return CollectDefaultCoin();
            yield return ClaimWelcomeBack();
            yield return PresentOffers();
            
            yield return PlayCoinFly();
            yield return DailyBonus.CheckAndShow();
            yield return CheckToRequestNotify();

            playButton.SetInteract(true);
            blockedButtons.ForEach(b => b.interactable = true);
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

        private IEnumerator CollectDefaultCoin()
        {
            if (_gameCoinData.IsCollectDefaultCoin)
                yield break;

            if (_gameUserData.Level != GameConfigAdapter.LevelForcePlay)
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
            if (_gameUserData.Level != GameConfigAdapter.LevelForcePlay)
            {
                yield break;
            }

            // Để tạm đây, sau này có thể check điều kiện để request permission
            NotificationService.RequestPermission();
        }                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             

        private IEnumerator PlayCoinFly()
        {
            if (coinRewardPresenter == null || !coinRewardPresenter.CanPlayAnim())
                yield break;

            bool done = false;
            coinRewardPresenter.Play(() => done = true);
            yield return new WaitUntil(() => done);
        }
    }
}
