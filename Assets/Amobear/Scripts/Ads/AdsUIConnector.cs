using Amobear.Core;
using System;
using UnityEngine;

namespace ColorAMBPuzzle
{
    /// <summary>
    /// Bridges Ads layer → UIManager. Ads classes dispatch events; this connector opens the popups.
    /// Keeps UIManager/Popup references out of the Ads folder.
    /// </summary>
    public class AdsUIConnector : MonoBehaviour
    {
        private void OnEnable()
        {
            Server.Get<OnShowAdSimulationPopup>().AddListener(OnShowAdSimulation);
            Server.Get<OnShowAdNotAvailableNoti>().AddListener(OnShowAdNotAvailable);
            Server.Get<OnShowRemoveAdsPopup>().AddListener(OnShowRemoveAds);
        }

        private void OnDisable()
        {
            Server.Get<OnShowAdSimulationPopup>().RemoveListener(OnShowAdSimulation);
            Server.Get<OnShowAdNotAvailableNoti>().RemoveListener(OnShowAdNotAvailable);
            Server.Get<OnShowRemoveAdsPopup>().RemoveListener(OnShowRemoveAds);
        }

        private void OnShowAdSimulation(Action onComplete)
        {
            //UIManager.Instance.ShowPopup<PopupAds>(onComplete);
        }

        private void OnShowAdNotAvailable()
        {
            //UIManager.Instance.ShowPopup<PopupMiniNoti>(null).Show("Ad not available");
        }

        private void OnShowRemoveAds()
        {
            //UIManager.Instance.ShowPopup<PopupRemoveAds>(null);
        }
    }
}
