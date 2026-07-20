using System.Collections.Generic;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class ContinueHolderView : MonoBehaviour
    {
        [SerializeField] private HolderView holderView;

        [SerializeField] private GameObject mode4;
        [SerializeField] private GameObject mode6;
        [SerializeField] private GameObject mode8;

        [SerializeField] private List<Transform> slots4;
        [SerializeField] private List<Transform> slots6;
        [SerializeField] private List<Transform> slots8;

        public void SetMode(int slotCount)
        {
            if (mode4 != null) mode4.SetActive(slotCount <= 4);
            if (mode6 != null) mode6.SetActive(slotCount == 6);
            if (mode8 != null) mode8.SetActive(slotCount >= 8);

            var slots = slotCount <= 4 ? slots4 : slotCount == 6 ? slots6 : slots8;
            if (holderView != null && slots != null) holderView.OverrideSlots(slots);
        }
    }
}
