using Electron.Eject;
using UnityEngine;
using UnityEngine.UI;

namespace MNV.Monetization
{
    public class OfferButton : MonoBehaviour
    {
        [SerializeField] private string offerId;
        [SerializeField] private Button button;

        [Inject] private readonly IOfferService _offerService;

        private void Awake()
        {
            if (button == null)
                button = GetComponent<Button>();

            button.onClick.AddListener(OnClick);
        }

        private void OnEnable()
        {
            _offerService.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            _offerService.Changed -= Refresh;
        }

        public void Refresh()
        {
            gameObject.SetActive(_offerService.IsAvailable(offerId));
        }

        private void OnClick()
        {
            _offerService.Show(offerId);
        }
    }
}
