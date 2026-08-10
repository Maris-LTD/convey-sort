using Electron.Eject;
using UnityEngine;
using MNV;

namespace BallSort.GameFlow
{
    public class LoadingSceneController : MonoBehaviour
    {
        [SerializeField] private string targetSceneName = "Play";
        [SerializeField] private ShaderVariantCollection shaderVariantCollection;

        [Inject] readonly IGamePopup _gamePopup;
        [Inject] readonly IGameAdsService _gameAdsService;

        private void Awake()
        {
            Application.targetFrameRate = 60;

            if (shaderVariantCollection != null && !shaderVariantCollection.isWarmedUp)
            {
                shaderVariantCollection.WarmUp();
            }

#if !UNITY_EDITOR
          // Debug.unityLogger.logEnabled = false;
#endif
        }

        private void Start()
        {
            // Bypasses the show animation since we are in the loading scene
            LoadingPopup.SkipShowAnimation = true;

            // Show the loading popup and load the target scene
            var loadingPopup = _gamePopup.Show<LoadingPopup>();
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

            _gameAdsService.CanShowReward(RewardPlacement.Victory);
        }
    }
}