using BallSort.Adapter;
using MNV;
using UnityEngine;

namespace BallSort.Gameplay
{
    public class UiLightViewGate : MonoBehaviour
    {
        [SerializeField] private GameObject uiLightView;
        [SerializeField] private GameObject onLevelPanel;
        [SerializeField] private GameObject offLevelPanel;

        private void OnEnable()
        {
            Apply();
            RemoteConfigManager.OnFetchSuccess += Apply;
        }

        private void OnDisable()
        {
            RemoteConfigManager.OnFetchSuccess -= Apply;
        }

        private void Apply()
        {
            if (uiLightView == null) return;

            bool shouldShow = GameConfigAdapter.IsUiLightViewEnabled;
            if (uiLightView.activeSelf != shouldShow)
            {
                uiLightView.SetActive(shouldShow);
            }

            if (onLevelPanel != null)
            {
                onLevelPanel.SetActive(shouldShow);
            }

            if (offLevelPanel != null)
            {
                offLevelPanel?.SetActive(!shouldShow);
            }
        }
    }
}