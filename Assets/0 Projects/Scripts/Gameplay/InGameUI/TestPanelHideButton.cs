using UnityEngine;
using UnityEngine.UI;

namespace BallSort.Gameplay
{
    public class TestPanelHideButton : MonoBehaviour
    {
        [SerializeField] private Button hideButton;

        private void Awake()
        {
            if (hideButton == null)
                hideButton = GetComponent<Button>();

            hideButton.onClick.AddListener(HandleHide);
        }

        private void OnDestroy()
        {
            if (hideButton != null)
                hideButton.onClick.RemoveListener(HandleHide);
        }

        private void HandleHide()
        {
            TestPanel.SetVisible(false);
        }
    }
}
