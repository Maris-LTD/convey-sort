using UnityEngine;
using MNV;

namespace BallSort.GameFlow
{
    public class LoadingSceneController : MonoBehaviour
    {
        [SerializeField] private string targetSceneName = "Play";

        private void Awake()
        {
            Application.targetFrameRate = 60;
        }
        
        private void Start()
        {
            // Bypasses the show animation since we are in the loading scene
            LoadingPopup.SkipShowAnimation = true;

            // Show the loading popup and load the target scene
            var loadingPopup = PopupManager.Instance.Show<LoadingPopup>();
            if (loadingPopup != null)
            {
                loadingPopup.LoadScene(targetSceneName);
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