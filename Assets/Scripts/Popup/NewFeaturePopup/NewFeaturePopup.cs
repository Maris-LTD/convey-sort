using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MNV.NewFeaturePopup
{
    [PopupPath("UI/Popups/NewFeaturePopup")]
    public class NewFeaturePopup : PopupBase
    {
        [SerializeField] private Image featureIcon;
        [SerializeField] private TMP_Text featureName;
        [SerializeField] private TMP_Text featureDescription;
        [SerializeField] private Button continueButton;

        private Action _onContinue;

        public override void Init()
        {
            if (continueButton != null)
                continueButton.onClick.AddListener(OnClickContinue);
        }

        public void Setup(Sprite icon, string featureTitle, string description, Action onContinue)
        {
            if (featureIcon != null)
                featureIcon.sprite = icon;

            if (featureName != null)
                featureName.text = featureTitle;

            if (featureDescription != null)
                featureDescription.text = description;

            _onContinue = onContinue;
        }

        private void OnClickContinue()
        {
            Action callback = _onContinue;
            _onContinue = null;

            Hide();
            callback?.Invoke();
        }
    }
}
