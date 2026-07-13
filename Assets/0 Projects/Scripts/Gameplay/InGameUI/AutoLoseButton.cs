using Electron.Eject;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Gameplay
{
    public class AutoLoseButton : MonoBehaviour
    {
        [Inject] private readonly IGameStatusService _gameStatusService;
        
        private Button _button;
        
        private void  Awake()
        {
            _button = GetComponent<Button>();
            
            _button.onClick.AddListener(() =>
            {
                _gameStatusService.SetGameLose();
            });
        }
    }
}