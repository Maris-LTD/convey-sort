using Electron.Eject;
using MNV;
using UnityEngine.UI;

namespace BallSort.OutGame
{
    using UnityEngine;

    public class SettingButton : MonoBehaviour
    {
        [SerializeField] private Button button;

        [Inject] private readonly IGamePopup _gamePopup;
        
        private void Awake()
        {
            button.onClick.AddListener(() => _gamePopup.Show<PopupSettings>());
        }
    }
}