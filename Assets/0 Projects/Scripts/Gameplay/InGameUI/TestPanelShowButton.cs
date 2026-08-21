using BallSort.Global;
using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Gameplay
{
    public class TestPanelShowButton : MonoBehaviour
    {
        [SerializeField] private Button showButton;

        private void Awake()
        {
            if (!AppBuildVariant.TestToolsEnabled)
            {
                gameObject.SetActive(false);
                return;
            }

            if (showButton == null)
                showButton = GetComponent<Button>();

            showButton.onClick.AddListener(HandleShow);
        }

        private void OnDestroy()
        {
            if (showButton != null)
                showButton.onClick.RemoveListener(HandleShow);
        }

        private void HandleShow()
        {
            TestPanel.SetVisible(true);
        }
    }
}
