using Games.Core.Services;
using MNV;
using System;
using Electron.Eject;
using UnityEngine;

namespace BallSort.OutGame
{
    public class OutGameManager : MonoBehaviour
    {
        [SerializeField] private PageManager pageManager;
        [SerializeField] private HomePage homePage;
        
        private LoadingPopup _loadingPopup;
        private bool _tweenDone;
        private bool _levelReady;
        
        [Inject] readonly IGamePopup _gamePopup;
        [Inject] private readonly IGameLiveData _gameLiveData;
        
        public event Action OnPlayClicked;

        private void Start()
        {
            if (homePage != null)
            {
                homePage.OnPlayClicked += HandlePlayClicked;
            }
        }

        private void OnDestroy()
        {
            if (homePage != null)
            {
                homePage.OnPlayClicked -= HandlePlayClicked;
            }
        }

        private void HandlePlayClicked()
        {
            if (!_gameLiveData.HasLife())
            {
                _gamePopup.Show<MoreLivesPopup>()
                    .SetOnClose(ExecutePlay);
                return;
            }

            ExecutePlay();
        }

        private void ExecutePlay()
        {
            _loadingPopup = _gamePopup.Get<LoadingPopup>();
            if (_loadingPopup != null)
            {
                _loadingPopup.SetOnShowComplete(HandleOnPlayClicked);
            }

            _gamePopup.Show<LoadingPopup>();
            _loadingPopup.StartManualLoading();
        }

        public void PrepareSceneEntry()
        {
            ResetToHomePage();

            if (homePage != null)
            {
                homePage.gameObject.SetActive(true);
                homePage.ShowSceneEntry();
            }
        }

        private void ResetToHomePage()
        {
            if (pageManager == null && !PageManager.IsNullUnchecked)
            {
                pageManager = PageManager.Instance;
            }

            if (pageManager != null)
            {
                pageManager.ResetToHome();
            }
        }


        private void HandleOnPlayClicked()
        {
            _tweenDone = false;
            _levelReady = false;
            OnPlayClicked?.Invoke();
            _loadingPopup.TweenProgress(1, 0.5f, () =>
            {
                _tweenDone = true;
                TryHideLoading();
            });
        }

        public void FinishPlayLoading()
        {
            _levelReady = true;
            TryHideLoading();
        }

        private void TryHideLoading()
        {
            if (!_tweenDone || !_levelReady) return;

            _gamePopup.Hide<LoadingPopup>();
        }
    }
}