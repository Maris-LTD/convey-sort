using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MNV
{
    [RequireComponent(typeof(Button))]
    public class MyButton : MonoBehaviour, IPointerDownHandler
    {
        public void OnPointerDown(PointerEventData eventData)
        {
            AudioManager.Instance.PlaySfx(SfxId.ButtonClick);
        }
    }
}