using System.Collections;
using MNV;
using UnityEngine;

namespace BallSort.OutGame
{
    public class NoInternetGate : MonoBehaviour
    {
        [SerializeField] private float checkInterval = 1f;

        private void OnEnable()
        {
            StartCoroutine(WatchConnection());
        }

        private void OnDisable()
        {
            if (PopupManager.IsNull)
                return;

            if (PopupManager.Instance.IsShowing<NoInternetPopup>())
                PopupManager.Instance.Hide<NoInternetPopup>();
        }

        private IEnumerator WatchConnection()
        {
            while (true)
            {
                Evaluate();

                yield return new WaitForSecondsRealtime(checkInterval);
            }
        }

        private void Evaluate()
        {
            if (PopupManager.IsNull)
                return;

            PopupManager popupManager = PopupManager.Instance;

            if (!InternetStatus.ShouldBlock)
            {
                if (popupManager.IsShowing<NoInternetPopup>())
                    popupManager.Hide<NoInternetPopup>();

                return;
            }

            if (!popupManager.IsShowing<NoInternetPopup>())
            {
                popupManager.Show<NoInternetPopup>();

                return;
            }

            NoInternetPopup popup = popupManager.Get<NoInternetPopup>();

            if (popup != null)
                popup.transform.SetAsLastSibling();
        }
    }
}
