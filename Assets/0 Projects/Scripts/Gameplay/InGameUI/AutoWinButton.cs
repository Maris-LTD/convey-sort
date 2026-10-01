using BallSort.Gameplay.Events;
using Electron.Eject;
using Games.Core.Events;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Gameplay
{
    public class AutoWinButton : MonoBehaviour
    {
        [Inject] private readonly IEventBus _eventBus;
        
        private Button _button;
        
        private void  Awake()
        {
            _button = GetComponent<Button>();
            
            _button.onClick.AddListener(() =>
            {
                _eventBus.Publish(new GameWonEvent());
            });
        }
    }
}