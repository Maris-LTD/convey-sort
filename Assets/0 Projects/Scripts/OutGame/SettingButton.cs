using MNV;
using UnityEngine.UI;

namespace VcGame.OutGame
{
    using UnityEngine;

    public class SettingButton : MonoBehaviour
    {
        [SerializeField] private Button button;

        private void Awake()
        {
            button.onClick.AddListener(() => PopupManager.Instance.Show<PopupSettings>());
        }
    }
}