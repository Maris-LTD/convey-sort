using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VcGame.AnimationSequencer;

namespace MNV.WinPopup
{
    [PopupPath("UI/Popups/WinPopup")]
    public class WinPopup : PopupBase
    {
        [SerializeField] private Button defaultNextButton;
        [SerializeField] private Button adsNextButton;
        [SerializeField] private AdsGroupDetector adsGroupDetector;
        [SerializeField] private NewFeatureBar newFeatureBar;
        [SerializeField] private AnimationHelper animationHelper;

        [SerializeField] private TMP_Text defaultCoin;
        [SerializeField] private TMP_Text adsCoin;

        public event Action OnClaimAdsNext;
        public event Action OnClaimDefaultNext;

        private float _coin = 10;
        private int _levelCompleted;

        protected override void Awake()
        {
            base.Awake();

            if (adsNextButton != null)
                adsNextButton.onClick.AddListener(OnClickAdsNext);

            if (defaultNextButton != null)
                defaultNextButton.onClick.AddListener(OnClickDefaultNext);

            if (adsGroupDetector == null)
                adsGroupDetector = GetComponentInChildren<AdsGroupDetector>();

            if (newFeatureBar == null)
                newFeatureBar = GetComponentInChildren<NewFeatureBar>(true);
            
            adsGroupDetector.OnMultiplierChanged += OnMultiplierChange;
        }

        public override void Show()
        {
            if (IsShowing)
                return;

            IsShowing = true;

            gameObject.SetActive(true);
            
            animationHelper.StartAnimation();
            
            defaultCoin.text = $"+{_coin}";
            adsCoin.text = $"+{_coin * adsGroupDetector.GetCurrentMultiplier()}";
        }

        public override void Hide()
        {
            if (!IsShowing)
                return;

            IsShowing = false;
            
            gameObject.SetActive(false);
            adsGroupDetector.ResetMoving();
        }

        public void Setup(int levelCompleted)
        {
            _levelCompleted = levelCompleted;
            if (newFeatureBar != null)
                newFeatureBar.Initialize(_levelCompleted);
        }

        public override void Refresh()
        {
            base.Refresh();

            if (adsGroupDetector != null)
                adsGroupDetector.StartRunning();

            if (newFeatureBar != null && newFeatureBar.gameObject.activeSelf)
                newFeatureBar.StartManually();
        }

        private void OnClickAdsNext()
        {
            if (adsGroupDetector != null)
            {
                float multiplier = adsGroupDetector.StopRunning();
                Debug.Log($"[WinPopup] Claim with multiplier: {multiplier}");
                // Handle ads reward with multiplier here
            }
            OnClaimAdsNext?.Invoke();
        }

        private void OnClickDefaultNext()
        {
            if (adsGroupDetector != null)
                adsGroupDetector.StopRunning();

            Debug.Log("[WinPopup] Claim default reward (1.0x)");
            OnClaimDefaultNext?.Invoke();
        }

        private void OnMultiplierChange(float multiplier)
        {
            adsCoin.text = $"+{multiplier * _coin}";
        }
    }
}