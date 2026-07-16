using BallSort.GameFlow;
using Electron.Eject;
using MNV;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Gameplay
{
    public class GoToSpecificLevelButton : MonoBehaviour
    {
        [SerializeField] private TMP_InputField inputField;
        [SerializeField] private Button goButton;

        [Inject] private readonly IGamePopup _gamePopup;
        [Inject] private readonly ILevelFlowService _levelFlowService;
        
        private LoadingPopup _loadingPopup;
        
        private void Awake()
        {
            goButton.onClick.AddListener(HandleGoToSpecificLevel);
        }

        private void HandleGoToSpecificLevel()
        {
            var level = int.Parse(inputField.text);
            UserData.Data.level = level;
            _loadingPopup = _gamePopup.Get<LoadingPopup>();
            if (_loadingPopup != null)
            {
                _loadingPopup.SetOnShowComplete(() =>
                {
                    _levelFlowService.ToggleInGame(level);
                    _loadingPopup.TweenProgress(1, 0.5f, () => _gamePopup.Hide<LoadingPopup>());
                });
            }

            _gamePopup.Show<LoadingPopup>();
            _loadingPopup.StartManualLoading();
        }
    }
}