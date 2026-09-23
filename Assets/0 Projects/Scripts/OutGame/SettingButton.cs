using Electron.Eject;
using Games.Core.Services;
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
            button.onClick.AddListener(() =>
            {
                Analytics.GameScreenAnalytics.Click(
                    VCGames.LiveOps.Analytics.Game.ElementId.BtnSettings);
                _gamePopup.Show<PopupSettings>();
            });
        }
    }
}