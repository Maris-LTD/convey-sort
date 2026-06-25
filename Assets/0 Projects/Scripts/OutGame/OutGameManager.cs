using MNV;
using System;
using BallSort.Adapter;
using UnityEngine;

namespace BallSort.OutGame
{
    public class OutGameManager : MonoBehaviour
    {
        [SerializeField] private PageManager pageManager;
        [SerializeField] private HomePage homePage;
        
        private LoadingPopup _loadingPopup;
        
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
            if (!GameDataAdapter.IsLiveRemain())
            {
                PopupManager.Instance.Show<MoreLivesPopup>();
                return;
            }
            
            _loadingPopup = PopupManager.Instance.Get<LoadingPopup>();
            if (_loadingPopup != null)
            {
                _loadingPopup.SetOnShowComplete(HandleOnPlayClicked);
            }
            
            PopupManager.Instance.Show<LoadingPopup>();
            _loadingPopup.StartManualLoading();
        }

        public void PrepareSceneEntry()
        {
            if (homePage != null)
            {
                homePage.ShowSceneEntry();
            }
        }


        private void HandleOnPlayClicked()
        {
            OnPlayClicked?.Invoke();
            _loadingPopup.TweenProgress(1, 0.5f, () => PopupManager.Instance.Hide<LoadingPopup>());
        }
    }
}