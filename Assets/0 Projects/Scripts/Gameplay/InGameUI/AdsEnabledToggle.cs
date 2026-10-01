using Electron.Eject;
using Games.Modules.Ads;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Gameplay
{
    public class AdsEnabledToggle : MonoBehaviour
    {
        [SerializeField] private Toggle toggle;

        [Inject] private readonly IAdsSwitch _gameAdsService;

        private void Start()
        {
            toggle.SetIsOnWithoutNotify(_gameAdsService.IsAdsEnabled);
            toggle.onValueChanged.AddListener(HandleToggleChanged);
        }

        private void OnDestroy()
        {
            toggle.onValueChanged.RemoveListener(HandleToggleChanged);
        }

        private void HandleToggleChanged(bool isOn)
        {
            _gameAdsService.IsAdsEnabled = isOn;
        }
    }
}
