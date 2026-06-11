using UnityEngine;
using MNV;

namespace VcGame.GameFlow
{
    public class LoadingSceneController : MonoBehaviour
    {
        [SerializeField] private string targetSceneName = "Play";

        private void Start()
        {
            // Show the loading popup and load the target scene
            var loadingPopup = PopupManager.Instance.Show<LoadingPopup>();
            if (loadingPopup != null)
            {
                loadingPopup.LoadScene(targetSceneName, isForceShow: true);
            }
            else
            {
                Debug.LogError("Failed to show LoadingPopup!");
                // Fallback to loading directly if popup is missing
                UnityEngine.SceneManagement.SceneManager.LoadScene(targetSceneName);
            }
        }
    }
}