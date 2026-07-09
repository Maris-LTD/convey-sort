using MNV;
using System;
using System.Collections;
using System.Collections.Generic;
using Electron.Eject;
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
        
        public event Action OnPlayClicked;
        
        [Inject] private readonly IGameUserData _gameUserData;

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
    }
}
