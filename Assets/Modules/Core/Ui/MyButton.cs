using Electron.Eject;
using Games.Core.Services;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Games.Core.Ui
{
    [RequireComponent(typeof(Button))]
    public class MyButton : MonoBehaviour, IPointerDownHandler
    {
        [Inject] private readonly IUiFeedback _uiFeedback;

        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_button.interactable || _uiFeedback == null) return;
            _uiFeedback.PlayClickSound();
        }
    }
}
