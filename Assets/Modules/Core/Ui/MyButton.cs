using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MNV
{
    [RequireComponent(typeof(Button))]
    public class MyButton : MonoBehaviour, IPointerDownHandler
    {
        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_button.interactable) return;
            AudioManager.Instance.PlaySfx(SfxId.ButtonClick);
        }
    }
}