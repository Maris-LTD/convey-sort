using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class SettingToggle : MonoBehaviour
    {
        [SerializeField] private List<Button> button;

        [SerializeField] private Image outBg;
        [SerializeField] private Image inBg;
        [SerializeField] private Image icon;

        [SerializeField] private Sprite outBgOn;
        [SerializeField] private Sprite inBgOn;
        [SerializeField] private Sprite outBgOff;
        [SerializeField] private Sprite inBgOff;
        [SerializeField] private Sprite iconOn;
        [SerializeField] private Sprite iconOff;

        private bool isOn;

        public bool IsOn => isOn;

        public System.Action<bool> OnValueChanged;

        public void Setup(bool value)
        {
            isOn = value;
            Refresh();
        }

        private void Awake()
        {
            button.ForEach(x => x.onClick.AddListener(Toggle));
        }

        private void Toggle()
        {
            isOn = !isOn;

            Refresh();

            OnValueChanged?.Invoke(isOn);

            AudioManager.Instance.PlaySfx(SfxId.ButtonClick);
        }

        private void Refresh()
        {
            if (outBg != null)
            {
                outBg.sprite = IsOn ? outBgOn : outBgOff;
            }

            if (inBg != null)
            {
                inBg.sprite = IsOn ? inBgOn : inBgOff;
            }

            if (icon != null)
            {
                icon.sprite = IsOn ? iconOn : iconOff;
            }
        }
    }
}