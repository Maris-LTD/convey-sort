using UnityEngine;
using UnityEngine.UI;

namespace MNV
{
    public class SettingToggle : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private GameObject onState;
        [SerializeField] private GameObject offState;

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
            if (button == null)
            {
                button = GetComponent<Button>();
            }
            button.onClick.AddListener(Toggle);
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
            if (button == null)
            {
                button = GetComponent<Button>();
            }
            // button.image.sprite = IsOn ? onState : offState;
            onState.SetActive(isOn);
            offState.SetActive(!isOn);
        }
    }
}