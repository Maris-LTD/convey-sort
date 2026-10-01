using Electron.Eject;
using TMPro;
using UnityEngine;

namespace Games.Modules.Shop
{
    public class ReviveOfferCountdown : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;

        [Inject] private readonly IReviveOfferService _offerService;

        private bool _wasActive;

        private void Update()
        {
            if (_offerService == null)
                return;

            if (_offerService.IsOfferActive)
            {
                _wasActive = true;
                if (label != null)
                    label.text = Format(_offerService.RemainingSeconds);
            }
            else if (_wasActive)
            {
                _wasActive = false;
                _offerService.Expire();
            }
        }

        private static string Format(float seconds)
        {
            int total = Mathf.CeilToInt(seconds);
            return $"{total / 60:00}:{total % 60:00}";
        }
    }
}
