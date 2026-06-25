using MNV;
using UnityEngine.UI;

namespace BallSort.OutGame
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