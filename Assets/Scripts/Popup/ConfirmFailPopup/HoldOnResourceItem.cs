using UnityEngine;

namespace MNV
{
    public class HoldOnResourceItem : MonoBehaviour
    {
        [SerializeField] private RectTransform resourceRect;
        [SerializeField] private TMPro.TextMeshProUGUI quantityText;
        [SerializeReference] private IHoldOnResourceBehaviour behaviour;

        public RectTransform ResourceRect => resourceRect != null ? resourceRect : GetComponent<RectTransform>();
        public IHoldOnResourceBehaviour Behaviour => behaviour;

        public bool Setup()
        {
            if (behaviour == null)
            {
                gameObject.SetActive(false);
                return false;
            }

            bool shouldShow = behaviour.ShouldShow();
            behaviour.OnSetup(shouldShow);
            gameObject.SetActive(shouldShow);

            if (shouldShow)
            {
                int quantity = behaviour.GetQuantity();
                if (quantityText != null)
                {
                    quantityText.text = $"-{quantity}";
                }
            }

            return shouldShow;
        }
    }
}
