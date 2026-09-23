using Electron.Eject;
using Games.Core.Services;
using UnityEngine.UI;

namespace Games.Modules.GameFlow
{
    using UnityEngine;

    public class SettingButton : MonoBehaviour
    {
        [SerializeField] private Button button;

        [Inject] private readonly IGamePopup _gamePopup;
        
        private void Awake()
        {
            button.onClick.AddListener(() =>
            {
                GameFlowAnalytics.Click(
                    GameFlowAnalytics.BtnSettings);
                _gamePopup.Show<PopupSettings>();
            });
        }
    }
}