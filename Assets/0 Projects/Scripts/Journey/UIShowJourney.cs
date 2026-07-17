using MNV;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BallSort.Journey
{
    public class UIShowJourney : MonoBehaviour, IPointerClickHandler
    {
        public void OnPointerClick(PointerEventData eventData)
        {
            PopupManager.Instance.Show<JourneyPopUp>();
        }
    }
}