using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Games.Modules.Shop
{
    public class ShopPageIndicator : MonoBehaviour
    {
        [Serializable]
        private class Knob
        {
            public GameObject root;
            public Button button;
            public GameObject selectedVisual;
            public GameObject unselectedVisual;
        }

        [SerializeField] private List<Knob> knobs = new();

        public event Action<int> OnKnobClicked;

        private void Awake()
        {
            for (int i = 0; i < knobs.Count; i++)
            {
                int index = i;
                knobs[i].button.onClick.AddListener(() => OnKnobClicked?.Invoke(index));
            }
        }

        public void Setup(int count)
        {
            for (int i = 0; i < knobs.Count; i++)
                knobs[i].root.SetActive(i < count);
        }

        public void SetSelected(int index)
        {
            for (int i = 0; i < knobs.Count; i++)
            {
                bool selected = i == index;
                if (knobs[i].selectedVisual != null)
                    knobs[i].selectedVisual.SetActive(selected);
                if (knobs[i].unselectedVisual != null)
                    knobs[i].unselectedVisual.SetActive(!selected);
            }
        }
    }
}
